using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DestroyFishingBoat : ActionParams
{
	private IDestroyFishingBoat Instance;

	public static DestroyFishingBoat Create(IDestroyFishingBoat? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DestroyFishingBoat
		{
			Instance = instance.Value
		};
	}
}
