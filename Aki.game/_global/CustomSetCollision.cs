using System;
using UnrealEngine;

public class CustomSetCollision : CustomActionBase
{
	private readonly CharacterActorComponent ActorComp;

	private readonly BaseActorComponent TargetActor;

	private readonly bool IgnoreCollision;

	public CustomSetCollision(CharacterActorComponent actorComp, BaseActorComponent targetActor, bool ignoreCollision, Action? callback = null)
	{
		ActorComp = actorComp;
		TargetActor = targetActor;
		IgnoreCollision = ignoreCollision;
		Callback = callback;
	}

	protected override void OnRunAction()
	{
		if (TargetActor == null || ActorComp == null)
		{
			Finish(success: false);
			return;
		}
		TsBaseCharacter actor = ActorComp.Actor;
		UCapsuleComponent val = ((actor != null) ? ((ACharacter)actor).CapsuleComponent : null);
		AActor? owner = TargetActor.Owner;
		ACharacter val2 = (ACharacter)(object)((owner is ACharacter) ? owner : null);
		UCapsuleComponent val3 = ((val2 != null) ? val2.CapsuleComponent : null);
		if (val == null || !((UnrealObject)val).IsValid() || val2 == null || !((UnrealObject)val2).IsValid() || val3 == null || !((UnrealObject)val3).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)ActorComp).Entity).Id);
			buffer[1] = ("Ignore", IgnoreCollision);
			instance.Warn((ELogModule)29, (ELogAuthor)43, "[CustomAction][SetCollision] Capsule 无效，跳过", (ReadOnlySpan<(string, object)>)buffer);
			Finish(success: false);
		}
		else
		{
			((UPrimitiveComponent)val).IgnoreActorWhenMoving((AActor)(object)val2, IgnoreCollision);
			((UPrimitiveComponent)val3).IgnoreActorWhenMoving((AActor)(object)ActorComp.Actor, IgnoreCollision);
			Finish(success: true);
		}
	}
}
