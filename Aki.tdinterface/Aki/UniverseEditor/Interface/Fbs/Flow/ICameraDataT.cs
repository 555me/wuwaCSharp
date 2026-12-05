using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public class ICameraDataT
{
	public IVectorInfoT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public ICameraDataT()
	{
		Pos = null;
		Rot = null;
	}
}
