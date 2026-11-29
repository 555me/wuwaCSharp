using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

public class BaseFrozenComponent : EntityComponent
{
	protected CharacterActorComponent? ActorComponent;

	private CharacterHitComponent? HitComponent;

	private PawnTimeScaleComponent? TimeScaleComponent;

	private ITagTask? StunnedTagListenTask;

	private ITagTask? FrozenTagListenTask;

	private readonly Dictionary<int, int> BuffTimeScaleMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> ForeverTimeScaleMap = new Dictionary<int, int>();

	private float BaseBuffForeverTimeScale;

	private int BaseBuffTimeScaleHandle;

	protected HashSet<string> FrozenLockSet = new HashSet<string>();

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		HitComponent = ((EntityComponent)this).Entity.GetComponent<CharacterHitComponent>();
		TimeScaleComponent = ((EntityComponent)this).Entity.CheckGetComponent<PawnTimeScaleComponent>();
		AddListenTasks();
		return true;
	}

	protected override bool OnEnd()
	{
		if (StunnedTagListenTask != null)
		{
			StunnedTagListenTask.EndTask();
			StunnedTagListenTask = null;
		}
		if (FrozenTagListenTask != null)
		{
			FrozenTagListenTask.EndTask();
			FrozenTagListenTask = null;
		}
		return true;
	}

	protected override bool OnClear()
	{
		FrozenLockSet.Clear();
		return true;
	}

	private void AddListenTasks()
	{
		BaseTagComponent baseTagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		StunnedTagListenTask = baseTagComponent.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["Damage.Stunned"], StunnedTagListenTaskCallback);
	}

	private void StunnedTagListenTaskCallback(int tagId, bool tagExists)
	{
		if (tagExists)
		{
			((ACharacter)ActorComponent.Actor).StopAnimMontage((UAnimMontage)null);
		}
	}

	public void AddTimeScaleByBuff(int handleId, int priority, double timeDilation, double? duration, UCurveFloat? curve)
	{
		if (!BuffTimeScaleMap.ContainsKey(handleId) && !HitComponent.IsImmuneTimeScaleEffect())
		{
			int value = TimeScaleComponent.SetTimeScale(priority, (float)timeDilation, curve, (float)(duration ?? 10000000.0), ETimeScaleSourceType.Buff);
			BuffTimeScaleMap[handleId] = value;
		}
	}

	public void RemoveTimeScaleByBuff(int handleId)
	{
		if (BuffTimeScaleMap.TryGetValue(handleId, out var value))
		{
			TimeScaleComponent.RemoveTimeScale(value);
		}
		BuffTimeScaleMap.Remove(handleId);
	}

	public void SetForeverTimeScale(int handleId, int priority, float timeDilation)
	{
		RemoveForeverTimeScale(handleId);
		float num = timeDilation + BaseBuffForeverTimeScale;
		if (num < 0f)
		{
			CombatLog instance = CombatLog.Instance;
			Entity entity = ((EntityComponent)this).Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("BuffHandleId", handleId);
			buffer[1] = ("timeDilation", timeDilation);
			buffer[2] = ("BaseBuffForeverTimeScale", BaseBuffForeverTimeScale);
			instance.Warn(CombatLog.EDebugModule.Buff, entity, "buff额外效果83设置时间碰撞系数小于0,强制设置为0", buffer);
			num = 0f;
		}
		int value = TimeScaleComponent.SetForeverTimeScale(ETimeScaleSourceType.Buff, num, priority);
		ForeverTimeScaleMap[handleId] = value;
	}

	public void RemoveForeverTimeScale(int handleId)
	{
		if (ForeverTimeScaleMap.TryGetValue(handleId, out var value))
		{
			TimeScaleComponent.RemoveForeverTimeScale(value);
			ForeverTimeScaleMap.Remove(handleId);
		}
	}

	public void SetBuffBaseForeverTimeScale(float baseBuffTimeScale)
	{
		if (!MathUtils.Instance.IsNearlyEqual((double)BaseBuffForeverTimeScale, (double)baseBuffTimeScale, (double?)null))
		{
			BaseBuffForeverTimeScale = baseBuffTimeScale;
			if (BaseBuffTimeScaleHandle != 0)
			{
				TimeScaleComponent.RemoveForeverTimeScale(BaseBuffTimeScaleHandle);
				BaseBuffTimeScaleHandle = 0;
			}
			if (baseBuffTimeScale > 0f)
			{
				BaseBuffTimeScaleHandle = TimeScaleComponent.SetForeverTimeScale(ETimeScaleSourceType.Buff, baseBuffTimeScale);
			}
		}
	}

	public virtual bool IsFrozen()
	{
		return false;
	}

	protected virtual void SetFrozen(bool bFrozen)
	{
	}

	protected virtual void RefreshFrozen()
	{
		bool flag = FrozenLockSet.Count > 0;
		SetFrozen(flag);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharAfterFrozenChange, flag);
	}

	public void LockFrozen(string lockName)
	{
		if (!FrozenLockSet.Contains(lockName))
		{
			FrozenLockSet.Add(lockName);
			RefreshFrozen();
		}
	}

	public void UnlockFrozen(string lockName)
	{
		if (FrozenLockSet.Remove(lockName))
		{
			RefreshFrozen();
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseFrozenComponent baseFrozenComponent = (BaseFrozenComponent)(object)componentTemplate;
		if (baseFrozenComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (baseFrozenComponent.HitComponent == null)
		{
			HitComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitComponent), "HitComponent"))
		{
			return false;
		}
		if (baseFrozenComponent.TimeScaleComponent == null)
		{
			TimeScaleComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimeScaleComponent), "TimeScaleComponent"))
		{
			return false;
		}
		if (baseFrozenComponent.StunnedTagListenTask == null)
		{
			StunnedTagListenTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StunnedTagListenTask), "StunnedTagListenTask"))
		{
			return false;
		}
		if (baseFrozenComponent.FrozenTagListenTask == null)
		{
			FrozenTagListenTask = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FrozenTagListenTask), "FrozenTagListenTask"))
		{
			return false;
		}
		if (baseFrozenComponent.BuffTimeScaleMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffTimeScaleMap), "BuffTimeScaleMap"))
		{
			return false;
		}
		if (baseFrozenComponent.ForeverTimeScaleMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ForeverTimeScaleMap), "ForeverTimeScaleMap"))
		{
			return false;
		}
		BaseBuffForeverTimeScale = baseFrozenComponent.BaseBuffForeverTimeScale;
		BaseBuffTimeScaleHandle = baseFrozenComponent.BaseBuffTimeScaleHandle;
		if (baseFrozenComponent.FrozenLockSet == null)
		{
			FrozenLockSet = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<string>(FrozenLockSet), "FrozenLockSet"))
		{
			return false;
		}
		return true;
	}
}
