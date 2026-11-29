using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStopNewMoveWithSplineAtCurrentPos : IStopNewMoveWithSplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStopNewMoveWithSplineAtCurrentPos Instance;

	public override EStopNewMoveWithSplineType Type => (EStopNewMoveWithSplineType)Instance.Type;

	public static IStopNewMoveWithSplineAtCurrentPos Create(Aki.UniverseEditor.Interface.Fbs.Action.IStopNewMoveWithSplineAtCurrentPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStopNewMoveWithSplineAtCurrentPos
		{
			Instance = instance.Value
		};
	}
}
