using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INearbyTracking
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INearbyTracking Instance;

	public virtual ENearbyTrackingType Type => (ENearbyTrackingType)Instance.Type;

	public static INearbyTracking Create(Aki.UniverseEditor.Interface.Fbs.Component.INearbyTracking? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INearbyTracking
		{
			Instance = instance.Value
		};
	}
}
