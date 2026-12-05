using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DangoAbyssGotoNextFloor : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DangoAbyssGotoNextFloor? FbInstance;

	public static DangoAbyssGotoNextFloor Create(Aki.TDConfigMgr.Action.Fb.DangoAbyssGotoNextFloor? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DangoAbyssGotoNextFloor
		{
			FbInstance = instance
		};
	}
}
