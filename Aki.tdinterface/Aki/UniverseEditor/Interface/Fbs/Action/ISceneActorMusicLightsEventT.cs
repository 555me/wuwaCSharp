namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneActorMusicLightsEventT
{
	public ESceneActorEventType Type { get; set; }

	public ISceneActorMusicLightsEventT()
	{
		Type = ESceneActorEventType.PlayMusicPlants;
	}
}
