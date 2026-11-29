namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICustomShowUiT
{
	public ICustomScreenTextSettingT TextSetting { get; set; }

	public bool IsHideCircle { get; set; }

	public byte NullMask { get; set; }

	public ICustomShowUiT()
	{
		TextSetting = null;
		IsHideCircle = false;
		NullMask = 0;
	}
}
