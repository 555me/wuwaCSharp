using System;
using UnrealEngine;

internal sealed class AnimalJumpMovement
{
	private const string GROUND_TRACE_PROFILE = "FoxJumpGround";

	private const float DEFAULT_GRAVITY_SCALE = 2f;

	private readonly Vector JumpTmpVec = Vector.Create();

	public float SavedGravityScale { get; set; } = 2f;

	public bool Prepared { get; set; }

	public float TraceJumpGroundZ(CharacterActorComponent? actorComp, Vector endPos, string traceFailureMessage)
	{
		if (actorComp == null)
		{
			return (float)endPos.Z;
		}
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)actorComp.Actor;
		actorTrace.Radius = actorComp.ScaledRadius;
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		float num = actorComp.ScaledHalfHeight * 2f;
		JumpTmpVec.Set(endPos.X, endPos.Y, endPos.Z);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, JumpTmpVec, num);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)JumpTmpVec);
		JumpTmpVec.Set(endPos.X, endPos.Y, endPos.Z);
		GravityUtils.Instance.AddZnInGravityForActor(actorComp, JumpTmpVec, 0f - num);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)JumpTmpVec);
		if (TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)actorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "FoxJumpGround", "FoxJumpGround") && ((UTraceBaseElement)actorTrace).HitResult.bBlockingHit && !((UTraceBaseElement)actorTrace).HitResult.bStartPenetrating)
		{
			TraceElementCommon.Instance.GetImpactPoint(((UTraceBaseElement)actorTrace).HitResult, 0, (IVector)(object)JumpTmpVec);
			return (float)JumpTmpVec.Z;
		}
		Log instance = Log.Instance;
		(string, object) reference = ("endPos", $"{Math.Round(endPos.X)},{Math.Round(endPos.Y)},{Math.Round(endPos.Z)}");
		instance.Warn((ELogModule)29, (ELogAuthor)43, traceFailureMessage, new ReadOnlySpan<(string, object)>(in reference));
		return (float)endPos.Z;
	}
}
