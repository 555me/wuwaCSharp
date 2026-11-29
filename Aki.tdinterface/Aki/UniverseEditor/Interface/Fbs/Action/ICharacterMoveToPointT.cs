using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICharacterMoveToPointT
{
	public TTargetEntityUnion Target { get; set; }

	public IVectorInfoT Pos { get; set; }

	public ECharacterMoveToPointType MoveType { get; set; }

	public ICharacterMoveToPointT()
	{
		Target = null;
		Pos = null;
		MoveType = ECharacterMoveToPointType.Walk;
	}
}
