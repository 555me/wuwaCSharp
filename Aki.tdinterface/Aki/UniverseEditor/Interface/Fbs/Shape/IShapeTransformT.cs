using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IShapeTransformT
{
	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public IVectorInfoT Scale { get; set; }

	public IShapeTransformT()
	{
		Pos = null;
		Rot = null;
		Scale = null;
	}
}
