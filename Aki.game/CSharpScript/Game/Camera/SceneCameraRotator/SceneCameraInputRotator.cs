using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using UnrealEngine;

namespace CSharpScript.Game.Camera.SceneCameraRotator;

public class SceneCameraInputRotator : SceneCameraRotatorBase
{
	private const float DEFAULT_FPS = 60f;

	private const float TOUCH_DEFAULT_PARAM = 3f;

	private const float DEFAULT_DPI = 180f;

	private const float DEFAULT_GAMEPAD_INPUT_RATE = 1f;

	private readonly SceneFixInputData CapturedFixInputData = new SceneFixInputData();

	private readonly float MobileDensityYawScale;

	private readonly float MobileDensityPitchScale;

	private float PitchRotateSpeed;

	private float YawRotateSpeed;

	private bool CurrentFrameHasCameraRotationInput;

	public SceneCameraInputRotator(SceneFixInputData fixInputData)
	{
		CapturedFixInputData.DeepCopy(fixInputData);
		CameraModel instance = CameraModel.Instance;
		MobileDensityYawScale = instance.MobileDensityYawScale;
		MobileDensityPitchScale = instance.MobileDensityPitchScale;
	}

	public override bool IsValid()
	{
		return true;
	}

	public override void ComputeExpectRotation()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		ComputeCameraInput(FightCameraLogicComp);
		BP_CineCamera_C bP_CineCamera_C = SubCamera?.Camera;
		if (bP_CineCamera_C == null || !((UnrealObject)bP_CineCamera_C).IsValid())
		{
			return;
		}
		Rotator workingRotator = WorkingRotator;
		FRotator val = ((AActor)bP_CineCamera_C).K2_GetActorRotation();
		workingRotator.DeepCopy(ref val);
		if (IsNormalGravity)
		{
			if (CurrentFrameHasCameraRotationInput)
			{
				WorkingRotator.Pitch = MathUtils.Instance.WrapAngle(WorkingRotator.Pitch + PitchRotateSpeed);
				WorkingRotator.Yaw = MathUtils.Instance.WrapAngle(WorkingRotator.Yaw + YawRotateSpeed);
			}
			return;
		}
		WorkingRotator.Quaternion(WorkingQuat);
		if (CurrentFrameHasCameraRotationInput)
		{
			Quat.ConstructorByAxisAngle(GravityUp, YawRotateSpeed * ((float)Math.PI / 180f), ScratchQuat1);
			ScratchQuat1.Multiply(WorkingQuat, ScratchQuat2);
			WorkingQuat.DeepCopy(ScratchQuat2);
			ScratchRotator.Set(PitchRotateSpeed, 0f, 0f);
			ScratchRotator.Quaternion(ScratchQuat1);
			WorkingQuat.Multiply(ScratchQuat1, ScratchQuat2);
			WorkingQuat.DeepCopy(ScratchQuat2);
		}
	}

	public override void ApplyRotationLimit()
	{
		if (IsNormalGravity)
		{
			if (CurrentFrameHasCameraRotationInput)
			{
				ApplyRotatorInputLimits(CapturedFixInputData, StartRotator);
			}
		}
		else if (CurrentFrameHasCameraRotationInput)
		{
			FixCameraPitchInSpecialGravity(CapturedFixInputData.PitchLimitMin, CapturedFixInputData.PitchLimitMax);
			FixCameraYawInSpecialGravity(CapturedFixInputData.YawLimitMin, CapturedFixInputData.YawLimitMax);
		}
	}

	public override void ApplyRotationToCameraActor()
	{
		if (IsNormalGravity)
		{
			if (CurrentFrameHasCameraRotationInput)
			{
				WriteCameraRotation();
			}
		}
		else
		{
			ClearCameraGravityRoll();
			WorkingQuat.Rotator(WorkingRotator);
			WriteCameraRotation();
		}
	}

	private void ComputeCameraInput(FightCameraLogicComponent? fightCameraLogicComp)
	{
		PitchRotateSpeed = 0f;
		YawRotateSpeed = 0f;
		CurrentFrameHasCameraRotationInput = false;
		if (fightCameraLogicComp == null)
		{
			return;
		}
		EntityHandle characterEntityHandle = fightCameraLogicComp.CharacterEntityHandle;
		if (characterEntityHandle == null || !characterEntityHandle.IsInit)
		{
			return;
		}
		WorldEntity? entity = characterEntityHandle.Entity;
		CharacterInputComponent characterInputComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterInputComponent>() : null);
		if (characterInputComponent != null)
		{
			(float, float) cameraInput = characterInputComponent.GetCameraInput();
			float num = cameraInput.Item1;
			float num2 = cameraInput.Item2;
			bool flag = (double)Math.Abs(num) >= 0.0001;
			bool flag2 = (double)Math.Abs(num2) >= 0.0001;
			CurrentFrameHasCameraRotationInput = flag | flag2;
			if (IsInGamepad())
			{
				num *= 1f;
				num2 *= 1f;
			}
			else if (Info.Instance.IsInKeyBoard())
			{
				num *= CharacterModel.Instance.SelfCenteredTimeDilation;
				num2 *= CharacterModel.Instance.SelfCenteredTimeDilation;
				num /= 60f;
				num2 /= 60f;
			}
			else if (IsInTouch())
			{
				num *= 180f * MobileDensityYawScale;
				num2 *= 180f * MobileDensityPitchScale;
				num /= 3f;
				num2 /= 3f;
			}
			YawRotateSpeed = num * CapturedFixInputData.YawInputSpeed;
			PitchRotateSpeed = (0f - num2) * CapturedFixInputData.PitchInputSpeed;
		}
	}

	private static bool IsInTouch()
	{
		if (!Info.Instance.IsInTouch())
		{
			if (Info.Instance.IsInGamepad())
			{
				return ControlScreenModel.Instance.IsTouching;
			}
			return false;
		}
		return true;
	}

	private static bool IsInGamepad()
	{
		if (Info.Instance.IsInGamepad())
		{
			return !ControlScreenModel.Instance.IsTouching;
		}
		return false;
	}
}
