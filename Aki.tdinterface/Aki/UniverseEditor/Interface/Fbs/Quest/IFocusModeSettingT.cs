namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFocusModeSettingT
{
	public bool CanOpenFocusMode { get; set; }

	public bool IsFocusModeInherit { get; set; }

	public bool CanAcceptInFocusMode { get; set; }

	public bool IsFocusModeWhiteList { get; set; }

	public byte NullMask { get; set; }

	public IFocusModeSettingT()
	{
		CanOpenFocusMode = false;
		IsFocusModeInherit = false;
		CanAcceptInFocusMode = false;
		IsFocusModeWhiteList = false;
		NullMask = 0;
	}
}
