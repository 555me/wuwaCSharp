namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectStraightLayoutT
{
	public ECircuitConnectElementType Type { get; set; }

	public ETurntableConnectorDisk Disk { get; set; }

	public ICircuitConnectStraightLayoutT()
	{
		Type = ECircuitConnectElementType.Straight;
		Disk = ETurntableConnectorDisk.Disk0;
	}
}
