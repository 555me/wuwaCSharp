using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class VehiclePlayPassengerVoice : ActionParams
{
	private IVehiclePlayPassengerVoice Instance;

	private IPlayVoicePassengersConfig? _TriggerPassengersCache;

	private bool _TriggerPassengersInited;

	private List<float>? _TriggerParamsCache;

	private bool _TriggerParamsInited;

	public virtual EGondolaVoiceTriggeredType TriggerType => (EGondolaVoiceTriggeredType)Instance.TriggerType;

	public virtual IPlayVoicePassengersConfig? TriggerPassengers
	{
		get
		{
			if (_TriggerPassengersInited)
			{
				return _TriggerPassengersCache;
			}
			_TriggerPassengersInited = true;
			_TriggerPassengersCache = IPlayVoicePassengersConfig.Create(Instance.TriggerPassengers);
			return _TriggerPassengersCache;
		}
	}

	public virtual List<float>? TriggerParams
	{
		get
		{
			if (_TriggerParamsInited)
			{
				return _TriggerParamsCache;
			}
			_TriggerParamsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int triggerParamsLength = Instance.TriggerParamsLength;
			_TriggerParamsCache = new List<float>(triggerParamsLength);
			for (int i = 0; i < triggerParamsLength; i++)
			{
				_TriggerParamsCache.Add(Instance.TriggerParams(i));
			}
			return _TriggerParamsCache;
		}
	}

	public static VehiclePlayPassengerVoice Create(IVehiclePlayPassengerVoice? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new VehiclePlayPassengerVoice
		{
			Instance = instance.Value
		};
	}
}
