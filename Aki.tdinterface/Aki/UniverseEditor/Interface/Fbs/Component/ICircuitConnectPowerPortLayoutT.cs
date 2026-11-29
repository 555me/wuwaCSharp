namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectPowerPortLayoutT
{
	public ECircuitConnectElementType Type { get; set; }

	public ETurntableConnectorDisk Disk { get; set; }

	public ICircuitConnectPowerPortLayoutT()
	{
		Type = ECircuitConnectElementType.Straight;
		Disk = ETurntableConnectorDisk.Disk0;
	}
}
