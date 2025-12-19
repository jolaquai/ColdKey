using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ColdKey;

public static class HotkeyManagerExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ConvertKeys(Key keyEnum, ModifierKeys modifiers, out byte key, out byte modifierMask)
    {
        key = (byte)KeyInterop.VirtualKeyFromKey(keyEnum);
        modifierMask = (byte)modifiers;
    }

    extension(HotkeyManager hotkeyManager)
    {
        #region (Un)Register
        /// <summary>
        /// Creates a hotkey registration with a synchronous callback.
        /// </summary>
        /// <param name="key">The Windows virtual key code of the hotkey. For convenience, a common subset of the valid key codes is defined in <see cref="VirtualKeyBytes"/>.</param>
        /// <param name="modifiers">The modifier keys (Ctrl, Alt, Shift, Win) as a bitmask. For convenience, the modifier bits are defined in <see cref="ModifierKeyBytes"/>.</param>
        /// <param name="callback">An <see cref="Action"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Register(Key key, ModifierKeys modifiers, Action callback)
        {
            if (!TryRegister(hotkeyManager, key, modifiers, callback))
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
        public void Register(Key key, ModifierKeys modifiers, Func<Task> callback)
#else
        /// <param name="callback">A <see cref="ValueTask"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Register(Key key, ModifierKeys modifiers, Func<ValueTask> callback)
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
        /// <param name="key">The Windows virtual key code of the hotkey. For convenience, a common subset of the valid key codes is defined in <see cref="VirtualKeyBytes"/>.</param>
        /// <param name="modifiers">The modifier keys (Ctrl, Alt, Shift, Win) as a bitmask. For convenience, the modifier bits are defined in <see cref="ModifierKeyBytes"/>.</param>
        /// <param name="callback">An <see cref="Action"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRegister(Key key, ModifierKeys modifiers, Action callback)
        {
            ConvertKeys(key, modifiers, out var keyVal, out var modifierVal);
            return !hotkeyManager.TryRegister(keyVal, modifierVal, callback);
        }
        /// <summary>
        /// Creates a hotkey registration with an asynchronous callback.
        /// </summary>
        /// <param name="key">The Windows virtual key code of the hotkey. For convenience, a common subset of the valid key codes is defined in <see cref="VirtualKeyBytes"/>.</param>
        /// <param name="modifiers">The modifier keys (Ctrl, Alt, Shift, Win) as a bitmask. For convenience, the modifier bits are defined in <see cref="ModifierKeyBytes"/>.</param>
#if !NET8_0_OR_GREATER
        /// <param name="callback">A <see cref="Task"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRegister(Key key, ModifierKeys modifiers, Func<Task> callback)
#else
        /// <param name="callback">A <see cref="ValueTask"/>-returning <see cref="Func{TResult}"/> to invoke when the hotkey is pressed.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRegister(Key key, ModifierKeys modifiers, Func<ValueTask> callback)
#endif
        {
            ConvertKeys(key, modifiers, out var keyVal, out var modifierVal);
            return !hotkeyManager.TryRegister(keyVal, modifierVal, callback);
        }

        /// <summary>
        /// Unregisters a previously registered hotkey.
        /// </summary>
        /// <param name="key">The Windows virtual key code of the hotkey. For convenience, a common subset of the valid key codes is defined in <see cref="VirtualKeyBytes"/>.</param>
        /// <param name="modifiers">The modifier keys (Ctrl, Alt, Shift, Win) as a bitmask. For convenience, the modifier bits are defined in <see cref="ModifierKeyBytes"/>.</param>
        /// <returns><see langword="true"/> if a hotkey with that combination was found and unregistered, otherwise <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Unregister(Key key, ModifierKeys modifiers)
        {
            ConvertKeys(key, modifiers, out var keyVal, out var modifierVal);
            return hotkeyManager.Unregister(keyVal, modifierVal);
        }
        #endregion
    }
}
