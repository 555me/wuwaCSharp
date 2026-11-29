using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetAiBehaviorTree : LevelEventBase
{
	public LevelEventSetAiBehaviorTree(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventSetAiBehaviorTree 参数配置错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		OverrideAiBehaviorTree aiBehaviorTree = (OverrideAiBehaviorTree)(object)((inParams is OverrideAiBehaviorTree) ? inParams : null);
		AiModel.Instance?.SetAiBehaviorTree(aiBehaviorTree);
	}
}
