using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IUseWeatherSwitchConditionAnyWeather : IUseWeatherSwitchConditionBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IUseWeatherSwitchConditionAnyWeather? FbInstance;

	protected new IUseWeatherSwitchConditionAnyWeather_SetValue? PocoInterface;

	public override EUseWeatherSwitchCheckType Type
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

	private IUseWeatherSwitchConditionAnyWeather_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUseWeatherSwitchConditionAnyWeather 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUseWeatherSwitchConditionAnyWeather_SetValue());
	}

	public static IUseWeatherSwitchConditionAnyWeather Create(Aki.TDConfigMgr.Quest.Fb.IUseWeatherSwitchConditionAnyWeather? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUseWeatherSwitchConditionAnyWeather
		{
			FbInstance = instance
		};
	}

	public static IUseWeatherSwitchConditionAnyWeather CreateFromSetValue(IUseWeatherSwitchConditionAnyWeather_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUseWeatherSwitchConditionAnyWeather
		{
			PocoInterface = value
		};
	}

	public new IUseWeatherSwitchConditionAnyWeather_SetValue ToSetValue()
	{
		return new IUseWeatherSwitchConditionAnyWeather_SetValue
		{
			Type = Type
		};
	}
}
