using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneNewItemSplineStopTarget : INewSplineStopTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneNewItemSplineStopTarget Instance;

	public override ENewSplineMoveTargetType Type => (ENewSplineMoveTargetType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static ISceneNewItemSplineStopTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneNewItemSplineStopTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneNewItemSplineStopTarget
		{
			Instance = instance.Value
		};
	}
}
