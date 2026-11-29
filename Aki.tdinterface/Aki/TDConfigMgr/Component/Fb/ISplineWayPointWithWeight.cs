using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISplineWayPointWithWeight : ISplineWayPoint
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISplineWayPointWithWeight Instance;

	public override int Spline => Instance.Spline;

	public override int PointId => Instance.PointId;

	public virtual int Weight => Instance.Weight;

	public static ISplineWayPointWithWeight Create(Aki.UniverseEditor.Interface.Fbs.Component.ISplineWayPointWithWeight? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISplineWayPointWithWeight
		{
			Instance = instance.Value
		};
	}
}
