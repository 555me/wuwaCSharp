namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectT
{
	public ETurntableConnectorGameplayType Type { get; set; }

	public int AssetConfigId { get; set; }

	public ICircuitConnectLevelDataT LevelData { get; set; }

	public ICircuitConnectT()
	{
		Type = ETurntableConnectorGameplayType.CircuitConnect;
		AssetConfigId = 0;
		LevelData = null;
	}
}
