using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventTrapDefenseChangeMiniMap : LevelEventBase
{
	public LevelEventTrapDefenseChangeMiniMap(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		TrapDefenseChangeMiniMap val = (TrapDefenseChangeMiniMap)(object)((inParams is TrapDefenseChangeMiniMap) ? inParams : null);
		TrapDefenseController.Instance.ChangeMap(val.MiniMapId);
		FinishExecute(value: true);
	}
}
