using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class CodeSkill_Rebecca_BurstAttack(SpecialSkillBase specialSkill) : CodeSkillBase(specialSkill)
{
	private enum EBurstTickMode
	{
		None,
		Normal,
		Mowing
	}

	private const int BURST_FINISH_SKILL_ID = 1308302;

	private const float DURATION = 9.5f;

	private const int INTERRUPT_PRIORITY = 9;

	private const int ENERGY_FINISH_THRESHOLD = 9000;

	private const long BUFF_STAGE_1 = 1308504001L;

	private const long BUFF_STAGE_2 = 1308504002L;

	private const long BUFF_STAGE_3 = 1308504003L;

	private const long BUFF_BURST_END = 1308301006L;

	private const string BULLET_EVENT_1_NORMAL = "1308201002";

	private const string BULLET_EVENT_1_RESONANCE_3 = "1308201003";

	private const string BULLET_EVENT_2_NORMAL = "1308202002";

	private const string BULLET_EVENT_2_RESONANCE_3 = "1308202003";

	private const string BULLET_EVENT_3_NORMAL = "1308203002";

	private const string BULLET_EVENT_3_RESONANCE_3 = "1308203003";

	private const float DELAY_STAGE_2_MS = 1000f;

	private const float DELAY_STAGE_3_MS = 1000f;

	private const float DELAY_NORMAL_FINISH_MS = 8500f;

	private const float DELAY_MOWING_FINISH_MS = 29000f;

	private Skill? ActiveSkill;

	private EBurstTickMode TickMode;

	private bool BurstFinishTriggered;

	private bool EventListenersActive;

	private readonly List<IGameplayEventTask> OnceEventTasks = new List<IGameplayEventTask>();

	private ITagTask? HorizontalCameraTask;

	private readonly List<TimerHandle> Timers = new List<TimerHandle>();

	public override void OnBegin(Skill skill)
	{
		ActiveSkill = skill;
		TickMode = EBurstTickMode.None;
		BurstFinishTriggered = false;
		ClearTimers();
		CameraBlueprintFunctionLibrary.ForceStopCameraModify(withFadeOut: false);
		AddTag(GameplayTagDefine.EGameplayTagId["功能.通用镜头.屏蔽modify强制生效.丽贝卡专用"]);
		AddTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏状态功能.隐藏战斗UI仅允许战斗输入"]);
		AddBuff(1308504001L, skill);
		bool flag = HasTag(GameplayTagDefine.EGameplayTagId["关卡.副本.电玩割草.丽贝卡大招"]);
		if (!flag)
		{
			SkillUtils.BeginAbsoluteTimeStop(((ObjectBase)Entity).Id, 9.5f, stopMove: true);
			SkillUtils.BeginTimeStopRequest(((ObjectBase)Entity).Id, 9.5f);
		}
		EnterAiming();
		AddTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.专属Special动作"]);
		AddTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.覆盖基础层动作"]);
		RemoveTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.下半身通用融合"]);
		AddTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射一阶"]);
		RegisterBulletEventListeners();
		if (flag)
		{
			StartMowingFlow();
		}
		else
		{
			StartNormalFlow();
		}
	}

	public override void OnTick(float delta, Skill skill)
	{
		if (TickMode == EBurstTickMode.None)
		{
			return;
		}
		FaceToFightCameraYaw();
		if (TickMode == EBurstTickMode.Mowing)
		{
			if (HasTag(GameplayTagDefine.EGameplayTagId["关卡.副本.电玩割草.全部击杀"]))
			{
				TryBeginFinishSkill(skill);
			}
		}
		else if ((Entity.GetComponent<BaseAttributeComponent>()?.GetCurrentValue((EAttributeType)66)).GetValueOrDefault() >= 9000f)
		{
			TryBeginFinishSkill(skill);
		}
	}

	public override void OnEnd(Skill skill)
	{
		TickMode = EBurstTickMode.None;
		RemoveBulletEventListeners();
		RemoveOnceGameplayEventListeners();
		HorizontalCameraTask?.EndTask();
		HorizontalCameraTask = null;
		ClearTimers();
		RemoveTag(GameplayTagDefine.EGameplayTagId["功能.通用镜头.屏蔽modify强制生效.丽贝卡专用"]);
		RemoveTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.隐藏状态功能.隐藏战斗UI仅允许战斗输入"]);
		RemoveBuff(1308504001L, skill);
		RemoveBuff(1308504002L, skill);
		RemoveBuff(1308504003L, skill);
		SkillUtils.EndAbsoluteTimeStop(((ObjectBase)Entity).Id);
		SkillUtils.EndTimeStopRequest(((ObjectBase)Entity).Id);
		ExitAiming();
		RemoveTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.专属Special动作"]);
		RemoveTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.融合.覆盖基础层动作"]);
		RemoveTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射一阶"]);
		RemoveTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射二阶"]);
		RemoveTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射三阶"]);
		AddBuff(1308301006L, skill);
		ActiveSkill = null;
	}

	private void StartNormalFlow()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		TickMode = EBurstTickMode.Normal;
		RegisterOnceGameplayEvent(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.终结一击"], OnFinishEvent);
		RegisterHorizontalCameraListener();
		AddTimer(TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			RegisterStage2Event(1000f);
			AddTimer(TimerSystem.Instance.Delay((TTimerAction)((float num) =>
			{
				OnFinishEvent();
			}), 8500f, (Stat)null, (string)null, true, 1f));
		}), 1000f, (Stat)null, (string)null, true, 1f));
	}

	private void StartMowingFlow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		TickMode = EBurstTickMode.Mowing;
		AddTimer(TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			RegisterStage2Event(1000f);
			AddTimer(TimerSystem.Instance.Delay((TTimerAction)((float num) =>
			{
				OnFinishEvent();
			}), 29000f, (Stat)null, (string)null, true, 1f));
		}), 1000f, (Stat)null, (string)null, true, 1f));
	}

	private void RegisterStage2Event(float delayToStage3Ms)
	{
		TTimerAction val2 = default;
		RegisterOnceGameplayEvent(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射二阶"], () =>
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected Obj, but got Unknown
			//IL_0091: Expected Obj, but got Unknown
			Skill activeSkill = ActiveSkill;
			if (activeSkill != null)
			{
				AddTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射二阶"]);
				RemoveTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射一阶"]);
				AddBuff(1308504002L, activeSkill);
				RemoveBuff(1308504001L, activeSkill);
				CodeSkill_Rebecca_BurstAttack codeSkill_Rebecca_BurstAttack = this;
				TimerSystemInstance instance = TimerSystem.Instance;
				TTimerAction val = val2;
				if (val == null)
				{
					val2 = (float _) =>
					{
						RegisterStage3Event();
					};
					TTimerAction val3 = val2;
					val2 = val2;
					val = val3;
				}
				codeSkill_Rebecca_BurstAttack.AddTimer(instance.Delay(val, delayToStage3Ms, (Stat)null, (string)null, true, 1f));
			}
		});
	}

	private void RegisterStage3Event()
	{
		RegisterOnceGameplayEvent(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射三阶"], () =>
		{
			Skill activeSkill = ActiveSkill;
			if (activeSkill != null)
			{
				AddTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射三阶"]);
				RemoveTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.技能ID.大招组.连射二阶"]);
				AddBuff(1308504003L, activeSkill);
				RemoveBuff(1308504002L, activeSkill);
			}
		});
	}

	private void RegisterHorizontalCameraListener()
	{
		HorizontalCameraTask = Entity.GetComponent<BaseTagComponent>()?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["关卡.Common.镜头.横版镜头"], (int tagId, bool tagExist) =>
		{
			if (tagExist)
			{
				HorizontalCameraTask?.EndTask();
				HorizontalCameraTask = null;
				OnFinishEvent();
			}
		});
	}

	private void RegisterBulletEventListeners()
	{
		BaseAbilityComponent component = Entity.GetComponent<BaseAbilityComponent>();
		if (component != null)
		{
			component.AddGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.大招GA指令.创建子弹1"], OnCreateBullet1Event);
			component.AddGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.大招GA指令.创建子弹2"], OnCreateBullet2Event);
			component.AddGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.大招GA指令.创建子弹3"], OnCreateBullet3Event);
			EventListenersActive = true;
		}
	}

	private void RemoveBulletEventListeners()
	{
		if (EventListenersActive)
		{
			EventListenersActive = false;
			BaseAbilityComponent component = Entity.GetComponent<BaseAbilityComponent>();
			component?.RemoveGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.大招GA指令.创建子弹1"], OnCreateBullet1Event);
			component?.RemoveGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.大招GA指令.创建子弹2"], OnCreateBullet2Event);
			component?.RemoveGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.大招GA指令.创建子弹3"], OnCreateBullet3Event);
		}
	}

	private void RegisterOnceGameplayEvent(int tagId, Action callback)
	{
		BaseAbilityComponent component = Entity.GetComponent<BaseAbilityComponent>();
		IGameplayEventTask task = null;
		task = component?.AddGameplayEventListenerOnce(tagId, (int id, FGameplayEventData payload) =>
		{
			if (task != null)
			{
				int num = OnceEventTasks.IndexOf(task);
				if (num >= 0)
				{
					OnceEventTasks.RemoveAt(num);
				}
				callback();
			}
		});
		if (task != null)
		{
			OnceEventTasks.Add(task);
		}
	}

	private void RemoveOnceGameplayEventListeners()
	{
		foreach (IGameplayEventTask onceEventTask in OnceEventTasks)
		{
			onceEventTask.EndTask();
		}
		OnceEventTasks.Clear();
	}

	private void OnCreateBullet1Event(int tagId, FGameplayEventData payload)
	{
		SpawnTargetedBullet(HasResonance3() ? "1308201003" : "1308201002");
	}

	private void OnCreateBullet2Event(int tagId, FGameplayEventData payload)
	{
		SpawnTargetedBullet(HasResonance3() ? "1308202003" : "1308202002");
	}

	private void OnCreateBullet3Event(int tagId, FGameplayEventData payload)
	{
		SpawnTargetedBullet(HasResonance3() ? "1308203003" : "1308203002");
	}

	private void OnFinishEvent()
	{
		Skill activeSkill = ActiveSkill;
		if (activeSkill != null)
		{
			TryBeginFinishSkill(activeSkill);
		}
	}

	private void TryBeginFinishSkill(Skill skill)
	{
		if (!BurstFinishTriggered)
		{
			BurstFinishTriggered = true;
			SkillComp.SetSkillPriority(skill.SkillId, 9);
			WorldEntity? worldEntity = SkillComp.SkillTarget?.Entity;
			AActor targetActor = ((worldEntity == null) ? null : ((Entity)worldEntity).GetComponent<BaseActorComponent>()?.Owner);
			if (!SkillComp.BeginSkill(1308302, new SkillParam
			{
				TargetActor = targetActor,
				SocketName = SkillComp.SkillTargetSocket,
				Reason = "CodeSkill_Rebecca_BurstAttack"
			}))
			{
				EndSelf(skill);
			}
		}
	}

	private void SpawnTargetedBullet(string bulletId)
	{
		Skill activeSkill = ActiveSkill;
		if (activeSkill != null)
		{
			EntityHandle? skillTarget = SkillComp.SkillTarget;
			if (skillTarget != null && skillTarget.Valid)
			{
				long? skillContextId = BulletUtil.GetSkillContextId(Entity, activeSkill.SkillId);
				BulletController.Instance.CreateBulletCustomTarget(Entity, bulletId, null, new BulletController.BulletCreateParams
				{
					SkillId = activeSkill.SkillId,
					SkillContextId = skillContextId,
					SyncType = EBulletSyncType.SyncCreate,
					BattleContext = activeSkill.BattleContext
				}, skillContextId, EBulletCreateSource.Skill);
			}
		}
	}

	private void FaceToFightCameraYaw()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = Entity.GetComponent<CharacterActorComponent>();
		if (component != null)
		{
			FVectorDouble val = component.ActorForwardProxy.ToUeVector(false);
			FRotator val2 = val.Rotation();
			FRotator fightCameraRotation = CameraBlueprintFunctionLibrary.GetFightCameraRotation();
			component.SetActorRotation(new FRotator(0f, fightCameraRotation.Yaw, val2.Roll), "CodeSkill_Rebecca_BurstAttack.FaceToFightCameraYaw", sweep: false);
		}
	}

	private void EnterAiming()
	{
		Entity.GetComponent<CharacterUnifiedStateComponent>()?.EnterAimStatus(EAimViewState.Rebecca瞄准);
	}

	private void ExitAiming()
	{
		Entity.GetComponent<CharacterUnifiedStateComponent>()?.ExitAimStatus();
	}

	private bool HasResonance3()
	{
		return HasTag(GameplayTagDefine.EGameplayTagId["角色.R2T1RebeccaMd10011.共鸣链.共鸣3"]);
	}

	private bool HasTag(int tagId)
	{
		return Entity.GetComponent<BaseTagComponent>()?.HasTag(tagId) ?? false;
	}

	private void AddTag(int tagId)
	{
		Entity.GetComponent<BaseTagComponent>()?.AddTag(tagId);
	}

	private void RemoveTag(int tagId)
	{
		Entity.GetComponent<BaseTagComponent>()?.RemoveTag(tagId);
	}

	private void AddBuff(long buffId, Skill skill)
	{
		CharacterBuffComponent component = Entity.GetComponent<CharacterBuffComponent>();
		long? num = Entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
		if (component != null && num.HasValue && num != 0)
		{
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

	private void RemoveBuff(long buffId, Skill skill)
	{
		Entity.GetComponent<BaseBuffComponent>()?.RemoveBuff(buffId, -1, "CodeSkill_Rebecca_BurstAttack.RemoveBuff", skill.CombatMessageId);
	}

	private void AddTimer(TimerHandle? timer)
	{
		if (timer != null)
		{
			Timers.Add(timer);
		}
	}

	private void ClearTimers()
	{
		foreach (TimerHandle timer in Timers)
		{
			TimerSystem.Instance.Remove(timer);
		}
		Timers.Clear();
	}
}
