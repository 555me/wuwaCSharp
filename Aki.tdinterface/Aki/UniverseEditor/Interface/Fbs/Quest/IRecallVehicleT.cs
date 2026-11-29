using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallVehicleT
{
	public EVehicleType Type { get; set; }

	public IRecallVehicleT()
	{
		Type = EVehicleType.Gongduola;
	}
}
