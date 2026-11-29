using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehicleTypedConfigT
{
	public EVehicleType Type { get; set; }

	public IVehicleTypedConfigT()
	{
		Type = EVehicleType.Gongduola;
	}
}
