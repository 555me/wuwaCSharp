using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITransformT
{
	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public IVectorInfoT Scale { get; set; }

	public bool _Folded { get; set; }

	public byte NullMask { get; set; }

	public ITransformT()
	{
		Pos = null;
		Rot = null;
		Scale = null;
		_Folded = false;
		NullMask = 0;
	}
}
