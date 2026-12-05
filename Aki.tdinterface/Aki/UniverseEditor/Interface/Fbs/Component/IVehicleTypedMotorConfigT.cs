using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVehicleTypedMotorConfigT
{
	public EVehicleType Type { get; set; }

	public int TrialAttributeId { get; set; }

	public byte NullMask { get; set; }

	public IVehicleTypedMotorConfigT()
	{
		Type = EVehicleType.Gongduola;
		TrialAttributeId = 0;
		NullMask = 0;
	}
}
