using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class HonamiStoryActivateSafeEvacuation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.HonamiStoryActivateSafeEvacuation? FbInstance;

	public static HonamiStoryActivateSafeEvacuation Create(Aki.TDConfigMgr.Action.Fb.HonamiStoryActivateSafeEvacuation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new HonamiStoryActivateSafeEvacuation
		{
			FbInstance = instance
		};
	}
}
