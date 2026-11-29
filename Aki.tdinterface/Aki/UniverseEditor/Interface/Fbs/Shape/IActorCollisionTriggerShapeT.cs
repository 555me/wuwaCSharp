using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Shape;

public class IActorCollisionTriggerShapeT
{
	public ETriggerShape Type { get; set; }

	public IActorRefT ActorRef { get; set; }

	public IActorCollisionTriggerShapeT()
	{
		Type = ETriggerShape.Box;
		ActorRef = null;
	}
}
