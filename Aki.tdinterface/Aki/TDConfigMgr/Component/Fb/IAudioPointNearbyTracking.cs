using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAudioPointNearbyTracking : INearbyTracking
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAudioPointNearbyTracking Instance;

	public override ENearbyTrackingType Type => (ENearbyTrackingType)Instance.Type;

	public virtual int NearRadius => Instance.NearRadius;

	public virtual int MiddleRadius => Instance.MiddleRadius;

	public virtual int FarRadius => Instance.FarRadius;

	public static IAudioPointNearbyTracking Create(Aki.UniverseEditor.Interface.Fbs.Component.IAudioPointNearbyTracking? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAudioPointNearbyTracking
		{
			Instance = instance.Value
		};
	}
}
