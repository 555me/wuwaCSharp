using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStealthNearbyTrackingT
{
	public ENearbyTrackingType Type { get; set; }

	public int ShowRange { get; set; }

	public int HideRange { get; set; }

	public string Icon { get; set; }

	public IVectorInfoT IconOffset { get; set; }

	public IStealthNearbyTrackingT()
	{
		Type = ENearbyTrackingType.Icon;
		ShowRange = 0;
		HideRange = 0;
		Icon = null;
		IconOffset = null;
	}
}
