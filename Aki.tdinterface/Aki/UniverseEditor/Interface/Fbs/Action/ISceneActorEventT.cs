namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneActorEventT
{
	public ESceneActorEventType Type { get; set; }

	public ISceneActorEventT()
	{
		Type = ESceneActorEventType.PlayMusicPlants;
	}
}
