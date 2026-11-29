using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class ICircuitConnectStraightAssetT
{
	public ECircuitConnectElementType Type { get; set; }

	public ICircuitConnectStraightAssetT()
	{
		Type = ECircuitConnectElementType.Straight;
	}
}
