using Aki.UniverseEditor.Interface.Fbs.Shape;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITrafficNavigationConfigT
{
	public ERoadNetworkNavigationType Type { get; set; }

	public IVectorInfoT Size { get; set; }

	public TTriggerShapeUnion BoundingVolume { get; set; }

	public float MaxSpeed { get; set; }

	public float Acceleration { get; set; }

	public string MaxSpeedCurve { get; set; }

	public string HitEffect { get; set; }

	public ITrafficNavigationConfigT()
	{
		Type = ERoadNetworkNavigationType.Traffic;
		Size = null;
		BoundingVolume = null;
		MaxSpeed = 0f;
		Acceleration = 0f;
		MaxSpeedCurve = null;
		HitEffect = null;
	}
}
