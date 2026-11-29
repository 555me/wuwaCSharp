using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ChangeActorState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ChangeActorState? FbInstance;

	protected ChangeActorState_SetValue? PocoInterface;

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private ChangeActorState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ChangeActorState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ChangeActorState_SetValue());
	}

	public static ChangeActorState Create(Aki.TDConfigMgr.Action.Fb.ChangeActorState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ChangeActorState
		{
			FbInstance = instance
		};
	}

	public static ChangeActorState CreateFromSetValue(ChangeActorState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ChangeActorState
		{
			PocoInterface = value
		};
	}

	public ChangeActorState_SetValue ToSetValue()
	{
		return new ChangeActorState_SetValue
		{
			State = State
		};
	}
}
