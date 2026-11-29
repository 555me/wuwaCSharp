using System.Runtime.CompilerServices;
using UnrealEngine;

public class CodeSkill_Feixue_Burst02 : CodeSkillBase
{
	private const long CHARGE_BUFF_ID = 1108408002L;

	private const int BURST_ATTACK_SKILL_ID = 1108131;

	private const int BURST_MONTAGE_INDEX = 0;

	private bool ReceivedThreshold;

	private bool Released;

	private bool AttackTriggered;

	private bool ChargeReleaseGateUsed;

	private Skill? ActiveSkill;

	private IGameplayEventTask? ReleaseEventTask;

	private bool ThresholdListenerActive;

	public CodeSkill_Feixue_Burst02(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(Skill skill)
	{
		ReceivedThreshold = false;
		Released = false;
		AttackTriggered = false;
		ChargeReleaseGateUsed = false;
		ActiveSkill = skill;
		if (!SkillComp.PlaySkillMontage(0, "", 0f, (bool isInterrupted) =>
		{
			OnMontageCompleted(skill, isInterrupted);
		}, (bool isInterrupted) =>
		{
			OnMontageBlendOut(skill, isInterrupted);
		}))
		{
			EndSelf(skill);
		}
		else
		{
			RegisterChargeEventListeners();
		}
	}

	public override void OnEnd(Skill skill)
	{
		RemoveChargeEventListeners();
		ActiveSkill = null;
	}

	private void OnMontageCompleted(Skill skill, bool isInterrupted)
	{
		if (isInterrupted)
		{
			EndSelf(skill);
		}
		else
		{
			TriggerBurstAttack(skill);
		}
	}

	private void OnMontageBlendOut(Skill skill, bool isInterrupted)
	{
		if (!isInterrupted)
		{
			TriggerBurstAttack(skill);
		}
	}

	private void RegisterChargeEventListeners()
	{
		BaseAbilityComponent component = Entity.GetComponent<BaseAbilityComponent>();
		if (component != null)
		{
			ReleaseEventTask = component.AddGameplayEventListenerOnce(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.大招松开"], OnReleaseEvent);
			component.AddGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.大招阈值"], OnThresholdEvent);
			ThresholdListenerActive = true;
		}
	}

	private void RemoveChargeEventListeners()
	{
		ReleaseEventTask?.EndTask();
		ReleaseEventTask = null;
		if (ThresholdListenerActive)
		{
			ThresholdListenerActive = false;
			Entity.GetComponent<BaseAbilityComponent>()?.RemoveGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.大招阈值"], OnThresholdEvent);
		}
	}

	private void OnReleaseEvent(int tagId, FGameplayEventData payload)
	{
		Released = true;
		if (ReceivedThreshold)
		{
			OnChargeGateReady();
		}
	}

	private void OnThresholdEvent(int tagId, FGameplayEventData payload)
	{
		ReceivedThreshold = true;
		if (Released)
		{
			OnChargeGateReady();
			return;
		}
		BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
		if (component == null || !component.HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.特殊机制.收刀叠层"]))
		{
			DoChargeBuffAndAttack();
		}
	}

	private void OnChargeGateReady()
	{
		if (!ChargeReleaseGateUsed)
		{
			ChargeReleaseGateUsed = true;
			DoChargeBuffAndAttack();
		}
	}

	private void DoChargeBuffAndAttack()
	{
		Skill activeSkill = ActiveSkill;
		if (activeSkill != null)
		{
			AddChargeBuff(activeSkill);
			TriggerBurstAttack(activeSkill);
		}
	}

	private void AddChargeBuff(Skill skill)
	{
		CharacterBuffComponent component = Entity.GetComponent<CharacterBuffComponent>();
		long? num = Entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
		if (component != null && num.HasValue && num != 0)
		{
			long buffId = 1108408002L;
			AddBuffParam addBuffParam = new AddBuffParam
			{
				InstigatorId = num.Value,
				OuterStackCount = 1,
				PreMessageId = skill.CombatMessageId
			};
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
			defaultInterpolatedStringHandler.AppendLiteral("技能");
			defaultInterpolatedStringHandler.AppendFormatted(skill.SkillId);
			defaultInterpolatedStringHandler.AppendLiteral("GA");
			UClass? abilityClass = skill.AbilityClass;
			defaultInterpolatedStringHandler.AppendFormatted((abilityClass != null) ? ((UnrealUObject)abilityClass).GetName() : null);
			defaultInterpolatedStringHandler.AppendLiteral("的buff添加");
			addBuffParam.Reason = defaultInterpolatedStringHandler.ToStringAndClear();
			component.AddBuff(buffId, addBuffParam);
		}
	}

	private void TriggerBurstAttack(Skill skill)
	{
		if (!AttackTriggered)
		{
			AttackTriggered = true;
			if (!SkillComp.BeginSkill(1108131, new SkillParam
			{
				Reason = "CodeSkill_Feixue_Burst02"
			}))
			{
				EndSelf(skill);
			}
		}
	}
}
