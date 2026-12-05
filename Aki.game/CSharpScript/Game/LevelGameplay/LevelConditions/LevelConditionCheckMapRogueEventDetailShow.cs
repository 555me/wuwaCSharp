using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckMapRogueEventDetailShow : LevelConditionBase
{
	private bool IsShow;

	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs != null && eventArgs.Length != 0)
		{
			IsShow = Convert.ToBoolean(eventArgs[0]);
		}
		return IsShow;
	}
}
