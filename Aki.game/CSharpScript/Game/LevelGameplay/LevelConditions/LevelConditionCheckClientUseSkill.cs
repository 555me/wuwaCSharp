using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckClientUseSkill : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("SkillId");
		if (limitParams == null)
		{
			Log.Instance.Error((ELogModule)120, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的参数不符合条件类型{ELevelGeneralCondition.CheckClientUseSkill}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return false;
		}
		Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
		CharacterSkillComponent characterSkillComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterSkillComponent>() : null);
		if (characterSkillComponent == null)
		{
			return false;
		}
		Skill? skill = characterSkillComponent.GetSkill(int.Parse(limitParams));
		if (skill != null && skill.Active)
		{
			return true;
		}
		return false;
	}
}
