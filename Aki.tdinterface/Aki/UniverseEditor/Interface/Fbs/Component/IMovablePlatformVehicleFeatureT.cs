using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMovablePlatformVehicleFeatureT
{
	public EVehicleFeatureFlag Type { get; set; }

	public List<int> PlayerAttachTags { get; set; }

	public int SafePointId { get; set; }

	public IMovablePlatformVehicleFeatureT()
	{
		Type = EVehicleFeatureFlag.None;
		PlayerAttachTags = null;
		SafePointId = 0;
	}
}
