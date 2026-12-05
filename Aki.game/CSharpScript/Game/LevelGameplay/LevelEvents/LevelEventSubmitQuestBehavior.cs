using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSubmitQuestBehavior : LevelEventBase
{
	public LevelEventSubmitQuestBehavior(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams is ActionSubmitQuestBehavior { Callback: not null } actionSubmitQuestBehavior)
		{
			actionSubmitQuestBehavior.Callback();
		}
	}
}
