using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneActorEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneActorEvent Instance;

	public virtual ESceneActorEventType Type => (ESceneActorEventType)Instance.Type;

	public static ISceneActorEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneActorEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneActorEvent
		{
			Instance = instance.Value
		};
	}
}
