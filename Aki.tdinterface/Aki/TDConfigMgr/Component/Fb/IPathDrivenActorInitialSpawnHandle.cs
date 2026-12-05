using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPathDrivenActorInitialSpawnHandle
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPathDrivenActorInitialSpawnHandle Instance;

	public virtual int Index => Instance.Index;

	public virtual EPathDrivenActorInitialSpawnHandleType HandleType => (EPathDrivenActorInitialSpawnHandleType)Instance.HandleType;

	public static IPathDrivenActorInitialSpawnHandle Create(Aki.UniverseEditor.Interface.Fbs.Component.IPathDrivenActorInitialSpawnHandle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPathDrivenActorInitialSpawnHandle
		{
			Instance = instance.Value
		};
	}
}
