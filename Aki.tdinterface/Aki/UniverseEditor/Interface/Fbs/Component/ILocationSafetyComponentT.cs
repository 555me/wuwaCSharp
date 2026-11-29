using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILocationSafetyComponentT
{
	public bool Disabled { get; set; }

	public EDetectionFrequency DetectionFrequency { get; set; }

	public IVectorInfoT SafeLocation { get; set; }

	public byte NullMask { get; set; }

	public ILocationSafetyComponentT()
	{
		Disabled = false;
		DetectionFrequency = EDetectionFrequency.Low;
		SafeLocation = null;
		NullMask = 0;
	}
}
