using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventRunAction : LevelEventBase
{
	public LevelEventRunAction(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		RunActions val = (RunActions)(object)((inParams is RunActions) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		LevelGeneralController.Instance.ExecuteActionsNew(val.ActionList, GeneralContext.Copy(context), IsAsync ? ((Action<ELevelEventState>)((ELevelEventState _) =>
		{
		})) : ((Action<ELevelEventState>)((ELevelEventState result) =>
		{
			FinishExecute(result == ELevelEventState.Success);
		})));
		if (IsAsync)
		{
			FinishExecute(value: true);
		}
	}
}
