using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IHoldConfigT
{
	public int HoldSwingFreq { get; set; }

	public int HoldAngularVelocity { get; set; }

	public IVectorInfoT HoldRotation { get; set; }

	public IVectorInfoT HoldOffset { get; set; }

	public IVectorInfoT SecondaryOffset { get; set; }

	public int HoldSwingRange { get; set; }

	public string HoldCameraShake { get; set; }

	public string HoldCameraStateTag { get; set; }

	public IHoldConfigT()
	{
		HoldSwingFreq = 0;
		HoldAngularVelocity = 0;
		HoldRotation = null;
		HoldOffset = null;
		SecondaryOffset = null;
		HoldSwingRange = 0;
		HoldCameraShake = null;
		HoldCameraStateTag = null;
	}
}
