using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneActorMusicPlantsEvent : ISceneActorEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneActorMusicPlantsEvent Instance;

	public override ESceneActorEventType Type => (ESceneActorEventType)Instance.Type;

	public static ISceneActorMusicPlantsEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneActorMusicPlantsEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneActorMusicPlantsEvent
		{
			Instance = instance.Value
		};
	}
}
