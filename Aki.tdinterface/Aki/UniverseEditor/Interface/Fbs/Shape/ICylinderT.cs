using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class ICylinderT
{
	public ERangeType Type { get; set; }

	public IVectorInfoT Pos { get; set; }

	public int Radius { get; set; }

	public int Height { get; set; }

	public ICylinderT()
	{
		Type = ERangeType.CircleRange;
		Pos = null;
		Radius = 0;
		Height = 0;
	}
}
