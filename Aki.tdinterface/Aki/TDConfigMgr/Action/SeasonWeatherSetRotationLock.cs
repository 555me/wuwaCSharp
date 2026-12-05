using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SeasonWeatherSetRotationLock : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SeasonWeatherSetRotationLock? FbInstance;

	protected SeasonWeatherSetRotationLock_SetValue? PocoInterface;

	public virtual bool IsLocked
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLocked;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsLocked;
		}
		set
		{
			GetOrCreatePoco().IsLocked = value;
		}
	}

	private SeasonWeatherSetRotationLock_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SeasonWeatherSetRotationLock 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SeasonWeatherSetRotationLock_SetValue());
	}

	public static SeasonWeatherSetRotationLock Create(Aki.TDConfigMgr.Action.Fb.SeasonWeatherSetRotationLock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SeasonWeatherSetRotationLock
		{
			FbInstance = instance
		};
	}

	public static SeasonWeatherSetRotationLock CreateFromSetValue(SeasonWeatherSetRotationLock_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SeasonWeatherSetRotationLock
		{
			PocoInterface = value
		};
	}

	public SeasonWeatherSetRotationLock_SetValue ToSetValue()
	{
		return new SeasonWeatherSetRotationLock_SetValue
		{
			IsLocked = IsLocked
		};
	}
}
