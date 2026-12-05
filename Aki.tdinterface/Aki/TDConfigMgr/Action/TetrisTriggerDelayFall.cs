using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TetrisTriggerDelayFall : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TetrisTriggerDelayFall? FbInstance;

	public static TetrisTriggerDelayFall Create(Aki.TDConfigMgr.Action.Fb.TetrisTriggerDelayFall? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TetrisTriggerDelayFall
		{
			FbInstance = instance
		};
	}
}
