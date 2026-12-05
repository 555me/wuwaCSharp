using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnTrapDefenseBuffGroupUpgrade : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		var (flag, eTrapDefenseBdBuffQuality) = (eventArgs[1] as TrapDefenseBdData).PreAddedBuffIsActiveNewQuality();
		if (!int.TryParse(inConditionInfo.GetLimitParams("TargetQuality"), out var result) || result == 0)
		{
			return false;
		}
		if (flag)
		{
			return eTrapDefenseBdBuffQuality == (ETrapDefenseBdBuffQuality)result;
		}
		return false;
	}
}
