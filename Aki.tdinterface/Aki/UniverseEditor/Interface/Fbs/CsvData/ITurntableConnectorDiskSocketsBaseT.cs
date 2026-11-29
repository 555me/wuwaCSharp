namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ITurntableConnectorDiskSocketsBaseT
{
	public ETurntableConnectorDiskLayout Type { get; set; }

	public ITurntableConnectorDiskSocketsBaseT()
	{
		Type = ETurntableConnectorDiskLayout.Normal;
	}
}
