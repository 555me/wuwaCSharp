namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConveyorBeltFieldT
{
	public EConveyorBeltFieldType Type { get; set; }

	public IConveyorBeltFieldT()
	{
		Type = EConveyorBeltFieldType.DirectionalField;
	}
}
