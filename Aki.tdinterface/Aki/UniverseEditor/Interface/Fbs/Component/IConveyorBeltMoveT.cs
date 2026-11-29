namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConveyorBeltMoveT
{
	public EConveyorBeltMoveType Type { get; set; }

	public IConveyorBeltMoveT()
	{
		Type = EConveyorBeltMoveType.FixSpeed;
	}
}
