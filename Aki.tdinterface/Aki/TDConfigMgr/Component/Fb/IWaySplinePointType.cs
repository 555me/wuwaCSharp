using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWaySplinePointType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWaySplinePointType Instance;

	public virtual EWaySplinePointType Type => (EWaySplinePointType)Instance.Type;

	public static IWaySplinePointType Create(Aki.UniverseEditor.Interface.Fbs.Component.IWaySplinePointType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWaySplinePointType
		{
			Instance = instance.Value
		};
	}
}
