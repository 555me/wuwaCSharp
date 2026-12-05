using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IBoxRangeT
{
	public ERangeType Type { get; set; }

	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Size { get; set; }

	public IVectorInfoT Rotator { get; set; }

	public IBoxRangeT()
	{
		Type = ERangeType.CircleRange;
		Pos = null;
		Size = null;
		Rotator = null;
	}
}
