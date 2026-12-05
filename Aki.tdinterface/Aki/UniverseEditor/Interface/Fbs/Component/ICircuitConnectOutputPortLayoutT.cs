namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectOutputPortLayoutT
{
	public ECircuitConnectElementType Type { get; set; }

	public ICircuitConnectOutputPortLayoutT()
	{
		Type = ECircuitConnectElementType.Straight;
	}
}
