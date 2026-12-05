using System;
using UnrealEngine;

public class LocomotionUtils
{
	private const string PROFILE_KEY = "DetectCapsuleSizeLocation";

	private const float HIT_TIME_THREHOLD = 0.95f;

	[StaticVariableRuleIgnore]
	private static readonly float SinCos45 = (float)Math.Cos(Math.PI / 4.0);

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2 = Vector.Create();

	private static EDetectCapsuleResult DetectCapsuleSizeLocationInternal(UShapeComponent shape, UTraceCapsuleElement element, UTraceSphereElement element2, Vector start, Vector outVector)
	{
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)element, (IVector)(object)start);
		if (!TraceElementCommon.Instance.ShapeTrace(shape, (UTraceBaseElement)(object)element, "DetectCapsuleSizeLocation", "DetectCapsuleSizeLocation") || ((UTraceBaseElement)element).HitResult == null)
		{
			return EDetectCapsuleResult.None;
		}
		if (((UTraceBaseElement)element).HitResult.bStartPenetrating || (double)((UTraceBaseElement)element).HitResult.TimeArray.Get(0) <= 1E-08)
		{
			return EDetectCapsuleResult.StartPenetrate;
		}
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)element2, (IVector)(object)start);
		if (TraceElementCommon.Instance.ShapeTrace(shape, (UTraceBaseElement)(object)element2, "DetectCapsuleSizeLocation", "DetectCapsuleSizeLocation") && ((UTraceBaseElement)element2).HitResult != null && ((UTraceBaseElement)element2).HitResult.GetHitCount() > 0 && ((UTraceBaseElement)element2).HitResult.TimeArray.Get(0) < 0.95f)
		{
			return EDetectCapsuleResult.None;
		}
		TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)element).HitResult, 0, (IVector)(object)outVector);
		return EDetectCapsuleResult.NormalHit;
	}

	public static EResultForExitClimb FindSpaceForExitClimb(CharacterActorComponent actorComp, float halfHeight, float radius, float minRadius, Vector outVector)
	{
		UCapsuleComponent capsuleComponent = ((ACharacter)actorComp.Actor).CapsuleComponent;
		if (capsuleComponent == null)
		{
			return EResultForExitClimb.NoHit;
		}
		UTraceCapsuleElement capsuleTrace = TraceElementModel.Instance.GetCapsuleTrace();
		((UTraceBaseElement)capsuleTrace).WorldContextObject = (UObject)(object)actorComp.Actor;
		capsuleTrace.Radius = radius;
		capsuleTrace.HalfHeight = halfHeight;
		actorComp.ActorUpProxy.Multiply(1.0, TmpVector);
		TmpVector.AdditionEqual(actorComp.ActorLocationProxy);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)capsuleTrace, (IVector)(object)TmpVector);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)capsuleTrace, (IVector)(object)actorComp.ActorLocationProxy);
		((UTraceBaseElement)capsuleTrace).ActorsToIgnore.Empty(true);
		if (!TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)capsuleComponent, (UTraceBaseElement)(object)capsuleTrace, "DetectCapsuleSizeLocation", "DetectCapsuleSizeLocation") || ((UTraceBaseElement)capsuleTrace).HitResult == null)
		{
			return EResultForExitClimb.NoHit;
		}
		if (!((UTraceBaseElement)capsuleTrace).HitResult.bStartPenetrating && (double)((UTraceBaseElement)capsuleTrace).HitResult.TimeArray.Get(0) > 1E-08)
		{
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)capsuleTrace).HitResult, 0, (IVector)(object)outVector);
			return EResultForExitClimb.Safety;
		}
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)actorComp.Actor;
		actorTrace.Radius = minRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)actorComp.ActorLocationProxy);
		actorComp.ActorUpProxy.Multiply((double)(halfHeight / 2f), TmpVector2);
		actorComp.ActorLocationProxy.Addition(TmpVector2, TmpVector);
		switch (DetectCapsuleSizeLocationInternal((UShapeComponent)(object)capsuleComponent, capsuleTrace, actorTrace, TmpVector, outVector))
		{
		case EDetectCapsuleResult.NormalHit:
			return EResultForExitClimb.Safety;
		case EDetectCapsuleResult.StartPenetrate:
			TmpVector.AdditionEqual(TmpVector2);
			if (DetectCapsuleSizeLocationInternal((UShapeComponent)(object)capsuleComponent, capsuleTrace, actorTrace, TmpVector, outVector) == EDetectCapsuleResult.NormalHit)
			{
				return EResultForExitClimb.Safety;
			}
			break;
		}
		actorComp.ActorForwardProxy.Multiply((double)(0f - radius), TmpVector2);
		actorComp.ActorLocationProxy.Addition(TmpVector2, TmpVector);
		switch (DetectCapsuleSizeLocationInternal((UShapeComponent)(object)capsuleComponent, capsuleTrace, actorTrace, TmpVector, outVector))
		{
		case EDetectCapsuleResult.NormalHit:
			return EResultForExitClimb.Safety;
		case EDetectCapsuleResult.StartPenetrate:
			TmpVector.AdditionEqual(TmpVector2);
			if (DetectCapsuleSizeLocationInternal((UShapeComponent)(object)capsuleComponent, capsuleTrace, actorTrace, TmpVector, outVector) == EDetectCapsuleResult.NormalHit)
			{
				return EResultForExitClimb.Safety;
			}
			break;
		}
		actorComp.ActorUpProxy.Multiply((double)halfHeight, TmpVector);
		TmpVector2.AdditionEqual(TmpVector);
		actorComp.ActorLocationProxy.Addition(TmpVector2, TmpVector);
		switch (DetectCapsuleSizeLocationInternal((UShapeComponent)(object)capsuleComponent, capsuleTrace, actorTrace, TmpVector, outVector))
		{
		case EDetectCapsuleResult.NormalHit:
			return EResultForExitClimb.Safety;
		case EDetectCapsuleResult.StartPenetrate:
			TmpVector.AdditionEqual(TmpVector2);
			if (DetectCapsuleSizeLocationInternal((UShapeComponent)(object)capsuleComponent, capsuleTrace, actorTrace, TmpVector, outVector) == EDetectCapsuleResult.NormalHit)
			{
				return EResultForExitClimb.Safety;
			}
			break;
		}
		return EResultForExitClimb.NoSafety;
	}

	public static bool FindSpaceForSafety(CharacterActorComponent actorComp, float halfHeight, float radius, Vector outVector)
	{
		UCapsuleComponent capsuleComponent = ((ACharacter)actorComp.Actor).CapsuleComponent;
		if (capsuleComponent == null)
		{
			return false;
		}
		UTraceCapsuleElement capsuleTrace = TraceElementModel.Instance.GetCapsuleTrace();
		((UTraceBaseElement)capsuleTrace).WorldContextObject = (UObject)(object)actorComp.Actor;
		capsuleTrace.Radius = radius;
		capsuleTrace.HalfHeight = halfHeight;
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)capsuleTrace, (IVector)(object)actorComp.ActorLocationProxy);
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)actorComp.Actor;
		actorTrace.Radius = 1f;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)actorComp.ActorLocationProxy);
		Vector[] array = new Vector[9]
		{
			Vector.Create(0.0, 0.0, (double)(halfHeight / 2f)),
			Vector.Create((double)(radius * 4f), 0.0, (double)(halfHeight / 2f)),
			Vector.Create((double)((0f - radius) * 4f), 0.0, (double)(halfHeight / 2f)),
			Vector.Create(0.0, (double)(radius * 4f), (double)(halfHeight / 2f)),
			Vector.Create(0.0, (double)((0f - radius) * 4f), (double)(halfHeight / 2f)),
			Vector.Create((double)(SinCos45 * radius * 4f), (double)(SinCos45 * radius * 4f), (double)(halfHeight / 2f)),
			Vector.Create((double)((0f - SinCos45) * radius * 4f), (double)(SinCos45 * radius * 4f), (double)(halfHeight / 2f)),
			Vector.Create((double)(SinCos45 * radius * 4f), (double)((0f - SinCos45) * radius * 4f), (double)(halfHeight / 2f)),
			Vector.Create((double)((0f - SinCos45) * radius * 4f), (double)((0f - SinCos45) * radius * 4f), (double)(halfHeight / 2f))
		};
		foreach (Vector val in array)
		{
			actorComp.ActorQuatProxy.RotateVector(val, TmpVector2);
			actorComp.ActorLocationProxy.Addition(TmpVector2, TmpVector);
			switch (DetectCapsuleSizeLocationInternal((UShapeComponent)(object)capsuleComponent, capsuleTrace, actorTrace, TmpVector, outVector))
			{
			case EDetectCapsuleResult.NormalHit:
				return true;
			case EDetectCapsuleResult.StartPenetrate:
				TmpVector.AdditionEqual(TmpVector2);
				if (DetectCapsuleSizeLocationInternal((UShapeComponent)(object)capsuleComponent, capsuleTrace, actorTrace, TmpVector, outVector) == EDetectCapsuleResult.NormalHit)
				{
					return true;
				}
				break;
			}
		}
		return false;
	}
}
