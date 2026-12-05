namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectLayoutBaseT
{
	public ECircuitConnectElementType Type { get; set; }

	public ICircuitConnectLayoutBaseT()
	{
		Type = ECircuitConnectElementType.Straight;
	}
}
