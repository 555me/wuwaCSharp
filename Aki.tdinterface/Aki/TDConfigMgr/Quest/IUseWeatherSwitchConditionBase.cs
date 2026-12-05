using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IUseWeatherSwitchConditionBase
{
	protected Aki.TDConfigMgr.Quest.Fb.IUseWeatherSwitchConditionBase? FbInstance;

	protected IUseWeatherSwitchConditionBase_SetValue? PocoInterface;

	public virtual EUseWeatherSwitchCheckType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EUseWeatherSwitchCheckType.SpecifiedWeather;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IUseWeatherSwitchConditionBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUseWeatherSwitchConditionBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUseWeatherSwitchConditionBase_SetValue());
	}

	public static IUseWeatherSwitchConditionBase Create(Aki.TDConfigMgr.Quest.Fb.IUseWeatherSwitchConditionBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUseWeatherSwitchConditionBase
		{
			FbInstance = instance
		};
	}

	public static IUseWeatherSwitchConditionBase CreateFromSetValue(IUseWeatherSwitchConditionBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUseWeatherSwitchConditionBase
		{
			PocoInterface = value
		};
	}

	public IUseWeatherSwitchConditionBase_SetValue ToSetValue()
	{
		return new IUseWeatherSwitchConditionBase_SetValue
		{
			Type = Type
		};
	}
}
