using Aki.Config;
using CSharpScript.Game.Module.ActivityCommonRootView;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnCommonChildViewShowDone : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (eventArgs.Length != 0)
		{
			return ((ECommonChildViewName)eventArgs[0]).ToEnumString() == inConditionInfo.GetLimitParams("ChildViewName");
		}
		return false;
	}
}
