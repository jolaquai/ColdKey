# `ColdKey.WindowsForms`

Contains convenience methods that translate `System.Windows.Forms.Keys` values to the VK key codes used by `ColdKey.HotkeyManager`. Makes sense only when your application already has a dependency on `System.Windows.Forms`, otherwise this will pull in unnecessary dependencies.

&#x26A0; `System.Windows.Forms.Keys` does _not_ natively support the Win keys (left or right) as a modifier key. There is nothing I can do about that. You may, of course, still use `Keys` for the key codes themselves, cast to `byte` (non-modifier keys only) and specify the Win key modifier manually using the non-extension `HotkeyManager.(Try)Register` and `HotkeyManager.Unregister`;