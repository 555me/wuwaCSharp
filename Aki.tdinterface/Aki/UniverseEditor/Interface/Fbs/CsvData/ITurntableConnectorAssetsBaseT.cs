using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ITurntableConnectorAssetsBaseT
{
	public ETurntableConnectorGameplayType Type { get; set; }

	public ITurntableConnectorAssetsBaseT()
	{
		Type = ETurntableConnectorGameplayType.CircuitConnect;
	}
}
