using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SetWeatherLockState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SetWeatherLockState? FbInstance;

	protected SetWeatherLockState_SetValue? PocoInterface;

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

	public virtual List<int>? AreaIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaIds;
			}
			return PocoInterface?.AreaIds;
		}
		set
		{
			GetOrCreatePoco().AreaIds = value;
		}
	}

	private SetWeatherLockState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SetWeatherLockState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SetWeatherLockState_SetValue());
	}

	public static SetWeatherLockState Create(Aki.TDConfigMgr.Action.Fb.SetWeatherLockState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SetWeatherLockState
		{
			FbInstance = instance
		};
	}

	public static SetWeatherLockState CreateFromSetValue(SetWeatherLockState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SetWeatherLockState
		{
			PocoInterface = value
		};
	}

	public SetWeatherLockState_SetValue ToSetValue()
	{
		return new SetWeatherLockState_SetValue
		{
			LockState = LockState,
			AreaIds = AreaIds
		};
	}
}
