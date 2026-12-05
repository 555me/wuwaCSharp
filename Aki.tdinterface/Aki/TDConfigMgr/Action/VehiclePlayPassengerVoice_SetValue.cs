using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class VehiclePlayPassengerVoice_SetValue
{
	public EGondolaVoiceTriggeredType TriggerType;

	public IPlayVoicePassengersConfig? TriggerPassengers;

	public List<float>? TriggerParams;
}
