using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RogueGotoNextFloor : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RogueGotoNextFloor? FbInstance;

	public static RogueGotoNextFloor Create(Aki.TDConfigMgr.Action.Fb.RogueGotoNextFloor? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RogueGotoNextFloor
		{
			FbInstance = instance
		};
	}
}
