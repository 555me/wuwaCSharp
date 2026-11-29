using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayerMoveToPointT
{
	public IVectorInfoT Pos { get; set; }

	public EMoveToPointType MoveType { get; set; }

	public bool IsExact { get; set; }

	public byte NullMask { get; set; }

	public IPlayerMoveToPointT()
	{
		Pos = null;
		MoveType = EMoveToPointType.Straight;
		IsExact = false;
		NullMask = 0;
	}
}
