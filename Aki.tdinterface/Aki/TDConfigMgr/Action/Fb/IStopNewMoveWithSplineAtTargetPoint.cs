using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStopNewMoveWithSplineAtTargetPoint : IStopNewMoveWithSplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStopNewMoveWithSplineAtTargetPoint Instance;

	public override EStopNewMoveWithSplineType Type => (EStopNewMoveWithSplineType)Instance.Type;

	public virtual int PointId => Instance.PointId;

	public static IStopNewMoveWithSplineAtTargetPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IStopNewMoveWithSplineAtTargetPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtTargetPoint
		{
			Instance = instance.Value
		};
	}
}
