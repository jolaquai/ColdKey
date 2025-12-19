using System.Reflection;

namespace ColdKey;

internal static partial class Interop
{
    public delegate nint LowLevelKeyboardProc(int nCode, nint wParam, nint lParam);

    [StructLayout(LayoutKind.Sequential)]
    public struct KBDLLHOOKSTRUCT
    {
        public uint vkCode;
        public uint scanCode;
        public uint flags;
        public uint time;
        public nuint dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct MSG
    {
        public nint hwnd, message, wParam, lParam, time;
        public int pt_x, pt_y;
    }

    public const int WH_KEYBOARD_LL = 13;
    public const int WM_KEYDOWN = 0x0100;
    public const int WM_SYSKEYDOWN = 0x0104;
    public const int WM_QUIT = 0x0012;
    public const int VK_CONTROL = 0x11;
    public const int VK_SHIFT = 0x10;
    public const int VK_MENU = 0x12;
    public const int VK_LWIN = 0x5B;
    public const int VK_RWIN = 0x5C;

    private static readonly Type _systemWindowsFormsApplicationType = Type.GetType("System.Windows.Forms.Application, System.Windows.Forms");
    public static bool HasMessageLoop()
    {
        if (_systemWindowsFormsApplicationType?.GetProperty("MessageLoop", BindingFlags.Static | BindingFlags.Public)?.GetValue(null) is true)
        {
            return true;
        }

        var ctx = SynchronizationContext.Current;
        return ctx?.GetType().FullName?.Contains("Dispatcher") is true;
    }
}
