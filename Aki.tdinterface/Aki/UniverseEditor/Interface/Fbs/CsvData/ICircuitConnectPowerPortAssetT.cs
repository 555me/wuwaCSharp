using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ICircuitConnectPowerPortAssetT
{
	public ECircuitConnectElementType Type { get; set; }

	public ICircuitConnectPowerPortAssetT()
	{
		Type = ECircuitConnectElementType.Straight;
	}
}
