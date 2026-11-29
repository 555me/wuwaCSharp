using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public sealed class DartsBoardCameraController
{
	private readonly struct DartsViewportCircle(float centerXpx, float centerYpx, float radiusPx)
	{
		public float CenterXpx { get; } = centerXpx;

		public float CenterYpx { get; } = centerYpx;

		public float RadiusPx { get; } = radiusPx;
	}

	private const string BOARD_CENTER_ACTOR_KEY = "DartboardCenter";

	private const string BOARD_CAMERA_REASON = "DartsBoardCamera";

	private const float CAMERA_BLEND_TIME_SECONDS = 0f;

	private const float MILLIMETERS_TO_WORLD_UNITS = 0.1f;

	private const float MIN_TARGET_RADIUS_PX = 1f;

	private const float AXIS_SCALE_TOLERANCE = 0.001f;

	private readonly DartsBoardCameraContext Context;

	private readonly Vector CameraLocation = Vector.Create();

	private readonly Vector CameraViewForward = Vector.Create();

	private readonly Vector CameraViewUp = Vector.Create();

	private readonly Rotator CameraRotation = Rotator.Create();

	private SceneSubCamera? BoardSceneCamera;

	private DartsBoardFrame? BoardFrame;

	private DartsBoardLayoutSnapshot? CurrentLayoutInternal;

	private float DistanceCalibrationScale = 1f;

	private float CurrentDistanceWorld;

	private float PreviousManualFocusDistance;

	private bool PreviousScissorOffCenter;

	private bool HasSavedCameraOverrides;

	private ACameraActor? CameraActor => (ACameraActor?)(object)BoardSceneCamera?.Camera;

	public bool IsActive
	{
		get
		{
			SceneSubCamera? boardSceneCamera = BoardSceneCamera;
			if (boardSceneCamera != null && boardSceneCamera.Type == ESceneSubCameraType.Gameplay)
			{
				ACameraActor? cameraActor = CameraActor;
				if (cameraActor == null)
				{
					return false;
				}
				return ((UnrealObject)cameraActor).IsValid();
			}
			return false;
		}
	}

	public bool IsCurrentViewTarget
	{
		get
		{
			ACameraActor? cameraActor = CameraActor;
			if (cameraActor != null && ((UnrealObject)cameraActor).IsValid())
			{
				APlayerController? playerController = Global.PlayerController;
				return (object)((playerController != null) ? ((AController)playerController).GetViewTarget() : null) == CameraActor;
			}
			return false;
		}
	}

	public DartsBoardLayoutSnapshot? CurrentLayout => CurrentLayoutInternal;

	public DartsBoardCameraController(DartsBoardCameraContext context)
	{
		Context = context;
	}

	public DartsResult ActivatePrepareCamera(in FTransform relativeTransform, float fovDegrees)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		DartsValueResult<AActor> dartsValueResult = ResolveBoardCenterActor();
		if (!dartsValueResult.Success || dartsValueResult.Value == null)
		{
			return DartsResult.Fail(dartsValueResult.Code, dartsValueResult.Message);
		}
		FTransformDouble val = dartsValueResult.Value.D_GetTransform();
		FQuat rotation = relativeTransform.GetRotation();
		FVector translation = relativeTransform.GetTranslation();
		FVectorDouble val2 = FVectorDouble.op_Implicit(ref translation);
		FVector scale3D = relativeTransform.GetScale3D();
		FTransformDouble val3 = new FTransformDouble(ref rotation, ref val2, ref scale3D);
		FTransformDouble val4 = (ref val3) * (ref val);
		Vector cameraLocation = CameraLocation;
		val2 = val4.GetLocation();
		cameraLocation.FromUeVector(ref val2);
		Rotator cameraRotation = CameraRotation;
		rotation = val4.GetRotation();
		FRotator val5 = rotation.Rotator();
		cameraRotation.FromUeRotator(ref val5);
		val2 = val4.GetLocation();
		FVectorDouble location = val.GetLocation();
		float focusDistance = (float)FVectorDouble.Distance(ref val2, ref location);
		BoardFrame = null;
		CurrentLayoutInternal = null;
		ResetCalibration();
		DartsResult dartsResult = EnterSceneSubCameraWithCurrentPose(fovDegrees, focusDistance);
		if (!dartsResult.Success)
		{
			Destroy();
			return dartsResult;
		}
		return DartsResult.Ok();
	}

	public DartsResult Activate(DartsScreenGeometry geometry, DartsBoardLayoutRuntimeConfig layoutConfig, int generation)
	{
		DartsValueResult<DartsBoardFrame> dartsValueResult = ResolveBoardFrame(layoutConfig);
		if (!dartsValueResult.Success || dartsValueResult.Value == null)
		{
			return DartsResult.Fail(dartsValueResult.Code, dartsValueResult.Message);
		}
		DartsBoardFrame value = dartsValueResult.Value;
		ResetCalibration();
		DartsBoardLayoutSnapshot dartsBoardLayoutSnapshot = BuildLayout(generation, geometry, value, layoutConfig);
		DartsResult dartsResult = EnterBoardSceneCamera(dartsBoardLayoutSnapshot);
		if (!dartsResult.Success)
		{
			Destroy();
			return dartsResult;
		}
		BoardFrame = value;
		CurrentLayoutInternal = dartsBoardLayoutSnapshot;
		return DartsResult.Ok();
	}

	public DartsResult UpdateGeometry(DartsScreenGeometry geometry, DartsBoardLayoutRuntimeConfig layoutConfig, int generation)
	{
		if (!IsActive)
		{
			return DartsResult.Ok();
		}
		DartsValueResult<DartsBoardFrame> dartsValueResult = ResolveBoardFrame(layoutConfig);
		if (!dartsValueResult.Success || dartsValueResult.Value == null)
		{
			return DartsResult.Fail(dartsValueResult.Code, dartsValueResult.Message);
		}
		DartsBoardFrame value = dartsValueResult.Value;
		ResetCalibration();
		UCameraComponent cameraComponent = CameraActor.CameraComponent;
		if (cameraComponent != null)
		{
			cameraComponent.bConstrainAspectRatio = false;
			cameraComponent.SetFieldOfView(layoutConfig.CameraFovDegrees);
		}
		SceneSubCamera? boardSceneCamera = BoardSceneCamera;
		object obj;
		if (boardSceneCamera == null)
		{
			obj = null;
		}
		else
		{
			BP_CineCamera_C? camera = boardSceneCamera.Camera;
			obj = ((camera != null) ? ((ACineCameraActor)camera).GetCineCameraComponent() : null);
		}
		UCineCameraComponent val = (UCineCameraComponent)obj;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			((UCameraComponent)val).SetFieldOfView(layoutConfig.CameraFovDegrees);
		}
		DartsBoardLayoutSnapshot dartsBoardLayoutSnapshot = BuildLayout(generation, geometry, value, layoutConfig);
		DartsResult dartsResult = ApplyCameraTransform(dartsBoardLayoutSnapshot);
		if (!dartsResult.Success)
		{
			return dartsResult;
		}
		BoardFrame = value;
		CurrentLayoutInternal = dartsBoardLayoutSnapshot;
		return DartsResult.Ok();
	}

	public DartsResult ReuseActiveCamera()
	{
		SceneSubCamera boardSceneCamera = BoardSceneCamera;
		SceneCamera? sceneCamera = CameraController.Instance.MainModel.SceneCamera;
		SceneCameraPlayerComponent sceneCameraPlayerComponent = sceneCamera?.PlayerComponent;
		SceneCameraDisplayComponent sceneCameraDisplayComponent = sceneCamera?.DisplayComponent;
		if (!IsActive || boardSceneCamera == null || sceneCameraPlayerComponent == null || sceneCameraDisplayComponent?.CurSceneSubCamera != boardSceneCamera)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts board camera is not active");
		}
		if (CameraController.Instance.MainModel.IsToSceneCameraMode())
		{
			sceneCameraPlayerComponent.EnterSceneSubCamera(boardSceneCamera);
		}
		else if (!CameraController.Instance.EnterCameraMode(ECustomCameraMode.Scene, 0f, (EViewTargetBlendFunction)0))
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts board camera cannot enter scene camera mode");
		}
		DisableViewportCropping();
		return DartsResult.Ok();
	}

	public DartsValueResult<DartsBoardFrame> GetBoardFrame(DartsBoardLayoutRuntimeConfig layoutConfig)
	{
		if (BoardFrame == null)
		{
			return ResolveBoardFrame(layoutConfig);
		}
		return DartsResult.OkValue(BoardFrame);
	}

	public DartsResult ValidateProjection(DartsBoardLayoutSnapshot layout, DartsBoardGeometryConfig boardGeometry)
	{
		DartsBoardFrame boardFrame = BoardFrame;
		if (!IsActive || boardFrame == null)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts board camera is not active");
		}
		bool projectionFailed = false;
		DartsProjectionValidation dartsProjectionValidation = DartsBoardMappingUtil.ValidateProjectionLoop(layout, boardGeometry, (FVector worldLocation) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			if (!TryProjectWorldToScreenGeometry(worldLocation, out var screenPosition))
			{
				projectionFailed = true;
			}
			return screenPosition;
		});
		if (projectionFailed || !dartsProjectionValidation.IsValid)
		{
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, $"Darts board projection mismatch: max error {dartsProjectionValidation.MaxErrorPx:F2}px, tolerance {layout.EffectiveProjectionTolerancePx:F2}px");
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("machineEntityId", Context.MachineEntityId);
		buffer[1] = ("maxErrorPx", dartsProjectionValidation.MaxErrorPx);
		buffer[2] = ("tolerancePx", layout.EffectiveProjectionTolerancePx);
		instance.Info((ELogModule)47, (ELogAuthor)105, "[DartsBoardCameraController] Projection loop validated", (ReadOnlySpan<(string, object)>)buffer);
		return DartsResult.Ok();
	}

	public DartsResult CalibrateProjection(DartsBoardLayoutSnapshot layout)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		DartsBoardFrame boardFrame = BoardFrame;
		if (!IsActive || boardFrame == null || CurrentDistanceWorld <= 0f || CurrentLayoutInternal != layout)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts board camera is not active");
		}
		DartsValueResult<DartsViewportCircle> dartsValueResult = ResolveTargetViewportCircle(layout.ScreenGeometry);
		if (!dartsValueResult.Success)
		{
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts board calibration target is invalid");
		}
		DartsViewportCircle value = dartsValueResult.Value;
		if (!TryProjectWorldToViewport(boardFrame.Center, out var viewportPosition) || !TryProjectWorldToViewport(DartsBoardMappingUtil.BoardLocalToWorld(new DartsBoardLocal
		{
			Xmm = layout.LogicalBoardRadiusMm,
			Ymm = 0f
		}, layout), out var viewportPosition2) || !TryProjectWorldToViewport(DartsBoardMappingUtil.BoardLocalToWorld(new DartsBoardLocal
		{
			Xmm = 0f,
			Ymm = layout.LogicalBoardRadiusMm
		}, layout), out var viewportPosition3))
		{
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts board calibration projection failed");
		}
		float num = MathF.Abs(viewportPosition2.X - viewportPosition.X);
		float num2 = MathF.Abs(viewportPosition3.Y - viewportPosition.Y);
		if (num < 1f || num2 < 1f)
		{
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts board calibration radius is invalid");
		}
		float num3 = (num + num2) / (2f * value.RadiusPx);
		DistanceCalibrationScale *= num3;
		return SetCameraTransform(layout, CurrentDistanceWorld * num3);
	}

	public void Destroy()
	{
		if (BoardSceneCamera != null)
		{
			RestoreCameraOverrides();
			CameraController.Instance.MainModel.SceneCamera?.PlayerComponent?.ExitGameplaySubCamera("DartsBoardCamera", null, needYaw: false);
		}
		BoardSceneCamera = null;
		BoardFrame = null;
		CurrentLayoutInternal = null;
		DistanceCalibrationScale = 1f;
		CurrentDistanceWorld = 0f;
	}

	private DartsResult EnterBoardSceneCamera(DartsBoardLayoutSnapshot layout)
	{
		DartsValueResult<float> dartsValueResult = ResolveCameraDistance(layout);
		if (!dartsValueResult.Success)
		{
			return DartsResult.Fail(dartsValueResult.Code, dartsValueResult.Message);
		}
		BuildCameraPose(layout, dartsValueResult.Value);
		DartsResult dartsResult = EnterSceneSubCameraWithCurrentPose(layout.CameraFovDegrees, dartsValueResult.Value);
		if (!dartsResult.Success)
		{
			return dartsResult;
		}
		CurrentDistanceWorld = dartsValueResult.Value;
		return DartsResult.Ok();
	}

	private DartsResult EnterSceneSubCameraWithCurrentPose(float fovDegrees, float focusDistance)
	{
		SceneCamera? sceneCamera = CameraController.Instance.MainModel.SceneCamera;
		SceneCameraPlayerComponent sceneCameraPlayerComponent = sceneCamera?.PlayerComponent;
		SceneCameraDisplayComponent sceneCameraDisplayComponent = sceneCamera?.DisplayComponent;
		if (sceneCameraPlayerComponent == null || sceneCameraDisplayComponent == null)
		{
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts scene camera is unavailable");
		}
		sceneCameraPlayerComponent.EnterFixSceneSubCamera(CameraLocation, CameraRotation, fovDegrees, 0f, 0f, ESceneSubCameraType.Gameplay, null, (EViewTargetBlendFunction)0, 0f, (EViewTargetBlendFunction)0, 0f, false, null, false, null, "DartsBoardCamera");
		SceneSubCamera curSceneSubCamera = sceneCameraDisplayComponent.CurSceneSubCamera;
		BP_CineCamera_C bP_CineCamera_C = curSceneSubCamera?.Camera;
		if (curSceneSubCamera == null || curSceneSubCamera.Type != ESceneSubCameraType.Gameplay || bP_CineCamera_C == null || !((UnrealObject)bP_CineCamera_C).IsValid() || ((ACameraActor)bP_CineCamera_C).CameraComponent == null)
		{
			sceneCameraPlayerComponent.ExitGameplaySubCamera("DartsBoardCamera", null, needYaw: false);
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts board scene camera actor is unavailable");
		}
		BoardSceneCamera = curSceneSubCamera;
		if (!SaveCameraOverrides())
		{
			Destroy();
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts board camera settings are unavailable");
		}
		UpdateManualFocusDistance(focusDistance);
		DisableViewportCropping();
		return DartsResult.Ok();
	}

	private DartsValueResult<AActor> ResolveBoardCenterActor()
	{
		WorldEntity? worldEntity = CreatureModel.Instance.GetEntityByPbDataId(Context.MachineEntityId)?.Entity;
		AActor val = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<SceneItemActorComponent>() : null)?.GetActorInSceneInteraction("DartboardCenter");
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return DartsResult.FailValue<AActor>(EDartsResultCode.ResourceMissing, $"Darts machine {Context.MachineEntityId} is missing scene actor {"DartboardCenter"}");
		}
		return DartsResult.OkValue<AActor>(val);
	}

	private DartsValueResult<DartsBoardFrame> ResolveBoardFrame(DartsBoardLayoutRuntimeConfig layoutConfig)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity? worldEntity = CreatureModel.Instance.GetEntityByPbDataId(Context.MachineEntityId)?.Entity;
		SceneItemActorComponent sceneItemActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<SceneItemActorComponent>() : null);
		AActor val = sceneItemActorComponent?.GetActorInSceneInteraction("DartboardCenter");
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return DartsResult.FailValue<DartsBoardFrame>(EDartsResultCode.ResourceMissing, $"Darts machine {Context.MachineEntityId} is missing scene actor {"DartboardCenter"}");
		}
		FVectorDouble val2 = val.D_GetActorScale3D();
		double num = Math.Abs(val2.X);
		double num2 = Math.Abs(val2.Z);
		if (num <= 0.0010000000474974513 || num2 <= 0.0010000000474974513 || Math.Abs(num - num2) > 0.0010000000474974513)
		{
			return DartsResult.FailValue<DartsBoardFrame>(EDartsResultCode.ResourceMissing, $"Darts board center scale must be uniform on X/Z: ({num:F4}, {num2:F4})");
		}
		Nullable actorTransformOrNull = sceneItemActorComponent.ActorTransformOrNull;
		if (!actorTransformOrNull.HasValue)
		{
			return DartsResult.FailValue<DartsBoardFrame>(EDartsResultCode.ResourceMissing, $"Darts machine {Context.MachineEntityId} actor transform is unavailable");
		}
		FVectorDouble val3 = val.D_K2_GetActorLocation();
		FTransformDouble value = actorTransformOrNull.Value;
		FVectorDouble location = value.GetLocation();
		FVector actorUpVector = val.GetActorUpVector();
		FVector actorRightVector = val.GetActorRightVector();
		FVector actorForwardVector = val.GetActorForwardVector();
		return DartsResult.OkValue(new DartsBoardFrame
		{
			MachineOrigin = new FVector((float)location.X, (float)location.Y, (float)location.Z),
			Center = new FVector((float)val3.X, (float)val3.Y, (float)val3.Z),
			Right = new FVector(actorForwardVector.X, actorForwardVector.Y, actorForwardVector.Z),
			Up = new FVector(actorUpVector.X, actorUpVector.Y, actorUpVector.Z),
			FrontNormal = new FVector(actorRightVector.X, actorRightVector.Y, actorRightVector.Z),
			ModelOuterRadiusWorld = layoutConfig.ModelOuterRadiusMm * 0.1f * (float)((num + num2) * 0.5)
		});
	}

	private DartsResult ApplyCameraTransform(DartsBoardLayoutSnapshot layout)
	{
		DartsValueResult<float> dartsValueResult = ResolveCameraDistance(layout);
		if (!dartsValueResult.Success)
		{
			return DartsResult.Fail(dartsValueResult.Code, dartsValueResult.Message);
		}
		return SetCameraTransform(layout, dartsValueResult.Value);
	}

	private DartsValueResult<float> ResolveCameraDistance(DartsBoardLayoutSnapshot layout)
	{
		DartsValueResult<DartsViewportCircle> dartsValueResult = ResolveTargetViewportCircle(layout.ScreenGeometry);
		if (!dartsValueResult.Success)
		{
			return DartsResult.FailValue<float>(dartsValueResult.Code, dartsValueResult.Message);
		}
		DartsViewportCircle value = dartsValueResult.Value;
		APlayerController? playerController = Global.PlayerController;
		int num = 0;
		int num2 = 0;
		if (playerController != null)
		{
			playerController.GetViewportSize(ref num, ref num2);
		}
		if (num <= 0 || num2 <= 0)
		{
			return DartsResult.FailValue<float>(EDartsResultCode.ResourceMissing, "Darts camera viewport size is invalid");
		}
		float x = layout.CameraFovDegrees * (float)Math.PI / 360f;
		float num3 = (float)num * 0.5f / MathF.Tan(x);
		return DartsResult.OkValue(layout.BoardFrame.ModelOuterRadiusWorld * num3 / value.RadiusPx * DistanceCalibrationScale);
	}

	private DartsResult SetCameraTransform(DartsBoardLayoutSnapshot layout, float distance)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		ACameraActor cameraActor = CameraActor;
		if (cameraActor == null || !((UnrealObject)cameraActor).IsValid() || distance <= 0f)
		{
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts board camera transform is invalid");
		}
		BuildCameraPose(layout, distance);
		((AActor)cameraActor).D_K2_SetActorLocationAndRotation(CameraLocation.ToUeVector(false), CameraRotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, true);
		CurrentDistanceWorld = distance;
		UpdateManualFocusDistance(CurrentDistanceWorld);
		return DartsResult.Ok();
	}

	private void BuildCameraPose(DartsBoardLayoutSnapshot layout, float distance)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		DartsBoardFrame boardFrame = layout.BoardFrame;
		CameraLocation.Set((double)(boardFrame.Center.X + boardFrame.FrontNormal.X * distance), (double)(boardFrame.Center.Y + boardFrame.FrontNormal.Y * distance), (double)(boardFrame.Center.Z + boardFrame.FrontNormal.Z * distance));
		CameraViewForward.Set((double)(0f - boardFrame.FrontNormal.X), (double)(0f - boardFrame.FrontNormal.Y), (double)(0f - boardFrame.FrontNormal.Z));
		CameraViewUp.Set((double)boardFrame.Up.X, (double)boardFrame.Up.Y, (double)boardFrame.Up.Z);
		MathUtils.Instance.LookRotationForwardFirst(CameraViewForward, CameraViewUp, (object)CameraRotation);
	}

	private DartsValueResult<DartsViewportCircle> ResolveTargetViewportCircle(DartsScreenGeometry geometry)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		ULGUICanvasScaler val = ((uiRootItem != null) ? uiRootItem.GetCanvasScaler() : null);
		if (uiRootItem == null || val == null)
		{
			return DartsResult.FailValue<DartsViewportCircle>(EDartsResultCode.ResourceMissing, "Darts UI canvas scaler is unavailable");
		}
		FVector2D val2 = new FVector2D(geometry.CenterXpx, uiRootItem.GetHeight() - geometry.CenterYpx);
		FVector2D val3 = val.ConvertPositionFromLGUICanvasToViewport(ref val2);
		val2 = new FVector2D(geometry.CenterXpx + geometry.RadiusPx, uiRootItem.GetHeight() - geometry.CenterYpx);
		FVector2D val4 = val.ConvertPositionFromLGUICanvasToViewport(ref val2);
		val2 = new FVector2D(geometry.CenterXpx, uiRootItem.GetHeight() - geometry.CenterYpx - geometry.RadiusPx);
		FVector2D val5 = val.ConvertPositionFromLGUICanvasToViewport(ref val2);
		float x = MathF.Abs(val4.X - val3.X);
		float y = MathF.Abs(val5.Y - val3.Y);
		float num = MathF.Min(x, y);
		if (num < 1f)
		{
			return DartsResult.FailValue<DartsViewportCircle>(EDartsResultCode.ResourceMissing, "Darts projected board radius is invalid");
		}
		return DartsResult.OkValue(new DartsViewportCircle(val3.X, val3.Y, num));
	}

	private static DartsBoardLayoutSnapshot BuildLayout(int generation, DartsScreenGeometry geometry, DartsBoardFrame frame, DartsBoardLayoutRuntimeConfig config)
	{
		return new DartsBoardLayoutSnapshot
		{
			Generation = generation,
			LogicalBoardRadiusMm = config.LogicalBoardRadiusMm,
			ModelOuterRadiusMm = config.ModelOuterRadiusMm,
			ModelDecorationOuterRadiusMm = config.ModelDecorationOuterRadiusMm,
			CameraFovDegrees = config.CameraFovDegrees,
			ProjectionTolerancePx = config.ProjectionTolerancePx,
			ProjectionToleranceRatio = config.ProjectionToleranceRatio,
			ScreenGeometry = geometry,
			BoardFrame = frame
		};
	}

	private void ResetCalibration()
	{
		DistanceCalibrationScale = 1f;
	}

	private void DisableViewportCropping()
	{
		ACameraActor? cameraActor = CameraActor;
		UCameraComponent val = ((cameraActor != null) ? cameraActor.CameraComponent : null);
		if (val != null)
		{
			val.bConstrainAspectRatio = false;
			val.bEnableScissorOffCenter = false;
		}
	}

	private bool SaveCameraOverrides()
	{
		if (HasSavedCameraOverrides)
		{
			return true;
		}
		ACameraActor? cameraActor = CameraActor;
		UCameraComponent val = ((cameraActor != null) ? cameraActor.CameraComponent : null);
		SceneSubCamera? boardSceneCamera = BoardSceneCamera;
		object obj;
		if (boardSceneCamera == null)
		{
			obj = null;
		}
		else
		{
			BP_CineCamera_C? camera = boardSceneCamera.Camera;
			obj = ((camera != null) ? ((ACineCameraActor)camera).GetCineCameraComponent() : null);
		}
		UCineCameraComponent val2 = (UCineCameraComponent)obj;
		if (val == null || val2 == null || !((UnrealObject)val2).IsValid())
		{
			return false;
		}
		PreviousScissorOffCenter = val.bEnableScissorOffCenter;
		PreviousManualFocusDistance = val2.FocusSettings.ManualFocusDistance;
		HasSavedCameraOverrides = true;
		return true;
	}

	private void RestoreCameraOverrides()
	{
		if (HasSavedCameraOverrides)
		{
			ACameraActor? cameraActor = CameraActor;
			UCameraComponent val = ((cameraActor != null) ? cameraActor.CameraComponent : null);
			SceneSubCamera? boardSceneCamera = BoardSceneCamera;
			object obj;
			if (boardSceneCamera == null)
			{
				obj = null;
			}
			else
			{
				BP_CineCamera_C? camera = boardSceneCamera.Camera;
				obj = ((camera != null) ? ((ACineCameraActor)camera).GetCineCameraComponent() : null);
			}
			UCineCameraComponent val2 = (UCineCameraComponent)obj;
			if (val != null)
			{
				val.bEnableScissorOffCenter = PreviousScissorOffCenter;
			}
			if (val2 != null && ((UnrealObject)val2).IsValid())
			{
				val2.FocusSettings.ManualFocusDistance = PreviousManualFocusDistance;
			}
			HasSavedCameraOverrides = false;
		}
	}

	private void UpdateManualFocusDistance(float distance)
	{
		SceneSubCamera? boardSceneCamera = BoardSceneCamera;
		object obj;
		if (boardSceneCamera == null)
		{
			obj = null;
		}
		else
		{
			BP_CineCamera_C? camera = boardSceneCamera.Camera;
			obj = ((camera != null) ? ((ACineCameraActor)camera).GetCineCameraComponent() : null);
		}
		UCineCameraComponent val = (UCineCameraComponent)obj;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			val.FocusSettings.ManualFocusDistance = distance;
		}
	}

	private bool TryProjectWorldToScreenGeometry(FVector worldLocation, out FVector2D screenPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		screenPosition = new FVector2D();
		APlayerController? playerController = Global.PlayerController;
		UUIItem uiRootItem = UiLayer.Instance.UiRootItem;
		ULGUICanvasScaler val = ((uiRootItem != null) ? uiRootItem.GetCanvasScaler() : null);
		if (playerController == null || uiRootItem == null || val == null)
		{
			return false;
		}
		if (!TryProjectWorldToViewport(worldLocation, out var viewportPosition))
		{
			return false;
		}
		FVector2D val2 = val.ConvertPositionFromViewportToLGUICanvas(ref viewportPosition);
		val2.Y = uiRootItem.GetHeight() - val2.Y;
		screenPosition = val2;
		return true;
	}

	private bool TryProjectWorldToViewport(FVector worldLocation, out FVector2D viewportPosition)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		viewportPosition = new FVector2D();
		APlayerController playerController = Global.PlayerController;
		if (playerController != null)
		{
			FVectorDouble val = FVectorDouble.op_Implicit(ref worldLocation);
			return UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val, ref viewportPosition, false);
		}
		return false;
	}
}
