namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConveyorBeltStateT
{
	public string EntityState { get; set; }

	public TConveyorBeltFieldTypeUnion FieldType { get; set; }

	public IFixSpeedT MoveType { get; set; }

	public IConveyorBeltStateT()
	{
		EntityState = null;
		FieldType = null;
		MoveType = null;
	}
}
