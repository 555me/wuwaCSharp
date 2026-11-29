using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FinishDoInteract : ActionParams
{
	private IFinishDoInteract Instance;

	public static FinishDoInteract Create(IFinishDoInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FinishDoInteract
		{
			Instance = instance.Value
		};
	}
}
