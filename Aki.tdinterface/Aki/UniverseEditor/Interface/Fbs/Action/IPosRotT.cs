using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPosRotT
{
	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public IPosRotT()
	{
		Pos = null;
		Rot = null;
	}
}
