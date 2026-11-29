using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IOnDollGrabDeliveryPerformT
{
	public string EventMontage { get; set; }

	public string StandByMontage { get; set; }

	public IPlayFlowT Flow { get; set; }

	public float PerformDuration { get; set; }

	public byte NullMask { get; set; }

	public IOnDollGrabDeliveryPerformT()
	{
		EventMontage = null;
		StandByMontage = null;
		Flow = null;
		PerformDuration = 0f;
		NullMask = 0;
	}
}
