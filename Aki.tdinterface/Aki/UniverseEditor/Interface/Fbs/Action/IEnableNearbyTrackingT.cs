namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableNearbyTrackingT
{
	public bool IsEnable { get; set; }

	public TControlTrackingTypeUnion ControlType { get; set; }

	public IEnableNearbyTrackingT()
	{
		IsEnable = false;
		ControlType = null;
	}
}
