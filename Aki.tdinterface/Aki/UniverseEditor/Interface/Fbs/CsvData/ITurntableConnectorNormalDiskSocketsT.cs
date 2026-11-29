using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ITurntableConnectorNormalDiskSocketsT
{
	public ETurntableConnectorDiskLayout Type { get; set; }

	public List<ITurntableConnectorDiskSocketT> Sockets { get; set; }

	public ITurntableConnectorNormalDiskSocketsT()
	{
		Type = ETurntableConnectorDiskLayout.Normal;
		Sockets = null;
	}
}
