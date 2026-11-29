using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStopNewMoveWithSplineAtStartPoint : IStopNewMoveWithSplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStopNewMoveWithSplineAtStartPoint Instance;

	public override EStopNewMoveWithSplineType Type => (EStopNewMoveWithSplineType)Instance.Type;

	public static IStopNewMoveWithSplineAtStartPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IStopNewMoveWithSplineAtStartPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtStartPoint
		{
			Instance = instance.Value
		};
	}
}
