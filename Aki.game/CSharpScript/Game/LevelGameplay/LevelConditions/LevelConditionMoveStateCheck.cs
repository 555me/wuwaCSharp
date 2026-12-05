using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionMoveStateCheck : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0 || inTrigger == null)
		{
			return false;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return false;
		}
		CharacterUnifiedStateComponent component = ((EntityComponent)baseCharacter.CharacterActorComponent).Entity.GetComponent<CharacterUnifiedStateComponent>();
		if (component == null)
		{
			return false;
		}
		switch (component.PositionState)
		{
		case ECharPositionState.Air:
			if (!(inConditionInfo.GetLimitParams("Glide") == "1"))
			{
				return false;
			}
			break;
		case ECharPositionState.Climb:
			if (!(inConditionInfo.GetLimitParams("Climb") == "1"))
			{
				return false;
			}
			break;
		case ECharPositionState.Water:
			if (!(inConditionInfo.GetLimitParams("Swim") == "1"))
			{
				return false;
			}
			break;
		}
		return true;
	}
}
