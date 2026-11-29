using CSharpScript.Game.Module.KeySetting;

internal interface ICommonKeySettingViewOpenData
{
	EKeySettingExclusiveType ViewType { get; set; }

	string? BgSourceId { get; set; }
}
