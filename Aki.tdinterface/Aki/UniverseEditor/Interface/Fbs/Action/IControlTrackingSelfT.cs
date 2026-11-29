namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IControlTrackingSelfT
{
	public EControlTrackingType Type { get; set; }

	public IControlTrackingSelfT()
	{
		Type = EControlTrackingType.Self;
	}
}
