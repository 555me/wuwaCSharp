using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetTimeLockState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetTimeLockState? FbInstance;

	protected SetTimeLockState_SetValue? PocoInterface;

	public virtual ELockState LockState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LockState;
			}
			if (PocoInterface == null)
			{
				return ELockState.Lock;
			}
			return PocoInterface.LockState;
		}
		set
		{
			GetOrCreatePoco().LockState = value;
		}
	}

	private SetTimeLockState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetTimeLockState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetTimeLockState_SetValue());
	}

	public static SetTimeLockState Create(Aki.TDConfigMgr.Action.Fb.SetTimeLockState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetTimeLockState
		{
			FbInstance = instance
		};
	}

	public static SetTimeLockState CreateFromSetValue(SetTimeLockState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetTimeLockState
		{
			PocoInterface = value
		};
	}

	public SetTimeLockState_SetValue ToSetValue()
	{
		return new SetTimeLockState_SetValue
		{
			LockState = LockState
		};
	}
}
