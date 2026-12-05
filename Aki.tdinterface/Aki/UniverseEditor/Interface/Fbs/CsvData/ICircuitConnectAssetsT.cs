using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ICircuitConnectAssetsT
{
	public ETurntableConnectorGameplayType Type { get; set; }

	public List<ICircuitConnectAssetConfigT> Assets { get; set; }

	public ICircuitConnectAssetsT()
	{
		Type = ETurntableConnectorGameplayType.CircuitConnect;
		Assets = null;
	}
}
