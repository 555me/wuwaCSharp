namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectThreeRingsT
{
	public ECircuitConnectMode Type { get; set; }

	public ICircuitConnectThreeRingsT()
	{
		Type = ECircuitConnectMode.TwoRings;
	}
}
