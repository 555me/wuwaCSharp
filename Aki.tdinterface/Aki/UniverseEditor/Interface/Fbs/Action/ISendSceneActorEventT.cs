namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISendSceneActorEventT
{
	public TSceneActorEventUnion ActorEvent { get; set; }

	public ISendSceneActorEventT()
	{
		ActorEvent = null;
	}
}
