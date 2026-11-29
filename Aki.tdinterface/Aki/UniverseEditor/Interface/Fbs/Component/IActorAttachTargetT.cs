using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IActorAttachTargetT
{
	public EAttachType Type { get; set; }

	public IActorRefT ActorRef { get; set; }

	public IActorAttachTargetT()
	{
		Type = EAttachType.Actor;
		ActorRef = null;
	}
}
