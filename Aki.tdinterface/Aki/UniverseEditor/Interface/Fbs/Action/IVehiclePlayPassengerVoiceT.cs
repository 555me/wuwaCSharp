using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVehiclePlayPassengerVoiceT
{
	public EGondolaVoiceTriggeredType TriggerType { get; set; }

	public IPlayVoicePassengersConfigT TriggerPassengers { get; set; }

	public List<float> TriggerParams { get; set; }

	public byte NullMask { get; set; }

	public IVehiclePlayPassengerVoiceT()
	{
		TriggerType = EGondolaVoiceTriggeredType.FindTreasure;
		TriggerPassengers = null;
		TriggerParams = null;
		NullMask = 0;
	}
}
