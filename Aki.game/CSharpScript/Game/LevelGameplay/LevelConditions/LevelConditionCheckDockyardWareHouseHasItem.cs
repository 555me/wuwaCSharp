using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDockyardWareHouseHasItem : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		return (DockyardModel.Instance?.BackpackUseSize).GetValueOrDefault() > 0;
	}
}
