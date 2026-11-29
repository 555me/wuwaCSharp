using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class VehiclePlayPassengerVoice : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.VehiclePlayPassengerVoice? FbInstance;

	protected VehiclePlayPassengerVoice_SetValue? PocoInterface;

	private IPlayVoicePassengersConfig _TriggerPassengersCache;

	private bool _TriggerPassengersInited;

	public virtual EGondolaVoiceTriggeredType TriggerType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerType;
			}
			if (PocoInterface == null)
			{
				return EGondolaVoiceTriggeredType.FindTreasure;
			}
			return PocoInterface.TriggerType;
		}
		set
		{
			GetOrCreatePoco().TriggerType = value;
		}
	}

	public virtual IPlayVoicePassengersConfig? TriggerPassengers
	{
		get
		{
			if (_TriggerPassengersInited)
			{
				return _TriggerPassengersCache;
			}
			_TriggerPassengersInited = true;
			if (FbInstance != null)
			{
				_TriggerPassengersCache = IPlayVoicePassengersConfig.Create(FbInstance.TriggerPassengers);
			}
			else
			{
				_TriggerPassengersCache = PocoInterface?.TriggerPassengers;
			}
			return _TriggerPassengersCache;
		}
		set
		{
			GetOrCreatePoco().TriggerPassengers = value;
			_TriggerPassengersInited = false;
		}
	}

	public virtual List<float>? TriggerParams
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TriggerParams;
			}
			return PocoInterface?.TriggerParams;
		}
		set
		{
			GetOrCreatePoco().TriggerParams = value;
		}
	}

	private VehiclePlayPassengerVoice_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("VehiclePlayPassengerVoice 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new VehiclePlayPassengerVoice_SetValue());
	}

	public static VehiclePlayPassengerVoice Create(Aki.TDConfigMgr.Action.Fb.VehiclePlayPassengerVoice? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new VehiclePlayPassengerVoice
		{
			FbInstance = instance
		};
	}

	public static VehiclePlayPassengerVoice CreateFromSetValue(VehiclePlayPassengerVoice_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new VehiclePlayPassengerVoice
		{
			PocoInterface = value
		};
	}

	public VehiclePlayPassengerVoice_SetValue ToSetValue()
	{
		return new VehiclePlayPassengerVoice_SetValue
		{
			TriggerType = TriggerType,
			TriggerPassengers = TriggerPassengers,
			TriggerParams = TriggerParams
		};
	}
}
