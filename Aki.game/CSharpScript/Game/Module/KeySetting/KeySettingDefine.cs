using System.Collections.Generic;
using CSharpScript.Game.Module.Menu;

namespace CSharpScript.Game.Module.KeySetting;

public static class KeySettingDefine
{
	[StaticVariableRuleIgnore]
	public static readonly EKeySettingExclusiveType[] menuKeySettingExclusiveTypeList = new EKeySettingExclusiveType[3]
	{
		EKeySettingExclusiveType.None,
		EKeySettingExclusiveType.Motor,
		EKeySettingExclusiveType.MeleeMecha
	};

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EKeySettingDeviceType, IKeySettingDeviceInfo> keySettingDeviceInfoRecord = new Dictionary<EKeySettingDeviceType, IKeySettingDeviceInfo>
	{
		[EKeySettingDeviceType.None] = new KeySettingDeviceInfoClass
		{
			DeviceType = EKeySettingDeviceType.None,
			NameTextId = ""
		},
		[EKeySettingDeviceType.Keyboard] = new KeySettingDeviceInfoClass
		{
			DeviceType = EKeySettingDeviceType.Keyboard,
			NameTextId = "Text_KeyBoard_Text"
		},
		[EKeySettingDeviceType.Gamepad] = new KeySettingDeviceInfoClass
		{
			DeviceType = EKeySettingDeviceType.Gamepad,
			NameTextId = "Text_Handle_Text"
		}
	};
}
