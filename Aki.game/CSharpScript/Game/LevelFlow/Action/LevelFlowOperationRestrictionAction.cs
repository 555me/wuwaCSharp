using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.OperationRestrict;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowOperationRestrictionAction : LevelFlowActionBase
{
	private SetPlayerOperationRestriction? RestrictionParam;

	public LevelFlowOperationRestrictionAction Init(SetPlayerOperationRestriction? param)
	{
		RestrictionParam = param;
		return this;
	}

	protected override void OnExecute()
	{
		EventSystem.Instance.Emit(EEventName.ForceReleaseInput, "Set Player Operation Action");
		Log.Instance.Info((ELogModule)275, (ELogAuthor)5, "关卡事件-设置玩家操作限制", new ReadOnlySpan<(string, object)>(("配置param:", (object)RestrictionParam)));
		OperationRestrictUtils.Instance.SetOperationRestrictByOption(RestrictionParam);
		FinishExecute(isSuccess: true);
	}
}
