using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventHideTargetRange : LevelEventBase
{
	public LevelEventHideTargetRange(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			FinishExecute(value: false);
		}
		if (((HideTargetRange)((inParams is HideTargetRange) ? inParams : null)).IsHideSimpleNpc == true)
		{
			SimpleNpcController.Instance.SetClearOutState(ESimpleNpcClearOutModuleDefine.Quest, isClearOut: true);
		}
		FinishExecute(value: true);
	}
}
