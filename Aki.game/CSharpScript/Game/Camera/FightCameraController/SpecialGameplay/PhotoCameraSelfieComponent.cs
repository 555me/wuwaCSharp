using System;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera.Struct;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move.Selfie;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

[RegisterPhotoCameraComponent(EPhotoCameraComponent.Selfie)]
public class PhotoCameraSelfieComponent : PhotoCameraComponentBase
{
	private readonly SelfieLogic SelfieLogicInstance = new SelfieLogic();

	private readonly Quat CameraRotation = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Rotator IkCameraRotationOffsetFromHandSpace = Rotator.Create();

	private readonly Quat HandRotationOffsetFromCameraSpace = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat HandWorldRotation = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector IkPointToCameraOffset = Vector.Create();

	private readonly Vector WorldIkOffset = Vector.Create();

	private readonly Vector IkPointWorldLocation = Vector.Create();

	private readonly Vector CameraForward = Vector.Create();

	private readonly float[] HeadIkPitchLimit = new float[2];

	private readonly float[] HeadIkYawLimit = new float[2];

	protected override void OnModeChangeFinish(PhotoCameraType? prev, PhotoCameraType next)
	{
		if (next == PhotoCameraType.Selfie)
		{
			BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
			if (currentConfig != null)
			{
				ApplyConfig(currentConfig);
				EnterSelfie(currentConfig);
			}
		}
		else if (prev == PhotoCameraType.Selfie)
		{
			LeaveSelfie();
		}
	}

	protected override void OnTick(float deltaTime)
	{
		if (Host.CurrentMode != PhotoCameraType.Selfie || !SelfieLogicInstance.IsInSelfie())
		{
			return;
		}
		BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
		if (currentConfig != null)
		{
			if (currentConfig.IsOpenDebugChangeConfigPreview)
			{
				RefreshConfig(currentConfig);
			}
			VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
			virtualCamera.DesiredWorldRotation.Quaternion(CameraRotation);
			CameraRotation.Multiply(HandRotationOffsetFromCameraSpace, HandWorldRotation);
			CameraRotation.RotateVector(Vector.ForwardVectorProxy, CameraForward);
			CameraRotation.RotateVector(IkPointToCameraOffset, WorldIkOffset);
			virtualCamera.DesiredWorldLocation.Subtraction(WorldIkOffset, IkPointWorldLocation);
			Vector val = Host.Character?.CharacterActorComponent?.ActorUpProxy;
			float cameraPitchInGravity = ((val != null) ? ((float)(Math.Asin(MathUtils.Instance.Clamp(CameraForward.DotProduct(val), -1.0, 1.0)) * 57.295780181884766)) : virtualCamera.DesiredWorldRotation.Pitch);
			SelfieLogicInstance.SetSightByCameraLocation(virtualCamera.DesiredWorldLocation);
			SelfieLogicInstance.SetLeftHandIkByCameraPose(IkPointWorldLocation, HandWorldRotation, cameraPitchInGravity);
		}
	}

	protected override void OnDeactivate()
	{
		LeaveSelfie();
	}

	protected override void OnDestroy()
	{
		LeaveSelfie();
	}

	private void ApplyConfig(BP_PhotoCameraConfig_C config)
	{
		SPhotoCameraSelfieIkConfig selfieIkConfig = config.SelfieIkConfig;
		IkPointToCameraOffset.FromUeVector(ref selfieIkConfig.IkPointToCameraOffset);
		ApplyHandIkRotationConfig(selfieIkConfig);
		ApplyHeadIkConfig(selfieIkConfig);
	}

	private void ApplyHandIkRotationConfig(SPhotoCameraSelfieIkConfig selfieIk)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		FVector iKCameraRotationOffsetFromHandSpace = selfieIk.IKCameraRotationOffsetFromHandSpace;
		IkCameraRotationOffsetFromHandSpace.Set(iKCameraRotationOffsetFromHandSpace.X, iKCameraRotationOffsetFromHandSpace.Y, iKCameraRotationOffsetFromHandSpace.Z);
		IkCameraRotationOffsetFromHandSpace.Quaternion(HandRotationOffsetFromCameraSpace);
		HandRotationOffsetFromCameraSpace.Inverse(HandRotationOffsetFromCameraSpace);
	}

	private void ApplyHeadIkConfig(SPhotoCameraSelfieIkConfig selfieIk)
	{
		HeadIkPitchLimit[0] = selfieIk.HeadIKPitchLimitMin;
		HeadIkPitchLimit[1] = selfieIk.HeadIKPitchLimitMax;
		HeadIkYawLimit[0] = selfieIk.HeadIKYawLimitMin;
		HeadIkYawLimit[1] = selfieIk.HeadIKYawLimitMax;
	}

	private void RefreshConfig(BP_PhotoCameraConfig_C config)
	{
		SPhotoCameraSelfieIkConfig selfieIkConfig = config.SelfieIkConfig;
		IkPointToCameraOffset.FromUeVector(ref selfieIkConfig.IkPointToCameraOffset);
		ApplyHandIkRotationConfig(selfieIkConfig);
		if (HeadIkPitchLimit[0] != selfieIkConfig.HeadIKPitchLimitMin || HeadIkPitchLimit[1] != selfieIkConfig.HeadIKPitchLimitMax || HeadIkYawLimit[0] != selfieIkConfig.HeadIKYawLimitMin || HeadIkYawLimit[1] != selfieIkConfig.HeadIKYawLimitMax)
		{
			ApplyHeadIkConfig(selfieIkConfig);
			SelfieLogicInstance.UpdateSelfieSightLimit(HeadIkPitchLimit, HeadIkYawLimit);
		}
	}

	private void EnterSelfie(BP_PhotoCameraConfig_C config)
	{
		Entity val = Host.Character?.GetEntityNoBlueprint();
		if (val != null)
		{
			SelfieLogicInstance.EnterSelfie(val, HeadIkPitchLimit, HeadIkYawLimit, config.CharacterMoveSpeed);
		}
	}

	private void LeaveSelfie()
	{
		if (SelfieLogicInstance.IsInSelfie())
		{
			SelfieLogicInstance.LeaveSelfie();
		}
	}

	public SelfieLogic GetSelfieLogic()
	{
		return SelfieLogicInstance;
	}
}
