using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class CollectSunSpirit : ActionParams
{
	private ICollectSunSpirit Instance;

	public static CollectSunSpirit Create(ICollectSunSpirit? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new CollectSunSpirit
		{
			Instance = instance.Value
		};
	}
}
