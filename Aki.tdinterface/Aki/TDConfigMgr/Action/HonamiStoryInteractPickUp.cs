using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class HonamiStoryInteractPickUp : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.HonamiStoryInteractPickUp? FbInstance;

	public static HonamiStoryInteractPickUp Create(Aki.TDConfigMgr.Action.Fb.HonamiStoryInteractPickUp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new HonamiStoryInteractPickUp
		{
			FbInstance = instance
		};
	}
}
