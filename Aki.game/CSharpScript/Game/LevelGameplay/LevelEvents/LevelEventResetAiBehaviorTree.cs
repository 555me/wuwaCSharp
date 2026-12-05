using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventResetAiBehaviorTree : LevelEventBase
{
	public LevelEventResetAiBehaviorTree(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)43, "LevelEventResetAiBehaviorTree 参数配置错误", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RestoreAiBehaviorTree val = (RestoreAiBehaviorTree)(object)((inParams is RestoreAiBehaviorTree) ? inParams : null);
		AiModel.Instance?.ResetAiBehaviorTree(val.Key);
	}
}
