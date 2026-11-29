using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class SeasonWeatherUnlockSpecial : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.SeasonWeatherUnlockSpecial? FbInstance;

	protected SeasonWeatherUnlockSpecial_SetValue? PocoInterface;

	public virtual int Weather
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Weather;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Weather;
		}
		set
		{
			GetOrCreatePoco().Weather = value;
		}
	}

	private SeasonWeatherUnlockSpecial_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SeasonWeatherUnlockSpecial 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SeasonWeatherUnlockSpecial_SetValue());
	}

	public static SeasonWeatherUnlockSpecial Create(Aki.TDConfigMgr.Action.Fb.SeasonWeatherUnlockSpecial? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SeasonWeatherUnlockSpecial
		{
			FbInstance = instance
		};
	}

	public static SeasonWeatherUnlockSpecial CreateFromSetValue(SeasonWeatherUnlockSpecial_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SeasonWeatherUnlockSpecial
		{
			PocoInterface = value
		};
	}

	public SeasonWeatherUnlockSpecial_SetValue ToSetValue()
	{
		return new SeasonWeatherUnlockSpecial_SetValue
		{
			Weather = Weather
		};
	}
}
