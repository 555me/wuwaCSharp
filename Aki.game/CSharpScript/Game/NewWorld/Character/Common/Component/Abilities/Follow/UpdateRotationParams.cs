using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class UpdateRotationParams : IUpdateRotationParams
{
	public float DeltaTimeMs { get; set; }

	public float RotationInterpSpeed { get; set; }

	public required FRotator RotateOffset
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public required FollowShooterAimTarget AimTarget { get; set; }
}
