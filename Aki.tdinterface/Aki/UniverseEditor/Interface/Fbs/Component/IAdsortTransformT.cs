using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAdsortTransformT
{
	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public IAdsortTransformT()
	{
		Pos = null;
		Rot = null;
	}
}
