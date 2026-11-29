using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICyberpunkShareEmptyVehiclePerformT
{
	public EVehicleType Type { get; set; }

	public string Montage { get; set; }

	public ICyberpunkShareEmptyVehiclePerformT()
	{
		Type = EVehicleType.Gongduola;
		Montage = null;
	}
}
