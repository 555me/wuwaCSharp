using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISplineWayPoint
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISplineWayPoint Instance;

	public virtual int Spline => Instance.Spline;

	public virtual int PointId => Instance.PointId;

	public static ISplineWayPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.ISplineWayPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISplineWayPoint
		{
			Instance = instance.Value
		};
	}
}
