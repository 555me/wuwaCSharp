using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DarkTideInteractPickUp : ActionParams
{
	private IDarkTideInteractPickUp Instance;

	public static DarkTideInteractPickUp Create(IDarkTideInteractPickUp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DarkTideInteractPickUp
		{
			Instance = instance.Value
		};
	}
}
