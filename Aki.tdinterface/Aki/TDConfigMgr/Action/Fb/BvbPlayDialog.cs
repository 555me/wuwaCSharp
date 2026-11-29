using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class BvbPlayDialog : ActionParams
{
	private IBvbPlayDialog Instance;

	public virtual EBvbPlayDialogType DialogType => (EBvbPlayDialogType)Instance.DialogType;

	public static BvbPlayDialog Create(IBvbPlayDialog? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new BvbPlayDialog
		{
			Instance = instance.Value
		};
	}
}
