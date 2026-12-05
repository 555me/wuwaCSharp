using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ICircuitConnectOutputPortAssetT
{
	public ECircuitConnectElementType Type { get; set; }

	public ICircuitConnectOutputPortAssetT()
	{
		Type = ECircuitConnectElementType.Straight;
	}
}
