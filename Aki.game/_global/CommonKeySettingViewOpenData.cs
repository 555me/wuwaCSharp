using CSharpScript.Game.Module.KeySetting;

internal class CommonKeySettingViewOpenData : ICommonKeySettingViewOpenData
{
	public EKeySettingExclusiveType ViewType { get; set; }

	public string? BgSourceId { get; set; }
}
