namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectCurveLayoutT
{
	public ECircuitConnectElementType Type { get; set; }

	public ETurntableConnectorDisk Disk { get; set; }

	public ICircuitConnectCurveLayoutT()
	{
		Type = ECircuitConnectElementType.Straight;
		Disk = ETurntableConnectorDisk.Disk0;
	}
}
