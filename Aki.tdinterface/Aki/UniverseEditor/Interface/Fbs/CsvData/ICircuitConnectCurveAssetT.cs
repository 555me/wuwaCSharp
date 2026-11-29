using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ICircuitConnectCurveAssetT
{
	public ECircuitConnectElementType Type { get; set; }

	public ETurntableConnectorDisk Disk { get; set; }

	public ICircuitConnectCurveAssetT()
	{
		Type = ECircuitConnectElementType.Straight;
		Disk = ETurntableConnectorDisk.Disk0;
	}
}
