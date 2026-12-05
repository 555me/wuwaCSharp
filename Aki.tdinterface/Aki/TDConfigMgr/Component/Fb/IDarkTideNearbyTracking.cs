using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDarkTideNearbyTracking : INearbyTracking
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideNearbyTracking Instance;

	public override ENearbyTrackingType Type => (ENearbyTrackingType)Instance.Type;

	public virtual int ShowRange => Instance.ShowRange;

	public virtual int HideRange => Instance.HideRange;

	public static IDarkTideNearbyTracking Create(Aki.UniverseEditor.Interface.Fbs.Component.IDarkTideNearbyTracking? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDarkTideNearbyTracking
		{
			Instance = instance.Value
		};
	}
}
