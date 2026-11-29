using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.DemoInteract;

public class LevelEventRunDemoActorCustomEvent : LevelEventBase
{
	public LevelEventRunDemoActorCustomEvent(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
	}
}
