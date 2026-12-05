using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.SlidingBlocks;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventTetrisTriggerDelayFall : LevelEventBase
{
	public LevelEventTetrisTriggerDelayFall(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		TetrisTriggerDelayFall val = (TetrisTriggerDelayFall)(object)((inParams is TetrisTriggerDelayFall) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)119, (ELogAuthor)19, "LevelEventTetrisTriggerDelayFall配置类型不支持", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			SlidingBlocksController.Instance.MainLineModeTriggerDelayFall(val);
		}
	}
}
