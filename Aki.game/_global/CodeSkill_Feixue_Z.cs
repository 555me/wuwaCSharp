using System.Collections.Generic;
using UnrealEngine;

public class CodeSkill_Feixue_Z(SpecialSkillBase specialSkill) : CodeSkillBase(specialSkill)
{
	private enum EChargePhase
	{
		None,
		ChargeStart,
		ChargeLoop,
		Release
	}

	private const int CHARGE_START_MONTAGE_INDEX = 0;

	private const int CHARGE_LOOP_MONTAGE_INDEX = 1;

	private const int RELEASE_MONTAGE_INDEX = 2;

	private const string PARRY_TIMESTOP_BULLET_ID = "1108106003";

	private const string PARRY_GP_BULLET_NAME = "绯雪神刀重击-GP子弹（无伤害）";

	private const string PARRY_GP_PARRY_BULLET_NAME = "绯雪神刀重击-GP拼刀子弹（无伤害）";

	private EChargePhase Phase;

	private bool ReceivedThreshold;

	private bool Released;

	private bool EndAttack;

	private bool ReleaseTriggered;

	private Skill? ActiveSkill;

	private readonly List<IGameplayEventTask> ChargeEventTasks = new List<IGameplayEventTask>();

	private ITagTask? ForegroundLostTask;

	private ITagTask? EmptyStaminaAddedTask;

	private ITagTask? ParrySuccessTask;

	public override void OnBegin(Skill skill)
	{
		Phase = EChargePhase.None;
		ReceivedThreshold = false;
		Released = false;
		EndAttack = false;
		ReleaseTriggered = false;
		ActiveSkill = skill;
		Phase = EChargePhase.ChargeStart;
		if (!SkillComp.PlaySkillMontage(0, "", 0f, (bool isInterrupted) =>
		{
			OnChargeStartCompleted(skill, isInterrupted);
		}, (bool isInterrupted) =>
		{
			OnChargeStartBlendOut(skill, isInterrupted);
		}))
		{
			EndSelf(skill);
			return;
		}
		RegisterForegroundLostListener();
		RegisterChargeEventListeners();
		RegisterEmptyStaminaAddedListener();
		CheckEmptyStaminaAlready();
		RegisterParrySuccessListener();
	}

	public override void OnEnd(Skill skill)
	{
		RemoveChargeEventListeners();
		ForegroundLostTask?.EndTask();
		ForegroundLostTask = null;
		EmptyStaminaAddedTask?.EndTask();
		EmptyStaminaAddedTask = null;
		ParrySuccessTask?.EndTask();
		ParrySuccessTask = null;
		ActiveSkill = null;
	}

	private void TryRelease()
	{
		Skill activeSkill = ActiveSkill;
		if (activeSkill != null && !ReleaseTriggered)
		{
			ReleaseTriggered = true;
			EndAttack = true;
			PlayReleaseMontage(activeSkill);
		}
	}

