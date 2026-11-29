using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAttachTimingEntityStateConfigT
{
	public string State { get; set; }

	public IAttachTimingLinkEffectT LinkEffect { get; set; }

	public int Entity { get; set; }

	public IActorRefT ActorRef { get; set; }

	public byte NullMask { get; set; }

	public IAttachTimingEntityStateConfigT()
	{
		State = null;
		LinkEffect = null;
		Entity = 0;
		ActorRef = null;
		NullMask = 0;
	}
}
