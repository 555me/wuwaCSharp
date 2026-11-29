using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStopNewMoveWithSplineAtEndPoint : IStopNewMoveWithSplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStopNewMoveWithSplineAtEndPoint Instance;

	public override EStopNewMoveWithSplineType Type => (EStopNewMoveWithSplineType)Instance.Type;

	public static IStopNewMoveWithSplineAtEndPoint Create(Aki.UniverseEditor.Interface.Fbs.Action.IStopNewMoveWithSplineAtEndPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtEndPoint
		{
			Instance = instance.Value
		};
	}
}
