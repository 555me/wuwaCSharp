using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Camera.SceneCameraRotator;

public class SceneCameraFollowTargetRotator : SceneCameraRotatorBase
{
	private readonly SceneCameraFollowConfig CapturedConfig = new SceneCameraFollowConfig();

	private bool HasValidExpectation;

	public SceneCameraFollowTargetRotator(SceneCameraFollowConfig config)
	{
		CapturedConfig.DeepCopy(config);
	}

	public override bool IsValid()
	{
		return true;
	}

	public override void ComputeExpectRotation()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		HasValidExpectation = false;
		BP_CineCamera_C bP_CineCamera_C = SubCamera?.Camera;
		if (bP_CineCamera_C == null || !((UnrealObject)bP_CineCamera_C).IsValid())
		{
			return;
		}
		Vector val = ResolveTargetPosition();
		if (val != null)
		{
			ScratchVector1.DeepCopy(val);
			Vector scratchVector = ScratchVector2;
			FVectorDouble val2 = ((AActor)bP_CineCamera_C).D_K2_GetActorLocation();
			scratchVector.DeepCopy(ref val2);
			ScratchVector1.SubtractionEqual(ScratchVector2);
			if (!MathUtils.Instance.IsNearlyZero(ScratchVector1.SizeSquared(), (double?)null))
			{
				MathUtils.Instance.LookRotationForwardFirst(ScratchVector1, GravityUp, (object)WorkingQuat);
				HasValidExpectation = true;
			}
		}
	}

	public override void ApplyRotationLimit()
	{
	}

	public override void ApplyRotationToCameraActor()
	{
		if (!HasValidExpectation)
		{
			return;
		}
		BP_CineCamera_C bP_CineCamera_C = SubCamera?.Camera;
		if (bP_CineCamera_C != null && ((UnrealObject)bP_CineCamera_C).IsValid())
		{
			if (!IsNormalGravity)
			{
				ClearCameraGravityRoll();
			}
			WorkingQuat.Rotator(WorkingRotator);
			WriteCameraRotation();
		}
	}

	private Vector? ResolveTargetPosition()
	{
		switch (CapturedConfig.TargetType)
		{
		case ESceneCameraFollowTargetType.Player:
		{
			EntityHandle entityHandle = FightCameraLogicComp?.CharacterEntityHandle;
			if (entityHandle == null || !entityHandle.Valid)
			{
				return null;
			}
			WorldEntity? entity2 = entityHandle.Entity;
			return ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null)?.ActorLocationProxy;
		}
		case ESceneCameraFollowTargetType.Entity:
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(CapturedConfig.EntityId);
			if (entityByPbDataId == null || !entityByPbDataId.Valid)
			{
				return null;
			}
			WorldEntity? entity = entityByPbDataId.Entity;
			return ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null)?.ActorLocationProxy;
		}
		default:
			return null;
		}
	}
}
