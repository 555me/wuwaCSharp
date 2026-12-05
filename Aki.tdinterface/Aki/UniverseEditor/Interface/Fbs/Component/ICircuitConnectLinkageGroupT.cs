using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICircuitConnectLinkageGroupT
{
	public ETurntableConnectorDisk MainDisk { get; set; }

	public List<ETurntableConnectorDisk> LinkedDisks { get; set; }

	public ICircuitConnectLinkageGroupT()
	{
		MainDisk = ETurntableConnectorDisk.Disk0;
		LinkedDisks = null;
	}
}
