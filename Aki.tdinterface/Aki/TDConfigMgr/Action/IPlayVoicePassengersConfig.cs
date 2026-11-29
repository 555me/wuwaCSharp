using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPlayVoicePassengersConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IPlayVoicePassengersConfig? FbInstance;

	protected IPlayVoicePassengersConfig_SetValue? PocoInterface;

	public virtual List<int> Passengers
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Passengers;
			}
			return PocoInterface?.Passengers;
		}
		set
		{
			GetOrCreatePoco().Passengers = value;
		}
	}

	public virtual bool? MatchNone
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MatchNone;
			}
			return PocoInterface?.MatchNone;
		}
		set
		{
			GetOrCreatePoco().MatchNone = value;
		}
	}

	private IPlayVoicePassengersConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlayVoicePassengersConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlayVoicePassengersConfig_SetValue());
	}

	public static IPlayVoicePassengersConfig Create(Aki.TDConfigMgr.Action.Fb.IPlayVoicePassengersConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlayVoicePassengersConfig
		{
			FbInstance = instance
		};
	}

	public static IPlayVoicePassengersConfig CreateFromSetValue(IPlayVoicePassengersConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlayVoicePassengersConfig
		{
			PocoInterface = value
		};
	}

	public IPlayVoicePassengersConfig_SetValue ToSetValue()
	{
		return new IPlayVoicePassengersConfig_SetValue
		{
			Passengers = Passengers,
			MatchNone = MatchNone
		};
	}
}
