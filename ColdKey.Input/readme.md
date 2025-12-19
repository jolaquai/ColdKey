# `ColdKey.Input`

Contains convenience methods that translate `Windows.System.VirtualKey` and `Windows.System.VirtualKeyModifiers` values to the VK key codes used by `ColdKey.HotkeyManager`. Makes sense only when calling from a WinUI application, otherwise this package will unnecessarily cause your app to be constrained to the target framework: `net8.0-windows10.0.19041.0`.