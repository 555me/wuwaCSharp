using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckInstanceEntranceUnlockStatus : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		Log.Instance.Info((ELogModule)103, (ELogAuthor)5, "注意，该条件已经废弃，通知程序处理", default(ReadOnlySpan<(string, object)>));
		return false;
	}
}
