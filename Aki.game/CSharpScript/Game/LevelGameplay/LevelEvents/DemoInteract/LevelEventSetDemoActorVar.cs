using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.DemoInteract;

public class LevelEventSetDemoActorVar : LevelEventBase
{
	public LevelEventSetDemoActorVar(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
	}
}
