using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventTrapDefensePlayerOperationConstraint : LevelEventBase
{
	public LevelEventTrapDefensePlayerOperationConstraint(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		TrapDefensePlayerOperationConstraint val = (TrapDefensePlayerOperationConstraint)(object)((inParams is TrapDefensePlayerOperationConstraint) ? inParams : null);
		if (val != null)
		{
			TrapDefenseBattleGuideManager.RegisterBehaviorTreeGuideData(val);
			FinishExecute(value: true);
		}
	}
}
