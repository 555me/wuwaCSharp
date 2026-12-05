using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISceneActorMusicLightsEvent : ISceneActorEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISceneActorMusicLightsEvent Instance;

	public override ESceneActorEventType Type => (ESceneActorEventType)Instance.Type;

	public static ISceneActorMusicLightsEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.ISceneActorMusicLightsEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneActorMusicLightsEvent
		{
			Instance = instance.Value
		};
	}
}
