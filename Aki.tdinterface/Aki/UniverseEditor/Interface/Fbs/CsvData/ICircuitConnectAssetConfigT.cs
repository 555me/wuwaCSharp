namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ICircuitConnectAssetConfigT
{
	public string AssetPath { get; set; }

	public TCircuitConnectAssetTypeUnion AssetType { get; set; }

	public ICircuitConnectAssetConfigT()
	{
		AssetPath = null;
		AssetType = null;
	}
}
