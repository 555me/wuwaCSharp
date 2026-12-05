using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class INpcMoveToPointT
{
	public int Target { get; set; }

	public IVectorInfoT Pos { get; set; }

	public EMoveToPointType MoveType { get; set; }

	public INpcMoveToPointT()
	{
		Target = 0;
		Pos = null;
		MoveType = EMoveToPointType.Straight;
	}
}
