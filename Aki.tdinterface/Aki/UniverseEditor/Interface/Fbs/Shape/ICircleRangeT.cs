using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ICircleRangeT
{
	public ERangeType Type { get; set; }

	public IVectorInfoT Pos { get; set; }

	public int Radius { get; set; }

	public ICircleRangeT()
	{
		Type = ERangeType.CircleRange;
		Pos = null;
		Radius = 0;
	}
}
