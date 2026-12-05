using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ICircuitConnectAssetBaseT
{
	public ECircuitConnectElementType Type { get; set; }

	public ICircuitConnectAssetBaseT()
	{
		Type = ECircuitConnectElementType.Straight;
	}
}
