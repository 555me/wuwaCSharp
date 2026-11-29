using System;

public abstract class BuffEffect : BuffEffectBase
{
	protected int Timeout;

	protected Partial_RequirementPayload? ExecuteContext;

	public readonly int ActiveHandleId;

	public readonly int Index;

	public double RemainCd => OwnerBuffComponent?.GetBuffEffectCd(BuffId, Index) ?? 0.0;

	public double RemainCdForTarget
	{
		get
		{
			if (RequireAndLimits.Limits.ExtraEffectCdForTarget <= 0f)
			{
				return 0.0;
			}
			return OwnerBuffComponent?.GetBuffEffectCdForTarget(BuffId, Index, OpponentEntityId) ?? 0.0;
		}
	}

	protected IActiveBuff? Buff => OwnerBuffComponent?.GetBuffByHandle(ActiveHandleId);

	protected IActiveBuff? PendingBuff => OwnerBuffComponent?.GetPendingBuffByHandle(ActiveHandleId);

	protected BuffEffect(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent)
		: base(requireAndLimits)
	{
		ActiveHandleId = activeHandleId;
		Index = index;
		OwnerBuffComponent = ownerBuffComponent;
		IActiveBuff buffByHandle = ownerBuffComponent.GetBuffByHandle(activeHandleId);
		if (buffByHandle != null)
		{
			Level = buffByHandle.Level;
			ServerId = buffByHandle.ServerId;
			BuffId = buffByHandle.Id;
			if (instigatorBuffComponent != null)
			{
				InstigatorEntityId = ((ObjectBase)((EntityComponent)instigatorBuffComponent).Entity).Id;
			}
		}
	}

	public static BuffEffect Create(Type typeOfBuffEffect, int handleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent, ExtraEffectParameters? parameters = null)
	{
		BuffEffect buffEffect = (BuffEffect)Activator.CreateInstance(typeOfBuffEffect, handleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent);
		if (parameters != null)
		{
			buffEffect.InitParameters(parameters);
		}
		return buffEffect;
	}

	public virtual void OnCreated()
	{
	}

	public virtual void OnRemoved(bool bPremature)
	{
	}

	public virtual void OnStackDecreased(int newCount, int oldCount, bool bPremature)
	{
	}

	public virtual void OnStackIncreased(int newCount, int oldCount, long? instigatorId)
	{
	}

	public virtual void OnPeriodCallback()
	{
	}

	public override void OnBuffStackOverflow(ActiveBuffInternal buff, int oldStack, int newStack, int stackLimitMax)
	{
	}

	public bool TryExecute(Partial_RequirementPayload context, IBuffComponent opponent, params object[] parameters)
	{
		if (!Check(context, opponent))
		{
			return false;
		}
		ExecuteContext = context;
		Execute(parameters);
		ExecuteContext = null;
		return true;
	}

	public bool Check(Partial_RequirementPayload context, IBuffComponent opponent)
	{
		if (!CheckExecutable())
		{
			return false;
		}
		OpponentEntityId = ((ObjectBase)(opponent.GetEntity()?)).Id ?? 0;
		if (!CheckLoop())
		{
			return false;
		}
		if (!CheckRequirements(context))
		{
			return false;
		}
		if (ActiveHandleId < 0)
		{
			return true;
		}
		if (RemainCd > 0.0)
		{
			return false;
		}
		if (RemainCdForTarget > 0.0)
		{
			return false;
		}
		if (RandomSystem.GetRandomPercent() > RequireAndLimits.Limits.ExtraEffectProbability)
		{
			return false;
		}
		return true;
	}

	public object? Execute(params object[] parameters)
	{
		LoopLock = Time.Instance.Frame;
		object? result = OnExecute(parameters);
		PostExecuted();
		LoopLock = -1;
		return result;
	}

	public abstract object? OnExecute(params object[] parameters);

	protected virtual void PostExecuted()
	{
		if (ActiveHandleId < 0 || OwnerBuffComponent == null)
		{
			return;
		}
		if (CheckAuthority())
		{
			float remainCd = RequireAndLimits.Limits.ExtraEffectCd * 1000f;
			OwnerBuffComponent.SetBuffEffectCd(BuffId, Index, remainCd);
			float num = RequireAndLimits.Limits.ExtraEffectCdForTarget * 1000f;
			if (num > 0f)
			{
				OwnerBuffComponent.SetBuffEffectCdForTarget(BuffId, Index, OpponentEntityId, num);
			}
		}
		int extraEffectRemoveStackNum = RequireAndLimits.Limits.ExtraEffectRemoveStackNum;
		if (CheckAuthority() && extraEffectRemoveStackNum > 0)
		{
			OwnerBuffComponent.RemoveBuffByHandle(ActiveHandleId, extraEffectRemoveStackNum, "buff额外效果触发后移除");
		}
	}
}
