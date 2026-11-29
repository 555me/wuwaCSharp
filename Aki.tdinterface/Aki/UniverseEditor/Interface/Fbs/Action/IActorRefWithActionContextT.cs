using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorRefWithActionContextT
{
	public IActionInfoT ContextAction { get; set; }

	public IActorRefT ActorRef { get; set; }

	public IActorRefWithActionContextT()
	{
		ContextAction = null;
		ActorRef = null;
	}
}
