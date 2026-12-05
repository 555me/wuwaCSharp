namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRestorePlayerCameraAdjustmentT
{
	public IResetFocusConfigT ResetFocus { get; set; }

	public string SubScreenKey { get; set; }

	public IRestorePlayerCameraAdjustmentT()
	{
		ResetFocus = null;
		SubScreenKey = null;
	}
}
