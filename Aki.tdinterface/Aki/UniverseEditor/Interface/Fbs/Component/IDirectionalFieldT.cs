using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IDirectionalFieldT
{
	public EConveyorBeltFieldType Type { get; set; }

	public IVectorInfoT Direction { get; set; }

	public IDirectionalFieldT()
	{
		Type = EConveyorBeltFieldType.DirectionalField;
		Direction = null;
	}
}
