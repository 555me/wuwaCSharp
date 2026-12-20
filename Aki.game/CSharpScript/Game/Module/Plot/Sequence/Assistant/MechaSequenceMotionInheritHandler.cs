using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class MechaSequenceMotionInheritHandler : SequenceMotionInheritHandler
{
	public override void Apply(TsBaseCharacter target, float velocityCmPerSecond)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		target.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 17,
			Context = "[SequenceMotion] 机甲混出继承JetFlight",
			Callback = () =>
			{
				ApplyVelocity(target, velocityCmPerSecond);
				SyncJetFlightPitch(target);
			}
		});
	}

	private static void SyncJetFlightPitch(TsBaseCharacter target)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnrealObject)target).IsValid())
		{
			return;
		}
		CharacterActorComponent characterActorComponent = target.CharacterActorComponent;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return;
		}
		CharacterJetFlightComponent component = ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterJetFlightComponent>();
		if (component != null && component.IsOwnMode())
		{
			Vector val = Vector.Create();
			FVectorDouble val2 = ((AActor)target).D_GetActorForwardVector();
			val.FromUeVector(ref val2);
			double num = val.Size();
			if (!(num <= 0.0001))
			{
				float pitch = (float)(Math.Asin(Math.Clamp(GravityUtils.Instance.GetZnInGravityForActor(characterActorComponent, val) / num, -1.0, 1.0)) * 57.295780181884766);
				component.SetPitch(pitch);
			}
		}
	}
}
