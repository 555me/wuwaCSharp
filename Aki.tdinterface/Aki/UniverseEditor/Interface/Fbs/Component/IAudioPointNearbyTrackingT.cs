namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAudioPointNearbyTrackingT
{
	public ENearbyTrackingType Type { get; set; }

	public int NearRadius { get; set; }

	public int MiddleRadius { get; set; }

	public int FarRadius { get; set; }

	public IAudioPointNearbyTrackingT()
	{
		Type = ENearbyTrackingType.Icon;
		NearRadius = 0;
		MiddleRadius = 0;
		FarRadius = 0;
	}
}
