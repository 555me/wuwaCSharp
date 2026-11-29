using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnDangoBrawlBackpackAddItem : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs.Length == 0)
		{
			return false;
		}
		object obj = eventArgs[0];
		if (obj is EDangoBrawlModifyType)
		{
			return (EDangoBrawlModifyType)obj == EDangoBrawlModifyType.Add;
		}
		return false;
	}
}
