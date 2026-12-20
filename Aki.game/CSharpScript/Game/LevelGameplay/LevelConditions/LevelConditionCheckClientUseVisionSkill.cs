using System;
using Aki.Config;
using AkiClient.Game.Aki.Character.Vision;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckClientUseVisionSkill : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, "配置错误！条件的参数不应该为空", new ReadOnlySpan<(string, object)>(("inConditionInfo.Id", (object)inConditionInfo.Id)));
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("PhantomSkillId");
		if (limitParams == null)
		{
			Log.Instance.Error((ELogModule)123, (ELogAuthor)16, $"配置错误！条件{inConditionInfo.Id}的参数不符合条件类型{ELevelGeneralCondition.CheckClientUseVisionSkill}的定义", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return false;
		}
		Entity? entityNoBlueprint = baseCharacter.GetEntityNoBlueprint();
		CharacterVisionComponent characterVisionComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterVisionComponent>() : null);
		if (characterVisionComponent == null)
		{
			return false;
		}
		Entity? entityNoBlueprint2 = baseCharacter.GetEntityNoBlueprint();
		CharacterSkillComponent characterSkillComponent = ((entityNoBlueprint2 != null) ? entityNoBlueprint2.GetComponent<CharacterSkillComponent>() : null);
		if (characterSkillComponent == null)
		{
			return false;
		}
		SVisionData visionData = characterVisionComponent.GetVisionData(int.Parse(limitParams));
		if ((UnrealScriptStructProxy)(object)visionData == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		Skill? skill = characterSkillComponent.GetSkill(visionData.技能ID);
		if (skill != null && skill.Active)
		{
			return true;
		}
		return false;
	}
}
