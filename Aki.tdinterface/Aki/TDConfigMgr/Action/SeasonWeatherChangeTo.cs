using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SeasonWeatherChangeTo : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SeasonWeatherChangeTo? FbInstance;

	protected SeasonWeatherChangeTo_SetValue? PocoInterface;

	public virtual int Season
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Season;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Season;
		}
		set
		{
			GetOrCreatePoco().Season = value;
		}
	}

	public virtual int? Weather
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Weather;
			}
			return PocoInterface?.Weather;
		}
		set
		{
			GetOrCreatePoco().Weather = value;
		}
	}

	private SeasonWeatherChangeTo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SeasonWeatherChangeTo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SeasonWeatherChangeTo_SetValue());
	}

	public static SeasonWeatherChangeTo Create(Aki.TDConfigMgr.Action.Fb.SeasonWeatherChangeTo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SeasonWeatherChangeTo
		{
			FbInstance = instance
		};
	}

	public static SeasonWeatherChangeTo CreateFromSetValue(SeasonWeatherChangeTo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SeasonWeatherChangeTo
		{
			PocoInterface = value
		};
	}

	public SeasonWeatherChangeTo_SetValue ToSetValue()
	{
		return new SeasonWeatherChangeTo_SetValue
		{
			Season = Season,
			Weather = Weather
		};
	}
}
