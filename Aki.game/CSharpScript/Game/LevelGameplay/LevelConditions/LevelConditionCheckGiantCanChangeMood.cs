using Aki.Config;
using CSharpScript.Game.Module.Giant;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckGiantCanChangeMood : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		return GiantModel.Instance.CanChangeMood();
	}
}
