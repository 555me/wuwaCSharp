using System;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Camera;
using UnrealEngine;

public class FurnitureCameraComponent
{
	private EFurnitureCameraMode CameraMode;

	private IFurnitureCameraContext? CameraContext;

	private IFurnitureSlotContext? SlotContext;

	private IFurnitureAreaCameraContext? AreaCameraContext;

	public void EnterAreaCamera(int areaCameraId, IFurnitureCameraFadeInContext? fadeInContext = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		CameraMode = EFurnitureCameraMode.AreaCamera;
		FurnitureAreaCameraContext areaCameraContext = new FurnitureAreaCameraContext
		{
			AreaCameraId = areaCameraId
		};
		AreaCameraContext = areaCameraContext;
		Nullable areaCameraConfig = FurnitureConfig.Instance.GetAreaCameraConfig(areaCameraId);
		Vector val = Vector.Create();
		SpringFestivalAreaCamera value = areaCameraConfig.Value;
		val.FromConfigVector(value.CameraLocation.Value);
		value = areaCameraConfig.Value;
		Vector value2 = value.CameraRotator.Value;
		Rotator rot = Rotator.Create(value2.Y, value2.Z, value2.X);
		FurnitureCameraContext furnitureCameraContext = new FurnitureCameraContext
		{
			Pos = val,
			Rot = rot
		};
		value = areaCameraConfig.Value;
		furnitureCameraContext.Fov = value.CameraFov;
		FurnitureCameraContext cameraContext = furnitureCameraContext;
		IFurnitureCameraFadeInContext fadeInContext2 = fadeInContext ?? new FurnitureCameraFadeInContext
		{
			FadeInTime = 0f,
			FadeInExp = 1f
		};
		EnterCameraInternal(cameraContext, fadeInContext2);
	}

	public void EnterSlotCamera(IFurnitureSlotContext slotContext, IFurnitureCameraFadeInContext? fadeInContext = null)
	{
		CameraMode = EFurnitureCameraMode.SlotCamera;
		SlotContext = slotContext;
		int mapId = FurnitureModel.Instance.MapId;
		int slotEntityId = slotContext.SlotEntityId;
		FurnitureSlotComponent sceneSlotEntitySlotComponentData = FurnitureModel.Instance.GetSceneSlotEntitySlotComponentData(mapId, slotEntityId);
		if (sceneSlotEntitySlotComponentData == null)
		{
			return;
		}
		int subSlotIndex = slotContext.SubSlotIndex;
		bool flag = subSlotIndex == -1;
		IFurnitureCamera val = sceneSlotEntitySlotComponentData.FurnitureCamera;
		if (val == null)
		{
			return;
		}
		if (!flag)
		{
			IFurnitureSlot val2 = sceneSlotEntitySlotComponentData.Slots[subSlotIndex];
			IFurnitureCamera val3 = ((val2 != null) ? val2.SlotCamera : null);
			if (val3 != null)
			{
				val = val3;
			}
		}
		Vector val4 = Vector.Create();
		val4.FromConfigVector(val.Pos);
		Rotator rot = Rotator.Create(val.Rot.Y.GetValueOrDefault(), val.Rot.Z.GetValueOrDefault(), val.Rot.X.GetValueOrDefault());
		int num = val.Fov ?? 75;
		FurnitureCameraContext cameraContext = new FurnitureCameraContext
		{
			Pos = val4,
			Rot = rot,
			Fov = num
		};
		IFurnitureCameraFadeInContext furnitureCameraFadeInContext = fadeInContext;
		if (furnitureCameraFadeInContext == null)
		{
			float? fadeInTime = val.FadeInTime;
			IBlendFunction fadeInCurve = val.FadeInCurve;
			float? num2 = ((fadeInCurve != null) ? new float?(fadeInCurve.BlendExp) : ((float?)null));
			bool hasValue = fadeInTime.HasValue;
			bool hasValue2 = num2.HasValue;
			float? num3 = (hasValue ? fadeInTime : new float?(0.5f));
			float? num4 = (hasValue2 ? num2 : new float?(16f));
			furnitureCameraFadeInContext = new FurnitureCameraFadeInContext
			{
				FadeInTime = num3.Value,
				FadeInExp = num4.Value
			};
		}
		EnterCameraInternal(cameraContext, furnitureCameraFadeInContext);
	}

	private void EnterCameraInternal(IFurnitureCameraContext cameraContext, IFurnitureCameraFadeInContext fadeInContext)
	{
		CameraContext = cameraContext;
		CameraController.Instance.MainModel.SceneCamera.PlayerComponent?.EnterFixSceneSubCamera(cameraContext.Pos, cameraContext.Rot, cameraContext.Fov, fadeInContext.FadeInTime, 0f, ESceneSubCameraType.Fix, null, (EViewTargetBlendFunction)3, fadeInContext.FadeInExp, (EViewTargetBlendFunction)0, 0f, false, null, false);
	}

	public void ExitFurnitureCamera()
	{
		CameraController.Instance.MainModel.SceneCamera.PlayerComponent.ExitFixSceneSubCamera();
	}

	public EFurnitureCameraMode GetCameraMode()
	{
		return CameraMode;
	}

	public IFurnitureCameraContext? GetCameraContext()
	{
		return CameraContext;
	}

	public IFurnitureSlotContext? GetSlotContext()
	{
		return SlotContext;
	}

	public IFurnitureAreaCameraContext? GetAreaCameraContext()
	{
		return AreaCameraContext;
	}
}
