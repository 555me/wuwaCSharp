using Aki.UniverseEditor.Interface.Fbs.Shape;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBaseShapeElementalRangeT
{
	public EElementalRangeType Type { get; set; }

	public TTriggerShapeUnion Shape { get; set; }

	public IBaseShapeElementalRangeT()
	{
		Type = EElementalRangeType.BaseShape;
		Shape = null;
	}
}
