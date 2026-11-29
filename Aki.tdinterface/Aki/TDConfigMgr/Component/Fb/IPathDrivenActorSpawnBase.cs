using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPathDrivenActorSpawnBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPathDrivenActorSpawnBase Instance;

	public virtual EPathDrivenActorSpawnType Type => (EPathDrivenActorSpawnType)Instance.Type;

	public static IPathDrivenActorSpawnBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IPathDrivenActorSpawnBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPathDrivenActorSpawnBase
		{
			Instance = instance.Value
		};
	}
}
