using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetEntityPosT
{
	public int EntityId { get; set; }

	public IPosAT Pos { get; set; }

	public IVectorInfoT Rot { get; set; }

	public ISetEntityPosT()
	{
		EntityId = 0;
		Pos = null;
		Rot = null;
	}
}
