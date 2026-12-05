using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.InstanceDungeon;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventExitDungeon : LevelEventBase
{
	public LevelEventExitDungeon(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		SundryModel instance = SundryModel.Instance;
		if (instance != null && instance.IsBlockTpDungeon())
		{
			ScrollingTipsController.Instance.ShowTipsByText("ExitDungeon被GM屏蔽，跳过执行");
			FinishExecute(value: true);
			return;
		}
		FinishExecute(value: true);
		ActionParams obj = ((inParams is ExitDungeon) ? inParams : null);
		if (obj != null && ((ExitDungeon)obj).IsNeedSecondaryConfirmation == true)
		{
			InstanceDungeonController.Instance.OnClickInstanceDungeonExitButton(null, null, isButton: false);
		}
	}
}
