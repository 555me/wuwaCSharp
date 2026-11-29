using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckFloroRanchHasTechCanUnlock : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		return FloroRanchModel.Instance.GetActivityData()?.HasAnyTechPointCanUnlock() ?? false;
	}
}
