using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IUseWeatherSwitchConditionSpecifiedWeather : IUseWeatherSwitchConditionBase
{
	protected new Aki.TDConfigMgr.Quest.Fb.IUseWeatherSwitchConditionSpecifiedWeather? FbInstance;

	protected new IUseWeatherSwitchConditionSpecifiedWeather_SetValue? PocoInterface;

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

	public virtual int WeatherSwitchId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.WeatherSwitchId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.WeatherSwitchId;
		}
		set
		{
			GetOrCreatePoco().WeatherSwitchId = value;
		}
	}

	private IUseWeatherSwitchConditionSpecifiedWeather_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IUseWeatherSwitchConditionSpecifiedWeather 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IUseWeatherSwitchConditionSpecifiedWeather_SetValue());
	}

	public static IUseWeatherSwitchConditionSpecifiedWeather Create(Aki.TDConfigMgr.Quest.Fb.IUseWeatherSwitchConditionSpecifiedWeather? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IUseWeatherSwitchConditionSpecifiedWeather
		{
			FbInstance = instance
		};
	}

	public static IUseWeatherSwitchConditionSpecifiedWeather CreateFromSetValue(IUseWeatherSwitchConditionSpecifiedWeather_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IUseWeatherSwitchConditionSpecifiedWeather
		{
			PocoInterface = value
		};
	}

	public new IUseWeatherSwitchConditionSpecifiedWeather_SetValue ToSetValue()
	{
		return new IUseWeatherSwitchConditionSpecifiedWeather_SetValue
		{
			Type = Type,
			WeatherSwitchId = WeatherSwitchId
		};
	}
}