	private void PlayReleaseMontage(Skill skill)
	{
		Phase = EChargePhase.Release;
		if (!SkillComp.PlaySkillMontage(2, "", 0f, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}))
		{
			EndSelf(skill);
		}
	}

	private void OnChargeStartCompleted(Skill skill, bool isInterrupted)
	{
		if (Phase != EChargePhase.ChargeStart)
		{
			return;
		}
		if (isInterrupted)
		{
			if (!EndAttack)
			{
				EndSelf(skill);
			}
		}
		else
		{
			EnterChargeLoop(skill);
		}
	}

	private void OnChargeStartBlendOut(Skill skill, bool isInterrupted)
	{
		if (!isInterrupted)
		{
			EnterChargeLoop(skill);
		}
	}

	private void EnterChargeLoop(Skill skill)
	{
		if (Phase == EChargePhase.ChargeStart)
		{
			Phase = EChargePhase.ChargeLoop;
			if (!SkillComp.PlaySkillMontage(1, "", 0f, (bool isInterrupted) =>
			{
				OnChargeLoopCompleted(skill, isInterrupted);
			}))
			{
				EndSelf(skill);
			}
		}
	}

	private void OnChargeLoopCompleted(Skill skill, bool isInterrupted)
	{
		if (isInterrupted && !EndAttack)
		{
			EndSelf(skill);
		}
	}

	private void RegisterChargeEventListeners()
	{
		BaseAbilityComponent component = Entity.GetComponent<BaseAbilityComponent>();
		IGameplayEventTask gameplayEventTask = component?.AddGameplayEventListenerOnce(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.重击阈值"], OnThresholdEvent);
		if (gameplayEventTask != null)
		{
			ChargeEventTasks.Add(gameplayEventTask);
		}
		IGameplayEventTask gameplayEventTask2 = component?.AddGameplayEventListenerOnce(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.重击松开"], OnReleaseEvent);
		if (gameplayEventTask2 != null)
		{
			ChargeEventTasks.Add(gameplayEventTask2);
		}
	}

	private void RemoveChargeEventListeners()
	{
		foreach (IGameplayEventTask chargeEventTask in ChargeEventTasks)
		{
			chargeEventTask.EndTask();
		}
		ChargeEventTasks.Clear();
	}

	private void OnThresholdEvent(int tagId, FGameplayEventData payload)
	{
		ReceivedThreshold = true;
		if (Released)
		{
			TryRelease();
		}
	}

	private void OnReleaseEvent(int tagId, FGameplayEventData payload)
	{
		Released = true;
		if (ReceivedThreshold)
		{
			TryRelease();
		}
	}

	private void RegisterForegroundLostListener()
	{
		ForegroundLostTask = Entity.GetComponent<BaseTagComponent>()?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"], OnForegroundLost);
	}

	private void OnForegroundLost(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			Skill activeSkill = ActiveSkill;
			if (activeSkill != null && !EndAttack)
			{
				EndSelf(activeSkill);
			}
		}
	}

	private void RegisterEmptyStaminaAddedListener()
	{
		EmptyStaminaAddedTask = Entity.GetComponent<BaseTagComponent>()?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["功能.功能制作.禁止体力恢复.空体力惩罚"], OnEmptyStaminaAdded);
	}

	private void OnEmptyStaminaAdded(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			EmptyStaminaAddedTask?.EndTask();
			EmptyStaminaAddedTask = null;
			TryRelease();
		}
	}

	private void CheckEmptyStaminaAlready()
	{
		BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
		if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.禁止体力恢复.空体力惩罚"]))
		{
			TryRelease();
		}
	}

	private void RegisterParrySuccessListener()
	{
		ParrySuccessTask = Entity.GetComponent<BaseTagComponent>()?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.弹反成功"], OnParrySuccess);
	}

	private void OnParrySuccess(int tagId, bool tagExist)
	{
		if (tagExist)
		{
			ParrySuccessTask?.EndTask();
			ParrySuccessTask = null;
			SpawnParryTimestopBullet();
		}
	}

	private void SpawnParryTimestopBullet()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		Skill activeSkill = ActiveSkill;
		if (activeSkill != null)
		{
			long? skillContextId = BulletUtil.GetSkillContextId(Entity, activeSkill.SkillId);
			BulletController.Instance.CreateBulletCustomTarget(Entity, "1108106003", null, new BulletController.BulletCreateParams
			{
				SkillId = activeSkill.SkillId,
				SkillContextId = skillContextId,
				SyncType = EBulletSyncType.SyncCreate,
				BattleContext = activeSkill.BattleContext
			}, skillContextId, EBulletCreateSource.Skill);
			int id = ((ObjectBase)Entity).Id;
			BulletController.Instance.DestroySpecifiedBullet(id, new FName("绯雪神刀重击-GP子弹（无伤害）"));
			BulletController.Instance.DestroySpecifiedBullet(id, new FName("绯雪神刀重击-GP拼刀子弹（无伤害）"));
		}
	}
}
