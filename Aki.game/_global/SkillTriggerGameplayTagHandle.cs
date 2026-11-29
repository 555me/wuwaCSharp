using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class SkillTriggerGameplayTagHandle(Entity entity) : SkillTriggerBaseHandle(entity)
{
	private BaseSkillComponent? SkillComp;

	private CharacterAbilityComponent? AbilityComp;

	private BaseTagComponent? TagComponent;

	private UAsyncTaskWaitGameplayEvent? GameplayEventTask;

	private readonly Dictionary<EGameplayAbilityTriggerSource, Dictionary<int, (int, SkillTriggerGameplayTag)>> SkillTriggerGameplayTagMap = new Dictionary<EGameplayAbilityTriggerSource, Dictionary<int, (int, SkillTriggerGameplayTag)>>();

	private readonly List<ITagTask> TagListeners = new List<ITagTask>();

	public override void Create()
	{
		SkillComp = Entity.CheckGetComponent<BaseSkillComponent>();
		AbilityComp = Entity.CheckGetComponent<CharacterAbilityComponent>();
		TagComponent = Entity.CheckGetComponent<BaseTagComponent>();
	}

	public override void Destroy()
	{
		if (GameplayEventTask != null)
		{
			GameplayEventTask.EndTask();
		}
		foreach (ITagTask tagListener in TagListeners)
		{
			tagListener.EndTask();
		}
	}

	public override void AddSkillTrigger(SkillTriggerBase skillTrigger, int skillId, SSkillInfo info)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected I4, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		if (!(skillTrigger is SkillTriggerGameplayTag skillTriggerGameplayTag) || (UnrealScriptStructProxy)(object)skillTriggerGameplayTag.TriggerData == (UnrealScriptStructProxy)null)
		{
			return;
		}
		if (skillTriggerGameplayTag.TriggerData.TriggerTag.TagName == FName.op_Implicit("None"))
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("技能Id", skillId);
			buffer[1] = ("技能名", info.SkillName);
			buffer[2] = ("触发器", skillTriggerGameplayTag);
			instance.Error(CombatLog.EDebugModule.Skill, entity, "注册技能触发器失败，触发标签为空", buffer);
			return;
		}
		EGameplayAbilityTriggerSource val = TEnumAsByte<EGameplayAbilityTriggerSource>.op_Implicit(skillTriggerGameplayTag.TriggerData.TriggerSource);
		int num = GameplayTagExtensions.TagId(skillTriggerGameplayTag.TriggerData.TriggerTag);
		if (!SkillTriggerGameplayTagMap.TryGetValue(val, out Dictionary<int, (int, SkillTriggerGameplayTag)> value))
		{
			value = new Dictionary<int, (int, SkillTriggerGameplayTag)>();
			SkillTriggerGameplayTagMap[val] = value;
		}
		if (value.ContainsKey(num))
		{
			CombatLog instance2 = CombatLog.Instance;
			Entity entity2 = Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("技能Id", skillId);
			buffer2[1] = ("技能名", info.SkillName);
			buffer2[2] = ("触发器", skillTriggerGameplayTag);
			instance2.Error(CombatLog.EDebugModule.Skill, entity2, "注册技能触发器失败，重复的触发器", buffer2);
			return;
		}
		value[num] = (skillId, skillTriggerGameplayTag);
		switch ((int)val)
		{
		case 0:
			if (GameplayEventTask == null)
			{
				GameplayEventTask = AbilityComp.CreateGameplayEventTask(GameplayEventCallback);
			}
			break;
		case 1:
			TagListeners.Add(TagComponent.ListenForTagAddOrRemove(num, OnOwnedTagAdded));
			break;
		case 2:
			TagListeners.Add(TagComponent.ListenForTagAddOrRemove(num, OnOwnedTagPresent));
			break;
		}
		CombatLog instance3 = CombatLog.Instance;
		Entity entity3 = Entity;
		_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
		buffer3[0] = ("技能Id", skillId);
		buffer3[1] = ("技能名", info.SkillName);
		buffer3[2] = ("触发器", skillTriggerGameplayTag);
		instance3.Info(CombatLog.EDebugModule.Skill, entity3, "注册技能触发器成功", buffer3);
	}

	private void GameplayEventCallback(FGameplayTag eventTag, FGameplayEventData payload)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		int num = GameplayTagExtensions.TagId(eventTag);
		if (num != 0)
		{
			var (flag, skillId) = CheckCondition((EGameplayAbilityTriggerSource)0, num);
			if (flag)
			{
				SkillComp.BeginSkill(skillId, new SkillParam
				{
					Reason = "技能触发器GameplayEvent"
				});
			}
		}
	}

	private void OnOwnedTagAdded(int tagId, bool bTagExists)
	{
		if (bTagExists)
		{
			var (flag, skillId) = CheckCondition((EGameplayAbilityTriggerSource)1, tagId);
			if (flag)
			{
				SkillComp.BeginSkill(skillId, new SkillParam
				{
					Reason = "技能触发器OwnedTagAdded"
				});
			}
		}
	}

	private void OnOwnedTagPresent(int tagId, bool bTagExists)
	{
		var (flag, skillId) = CheckCondition((EGameplayAbilityTriggerSource)2, tagId);
		if (flag)
		{
			if (bTagExists)
			{
				SkillComp.BeginSkill(skillId, new SkillParam
				{
					Reason = "技能触发器OwnedTagPresent"
				});
			}
			else
			{
				SkillComp.EndSkill(skillId, "技能触发器OwnedTagPresent");
			}
		}
	}

	private (bool, int) CheckCondition(EGameplayAbilityTriggerSource triggerSource, int tagId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!SkillTriggerGameplayTagMap.TryGetValue(triggerSource, out Dictionary<int, (int, SkillTriggerGameplayTag)> value))
		{
			return (false, 0);
		}
		if (!value.TryGetValue(tagId, out var value2))
		{
			return (false, 0);
		}
		var (num, skillTriggerGameplayTag) = value2;
		if (!SkillBehaviorCondition.SatisfyGroup(skillTriggerGameplayTag.TriggerConditionGroup, skillTriggerGameplayTag.TriggerConditionFormula, new BeginSkillBehaviorConditionParam
		{
			Entity = Entity,
			SkillComponent = SkillComp,
			Skill = SkillComp.GetSkill(num)
		}))
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("技能Id", num);
			buffer[1] = ("技能名", skillTriggerGameplayTag);
			buffer[2] = ("触发标签", GameplayTagUtils.GetNameByTagId(tagId));
			instance.Info(CombatLog.EDebugModule.Skill, entity, "技能触发器条件不满足", buffer);
			return (false, 0);
		}
		return (true, num);
	}
}
