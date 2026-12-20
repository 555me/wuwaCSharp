using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

public sealed class DartsRolePreviewCameraController
{
	private const string ROLE_PREVIEW_CAMERA_REASON = "DartsRolePreviewCamera";

	private const float CAMERA_BLEND_TIME_SECONDS = 0f;

	private readonly DartsRolePreviewCameraContext Context;

	private readonly Vector CameraViewForward = Vector.Create();

	private readonly Vector CameraViewRight = Vector.Create();

	private readonly Vector CameraViewUp = Vector.Create();

	private readonly Vector OpponentUpperBodyLocation = Vector.Create();

	private readonly Vector CameraLocation = Vector.Create();

	private readonly Vector ScratchVector = Vector.Create();

	private readonly Rotator CameraRotation = Rotator.Create();

	private SceneSubCamera? RoleSceneCamera;

	private CommonNpcPerformComponent? OpponentPerformComponent;

	private float PreviousManualFocusDistance;

	private bool PreviousScissorOffCenter;

	private bool HasSavedCameraOverrides;

	private ACameraActor? CameraActor => (ACameraActor?)(object)RoleSceneCamera?.Camera;

	public bool IsActive
	{
		get
		{
			SceneSubCamera? roleSceneCamera = RoleSceneCamera;
			if (roleSceneCamera != null && roleSceneCamera.Type == ESceneSubCameraType.Gameplay)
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

	public DartsRolePreviewCameraController(DartsRolePreviewCameraContext context)
	{
		Context = context;
	}

	public DartsResult Activate()
	{
		DartsResult dartsResult = BuildCameraPose();
		if (!dartsResult.Success)
		{
			return dartsResult;
		}
		SceneCamera? sceneCamera = CameraController.Instance.MainModel.SceneCamera;
		SceneCameraPlayerComponent sceneCameraPlayerComponent = sceneCamera?.PlayerComponent;
		SceneCameraDisplayComponent sceneCameraDisplayComponent = sceneCamera?.DisplayComponent;
		if (sceneCameraPlayerComponent == null || sceneCameraDisplayComponent == null)
		{
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts scene camera is unavailable");
		}
		sceneCameraPlayerComponent.EnterFixSceneSubCamera(CameraLocation, CameraRotation, Context.CameraFovDegrees, 0f, 0f, ESceneSubCameraType.Gameplay, null, (EViewTargetBlendFunction)0, 0f, (EViewTargetBlendFunction)0, 0f, false, null, false, null, "DartsRolePreviewCamera");
		SceneSubCamera curSceneSubCamera = sceneCameraDisplayComponent.CurSceneSubCamera;
		BP_CineCamera_C bP_CineCamera_C = curSceneSubCamera?.Camera;
		if (curSceneSubCamera == null || curSceneSubCamera.Type != ESceneSubCameraType.Gameplay || bP_CineCamera_C == null || !((UnrealObject)bP_CineCamera_C).IsValid() || ((ACameraActor)bP_CineCamera_C).CameraComponent == null)
		{
			sceneCameraPlayerComponent.ExitGameplaySubCamera("DartsRolePreviewCamera", null, needYaw: false);
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts playable role scene camera actor is unavailable");
		}
		RoleSceneCamera = curSceneSubCamera;
		try
		{
			SuppressOpponentSightTarget();
			if (!SaveCameraOverrides())
			{
				Destroy();
				return DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts playable role camera settings are unavailable");
			}
			DisableViewportCropping();
			UpdateManualFocusDistance();
			return DartsResult.Ok();
		}
		catch
		{
			Destroy();
			throw;
		}
	}

	public void Destroy()
	{
		if (RoleSceneCamera != null)
		{
			RestoreCameraOverrides();
			CameraController.Instance.MainModel.SceneCamera?.PlayerComponent?.ExitGameplaySubCamera("DartsRolePreviewCamera", null, needYaw: false);
		}
		RoleSceneCamera = null;
		RestoreOpponentSightTarget();
	}

	private DartsResult BuildCameraPose()
	{
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(Context.OpponentEntityId);
		if (val == null || !((ObjectBase)val).Valid)
		{
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, $"Darts playable role camera entity is unavailable: {Context.OpponentEntityId}");
		}
		CharacterActorComponent component = val.GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts playable role camera requires an opponent character actor component");
		}
		CameraViewForward.DeepCopy(component.ActorForwardProxy);
		CameraViewForward.MultiplyEqual(-1.0);
		if (!CameraViewForward.Normalize(9.99999993922529E-09))
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts playable role camera requires a valid opponent forward direction");
		}
		CameraViewUp.DeepCopy(component.ActorUpProxy);
		if (!CameraViewUp.Normalize(9.99999993922529E-09))
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts playable role camera up direction is invalid");
		}
		CameraViewUp.CrossProduct(CameraViewForward, CameraViewRight);
		if (!CameraViewRight.Normalize(9.99999993922529E-09))
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts playable role camera right direction is invalid");
		}
		CameraViewForward.CrossProduct(CameraViewRight, CameraViewUp);
		if (!CameraViewUp.Normalize(9.99999993922529E-09))
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts playable role camera orthogonal up direction is invalid");
		}
		ResolveOpponentUpperBodyLocation(val, component);
		FVector cameraOffsetCm = Context.CameraOffsetCm;
		CameraLocation.Set(OpponentUpperBodyLocation.X + (0.0 - CameraViewForward.X) * (double)cameraOffsetCm.X + CameraViewRight.X * (double)cameraOffsetCm.Y + CameraViewUp.X * (double)cameraOffsetCm.Z, OpponentUpperBodyLocation.Y + (0.0 - CameraViewForward.Y) * (double)cameraOffsetCm.X + CameraViewRight.Y * (double)cameraOffsetCm.Y + CameraViewUp.Y * (double)cameraOffsetCm.Z, OpponentUpperBodyLocation.Z + (0.0 - CameraViewForward.Z) * (double)cameraOffsetCm.X + CameraViewRight.Z * (double)cameraOffsetCm.Y + CameraViewUp.Z * (double)cameraOffsetCm.Z);
		MathUtils.Instance.LookRotationForwardFirst(CameraViewForward, CameraViewUp, (object)CameraRotation);
		return DartsResult.Ok();
	}

	private void SuppressOpponentSightTarget()
	{
		Entity val = EntitySystem.Instance.Get(Context.OpponentEntityId);
		CommonNpcPerformComponent commonNpcPerformComponent = ((val != null) ? val.GetComponent<CommonNpcPerformComponent>() : null);
		if (commonNpcPerformComponent != null && ((EntityComponent)commonNpcPerformComponent).Valid)
		{
			OpponentPerformComponent = commonNpcPerformComponent;
			commonNpcPerformComponent.SetSightChangeEnabled(enabled: false, EEnableNpcSightChangeReason.DartsRolePreview);
		}
	}

	private void RestoreOpponentSightTarget()
	{
		CommonNpcPerformComponent? opponentPerformComponent = OpponentPerformComponent;
		if (opponentPerformComponent != null && ((EntityComponent)opponentPerformComponent).Valid)
		{
			OpponentPerformComponent.SetSightChangeEnabled(enabled: true, EEnableNpcSightChangeReason.DartsRolePreview);
		}
		OpponentPerformComponent = null;
	}

	private void ResolveOpponentUpperBodyLocation(Entity opponentEntity, CharacterActorComponent opponentActorComponent)
	{
		CharacterAnimationComponent component = opponentEntity.GetComponent<CharacterAnimationComponent>();
		if (component != null)
		{
			component.GetCameraPosition(OpponentUpperBodyLocation);
			return;
		}
		opponentActorComponent.ActorUpProxy.Multiply((double)(opponentActorComponent.HalfHeight * CameraUtility.CapsuleHeightRatio), ScratchVector);
		opponentActorComponent.ActorLocationProxy.Addition(ScratchVector, OpponentUpperBodyLocation);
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
		SceneSubCamera? roleSceneCamera = RoleSceneCamera;
		object obj;
		if (roleSceneCamera == null)
		{
			obj = null;
		}
		else
		{
			BP_CineCamera_C? camera = roleSceneCamera.Camera;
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
			SceneSubCamera? roleSceneCamera = RoleSceneCamera;
			object obj;
			if (roleSceneCamera == null)
			{
				obj = null;
			}
			else
			{
				BP_CineCamera_C? camera = roleSceneCamera.Camera;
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

	private void UpdateManualFocusDistance()
	{
		SceneSubCamera? roleSceneCamera = RoleSceneCamera;
		object obj;
		if (roleSceneCamera == null)
		{
			obj = null;
		}
		else
		{
			BP_CineCamera_C? camera = roleSceneCamera.Camera;
			obj = ((camera != null) ? ((ACineCameraActor)camera).GetCineCameraComponent() : null);
		}
		UCineCameraComponent val = (UCineCameraComponent)obj;
		if (val != null && ((UnrealObject)val).IsValid())
		{
			val.FocusSettings.ManualFocusDistance = (float)Vector.Distance(CameraLocation, OpponentUpperBodyLocation);
		}
	}
}
