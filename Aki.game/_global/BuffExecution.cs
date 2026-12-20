using System;
using Aki.Protocol;
using Google.Protobuf;

public abstract class BuffExecution : BuffEffectBase
{
	protected IActiveBuff? Buff;

	protected int Index;

	protected EExecutionTargetType TargetType;

	protected BuffExecution(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	public abstract object? OnExecute(params object[] args);

	public virtual void OnBuffRemovedCallback(ActiveBuffInternal buff)
	{
	}

	public virtual void OnBuffActiveChangedCallback(ActiveBuffInternal buff, bool isActive)
	{
	}

	public static BuffExecution Create(Type buffExecutionType, long buffId, int index, RequireAndLimits requireAndLimits, ExtraEffectParameters? parameters)
	{
		BuffExecution buffExecution = (BuffExecution)Activator.CreateInstance(buffExecutionType, requireAndLimits);
		buffExecution.BuffId = buffId;
		buffExecution.Index = index;
		if (parameters != null)
		{
			buffExecution.InitParameters(parameters);
		}
		return buffExecution;
	}

	protected override bool CheckExecutable()
	{
		return OwnerBuffComponent?.HasBuffAuthority() ?? false;
	}

	protected bool Check(Partial_RequirementPayload? context)
	{
		if (!CheckExecutable())
		{
			return false;
		}
		OpponentEntityId = ((ObjectBase)(OwnerBuffComponent.GetEntity()?)).Id ?? 0;
		if (!CheckRequirements(context ?? new Partial_RequirementPayload()))
		{
			return false;
		}
		return true;
	}

	public bool SetExecuteContext(ActiveBuffInternal buff)
	{
		Level = buff.Level;
		Buff = buff;
		IBuffComponent ownerBuffComponent = buff.GetOwnerBuffComponent();
		if (ownerBuffComponent == null)
		{
			CombatLog instance = CombatLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("handle", buff?.Handle ?? 0);
			buffer[1] = ("buffId", buff?.Id ?? 0);
			instance.Warn(CombatLog.EDebugModule.Buff, null, "设置执行效果上下文失败", buffer);
			return false;
		}
		CharacterBuffComponent? instigatorBuffComponent = buff.GetInstigatorBuffComponent();
		OwnerBuffComponent = ownerBuffComponent;
		if (instigatorBuffComponent != null)
		{
			InstigatorEntityId = ((ObjectBase)buff.GetInstigator()).Id;
		}
		return true;
	}

	public void ClearExecuteContext()
	{
		OwnerBuffComponent = null;
		Buff = null;
	}

	public bool TryExecute(ActiveBuffInternal buff, params object[] parameters)
	{
		if (!CheckLoop())
		{
			return false;
		}
		if (!SetExecuteContext(buff))
		{
			return false;
		}
		if (!Check(new Partial_RequirementPayload()))
		{
			return false;
		}
		LoopLock = Time.Instance.Frame;
		OnExecute(parameters);
		PostExecuted();
		LoopLock = -1;
		ClearExecuteContext();
		return true;
	}

	protected IBuffComponent? GetEffectTarget()
	{
		return TargetType switch
		{
			EExecutionTargetType.Self => OwnerBuffComponent, 
			EExecutionTargetType.Instigator => InstigatorBuffComponent, 
			_ => null, 
		};
	}

	public virtual void OnBuffAddedCallback(ActiveBuffInternal buff, bool isIterable)
	{
	}

	public virtual void OnPeriodCallback(ActiveBuffInternal buff)
	{
	}

	public override void OnBuffStackOverflow(ActiveBuffInternal buff, int oldStack, int newStack, int stackLimitMax)
	{
		if (SetExecuteContext(buff))
		{
			DoBuffStackOverflow(oldStack, newStack, stackLimitMax);
			ClearExecuteContext();
		}
	}

	public void BuffEffectExecutePush()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		Entity exactOwnerEntity = ExactOwnerEntity;
		if (exactOwnerEntity == null)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Buff, null, "[Buff]EffectExecutePush失败", ("buffId", (object)BuffId));
			return;
		}
		BuffEffectExecutePush val = new BuffEffectExecutePush();
		val.HandleId = Buff.Handle;
		val.Index = Index;
		CombatNet.Instance.Send((EPushMessageId)22857, exactOwnerEntity, (IMessage)(object)val);
	}

	protected void PostExecuted()
	{
		if (Buff != null && Buff.Handle >= 0 && OwnerBuffComponent != null)
		{
			int extraEffectRemoveStackNum = RequireAndLimits.Limits.ExtraEffectRemoveStackNum;
			if (CheckAuthority() && extraEffectRemoveStackNum > 0)
			{
				OwnerBuffComponent.RemoveBuffByHandle(Buff.Handle, extraEffectRemoveStackNum, "buff额外效果触发后移除");
			}
		}
	}
}
