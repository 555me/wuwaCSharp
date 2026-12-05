using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface IUpdateRotationParams
{
	float DeltaTimeMs { get; set; }

	float RotationInterpSpeed { get; set; }

	FRotator RotateOffset { get; set; }

	FollowShooterAimTarget AimTarget { get; set; }
}
