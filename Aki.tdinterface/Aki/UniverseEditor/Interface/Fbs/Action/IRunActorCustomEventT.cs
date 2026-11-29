using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRunActorCustomEventT
{
	public IActorRefT ActorRef { get; set; }

	public string EventName { get; set; }

	public IRunActorCustomEventT()
	{
		ActorRef = null;
		EventName = null;
	}
}
