using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace ColdKey;

public static class HotkeyManagerExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void SplitKeys(Keys keys, out byte key, out byte modifierMask)
    {
        key = (byte)((int)keys & 0xFF);
        modifierMask = (byte)((int)keys & 0xFF0000);
    }

    extension(HotkeyManager hotkeyManager)
    {
        #region (Un)Register
        /// <summary>
        /// Creates a hotkey registration with a synchronous callback.
        /// </summary>
        /// <param name="keys">A <see cref="Keys"/> value that specifies the key and modifiers of the hotkey.</param>
        /// <param name="callback">An <see cref="Action"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Register(Keys keys, Action callback)
        {
            if (!TryRegister(hotkeyManager, keys, callback))
            {
                throw new InvalidOperationException("Hotkey already registered.");
            }
        }
        /// <summary>
        /// Creates a hotkey registration with an asynchronous callback.
        /// </summary>
        /// <param name="keys">A <see cref="Keys"/> value that specifies the key and modifiers of the hotkey.</param>
#if !NET8_0_OR_GREATER
        /// <param name="callback">A <see cref="Task"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Register(Keys keys, Func<Task> callback)
#else
        /// <param name="callback">A <see cref="ValueTask"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Register(Keys keys, Func<ValueTask> callback)
#endif
        {
            if (!TryRegister(hotkeyManager, keys, callback))
            {
                throw new InvalidOperationException("Hotkey already registered.");
            }
        }

        /// <summary>
        /// Creates a hotkey registration with a synchronous callback.
        /// </summary>
        /// <param name="keys">A <see cref="Keys"/> value that specifies the key and modifiers of the hotkey.</param>
        /// <param name="callback">An <see cref="Action"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRegister(Keys keys, Action callback)
        {
            SplitKeys(keys, out var key, out var modifiers);
            return !hotkeyManager.TryRegister(key, modifiers, callback);
        }
        /// <summary>
        /// Creates a hotkey registration with an asynchronous callback.
        /// </summary>
        /// <param name="keys">A <see cref="Keys"/> value that specifies the key and modifiers of the hotkey.</param>
#if !NET8_0_OR_GREATER
        /// <param name="callback">A <see cref="Task"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRegister(Keys keys, Func<Task> callback)
#else
        /// <param name="callback">A <see cref="ValueTask"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRegister(Keys keys, Func<ValueTask> callback)
#endif
        {
            SplitKeys(keys, out var key, out var modifiers);
            return !hotkeyManager.TryRegister(key, modifiers, callback);
        }

        /// <summary>
        /// Unregisters a previously registered hotkey.
        /// </summary>
        /// <param name="keys">A <see cref="Keys"/> value that specifies the key and modifiers of the hotkey.</param>
        /// <returns><see langword="true"/> if a hotkey with that combination was found and unregistered, otherwise <see langword="false"/>.</returns>
        public bool Unregister(Keys keys)
        {
            SplitKeys(keys, out var key, out var modifiers);
            return !hotkeyManager.Unregister(key, modifiers);
        }
        #endregion
    }
}
