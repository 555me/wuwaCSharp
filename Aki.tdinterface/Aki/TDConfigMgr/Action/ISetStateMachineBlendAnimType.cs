using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetStateMachineBlendAnimType : IBlendAnimTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetStateMachineBlendAnimType? FbInstance;

	protected new ISetStateMachineBlendAnimType_SetValue? PocoInterface;

	public override EBlendAnimType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBlendAnimType.StateMachine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual EBlendAnimState State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return EBlendAnimState.CombatIdle;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private ISetStateMachineBlendAnimType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetStateMachineBlendAnimType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetStateMachineBlendAnimType_SetValue());
	}

	public static ISetStateMachineBlendAnimType Create(Aki.TDConfigMgr.Action.Fb.ISetStateMachineBlendAnimType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetStateMachineBlendAnimType
		{
			FbInstance = instance
		};
	}

	public static ISetStateMachineBlendAnimType CreateFromSetValue(ISetStateMachineBlendAnimType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetStateMachineBlendAnimType
		{
			PocoInterface = value
		};
	}

	public new ISetStateMachineBlendAnimType_SetValue ToSetValue()
	{
		return new ISetStateMachineBlendAnimType_SetValue
		{
			Type = Type,
			State = State
		};
	}
}
