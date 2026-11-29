using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class HonamiStoryInteractPickUp : ActionParams
{
	private IHonamiStoryInteractPickUp Instance;

	public static HonamiStoryInteractPickUp Create(IHonamiStoryInteractPickUp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new HonamiStoryInteractPickUp
		{
			Instance = instance.Value
		};
	}
}
