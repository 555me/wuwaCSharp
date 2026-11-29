using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStopNewMoveWithSplineType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStopNewMoveWithSplineType Instance;

	public virtual EStopNewMoveWithSplineType Type => (EStopNewMoveWithSplineType)Instance.Type;

	public static IStopNewMoveWithSplineType Create(Aki.UniverseEditor.Interface.Fbs.Action.IStopNewMoveWithSplineType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStopNewMoveWithSplineType
		{
			Instance = instance.Value
		};
	}
}
