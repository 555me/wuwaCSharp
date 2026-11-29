using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IControlTrackingOtherT
{
	public EControlTrackingType Type { get; set; }

	public List<int> Entities { get; set; }

	public IControlTrackingOtherT()
	{
		Type = EControlTrackingType.Self;
		Entities = null;
	}
}
