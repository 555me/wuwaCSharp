using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMainlineGuideNearbyTracking : INearbyTracking
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMainlineGuideNearbyTracking Instance;

	public override ENearbyTrackingType Type => (ENearbyTrackingType)Instance.Type;

	public virtual string EffectDaPath => Instance.EffectDaPath;

	public virtual int ShowRange => Instance.ShowRange;

	public virtual int HideRange => Instance.HideRange;

	public static IMainlineGuideNearbyTracking Create(Aki.UniverseEditor.Interface.Fbs.Component.IMainlineGuideNearbyTracking? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMainlineGuideNearbyTracking
		{
			Instance = instance.Value
		};
	}
}
