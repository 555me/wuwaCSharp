using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.SlidingBlocks;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventTetrisGameComplete : LevelEventBase
{
	public LevelEventTetrisGameComplete(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		TetrisGameComplete val = (TetrisGameComplete)(object)((inParams is TetrisGameComplete) ? inParams : null);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)19, "TetrisGameComplete配置类型不支持", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			SlidingBlocksController.Instance.MainLineModeGameComplete(val);
		}
	}
}
