using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class INewSplineStopTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.INewSplineStopTarget Instance;

	public virtual ENewSplineMoveTargetType Type => (ENewSplineMoveTargetType)Instance.Type;

	public static INewSplineStopTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.INewSplineStopTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INewSplineStopTarget
		{
			Instance = instance.Value
		};
	}
}
