using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class MowingTowerGotoNextFloor : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.MowingTowerGotoNextFloor? FbInstance;

	public static MowingTowerGotoNextFloor Create(Aki.TDConfigMgr.Action.Fb.MowingTowerGotoNextFloor? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new MowingTowerGotoNextFloor
		{
			FbInstance = instance
		};
	}
}
