namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IControlTrackingTypeT
{
	public EControlTrackingType Type { get; set; }

	public IControlTrackingTypeT()
	{
		Type = EControlTrackingType.Self;
	}
}
