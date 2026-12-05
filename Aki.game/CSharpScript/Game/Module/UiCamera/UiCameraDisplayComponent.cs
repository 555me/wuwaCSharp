using System;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.UI.NewModule.UiCameraAnimation;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCameraDisplayComponent : UiCameraComponent
{
	private BP_UiCameraAnimation_C? DisplayActor;

	private USpringArmComponent? SpringArm;

	private float? ManualFieldOfView;

	private float? ManualFocalDistance;

	private float? ManualAperture;

	private float? ManualFocalRegion;

	private float? ManualPostProcessBlendWeight;

	private float? LoadingFocalDistance;

	private float? LoadingAperture;

	private int AppliedOutputVersion = -1;

	private bool OutputDirty = true;

	protected override void OnInitialize()
	{
		if (Mode is UiCameraNormalMode)
		{
			SpawnDisplayActor();
		}
	}

	protected override void OnEnterMode()
	{
		if (Mode is UiCameraNormalMode)
		{
			SpawnDisplayActor();
			AttachCamera();
		}
		MarkDirty();
	}

	protected override void OnExitMode()
	{
		if (Mode is UiCameraNormalMode)
		{
			DetachCamera();
		}
	}

	public override void Apply(UiCameraHandleData data)
	{
		if (Mode is UiCameraNormalMode)
		{
			AttachCamera();
		}
		ClearOverrides();
		MarkDirty();
		ApplyCameraState();
		UCineCameraComponent cineCameraComponent = Owner.CineCameraComponent;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("HandleData", data.ToString());
		buffer[1] = ("TargetFieldOfView", data.GetTargetFieldOfView());
		buffer[2] = ("OutputFieldOfView", (cineCameraComponent != null) ? new float?(((UCameraComponent)cineCameraComponent).FieldOfView) : ((float?)null));
		buffer[3] = ("OutputFocalLength", (cineCameraComponent != null) ? new float?(cineCameraComponent.CurrentFocalLength) : ((float?)null));
		buffer[4] = ("TargetAperture", data.GetTargetAperture());
		buffer[5] = ("OutputAperture", (cineCameraComponent != null) ? new float?(cineCameraComponent.CurrentAperture) : ((float?)null));
		buffer[6] = ("CameraOutputTakenOver", IsCameraOutputTakenOver());
		instance.Info((ELogModule)67, (ELogAuthor)59, "应用Ui相机输出参数", (ReadOnlySpan<(string, object)>)buffer);
	}

	public override void Tick(float deltaTime)
	{
		UiCameraBlendComponent uiCameraBlendComponent = Mode.TryGetComponent<UiCameraBlendComponent>();
		bool flag = uiCameraBlendComponent != null && AppliedOutputVersion != uiCameraBlendComponent.GetOutputVersion();
		if (OutputDirty || flag)
		{
			ApplyCameraState();
		}
	}

	public void SetWorldLocation(FVectorDouble location)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		BP_UiCameraAnimation_C? displayActor = DisplayActor;
		if (displayActor != null && ((UnrealObject)displayActor).IsValid())
		{
			FHitResult val = new FHitResult();
			((AActor)DisplayActor).D_K2_SetActorLocation(location, false, ref val, false);
		}
	}

	public void SetWorldRotation(FRotator rotation)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BP_UiCameraAnimation_C? displayActor = DisplayActor;
		if (displayActor != null)
		{
			((AActor)displayActor).K2_SetActorRotation(rotation, false);
		}
	}

	public void SetCameraFocusMethod(ECameraFocusMethod focusMethod)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (Owner.CineCameraComponent != null)
		{
			Owner.CineCameraComponent.FocusSettings.FocusMethod = focusMethod;
		}
	}

	public void SetCameraFocalDistance(float distance)
	{
		ManualFocalDistance = distance;
		MarkDirty();
		ApplyCameraState();
	}

	public void SetCameraFieldOfView(float fieldOfView)
	{
		ManualFieldOfView = fieldOfView;
		MarkDirty();
		ApplyCameraState();
	}

	public void SetCameraCurrentFocalLength(float currentFocalLength)
	{
		if (Owner.CineCameraComponent != null)
		{
			Owner.CineCameraComponent.CurrentFocalLength = currentFocalLength;
		}
	}

	public void SetCameraAperture(float aperture)
	{
		ManualAperture = aperture;
		MarkDirty();
		ApplyCameraState();
	}

	public void SetCameraFocalRegion(float focalRegion)
	{
		ManualFocalRegion = focalRegion;
		MarkDirty();
		ApplyCameraState();
	}

	public void SetCameraPostProcessBlendWeight(float weight)
	{
		ManualPostProcessBlendWeight = weight;
		MarkDirty();
		ApplyCameraState();
	}

	public float GetManualFocusDistance()
	{
		UCineCameraComponent? cineCameraComponent = Owner.CineCameraComponent;
		if (cineCameraComponent == null)
		{
			return 0f;
		}
		return cineCameraComponent.FocusSettings.ManualFocusDistance;
	}

	public float GetCurrentAperture()
	{
		UCineCameraComponent? cineCameraComponent = Owner.CineCameraComponent;
		if (cineCameraComponent == null)
		{
			return 0f;
		}
		return cineCameraComponent.CurrentAperture;
	}

	internal bool RestoreCameraState()
	{
		UiCameraBlendComponent uiCameraBlendComponent = Mode.TryGetComponent<UiCameraBlendComponent>();
		BP_UiCameraAnimation_C? displayActor = DisplayActor;
		if (displayActor != null && ((UnrealObject)displayActor).IsValid())
		{
			USpringArmComponent? springArm = SpringArm;
			if (springArm != null && ((UnrealObject)springArm).IsValid())
			{
				UCameraComponent? camera = DisplayActor.Camera;
				if (camera != null && ((UnrealObject)camera).IsValid())
				{
					BP_CineCamera_C? cameraActor = Owner.CameraActor;
					if (cameraActor != null && ((UnrealObject)cameraActor).IsValid())
					{
						UCineCameraComponent? cineCameraComponent = Owner.CineCameraComponent;
						if (cineCameraComponent != null && ((UnrealObject)cineCameraComponent).IsValid() && uiCameraBlendComponent != null && uiCameraBlendComponent.GetOutputVersion() != 0)
						{
							MarkDirty();
							ApplyCameraState();
							AttachCamera();
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	public void AttachCameraAfterSequence()
	{
		AttachCamera();
		MarkDirty();
		ApplyCameraState();
	}

	public void DetachCameraForSequence()
	{
		DetachCamera();
		MarkDirty();
	}

	internal void SetLoadingEffect(float focalDistance, float aperture)
	{
		LoadingFocalDistance = focalDistance;
		LoadingAperture = aperture;
		MarkDirty();
		ApplyCameraState();
	}

	internal void ClearLoadingEffect()
	{
		LoadingFocalDistance = null;
		LoadingAperture = null;
		MarkDirty();
		ApplyCameraState();
	}

	public override void Clear()
	{
		DetachCamera();
		BP_UiCameraAnimation_C? displayActor = DisplayActor;
		if (displayActor != null && ((UnrealObject)displayActor).IsValid())
		{
			ActorSystem.Instance.Put("UiCameraDisplayComponent.Clear", (AActor)(object)DisplayActor, (TClearFunction)null);
		}
		DisplayActor = null;
		SpringArm = null;
		ClearOverrides();
		AppliedOutputVersion = -1;
		OutputDirty = true;
	}

	private void MarkDirty()
	{
		OutputDirty = true;
	}

	private void ApplyCameraState()
	{
		if (IsCameraOutputTakenOver())
		{
			return;
		}
		UiCameraBlendComponent uiCameraBlendComponent = Mode.TryGetComponent<UiCameraBlendComponent>();
		if (Mode is UiCameraNormalMode)
		{
			BP_UiCameraAnimation_C? displayActor = DisplayActor;
			if (displayActor == null || !((UnrealObject)displayActor).IsValid())
			{
				return;
			}
			USpringArmComponent? springArm = SpringArm;
			if (springArm == null || !((UnrealObject)springArm).IsValid() || uiCameraBlendComponent == null)
			{
				return;
			}
			ApplyTransform(uiCameraBlendComponent);
		}
		ApplyPostEffect(uiCameraBlendComponent);
		AppliedOutputVersion = uiCameraBlendComponent?.GetOutputVersion() ?? (-1);
		OutputDirty = false;
	}

	private void ApplyTransform(UiCameraBlendComponent blend)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		SetWorldLocation(blend.CurrentLocation);
		SetWorldRotation(blend.CurrentRotation);
		SpringArm.TargetArmLength = blend.CurrentArmLength;
		SpringArm.bDoCollisionTest = blend.CurrentArmCollisionTest;
		FHitResult val = new FHitResult();
		((USceneComponent)SpringArm).D_K2_SetRelativeLocation(blend.CurrentArmOffsetLocation, false, ref val, false);
		((USceneComponent)SpringArm).K2_SetRelativeRotation(blend.CurrentArmOffsetRotation, false, ref val, false);
	}

	private void ApplyPostEffect(UiCameraBlendComponent? blend)
	{
		float? num = ManualFieldOfView ?? blend?.CurrentFieldOfView;
		float? num2 = LoadingFocalDistance ?? ManualFocalDistance ?? blend?.CurrentFocalDistance;
		float? num3 = LoadingAperture ?? ManualAperture ?? blend?.CurrentAperture;
		float? num4 = ManualFocalRegion ?? blend?.CurrentFocalRegion;
		float? num5 = ManualPostProcessBlendWeight ?? blend?.CurrentPostProcessBlendWeight;
		if (num.HasValue)
		{
			UCineCameraComponent? cineCameraComponent = Owner.CineCameraComponent;
			if (cineCameraComponent != null)
			{
				((UCameraComponent)cineCameraComponent).SetFieldOfView(num.Value);
			}
		}
		if (num2.HasValue && Owner.CineCameraComponent != null)
		{
			Owner.CineCameraComponent.FocusSettings.ManualFocusDistance = num2.Value;
		}
		if (num3.HasValue && Owner.CineCameraComponent != null)
		{
			Owner.CineCameraComponent.CurrentAperture = num3.Value;
		}
		if (num4.HasValue && Owner.CineCameraComponent != null)
		{
			Owner.CineCameraComponent.CurrentFocalRegion = num4.Value;
		}
		if (num5.HasValue)
		{
			UCineCameraComponent? cineCameraComponent2 = Owner.CineCameraComponent;
			if (cineCameraComponent2 != null)
			{
				((UCameraComponent)cineCameraComponent2).SetPostProcessBlendWeight(num5.Value);
			}
		}
	}

	private bool IsCameraOutputTakenOver()
	{
		return (Mode as UiCameraNormalMode)?.IsCameraOutputTakenOverBySequence() ?? false;
	}

	private void ClearOverrides()
	{
		ManualFieldOfView = null;
		ManualFocalDistance = null;
		ManualAperture = null;
		ManualFocalRegion = null;
		ManualPostProcessBlendWeight = null;
		LoadingFocalDistance = null;
		LoadingAperture = null;
	}

	private void SpawnDisplayActor()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		BP_UiCameraAnimation_C? displayActor = DisplayActor;
		if (displayActor != null && ((UnrealObject)displayActor).IsValid())
		{
			return;
		}
		FQuat val = new FQuat(0f, 0f, 0f, 1f);
		FVector val2 = new FVector(1f, 1f, 1f);
		FTransform val3 = new FTransform(ref val, ref FVector.ZeroVector, ref val2);
		DisplayActor = UGameplayStatics.BeginDeferredActorSpawnFromClass((UObject)(object)GlobalData.World, TSubclassOf<AActor>.op_Implicit(BP_UiCameraAnimation_C.StaticClass()), ref val3, (ESpawnActorCollisionHandlingMethod)0, (AActor)null) as BP_UiCameraAnimation_C;
		if (DisplayActor != null)
		{
			((AActor)DisplayActor).SetTickableWhenPaused(true);
			UGameplayStatics.FinishSpawningActor((AActor)(object)DisplayActor, ref val3);
			SpringArm = DisplayActor.SpringArm;
			USpringArmComponent? springArm = SpringArm;
			if (springArm != null)
			{
				((UActorComponent)springArm).SetTickableWhenPaused(true);
			}
			UCameraComponent? camera = DisplayActor.Camera;
			if (camera != null)
			{
				((UActorComponent)camera).SetTickableWhenPaused(true);
			}
		}
	}

	private void AttachCamera()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		BP_CineCamera_C? cameraActor = Owner.CameraActor;
		if (cameraActor == null || !((UnrealObject)cameraActor).IsValid())
		{
			return;
		}
		BP_UiCameraAnimation_C? displayActor = DisplayActor;
		if (displayActor != null)
		{
			UCameraComponent? camera = displayActor.Camera;
			if (((camera != null) ? new bool?(((UnrealObject)camera).IsValid()) : ((bool?)null)) == true)
			{
				((AActor)Owner.CameraActor).K2_AttachToComponent((USceneComponent)(object)DisplayActor.Camera, FNameUtil.NONE, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)1, false, true);
			}
		}
	}

	private void DetachCamera()
	{
		BP_CineCamera_C? cameraActor = Owner.CameraActor;
		if (cameraActor != null)
		{
			((AActor)cameraActor).K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		}
	}
}
