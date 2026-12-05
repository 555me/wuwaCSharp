using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DestroyFishingBoat : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DestroyFishingBoat? FbInstance;

	public static DestroyFishingBoat Create(Aki.TDConfigMgr.Action.Fb.DestroyFishingBoat? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DestroyFishingBoat
		{
			FbInstance = instance
		};
	}
}
