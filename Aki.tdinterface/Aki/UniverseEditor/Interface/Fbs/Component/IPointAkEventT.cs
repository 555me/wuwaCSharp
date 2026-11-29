using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPointAkEventT
{
	public EAkEventType Type { get; set; }

	public List<int> PointIds { get; set; }

	public bool UseListenerCone { get; set; }

	public bool EnableOcclusion { get; set; }

	public byte NullMask { get; set; }

	public IPointAkEventT()
	{
		Type = EAkEventType.Point;
		PointIds = null;
		UseListenerCone = false;
		EnableOcclusion = false;
		NullMask = 0;
	}
}
