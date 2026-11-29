using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionSelfGameplayTagCheck : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0 || inTrigger == null)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("GamePlayTag");
		if (limitParams == null)
		{
			return false;
		}
		if (inTrigger is TsBaseCharacter)
		{
			CharacterActorComponent? characterActorComponent = ((TsBaseCharacter)(object)inTrigger).CharacterActorComponent;
			bool? flag;
			if (characterActorComponent == null)
			{
				flag = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				flag = ((entity == null) ? ((bool?)null) : entity.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagUtils.GetTagIdByName(limitParams)));
			}
			bool? flag2 = flag;
			return flag2 == true;
		}
		return false;
	}
}
