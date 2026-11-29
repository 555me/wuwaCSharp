using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICompassTrackingT
{
	public ENearbyTrackingType Type { get; set; }

	public int ShowRange { get; set; }

	public int HideRange { get; set; }

	public IIconNearByTrackingConfigT IconTrackingConfig { get; set; }

	public List<EVehicleType> VehicleTypes { get; set; }

	public byte NullMask { get; set; }

	public ICompassTrackingT()
	{
		Type = ENearbyTrackingType.Icon;
		ShowRange = 0;
		HideRange = 0;
		IconTrackingConfig = null;
		VehicleTypes = null;
		NullMask = 0;
	}
}
