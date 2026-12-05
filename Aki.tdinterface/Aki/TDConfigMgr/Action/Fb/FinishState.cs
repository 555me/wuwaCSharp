using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FinishState : ActionParams
{
	private IFinishState Instance;

	public static FinishState Create(IFinishState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FinishState
		{
			Instance = instance.Value
		};
	}
}
