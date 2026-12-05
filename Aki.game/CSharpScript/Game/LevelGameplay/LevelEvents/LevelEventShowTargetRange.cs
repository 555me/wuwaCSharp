using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventShowTargetRange : LevelEventBase
{
	public LevelEventShowTargetRange(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			FinishExecute(value: false);
			return;
		}
		SimpleNpcController.Instance.SetClearOutState(ESimpleNpcClearOutModuleDefine.Quest, isClearOut: false);
		FinishExecute(value: true);
	}
}
