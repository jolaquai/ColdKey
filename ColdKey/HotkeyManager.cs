using System.Collections.Concurrent;
using System.ComponentModel;
using System.Reflection;

namespace ColdKey;

/// <summary>
/// Represents a global hotkey manager that can register and handle system-wide hotkeys.
/// </summary>
public sealed class HotkeyManager : IDisposable
{
    private readonly ConcurrentDictionary<ulong, object> _hotkeys = new ConcurrentDictionary<ulong, object>();
    private readonly BlockingCollection<object> _callbackQueue = new BlockingCollection<object>(new ConcurrentQueue<object>());
    private readonly Thread _pumpThread;
    private readonly Thread _workerThread;
    private readonly Interop.LowLevelKeyboardProc _proc;
    private readonly IntPtr _hookId;
    private readonly bool _ownsPump;
    private uint _pumpThreadId;

    /// <summary>
    /// Initializes a new <see cref="HotkeyManager"/>.
    /// </summary>
    /// <param name="autoCreateMessagePump">Whether to automatically create a message pump thread if none exists.</param>
    /// <exception cref="InvalidOperationException">Thrown if no message loop is available and <paramref name="autoCreateMessagePump"/> is <see langword="false"/>, or if hooking into the message loop has failed.</exception>
    public HotkeyManager(bool autoCreateMessagePump = true)
    {
        _proc = HookCallback;

        _workerThread = new Thread(ProcessCallbacks)
        {
            IsBackground = true,
            Name = "HotkeyWorker"
        };
        _workerThread.Start();

        if (Interop.HasMessageLoop())
        {
            _hookId = InstallHook();
            _ownsPump = false;
        }
        else if (autoCreateMessagePump)
        {
            using var ready = new ManualResetEventSlim();

            Exception initEx = null;
            var hookId = IntPtr.Zero;

            _pumpThread = new Thread(() =>
            {
                _pumpThreadId = Interop.GetCurrentThreadId();
                try
                {
                    hookId = InstallHook();
                }
                catch (Exception ex)
                {
                    initEx = ex;
                }
                finally
                {
                    ready.Set();
                }

                if (initEx == null)
                {
                    HotkeyManagerHelpers.RunMessageLoop();
                }
            })
            {
                IsBackground = true,
                Name = "HotkeyPump"
            };

            _pumpThread.SetApartmentState(ApartmentState.STA);
            _pumpThread.Start();
            ready.Wait();

            if (initEx != null)
            {
                throw new InvalidOperationException("Hook installation failed.", initEx);
            }

            _hookId = hookId;
            _ownsPump = true;
        }
        else
        {
            throw new InvalidOperationException("No message loop. Use autoCreateMessagePump: true or call from UI thread.");
        }
    }

    /// <summary>
    /// Occurs when a hotkey handler throws an unhandled exception.
    /// </summary>
    public event Action<Exception> HandlerFaulted;

