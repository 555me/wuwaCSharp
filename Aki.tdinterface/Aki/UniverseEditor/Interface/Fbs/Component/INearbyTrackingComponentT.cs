namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INearbyTrackingComponentT
{
	public bool Disabled { get; set; }

	public bool IsEnable { get; set; }

	public bool IsEnableWhileUnlock { get; set; }

	public bool IsEnbaleWhileHoming { get; set; }

	public TNearbyTrackingUnion TrackingType { get; set; }

	public byte NullMask { get; set; }

	public INearbyTrackingComponentT()
	{
		Disabled = false;
		IsEnable = false;
		IsEnableWhileUnlock = false;
		IsEnbaleWhileHoming = false;
		TrackingType = null;
		NullMask = 0;
	}
}
