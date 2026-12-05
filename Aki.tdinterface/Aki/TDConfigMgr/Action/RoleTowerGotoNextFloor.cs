using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RoleTowerGotoNextFloor : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RoleTowerGotoNextFloor? FbInstance;

	public static RoleTowerGotoNextFloor Create(Aki.TDConfigMgr.Action.Fb.RoleTowerGotoNextFloor? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RoleTowerGotoNextFloor
		{
			FbInstance = instance
		};
	}
}
