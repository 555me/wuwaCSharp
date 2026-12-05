using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class AvgFocusRole : ActionParams
{
	private IAvgFocusRole Instance;

	public virtual bool IsFocus => Instance.IsFocus;

	public static AvgFocusRole Create(IAvgFocusRole? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new AvgFocusRole
		{
			Instance = instance.Value
		};
	}
}
