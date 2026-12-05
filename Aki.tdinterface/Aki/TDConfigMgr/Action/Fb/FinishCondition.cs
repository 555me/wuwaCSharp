using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FinishCondition : ActionParams
{
	private IFinishCondition Instance;

	public static FinishCondition Create(IFinishCondition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FinishCondition
		{
			Instance = instance.Value
		};
	}
}
