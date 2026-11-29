namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeLiftTargetT
{
	public bool IsSelf { get; set; }

	public TLiftMoveTypeUnion MoveType { get; set; }

	public int EntityId { get; set; }

	public int Location { get; set; }

	public byte NullMask { get; set; }

	public IChangeLiftTargetT()
	{
		IsSelf = false;
		MoveType = null;
		EntityId = 0;
		Location = 0;
		NullMask = 0;
	}
}
