namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPointFieldT
{
	public EConveyorBeltFieldType Type { get; set; }

	public IPointFieldT()
	{
		Type = EConveyorBeltFieldType.DirectionalField;
	}
}
