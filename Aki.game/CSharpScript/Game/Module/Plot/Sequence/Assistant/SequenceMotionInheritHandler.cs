using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class SequenceMotionInheritHandler
{
	public virtual void Apply(TsBaseCharacter target, float velocityCmPerSecond, float pitchBlendTime)
	{
		ApplyVelocity(target, velocityCmPerSecond);
	}

	protected void ApplyVelocity(TsBaseCharacter target, float velocityCmPerSecond)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)target).IsValid())
		{
			return;
		}
		CharacterActorComponent characterActorComponent = target.CharacterActorComponent;
		UCharacterMovementComponent characterMovement = ((ACharacter)target).CharacterMovement;
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid && characterMovement != null && ((UnrealObject)characterMovement).IsValid())
		{
			USceneComponent rootComponent = ((AActor)target).RootComponent;
			if (rootComponent != null && ((UnrealObject)rootComponent).IsValid())
			{
				Vector val = Vector.Create();
				FVectorDouble val2 = ((AActor)target).D_GetActorForwardVector();
				val.FromUeVector(ref val2);
				val.MultiplyEqual((double)velocityCmPerSecond);
				characterActorComponent.SetActorVelocity(val);
			}
		}
	}
}
