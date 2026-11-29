namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneActorMusicPlantsEventT
{
	public ESceneActorEventType Type { get; set; }

	public ISceneActorMusicPlantsEventT()
	{
		Type = ESceneActorEventType.PlayMusicPlants;
	}
}
