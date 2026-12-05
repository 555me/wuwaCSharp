using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ISunSpiritBlockExtraRangeT
{
	public EExtraRangeType Type { get; set; }

	public ICylinderTriggerShapeT CylinderRange { get; set; }

	public ISunSpiritBlockExtraRangeT()
	{
		Type = EExtraRangeType.SunSpiritBlock;
		CylinderRange = null;
	}
}
