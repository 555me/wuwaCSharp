namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectModeBaseT
{
	public ECircuitConnectMode Type { get; set; }

	public ICircuitConnectModeBaseT()
	{
		Type = ECircuitConnectMode.TwoRings;
	}
}
