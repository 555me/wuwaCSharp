namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITurntableConnectorGameplayBaseT
{
	public ETurntableConnectorGameplayType Type { get; set; }

	public ITurntableConnectorGameplayBaseT()
	{
		Type = ETurntableConnectorGameplayType.CircuitConnect;
	}
}
