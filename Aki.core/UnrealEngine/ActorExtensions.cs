namespace UnrealEngine;

public static class ActorExtensions
{
	public static bool D_K2_SetActorTransform(this AActor actor, in FTransformDouble newTransform, bool bSweep, FHitResult? sweepHitResult, bool bTeleport)
	{
		return actor.D_K2_SetActorTransform(ref newTransform, bSweep, ref sweepHitResult, bTeleport);
	}
}
