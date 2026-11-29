namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFixSpeedT
{
	public EConveyorBeltMoveType Type { get; set; }

	public int Speed { get; set; }

	public IFixSpeedT()
	{
		Type = EConveyorBeltMoveType.FixSpeed;
		Speed = 0;
	}
}
