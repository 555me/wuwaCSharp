using CSharpScript.Game.Module.Menu;

namespace CSharpScript.Game.Module.KeySetting;

public class KeySettingDeviceInfoClass : IKeySettingDeviceInfo
{
	public EKeySettingDeviceType DeviceType { get; set; }

	public string NameTextId { get; set; } = "";
}
