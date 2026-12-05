using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ITurntableConnectorDiskSocketT
{
	public ETurntableConnectorDisk Disk { get; set; }

	public string Socket { get; set; }

	public ITurntableConnectorDiskSocketT()
	{
		Disk = ETurntableConnectorDisk.Disk0;
		Socket = null;
	}
}