    #region Hook handling, callbacks
    private IntPtr InstallHook()
    {
        var hook = Interop.SetWindowsHookExW(Interop.WH_KEYBOARD_LL, _proc, Interop.GetModuleHandle(IntPtr.Zero), 0);
        if (hook == IntPtr.Zero)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error());
        }

        return hook;
    }
    private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
    {
        if (disposed == 0 && nCode >= 0 && (wParam == (IntPtr)Interop.WM_KEYDOWN || wParam == (IntPtr)Interop.WM_SYSKEYDOWN))
        {
            var kb = Marshal.PtrToStructure<Interop.KBDLLHOOKSTRUCT>(lParam);

            var key = HotkeyManagerHelpers.PackKey((byte)kb.vkCode, HotkeyManagerHelpers.GetModifiersFast());

            if (_hotkeys.TryGetValue(key, out var action))
            {
                _callbackQueue.Add(action);
                return (IntPtr)1;
            }
        }
        return Interop.CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
    }
    private void ProcessCallbacks()
    {
        foreach (var obj in _callbackQueue.GetConsumingEnumerable())
        {
            try
            {
                switch (obj)
                {
                    case Action action:
                        action();
                        break;
#if NET8_0_OR_GREATER
                    case Func<ValueTask> funcValueTask:
                    {
                        var vt = funcValueTask();
                        if (!vt.IsCompletedSuccessfully)
                        {
                            vt.AsTask().ContinueWith(t => BubbleOutException(t.Exception), TaskContinuationOptions.OnlyOnFaulted);
                        }
                        break;
                    }
#else
                    case Func<Task> funcTask:
                    {
                        var task = funcTask();
                        // There is no ValueTask or Task.IsCompletedSuccessfully in net462, so this disgusting double-check is the best we can do
                        if (!task.IsCompleted)
                        {
                            task.ContinueWith(t =>
                            {
                                if (t.Exception is not null)
                                {
                                    BubbleOutException(t.Exception);
                                }
                            }, TaskContinuationOptions.OnlyOnFaulted);
                        }
                        break;
                    }
#endif
                }
            }
            catch (Exception ex)
            {
                BubbleOutException(ex);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
#if NET8_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.DoesNotReturn]
#endif
        void BubbleOutException(Exception ex) => HandlerFaulted?.Invoke(ex);
    }
    #endregion

    #region (Un)Register
    /// <summary>
    /// Creates a hotkey registration with a synchronous callback.
    /// </summary>
    /// <param name="key">The Windows virtual key code of the hotkey. For convenience, a common subset of the valid key codes is defined in <see cref="VirtualKeyBytes"/>.</param>
    /// <param name="modifiers">The modifier keys (Ctrl, Alt, Shift, Win) as a bitmask. For convenience, the modifier bits are defined in <see cref="ModifierKeyBytes"/>.</param>
    /// <param name="callback">An <see cref="Action"/> to invoke when the hotkey is pressed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Register(byte key, byte modifiers, Action callback)
    {
        if (!TryRegister(key, modifiers, callback))
        {
            throw new InvalidOperationException("Hotkey already registered.");
        }
    }
    /// <summary>
    /// Creates a hotkey registration with an asynchronous callback.
    /// </summary>
    /// <param name="key">The Windows virtual key code of the hotkey. For convenience, a common subset of the valid key codes is defined in <see cref="VirtualKeyBytes"/>.</param>
    /// <param name="modifiers">The modifier keys (Ctrl, Alt, Shift, Win) as a bitmask. For convenience, the modifier bits are defined in <see cref="ModifierKeyBytes"/>.</param>
#if !NET8_0_OR_GREATER
    /// <param name="callback">A <see cref="Task"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Register(byte key, byte modifiers, Func<Task> callback)
#else
    /// <param name="callback">A <see cref="ValueTask"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Register(byte key, byte modifiers, Func<ValueTask> callback)
#endif
    {
        if (!TryRegister(key, modifiers, callback))
        {
            throw new InvalidOperationException("Hotkey already registered.");
        }
    }

    /// <summary>
    /// Creates a hotkey registration with a synchronous callback.
    /// </summary>
    /// <param name="key">The Windows virtual key code of the hotkey. For convenience, a common subset of the valid key codes is defined in <see cref="VirtualKeyBytes"/>.</param>
    /// <param name="modifiers">The modifier keys (Ctrl, Alt, Shift, Win) as a bitmask. For convenience, the modifier bits are defined in <see cref="ModifierKeyBytes"/>.</param>
    /// <param name="callback">An <see cref="Action"/> to invoke when the hotkey is pressed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryRegister(byte key, byte modifiers, Action callback)
    {
        return !_hotkeys.TryAdd(HotkeyManagerHelpers.PackKey(key, modifiers), callback);
    }
    /// <summary>
    /// Creates a hotkey registration with an asynchronous callback.
    /// </summary>
    /// <param name="key">The Windows virtual key code of the hotkey. For convenience, a common subset of the valid key codes is defined in <see cref="VirtualKeyBytes"/>.</param>
    /// <param name="modifiers">The modifier keys (Ctrl, Alt, Shift, Win) as a bitmask. For convenience, the modifier bits are defined in <see cref="ModifierKeyBytes"/>.</param>
#if !NET8_0_OR_GREATER
    /// <param name="callback">A <see cref="Task"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryRegister(byte key, byte modifiers, Func<Task> callback)
#else
    /// <param name="callback">A <see cref="ValueTask"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryRegister(byte key, byte modifiers, Func<ValueTask> callback)
#endif
    {
        return !_hotkeys.TryAdd(HotkeyManagerHelpers.PackKey(key, modifiers), callback);
    }

    /// <summary>
    /// Unregisters a previously registered hotkey.
    /// </summary>
    /// <param name="key">The Windows virtual key code of the hotkey. For convenience, a common subset of the valid key codes is defined in <see cref="VirtualKeyBytes"/>.</param>
    /// <param name="modifiers">The modifier keys (Ctrl, Alt, Shift, Win) as a bitmask. For convenience, the modifier bits are defined in <see cref="ModifierKeyBytes"/>.</param>
    /// <returns><see langword="true"/> if a hotkey with that combination was found and unregistered, otherwise <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Unregister(byte key, byte modifiers) => _hotkeys.TryRemove(HotkeyManagerHelpers.PackKey(key, modifiers), out _);
    #endregion

    #region Cleanup
    private volatile int disposed;
    /// <summary>
    /// Disposes the <see cref="HotkeyManager"/>, removing all registered hotkeys and stopping the message pump if owned.
    /// </summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref disposed, 1) == 1)
        {
            return;
        }

        Interop.UnhookWindowsHookEx(_hookId);
        _callbackQueue.CompleteAdding();

        if (_ownsPump && _pumpThreadId != 0)
        {
            Interop.PostThreadMessageW(_pumpThreadId, Interop.WM_QUIT, IntPtr.Zero, IntPtr.Zero);
            _pumpThread?.Join(500);
        }

        _workerThread.Join(500);
        _callbackQueue.Dispose();
    }
    #endregion
}