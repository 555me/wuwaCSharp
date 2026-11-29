using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPositionRollbackConfigT
{
	public IVectorInfoT CheckPoint { get; set; }

	public int CheckRange { get; set; }

	public Aki.UniverseEditor.Interface.Fbs.Action.IPosAT Position { get; set; }

	public IPositionRollbackConfigT()
	{
		CheckPoint = null;
		CheckRange = 0;
		Position = null;
	}
}
