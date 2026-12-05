using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISceneActorProjection3dTo2dEventT
{
	public ESceneActorEventType Type { get; set; }

	public IActorRefT BpActor { get; set; }

	public IActorRefT PPVolume { get; set; }

	public ISceneActorProjection3dTo2dEventT()
	{
		Type = ESceneActorEventType.PlayMusicPlants;
		BpActor = null;
		PPVolume = null;
	}
}
