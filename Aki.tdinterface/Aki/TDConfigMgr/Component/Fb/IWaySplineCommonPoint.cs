using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWaySplineCommonPoint : IWaySplinePointType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWaySplineCommonPoint Instance;

	public override EWaySplinePointType Type => (EWaySplinePointType)Instance.Type;

	public static IWaySplineCommonPoint Create(Aki.UniverseEditor.Interface.Fbs.Component.IWaySplineCommonPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWaySplineCommonPoint
		{
			Instance = instance.Value
		};
	}
}
