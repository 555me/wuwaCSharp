using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Camera.SceneCameraRotator;

public class SceneCameraBlendToTargetRotator : SceneCameraRotatorBase
{
	private SceneFixInputData? CapturedFixInputData;

	private readonly Quat BlendStartQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat BlendTargetQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private float BlendDuration;

	private float BlendElapsed;

	private bool Finished;

	public override bool IsValid()
	{
		return !Finished;
	}

	public override void OnActivate()
	{
		BlendElapsed = 0f;
		Finished = false;
	}

	public override void ComputeExpectRotation()
	{
		BP_CineCamera_C bP_CineCamera_C = SubCamera?.Camera;
		if (bP_CineCamera_C == null || !((UnrealObject)bP_CineCamera_C).IsValid())
		{
			Finished = true;
			return;
		}
		if (BlendDuration <= 0f)
		{
			WorkingQuat.DeepCopy(BlendTargetQuat);
			Finished = true;
			return;
		}
		BlendElapsed += DeltaTime;
		float num = MathUtils.Instance.Clamp(BlendElapsed / BlendDuration, 0f, 1f);
		Quat.Slerp(BlendStartQuat, BlendTargetQuat, num, WorkingQuat);
		if (num >= 1f)
		{
			Finished = true;
		}
	}

	public override void ApplyRotationLimit()
	{
		if (IsNormalGravity && CapturedFixInputData != null)
		{
			WorkingQuat.Rotator(WorkingRotator);
			ApplyRotatorInputLimits(CapturedFixInputData, StartRotator);
			WorkingRotator.Quaternion(WorkingQuat);
		}
	}

	public override void ApplyRotationToCameraActor()
	{
		BP_CineCamera_C bP_CineCamera_C = SubCamera?.Camera;
		if (bP_CineCamera_C == null || !((UnrealObject)bP_CineCamera_C).IsValid())
		{
			Finished = true;
			return;
		}
		if (!IsNormalGravity)
		{
			ClearCameraGravityRoll();
		}
		WorkingQuat.Rotator(WorkingRotator);
		WriteCameraRotation();
	}

	public bool InitFromLookAtTarget(SceneSubCamera subCamera, FightCameraLogicComponent fightCameraLogicComp, Vector targetPosition, float blendDurationMs)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		BP_CineCamera_C camera = subCamera.Camera;
		if (camera == null || !((UnrealObject)camera).IsValid())
		{
			return false;
		}
		PrepareFrame(subCamera, fightCameraLogicComp, 0f);
		ScratchVector1.DeepCopy(targetPosition);
		Vector scratchVector = ScratchVector2;
		FVectorDouble val = ((AActor)camera).D_K2_GetActorLocation();
		scratchVector.DeepCopy(ref val);
		ScratchVector1.SubtractionEqual(ScratchVector2);
		if (MathUtils.Instance.IsNearlyZero(ScratchVector1.SizeSquared(), (double?)null))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("targetPosition", targetPosition);
			buffer[1] = ("cameraLocation", ScratchVector2);
			instance.Warn((ELogModule)28, (ELogAuthor)104, "尝试让相机看向一个与相机位置重合的点，危险操作已被阻止", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		MathUtils.Instance.LookRotationForwardFirst(ScratchVector1, GravityUp, (object)WorkingQuat);
		if (!IsNormalGravity)
		{
			float pitchMin = -90f;
			float pitchMax = 90f;
			float yawMin = -180f;
			float yawMax = 180f;
			if (subCamera.CanAcceptInput && subCamera.FixInputData != null)
			{
				pitchMin = subCamera.FixInputData.PitchLimitMin;
				pitchMax = subCamera.FixInputData.PitchLimitMax;
				yawMin = subCamera.FixInputData.YawLimitMin;
				yawMax = subCamera.FixInputData.YawLimitMax;
			}
			FixCameraPitchInSpecialGravity(pitchMin, pitchMax);
			FixCameraYawInSpecialGravity(yawMin, yawMax);
			ClearCameraGravityRoll();
		}
		BlendTargetQuat.DeepCopy(WorkingQuat);
		Rotator scratchRotator = ScratchRotator;
		FRotator val2 = ((AActor)camera).K2_GetActorRotation();
		scratchRotator.DeepCopy(ref val2);
		ScratchRotator.Quaternion(BlendStartQuat);
		if (IsNormalGravity && subCamera.CanAcceptInput && subCamera.FixInputData != null)
		{
			WorkingQuat.DeepCopy(BlendTargetQuat);
			WorkingQuat.Rotator(WorkingRotator);
			ApplyRotatorInputLimits(subCamera.FixInputData, StartRotator);
			WorkingRotator.Quaternion(BlendTargetQuat);
			CapturedFixInputData = new SceneFixInputData();
			CapturedFixInputData.DeepCopy(subCamera.FixInputData);
		}
		else
		{
			CapturedFixInputData = null;
		}
		BlendDuration = blendDurationMs;
		BlendElapsed = 0f;
		Finished = false;
		return true;
	}
}
