using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayerNewSplineStopTarget : INewSplineStopTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayerNewSplineStopTarget Instance;

	public override ENewSplineMoveTargetType Type => (ENewSplineMoveTargetType)Instance.Type;

	public static IPlayerNewSplineStopTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayerNewSplineStopTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayerNewSplineStopTarget
		{
			Instance = instance.Value
		};
	}
}
