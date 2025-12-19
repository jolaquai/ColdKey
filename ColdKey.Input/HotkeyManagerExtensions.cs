using System.Runtime.CompilerServices;
using Windows.System;

namespace ColdKey;

public static class HotkeyManagerExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ConvertKeys(VirtualKey keyEnum, VirtualKeyModifiers modifiers, out byte key, out byte modifierMask)
    {
        key = (byte)keyEnum;
        modifierMask = (byte)modifiers;
    }

    extension(HotkeyManager hotkeyManager)
    {
        #region (Un)Register
        /// <summary>
        /// Creates a hotkey registration with a synchronous callback.
        /// </summary>
        /// <param name="key">A <see cref="VirtualKey"/> that specifies the key of the hotkey.</param>
        /// <param name="modifiers">A <see cref="VirtualKeyModifiers"/> value that specifies the modifier keys (Ctrl, Alt, Shift, Win) for the hotkey.</param>
        /// <param name="callback">An <see cref="Action"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Register(VirtualKey key, VirtualKeyModifiers modifiers, Action callback)
        {
            if (!TryRegister(hotkeyManager, key, modifiers, callback))
            {
                throw new InvalidOperationException("Hotkey already registered.");
            }
        }
        /// <summary>
        /// Creates a hotkey registration with an asynchronous callback.
        /// </summary>
        /// <param name="key">A <see cref="VirtualKey"/> that specifies the key of the hotkey.</param>
        /// <param name="modifiers">A <see cref="VirtualKeyModifiers"/> value that specifies the modifier keys (Ctrl, Alt, Shift, Win) for the hotkey.</param>
#if !NET8_0_OR_GREATER
        /// <param name="callback">A <see cref="Task"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Register(VirtualKey key, VirtualKeyModifiers modifiers, Func<Task> callback)
#else
        /// <param name="callback">A <see cref="ValueTask"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Register(VirtualKey key, VirtualKeyModifiers modifiers, Func<ValueTask> callback)
#endif
        {
            if (!TryRegister(hotkeyManager, key, modifiers, callback))
            {
                throw new InvalidOperationException("Hotkey already registered.");
            }
        }

        /// <summary>
        /// Creates a hotkey registration with a synchronous callback.
        /// </summary>
        /// <param name="key">A <see cref="VirtualKey"/> that specifies the key of the hotkey.</param>
        /// <param name="modifiers">A <see cref="VirtualKeyModifiers"/> value that specifies the modifier keys (Ctrl, Alt, Shift, Win) for the hotkey.</param>
        /// <param name="callback">An <see cref="Action"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRegister(VirtualKey key, VirtualKeyModifiers modifiers, Action callback)
        {
            ConvertKeys(key, modifiers, out var keyVal, out var modifierVal);
            return !hotkeyManager.TryRegister(keyVal, modifierVal, callback);
        }
        /// <summary>
        /// Creates a hotkey registration with an asynchronous callback.
        /// </summary>
        /// <param name="key">A <see cref="VirtualKey"/> that specifies the key of the hotkey.</param>
        /// <param name="modifiers">A <see cref="VirtualKeyModifiers"/> value that specifies the modifier keys (Ctrl, Alt, Shift, Win) for the hotkey.</param>
#if !NET8_0_OR_GREATER
        /// <param name="callback">A <see cref="Task"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRegister(VirtualKey key, VirtualKeyModifiers modifiers, Func<Task> callback)
#else
        /// <param name="callback">A <see cref="ValueTask"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRegister(VirtualKey key, VirtualKeyModifiers modifiers, Func<ValueTask> callback)
#endif
        {
            ConvertKeys(key, modifiers, out var keyVal, out var modifierVal);
            return !hotkeyManager.TryRegister(keyVal, modifierVal, callback);
        }

        /// <summary>
        /// Unregisters a previously registered hotkey.
        /// </summary>
        /// <param name="key">A <see cref="VirtualKey"/> that specifies the key of the hotkey.</param>
        /// <param name="modifiers">A <see cref="VirtualKeyModifiers"/> value that specifies the modifier keys (Ctrl, Alt, Shift, Win) for the hotkey.</param>
        /// <returns><see langword="true"/> if a hotkey with that combination was found and unregistered, otherwise <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Unregister(VirtualKey key, VirtualKeyModifiers modifiers)
        {
            ConvertKeys(key, modifiers, out var keyVal, out var modifierVal);
            return hotkeyManager.Unregister(keyVal, modifierVal);
        }
        #endregion
    }
}
