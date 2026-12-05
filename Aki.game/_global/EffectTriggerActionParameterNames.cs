using System.Collections.Generic;
using UnrealEngine;

public class EffectTriggerActionParameterNames
{
	public readonly IReadOnlyList<FName> Trigger;

	public readonly IReadOnlyList<FName> Duration;

	public readonly IReadOnlyList<FName> AttackRadius;

	public readonly IReadOnlyList<FName> AttackMagnitude;

	public readonly IReadOnlyList<FName> ActorLocation;

	public readonly IReadOnlyList<FName> CurveFloat;

	public readonly IReadOnlyList<FName> ElapsedTime;

	public readonly IReadOnlyList<FName> TextureHeight;

	public EffectTriggerActionParameterNames(IReadOnlyList<FName> trigger, IReadOnlyList<FName> duration, IReadOnlyList<FName> attackRadius, IReadOnlyList<FName> attackMagnitude, IReadOnlyList<FName> actorLocation, IReadOnlyList<FName> curveFloat, IReadOnlyList<FName> elapsedTime, IReadOnlyList<FName> textureHeight)
	{
		Trigger = trigger;
		Duration = duration;
		AttackRadius = attackRadius;
		AttackMagnitude = attackMagnitude;
		ActorLocation = actorLocation;
		CurveFloat = curveFloat;
		ElapsedTime = elapsedTime;
		TextureHeight = textureHeight;
	}
}
