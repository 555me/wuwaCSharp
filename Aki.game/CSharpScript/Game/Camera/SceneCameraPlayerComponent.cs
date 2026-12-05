using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Module.Plot;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class SceneCameraPlayerComponent : EntityComponent
{
	private CameraModelInstance? CameraModelInstanceInternal;

	private SceneCameraDisplayComponent? DisplayComponent;

	private SceneCameraInputComponent? SceneCameraInputComponent;

	private List<SceneSubCamera>? FixSceneSubCameraList;

	private readonly Dictionary<string, List<SceneSubCamera>> GameplaySceneSubCameraList = new Dictionary<string, List<SceneSubCamera>>();

	public override bool NeedCreateInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		CameraModelInstanceInternal = ((args != null) ? args.GetP1<CameraModelInstance>() : null);
		return ((EntityComponent)this).OnCreate(args);
	}

	protected override bool OnStart()
	{
		DisplayComponent = ((EntityComponent)this).Entity.GetComponent<SceneCameraDisplayComponent>();
		SceneCameraInputComponent = ((EntityComponent)this).Entity.GetComponent<SceneCameraInputComponent>();
		FixSceneSubCameraList = new List<SceneSubCamera>();
		return ((EntityComponent)DisplayComponent).Valid;
	}

	protected override bool OnEnd()
	{
		DisplayComponent = null;
		SceneCameraInputComponent = null;
		FixSceneSubCameraList = null;
		return true;
	}

	public void ExitCameraMode(Action? callback = null, SceneSubCamera? camera = null, Nullable transitionType = null)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		if (!CameraController.Instance.ExitCameraMode(ECustomCameraMode.Scene, (transitionType.HasValue && (int)transitionType.GetValueOrDefault() == 1) ? 0f : (camera?.FadeOut ?? 1f), (EViewTargetBlendFunction)0, 0f, callback, CameraModelInstanceInternal.CameraName))
		{
			callback?.Invoke();
		}
	}

	public void ExitSceneSubCamera(SceneSubCamera? camera, Action? callback = null, Nullable transitionType = null)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		DisplayComponent.RemoveBoundSceneCamera(camera);
		if ((camera == null || !camera.EnableInPlotMode) && PlotModel.Instance.IsInHighLevelPlot())
		{
			ExitCameraMode(callback, camera, transitionType);
		}
		else if (DisplayComponent.IsIdle())
		{
			if (CameraModelInstanceInternal.IsInHigherMode(ECustomCameraMode.Scene))
			{
				ExitCameraMode(callback, camera, transitionType);
				return;
			}
			DisplayComponent.UpdateViewTarget(0f);
			CameraModelInstanceInternal.FightCamera.LogicComponent.SetRotation(new FRotator(CameraModelInstanceInternal.FightCamera.LogicComponent.CameraRotation.Pitch, ((AActor)DisplayComponent.CineCamera).K2_GetActorRotation().Yaw, CameraModelInstanceInternal.FightCamera.LogicComponent.CameraRotation.Roll));
			ExitCameraMode(callback, camera, transitionType);
		}
		else
		{
			DisplayComponent.UpdateViewTarget();
			callback?.Invoke();
		}
	}

	public void EnterSceneSubCamera(SceneSubCamera camera, Action? callback = null)
	{
		if (camera == DisplayComponent.CurSceneSubCamera)
		{
			DisplayComponent.UpdateViewTarget(null, callback);
		}
	}

	public void EnterFixSceneSubCamera(Vector vectorLoc, Rotator vectorRot, float fov, float fadeInTime, float fadeOutTime, ESceneSubCameraType type, Action? callback = null, Nullable blendInFunc = (Nullable)0, float? blendInExp = 0f, Nullable blendOutFunc = (Nullable)0, float? blendOutExp = 0f, bool? isCameraAberrationEnable = false, CameraAberrationView? cameraAberrationView = null, bool? canAcceptInput = false, SceneFixInputData? fixInputData = null, string reason = "", SceneCameraFollowConfig? followConfig = null, UCurveFloat? blendInCurve = null, UCurveFloat? blendOutCurve = null, bool enableInPlotMode = false, bool mustCallback = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		EViewTargetBlendFunction valueOrDefault = blendInFunc.GetValueOrDefault();
		if (!blendInFunc.HasValue)
		{
			valueOrDefault = (EViewTargetBlendFunction)0;
			blendInFunc = valueOrDefault;
		}
		float valueOrDefault2 = blendInExp.GetValueOrDefault();
		if (!blendInExp.HasValue)
		{
			valueOrDefault2 = 0f;
			blendInExp = valueOrDefault2;
		}
		valueOrDefault = blendOutFunc.GetValueOrDefault();
		if (!blendOutFunc.HasValue)
		{
			valueOrDefault = (EViewTargetBlendFunction)0;
			blendOutFunc = valueOrDefault;
		}
		valueOrDefault2 = blendOutExp.GetValueOrDefault();
		if (!blendOutExp.HasValue)
		{
			valueOrDefault2 = 0f;
			blendOutExp = valueOrDefault2;
		}
		bool valueOrDefault3 = isCameraAberrationEnable == true;
		if (!isCameraAberrationEnable.HasValue)
		{
			valueOrDefault3 = false;
			isCameraAberrationEnable = valueOrDefault3;
		}
		valueOrDefault3 = canAcceptInput == true;
		if (!canAcceptInput.HasValue)
		{
			valueOrDefault3 = false;
			canAcceptInput = valueOrDefault3;
		}
		if (!enableInPlotMode && PlotModel.Instance.IsInHighLevelPlot())
		{
			return;
		}
		CameraModelInstanceInternal.FightCamera.LogicComponent.SetIsDitherEffectEnable(isEnable: false);
		SceneSubCamera unBoundSceneCamera = DisplayComponent.GetUnBoundSceneCamera(type);
		unBoundSceneCamera.FadeIn = fadeInTime;
		unBoundSceneCamera.FadeInFunc = blendInFunc.Value;
		unBoundSceneCamera.FadeInExp = blendInExp.Value;
		unBoundSceneCamera.FadeOut = fadeOutTime;
		unBoundSceneCamera.FadeOutFunc = blendOutFunc.Value;
		unBoundSceneCamera.FadeOutExp = blendOutExp.Value;
		((UCameraComponent)((ACineCameraActor)unBoundSceneCamera.Camera).GetCineCameraComponent()).SetFieldOfView(fov);
		((ACameraActor)unBoundSceneCamera.Camera).CameraComponent.bConstrainAspectRatio = false;
		unBoundSceneCamera.IsCameraAberrationEnable = isCameraAberrationEnable.Value;
		unBoundSceneCamera.CameraAberrationView = cameraAberrationView;
		unBoundSceneCamera.FadeInCurve = blendInCurve;
		unBoundSceneCamera.FadeOutCurve = blendOutCurve;
		unBoundSceneCamera.StartRotation = vectorRot;
		unBoundSceneCamera.CanAcceptInput = canAcceptInput.Value;
		unBoundSceneCamera.EnableInPlotMode = enableInPlotMode;
		unBoundSceneCamera.FixInputData = fixInputData;
		unBoundSceneCamera.FollowConfig = followConfig;
		BP_CineCamera_C? camera = unBoundSceneCamera.Camera;
		FRotator val = vectorRot.ToUeRotator();
		FVectorDouble val2 = vectorLoc.ToUeVector(false);
		FVectorDouble val3 = new FVectorDouble(1.0, 1.0, 1.0);
		FVector val4 = FVectorDouble.op_Implicit(ref val3);
		FTransformDouble val5 = new FTransformDouble(ref val, ref val2, ref val4);
		((AActor)camera).D_K2_SetActorTransform(ref val5, false, ref WorldGlobal.SweepHitResult, true);
		if (type == ESceneSubCameraType.Gameplay && reason != "")
		{
			if (GameplaySceneSubCameraList.ContainsKey(reason))
			{
				GameplaySceneSubCameraList[reason].Add(unBoundSceneCamera);
			}
			else
			{
				GameplaySceneSubCameraList[reason] = new List<SceneSubCamera> { unBoundSceneCamera };
			}
		}
		else
		{
			FixSceneSubCameraList.Add(unBoundSceneCamera);
		}
		if (CameraModelInstanceInternal.CameraMode == ECustomCameraMode.Scene)
		{
			EnterSceneSubCamera(unBoundSceneCamera, callback);
			return;
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.EnableCSMStable 0", (APlayerController)null);
		CameraController.Instance.EnterCameraMode(ECustomCameraMode.Scene, fadeInTime, blendInFunc.Value, blendInExp.Value, callback, mustCallback, CameraModelInstanceInternal.CameraName, blendInCurve);
		DisplayComponent?.EnableExtraCameraAction();
	}

	public void ExitFixSceneSubCamera(Action? exitFixCameraCallback = null, bool needYaw = true)
	{
		if (FixSceneSubCameraList.Count != 0)
		{
			ExitSceneSubCameraByType(ESceneSubCameraType.Fix, exitFixCameraCallback, needYaw);
		}
	}

	public void ExitGameplaySubCamera(string reason, Action? exitFixCameraCallback = null, bool needYaw = true)
	{
		if (GameplaySceneSubCameraList.ContainsKey(reason))
		{
			ExitSceneSubCameraByType(ESceneSubCameraType.Gameplay, exitFixCameraCallback, needYaw, reason);
		}
	}

	private void ExitSceneSubCameraByType(ESceneSubCameraType type, Action? exitFixCameraCallback = null, bool needYaw = true, string reason = "")
	{
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		Action callback = () =>
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.EnableCSMStable 1", (APlayerController)null);
			exitFixCameraCallback?.Invoke();
		};
		CameraModelInstanceInternal.FightCamera.LogicComponent.SetIsDitherEffectEnable(isEnable: true);
		SceneSubCamera sceneSubCamera = null;
		if (DisplayComponent.CurSceneSubCamera.Type == type && DisplayComponent.DefaultSceneSubCamera != DisplayComponent.CurSceneSubCamera)
		{
			sceneSubCamera = DisplayComponent.CurSceneSubCamera;
		}
		if (type != ESceneSubCameraType.Fix)
		{
			if (type == ESceneSubCameraType.Gameplay)
			{
				foreach (SceneSubCamera item in GameplaySceneSubCameraList[reason])
				{
					DisplayComponent.RemoveBoundSceneCamera(item);
				}
				GameplaySceneSubCameraList.Remove(reason);
				if (GameplaySceneSubCameraList.Count > 0)
				{
					return;
				}
			}
		}
		else
		{
			while (FixSceneSubCameraList.Count > 0)
			{
				SceneSubCamera camera = FixSceneSubCameraList[FixSceneSubCameraList.Count - 1];
				FixSceneSubCameraList.RemoveAt(FixSceneSubCameraList.Count - 1);
				DisplayComponent.RemoveBoundSceneCamera(camera);
			}
		}
		if (DisplayComponent.IsIdle())
		{
			if (CameraModelInstanceInternal.IsInHigherMode(ECustomCameraMode.Scene))
			{
				ExitCameraMode(callback);
				return;
			}
			if (sceneSubCamera != null && DisplayComponent.DefaultSceneSubCamera.Camera != null)
			{
				DisplayComponent.DefaultSceneSubCamera.CopyData(sceneSubCamera);
				DisplayComponent.UpdateViewTarget(0f);
			}
			if (needYaw && CameraModelInstanceInternal?.FightCamera?.LogicComponent != null && DisplayComponent?.CineCamera != null)
			{
				CameraModelInstanceInternal.FightCamera.LogicComponent.SetRotation(new FRotator(CameraModelInstanceInternal.FightCamera.LogicComponent.CameraRotation.Pitch, ((AActor)DisplayComponent.CineCamera).K2_GetActorRotation().Yaw, CameraModelInstanceInternal.FightCamera.LogicComponent.CameraRotation.Roll));
			}
			CameraController.Instance.ExitCameraMode(ECustomCameraMode.Scene, DisplayComponent.DefaultSceneSubCamera.FadeOut, DisplayComponent.DefaultSceneSubCamera.FadeOutFunc, DisplayComponent.DefaultSceneSubCamera.FadeOutExp, callback, CameraModelInstanceInternal.CameraName, DisplayComponent.DefaultSceneSubCamera.FadeOutCurve);
		}
		else
		{
			DisplayComponent.UpdateViewTarget();
		}
	}

	public bool IsCameraAberrationEnable()
	{
		return DisplayComponent.CurSceneSubCamera.IsCameraAberrationEnable;
	}

	public void EnableOrthographicToPerspectiveView(Action? callback = null)
	{
		DisplayComponent.EnableOrthographicToPerspectiveView(callback);
	}

	public bool IsDefaultSubCameraValid()
	{
		SceneCameraDisplayComponent? displayComponent = DisplayComponent;
		if (displayComponent == null)
		{
			return false;
		}
		SceneSubCamera? defaultSceneSubCamera = displayComponent.DefaultSceneSubCamera;
		bool? flag;
		if (defaultSceneSubCamera == null)
		{
			flag = null;
		}
		else
		{
			BP_CineCamera_C? camera = defaultSceneSubCamera.Camera;
			flag = ((camera != null) ? new bool?(((UnrealObject)camera).IsValid()) : ((bool?)null));
		}
		bool? flag2 = flag;
		return flag2 == true;
	}

	public void SetCameraFov(float fov, float minFov, float maxFov)
	{
		if (DisplayComponent.CurSceneSubCamera != null)
		{
			float fieldOfView = Math.Max(minFov, Math.Min(maxFov, fov));
			((UCameraComponent)((ACineCameraActor)DisplayComponent.CurSceneSubCamera.Camera).GetCineCameraComponent()).SetFieldOfView(fieldOfView);
		}
	}

	public void SetCameraLookAtPosition(Vector targetPosition, float duration = 1f)
	{
		SceneCameraInputComponent.SetLookAtTarget(targetPosition, duration * 1000f);
	}

	protected override bool OnClear()
	{
		CameraModelInstanceInternal = null;
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneCameraPlayerComponent sceneCameraPlayerComponent = (SceneCameraPlayerComponent)(object)componentTemplate;
		if (sceneCameraPlayerComponent.CameraModelInstanceInternal == null)
		{
			CameraModelInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraModelInstanceInternal), "CameraModelInstanceInternal"))
		{
			return false;
		}
		if (sceneCameraPlayerComponent.DisplayComponent == null)
		{
			DisplayComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisplayComponent), "DisplayComponent"))
		{
			return false;
		}
		if (sceneCameraPlayerComponent.SceneCameraInputComponent == null)
		{
			SceneCameraInputComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SceneCameraInputComponent), "SceneCameraInputComponent"))
		{
			return false;
		}
		if (sceneCameraPlayerComponent.FixSceneSubCameraList == null)
		{
			FixSceneSubCameraList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FixSceneSubCameraList), "FixSceneSubCameraList"))
		{
			return false;
		}
		if (sceneCameraPlayerComponent.GameplaySceneSubCameraList != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GameplaySceneSubCameraList), "GameplaySceneSubCameraList"))
		{
			return false;
		}
		return true;
	}
}
