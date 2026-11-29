using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class InputBehaviorAction
{
	public static void ExecuteGroup(TArray<SInputBehaviorAction> actions, IInputBehaviorParam param)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < actions.Num(); i++)
		{
			SInputBehaviorAction sInputBehaviorAction = actions.Get(i);
			try
			{
				Execute(sInputBehaviorAction, param);
			}
			catch (Exception e)
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = param.Entity;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("技能Id", param.Skill.SkillId);
				buffer[1] = ("技能名", param.Skill.SkillName);
				buffer[2] = ("行为类型", sInputBehaviorAction.ActionType);
				instance.ErrorWithStack(CombatLog.EDebugModule.Skill, entity, "InputBehaviorAction行为执行异常", e, buffer);
			}
		}
	}

	private static void Execute(SInputBehaviorAction action, IInputBehaviorParam param)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		switch (TEnumAsByte<EInputBehaviorActionType>.op_Implicit(action.ActionType))
		{
		case EInputBehaviorActionType.播放蒙太奇:
			PlaySkillMontage(action, param);
			break;
		case EInputBehaviorActionType.Tag增删:
			ModifyTags(action, param);
			break;
		case EInputBehaviorActionType.结束技能:
			EndSkill(action, param);
			break;
		}
	}

	private static void PlaySkillMontage(SInputBehaviorAction action, IInputBehaviorParam param)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(((ObjectBase)param.Entity).Id);
		if (component != null && ((EntityComponent)component).Valid)
		{
			component.PlaySkillMontageWithEndAbility(param.Skill, action.MontageIndex, action.StartSection, action.StartTime);
		}
	}

	private static void ModifyTags(SInputBehaviorAction action, IInputBehaviorParam param)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		BaseTagComponent component = EntitySystem.Instance.GetComponent<BaseTagComponent>(((ObjectBase)param.Entity).Id);
		TArray<FGameplayTag> gameplayTags = action.Tags.GameplayTags;
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		for (int i = 0; i < gameplayTags.Num(); i++)
		{
			FGameplayTag val = gameplayTags.Get(i);
			if (!(val.TagName == FName.op_Implicit("None")))
			{
				if (action.bAdd)
				{
					component.AddTag(GameplayTagExtensions.TagId(val));
				}
				else
				{
					component.RemoveTag(GameplayTagExtensions.TagId(val));
				}
			}
		}
	}

	private static void EndSkill(SInputBehaviorAction action, IInputBehaviorParam param)
	{
		BaseSkillComponent component = EntitySystem.Instance.GetComponent<BaseSkillComponent>(((ObjectBase)param.Entity).Id);
		if (component != null && ((EntityComponent)component).Valid && component.CurrentSkill == param.Skill)
		{
			component.EndSkill(param.Skill.SkillId, "InputBehaviorAction.EndSkill");
		}
	}
}
