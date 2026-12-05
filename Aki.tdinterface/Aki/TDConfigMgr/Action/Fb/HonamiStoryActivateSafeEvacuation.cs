using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class HonamiStoryActivateSafeEvacuation : ActionParams
{
	private IHonamiStoryActivateSafeEvacuation Instance;

	public static HonamiStoryActivateSafeEvacuation Create(IHonamiStoryActivateSafeEvacuation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new HonamiStoryActivateSafeEvacuation
		{
			Instance = instance.Value
		};
	}
}
