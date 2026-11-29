namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectTwoRingsT
{
	public ECircuitConnectMode Type { get; set; }

	public ICircuitConnectTwoRingsT()
	{
		Type = ECircuitConnectMode.TwoRings;
	}
}
