using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class MonsterDebugComponent : EntityComponent
{
	private const float DELAY_TIME = 5000f;

	private const float CHECK_TIME = 100f;

	private float TimeCount;

	private bool HasBeenHit;

	private bool HasBeenDamaged;

	private TimerHandle? Timer;

	private bool MarkedDirty;

	private bool IsInFight;

	private bool? IsOwnConcomitantTarget;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		EventSystem.Instance.AddWithTarget<int>(((EntityComponent)this).Entity, EEventName.MonsterDebug, MonsterDebug);
		EventSystem.Instance.AddWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(((EntityComponent)this).Entity, EEventName.CharBeDamage, OnBeDamage);
		EventSystem.Instance.Add(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		return true;
	}

	protected override void OnTick(float delta)
	{
		if (HasBeenHit && !MarkedDirty)
		{
			TimeCount += delta;
		}
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<int>(((EntityComponent)this).Entity, EEventName.MonsterDebug, MonsterDebug);
		EventSystem.Instance.RemoveWithTarget<Entity, Entity, RequirementPayload, DamageResult, FVectorDouble>(((EntityComponent)this).Entity, EEventName.CharBeDamage, OnBeDamage);
		EventSystem.Instance.Remove(EEventName.OnBattleStateChanged, (Delegate)new Action<bool>(OnBattleStateChanged));
		DestroyTimer();
		return true;
	}

	private void MonsterDebug(int attackerEntityId)
	{
		if (HasBeenHit || !((EntityComponent)this).Entity.Active)
		{
			return;
		}
		SceneTeamModel instance = SceneTeamModel.Instance;
		if (instance != null && ((ObjectBase)(instance.GetCurrentEntity?.Entity?)).Id == attackerEntityId && !ShouldIgnoreOwnConcomitantDebug())
		{
			if (FormationDataController.Instance.GlobalIsInFight)
			{
				IsInFight = true;
			}
			SetTimer();
			HasBeenHit = true;
		}
	}

	private bool ShouldIgnoreOwnConcomitantDebug()
	{
		if (IsOwnConcomitantTarget.HasValue)
		{
			return IsOwnConcomitantTarget.Value;
		}
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if (component == null)
		{
			return false;
		}
		if (!component.IsConcomitantEntity)
		{
			IsOwnConcomitantTarget = false;
			return IsOwnConcomitantTarget.Value;
		}
		CreatureModel instance = CreatureModel.Instance;
		if (instance == null)
		{
			return false;
		}
		IsOwnConcomitantTarget = component.GetSummonerPlayerId() == instance.GetPlayerId();
		return IsOwnConcomitantTarget.Value;
	}

	private void OnBeDamage(Entity attacker, Entity victim, RequirementPayload requirements, DamageResult damageResult, FVectorDouble damagePosition)
	{
		HasBeenDamaged = true;
	}

	private void SetTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		Timer = TimerSystem.FlowTimeInstance.Delay((TTimerAction)((float _) =>
		{
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			DestroyTimer();
			Entity entity = ((EntityComponent)this).Entity;
			uint num = ((entity != null) ? entity.GameBudgetManagedToken : 0u);
			if (TimeCount <= 100f)
			{
				MarkedDirty = true;
				CombatLog instance = CombatLog.Instance;
				Entity entity2 = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray6<(string, object)> buffer = default;
				buffer[0] = ("TimeCount", TimeCount);
				buffer[1] = ("DebugInfo", LogController.Instance.OutputDebugInfo(log: false));
				ref(string, object) reference = ref buffer[2];
				Entity entity3 = ((EntityComponent)this).Entity;
				reference = ("location", (entity3 == null) ? null : entity3.GetComponent<BaseActorComponent>()?.ActorLocationProxy);
				ref(string, object) reference2 = ref buffer[3];
				AActor centerRole = GameBudgetInterfaceController.Instance.CenterRole;
				reference2 = ("centerRoleLocation", (centerRole != null) ? new Nullable(centerRole.K2_GetActorLocation()) : ((Nullable)null));
				buffer[4] = ("centerOffset", GameBudgetInterfaceController.Instance.GetCenterOffset());
				buffer[5] = ("debugStr", (num != 0) ? UKuroGameBudgetAllocatorCSharpInterface.GetGameBudgetDebugString(num) : null);
				instance.Error(CombatLog.EDebugModule.Skill, entity2, "怪物状态出问题了！不Tick！", buffer);
			}
			if (!HasBeenDamaged)
			{
				CombatLog instance2 = CombatLog.Instance;
				Entity entity4 = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("DebugInfo", LogController.Instance.OutputDebugInfo(log: false));
				ref(string, object) reference3 = ref buffer2[1];
				Entity entity5 = ((EntityComponent)this).Entity;
				reference3 = ("location", (entity5 == null) ? null : entity5.GetComponent<BaseActorComponent>()?.ActorLocationProxy);
				ref(string, object) reference4 = ref buffer2[2];
				AActor centerRole2 = GameBudgetInterfaceController.Instance.CenterRole;
				reference4 = ("centerRoleLocation", (centerRole2 != null) ? new Nullable(centerRole2.K2_GetActorLocation()) : ((Nullable)null));
				buffer2[3] = ("centerOffset", GameBudgetInterfaceController.Instance.GetCenterOffset());
				instance2.Error(CombatLog.EDebugModule.Skill, entity4, "怪物状态出问题了！没有伤害结算！", buffer2);
			}
			if (!IsInFight)
			{
				CombatLog instance3 = CombatLog.Instance;
				Entity entity6 = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
				buffer3[0] = ("TimeCount", TimeCount);
				buffer3[1] = ("DebugInfo", LogController.Instance.OutputDebugInfo(log: false));
				ref(string, object) reference5 = ref buffer3[2];
				Entity entity7 = ((EntityComponent)this).Entity;
				reference5 = ("location", (entity7 == null) ? null : entity7.GetComponent<BaseActorComponent>()?.ActorLocationProxy);
				ref(string, object) reference6 = ref buffer3[3];
				AActor centerRole3 = GameBudgetInterfaceController.Instance.CenterRole;
				reference6 = ("centerRoleLocation", (centerRole3 != null) ? new Nullable(centerRole3.K2_GetActorLocation()) : ((Nullable)null));
				buffer3[4] = ("centerOffset", GameBudgetInterfaceController.Instance.GetCenterOffset());
				instance3.Error(CombatLog.EDebugModule.Skill, entity6, "怪物状态出问题了！没有进入战斗状态！", buffer3);
			}
		}), 5000f, (Stat)null, (string)null, true, 1f);
	}

	private void DestroyTimer()
	{
		if (TimerSystem.FlowTimeInstance.Has(Timer))
		{
			TimerSystem.FlowTimeInstance.Remove(Timer);
			Timer = null;
		}
	}

	private void OnBattleStateChanged(bool inFight)
	{
		if (inFight)
		{
			IsInFight = true;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MonsterDebugComponent monsterDebugComponent = (MonsterDebugComponent)(object)componentTemplate;
		TimeCount = monsterDebugComponent.TimeCount;
		HasBeenHit = monsterDebugComponent.HasBeenHit;
		HasBeenDamaged = monsterDebugComponent.HasBeenDamaged;
		if (monsterDebugComponent.Timer == null)
		{
			Timer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Timer), "Timer"))
		{
			return false;
		}
		MarkedDirty = monsterDebugComponent.MarkedDirty;
		IsInFight = monsterDebugComponent.IsInFight;
		IsOwnConcomitantTarget = monsterDebugComponent.IsOwnConcomitantTarget;
		return true;
	}
}
