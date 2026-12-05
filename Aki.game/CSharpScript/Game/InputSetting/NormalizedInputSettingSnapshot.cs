using System.Collections.Generic;

namespace CSharpScript.Game.InputSetting;

public class NormalizedInputSettingSnapshot
{
	public string? KeyboardStorageLang;

	public List<NormalizedOneDeviceInputSetting> DeviceSettings = new List<NormalizedOneDeviceInputSetting>();
}
