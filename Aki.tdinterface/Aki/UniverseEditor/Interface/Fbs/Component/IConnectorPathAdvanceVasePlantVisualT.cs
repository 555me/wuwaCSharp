using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConnectorPathAdvanceVasePlantVisualT
{
	public EConnectorPathAdvanceVisualType Type { get; set; }

	public float ScatterWidth { get; set; }

	public float ScatterDensity { get; set; }

	public float Scale { get; set; }

	public bool SnapToSurface { get; set; }

	public List<string> PathRtList { get; set; }

	public byte NullMask { get; set; }

	public IConnectorPathAdvanceVasePlantVisualT()
	{
		Type = EConnectorPathAdvanceVisualType.VasePlant;
		ScatterWidth = 0f;
		ScatterDensity = 0f;
		Scale = 0f;
		SnapToSurface = false;
		PathRtList = null;
		NullMask = 0;
	}
}
