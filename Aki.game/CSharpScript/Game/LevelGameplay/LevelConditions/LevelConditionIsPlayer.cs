using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionIsPlayer : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0 || inTrigger == null)
		{
			return false;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (inConditionInfo.GetLimitParams("IsPlayer") == "1")
		{
			return (object)baseCharacter == inTrigger;
		}
		return (object)baseCharacter != inTrigger;
	}
}
