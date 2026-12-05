using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventUnlockDungeonEntry : LevelEventBase
{
	public LevelEventUnlockDungeonEntry(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		Log.Instance.Info((ELogModule)103, (ELogAuthor)5, "注意，该行为已经废弃，通知程序处理", default(ReadOnlySpan<(string, object)>));
	}
}
