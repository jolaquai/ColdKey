namespace ColdKey;

internal static class HotkeyManagerHelpers
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static byte GetModifiersFast()
    {
        byte m = 0;
        if (IsKeyDown(Interop.VK_CONTROL))
        {
            m |= ModifierKeyBytes.Ctrl;
        }
        if (IsKeyDown(Interop.VK_SHIFT))
        {
            m |= ModifierKeyBytes.Shift;
        }
        if (IsKeyDown(Interop.VK_MENU))
        {
            m |= ModifierKeyBytes.Alt;
        }
        if (IsKeyDown(Interop.VK_LWIN) || IsKeyDown(Interop.VK_RWIN))
        {
            m |= ModifierKeyBytes.Win;
        }

        return m;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsKeyDown(int vk) => (Interop.GetAsyncKeyState(vk) & 0x8000) != 0;

    [MethodImpl(MethodImplOptions.AggressiveInlining)] public static ulong PackKey(byte vk, byte mods) => vk | ((ulong)mods << 32);

    public static void RunMessageLoop()
    {
        while (Interop.GetMessageW(out var msg, IntPtr.Zero, 0, 0))
        {
            Interop.TranslateMessage(in msg);
            Interop.DispatchMessageW(in msg);
        }
    }
}