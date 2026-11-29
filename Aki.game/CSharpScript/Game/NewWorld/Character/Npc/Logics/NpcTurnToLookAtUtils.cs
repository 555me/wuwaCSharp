using System;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Npc.Logics;

public static class NpcTurnToLookAtUtils
{
	public const int SMALL_ANGLE_TURN_TO_LOOK_AT_THRESHOLD = 30;

	public const EStareActionType SMALL_ANGLE_TURN_TO_LOOK_AT_CONTEXT = EStareActionType.TurnToTargetForSmallAngle;

	public static bool ShouldUseLookAtForSmallAngle(CharacterActorComponent actorComp, Vector targetPoint, int threshold = 30)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create((IVector)(object)targetPoint);
		val.SubtractionEqual(actorComp.ActorLocationProxy);
		val.Z = 0.0;
		if (val.IsNearlyZero(9.999999747378752E-05))
		{
			return false;
		}
		val.Normalize(9.99999993922529E-09);
		Vector val2 = Vector.Create((IVector)(object)actorComp.ActorForwardProxy);
		val2.Z = 0.0;
		if (val2.IsNearlyZero(9.999999747378752E-05))
		{
			return false;
		}
		val2.Normalize(9.99999993922529E-09);
		return MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(val2), Vector.op_Implicit(val)) < (double)threshold;
	}

	public static ETurnToTargetResult TurnToTargetOrLookAtForSmallAngle(Entity entity, CharacterActorComponent actorComp, Vector targetPoint, float turnSpeed, bool containZ = false, float minTurnTimeSeconds = 0f, bool useLookAtForThisTurn = false, Nullable sightTarget = null)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (useLookAtForThisTurn)
		{
			CommonNpcPerformComponent component = entity.GetComponent<CommonNpcPerformComponent>();
			if (component != null)
			{
				component.SightTarget(sightTarget ?? OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(targetPoint), EStareActionType.TurnToTargetForSmallAngle);
				return ETurnToTargetResult.LookAt;
			}
		}
		AiControllerLibrary.TurnToTarget(actorComp, targetPoint, turnSpeed, containZ, minTurnTimeSeconds);
		return ETurnToTargetResult.TurnToTarget;
	}

	public static void ClearSmallAngleTurnToLookAt(Entity? entity)
	{
		((entity != null) ? entity.GetComponent<CommonNpcPerformComponent>() : null)?.SightTarget(null, EStareActionType.TurnToTargetForSmallAngle);
	}
}
