using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPathDrivenActorMoveBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPathDrivenActorMoveBase Instance;

	public virtual EPathDrivenActorMoveType Type => (EPathDrivenActorMoveType)Instance.Type;

	public static IPathDrivenActorMoveBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IPathDrivenActorMoveBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPathDrivenActorMoveBase
		{
			Instance = instance.Value
		};
	}
}
