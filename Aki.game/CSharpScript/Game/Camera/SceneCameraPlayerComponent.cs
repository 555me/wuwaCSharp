using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Common.Event;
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

	private SceneSubCamera? ShownCamera;

	private bool IsPlotFilterActive;

	private const string CSM_STABLE_CVAR = "r.Shadow.EnableCSMStable";

	private bool IsCsmStableDisabled;

	private int CsmStableValueBeforeDisable = 1;

	public override bool NeedCreateInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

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
		if (!EventSystem.Instance.Has<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnModeChanged))
		{
			EventSystem.Instance.Add<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnModeChanged);
		}
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
		if (DisplayComponent != null)
		{
			SyncPlotFilter();
		}
		return ((EntityComponent)DisplayComponent).Valid;
	}

	protected override bool OnEnd()
	{
		if (EventSystem.Instance.Has<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnModeChanged))
		{
			EventSystem.Instance.Remove<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnModeChanged);
		}
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Remove<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
		RestoreCsmStable();
		ShownCamera = null;
		DisplayComponent = null;
		SceneCameraInputComponent = null;
		FixSceneSubCameraList = null;
		return true;
	}

	protected override void OnTick(float delta)
	{
		TryReconcilePlotFilter();
	}

	private void OnPlotNetworkEnd(PlotResultInfo plotResult)
	{
		TryReconcilePlotFilter();
	}

	private void TryReconcilePlotFilter()
	{
		if (DisplayComponent != null && ShouldFilterSceneForPlot() != IsPlotFilterActive)
		{
			Reconcile(allowEnter: true);
		}
	}

	public void ExitSceneSubCamera(SceneSubCamera? camera, Action? callback = null, Nullable transitionType = null)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		DisplayComponent.RemoveBoundSceneCamera(camera);
		Reconcile(allowEnter: false, null, mustCallback: false, callback, !IsInHighLevelPlot(), (transitionType.HasValue && (int)transitionType.GetValueOrDefault() == 1) ? 0f : (camera?.FadeOut ?? 1f));
	}

	public void EnterSceneSubCamera(SceneSubCamera camera, Action? callback = null)
	{
		if (camera == DisplayComponent.CurSceneSubCamera && (camera != ShownCamera || !CommitViewTarget(camera, callback)))
		{
			Reconcile(allowEnter: false, callback, mustCallback: true);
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
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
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
		if (!enableInPlotMode && IsInHighLevelPlot())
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
			if (type == ESceneSubCameraType.Gameplay)
			{
				Log.Instance.Warn((ELogModule)28, (ELogAuthor)58, "[SceneCamera]玩法相机未提供reason，按固定相机登记，只能由ExitFixSceneSubCamera释放", default(ReadOnlySpan<(string, object)>));
			}
			FixSceneSubCameraList.Add(unBoundSceneCamera);
		}
		bool num = CameraModelInstanceInternal.CameraMode == ECustomCameraMode.Scene;
		Reconcile(allowEnter: true, callback, mustCallback);
		if (!num)
		{
			DisplayComponent?.EnableExtraCameraAction();
		}
	}

	public void ExitFixSceneSubCamera(Action? exitFixCameraCallback = null, bool needYaw = true)
	{
		if (FixSceneSubCameraList.Count == 0)
		{
			exitFixCameraCallback?.Invoke();
		}
		else
		{
			ExitSceneSubCameraByType(ESceneSubCameraType.Fix, exitFixCameraCallback, needYaw);
		}
	}

	public void ExitGameplaySubCamera(string reason, Action? exitFixCameraCallback = null, bool needYaw = true)
	{
		if (!GameplaySceneSubCameraList.ContainsKey(reason))
		{
			exitFixCameraCallback?.Invoke();
		}
		else
		{
			ExitSceneSubCameraByType(ESceneSubCameraType.Gameplay, exitFixCameraCallback, needYaw, reason);
		}
	}

	private void ExitSceneSubCameraByType(ESceneSubCameraType type, Action? exitFixCameraCallback = null, bool needYaw = true, string reason = "")
	{
		CameraModelInstanceInternal.FightCamera.LogicComponent.SetIsDitherEffectEnable(isEnable: true);
		if (type != ESceneSubCameraType.Fix)
		{
			if (type == ESceneSubCameraType.Gameplay)
			{
				foreach (SceneSubCamera item in GameplaySceneSubCameraList[reason])
				{
					DisplayComponent.RemoveBoundSceneCamera(item);
				}
				GameplaySceneSubCameraList.Remove(reason);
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
		Reconcile(allowEnter: false, null, mustCallback: false, exitFixCameraCallback, needYaw);
	}

	private void OnClearWorld()
	{
		if (DisplayComponent != null)
		{
			bool flag = HasOwnedRequests();
			FixSceneSubCameraList?.Clear();
			GameplaySceneSubCameraList.Clear();
			DisplayComponent.RemoveAllBoundSceneCameras();
			DisplayComponent.ClearRemovedSceneCamera();
			ShownCamera = null;
			RestoreCsmStable(toDefault: true);
			if (flag)
			{
				CameraModelInstanceInternal?.FightCamera?.LogicComponent?.SetIsDitherEffectEnable(isEnable: true);
			}
		}
	}

	private bool CommitViewTarget(SceneSubCamera candidate, Action? callback)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		CameraModelInstance cameraModelInstanceInternal = CameraModelInstanceInternal;
		if (cameraModelInstanceInternal.CameraMode == ECustomCameraMode.Scene)
		{
			BP_CineCamera_C? camera = candidate.Camera;
			if (camera != null && ((UnrealObject)camera).IsValid())
			{
				CameraController.Instance.SetViewTarget((AActor?)(object)candidate.Camera, "SceneCamera.CommitViewTarget", candidate.FadeIn, candidate.FadeInFunc, candidate.FadeInExp, true, true, cameraModelInstanceInternal.CameraName, callback, candidate.FadeInCurve);
				return true;
			}
		}
		return false;
	}

	private void Reconcile(bool allowEnter = false, Action? enterCallback = null, bool mustCallback = false, Action? exitCallback = null, bool needYaw = false, float? exitBlendTime = null)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		CameraModelInstance cameraModelInstanceInternal = CameraModelInstanceInternal;
		SceneCameraDisplayComponent displayComponent = DisplayComponent;
		SyncPlotFilter();
		SceneSubCamera sceneSubCamera = (displayComponent.IsIdle() ? null : displayComponent.CurSceneSubCamera);
		bool flag = cameraModelInstanceInternal.IsModeEnabled(ECustomCameraMode.Scene);
		bool flag2 = cameraModelInstanceInternal.CameraMode == ECustomCameraMode.Scene;
		List<SceneSubCamera> list = displayComponent.TakeRemovedSceneCameras();
		bool flag3 = false;
		bool flag4 = false;
		if (sceneSubCamera == null)
		{
			if (flag)
			{
				SceneSubCamera sceneSubCamera2 = (flag2 ? ShownCamera : null);
				if (flag2 & needYaw)
				{
					HandOverYawToFightCamera(sceneSubCamera2);
				}
				Action action = WrapRecycle(list, exitCallback);
				list = null;
				flag4 = true;
				if (!(exitBlendTime.HasValue ? CameraController.Instance.ExitCameraMode(ECustomCameraMode.Scene, exitBlendTime.Value, (EViewTargetBlendFunction)0, 0f, action, cameraModelInstanceInternal.CameraName) : CameraController.Instance.ExitCameraMode(ECustomCameraMode.Scene, sceneSubCamera2?.FadeOut ?? 1f, (EViewTargetBlendFunction)((sceneSubCamera2 != null) ? ((int)sceneSubCamera2.FadeOutFunc) : 0), sceneSubCamera2?.FadeOutExp ?? 0f, action, cameraModelInstanceInternal.CameraName, sceneSubCamera2?.FadeOutCurve)))
				{
					action();
				}
			}
		}
		else if (!flag)
		{
			if (allowEnter)
			{
				flag3 = true;
				CameraController.Instance.EnterCameraMode(ECustomCameraMode.Scene, sceneSubCamera.FadeIn, sceneSubCamera.FadeInFunc, sceneSubCamera.FadeInExp, enterCallback, mustCallback, cameraModelInstanceInternal.CameraName, sceneSubCamera.FadeInCurve);
			}
		}
		else if (flag2 && sceneSubCamera != ShownCamera)
		{
			Action callback = WrapRecycle(list, enterCallback);
			if (CommitViewTarget(sceneSubCamera, callback))
			{
				ShownCamera = sceneSubCamera;
				list = null;
				flag3 = true;
			}
		}
		RecycleSceneCameras(list);
		if (!flag3 & mustCallback)
		{
			enterCallback?.Invoke();
		}
		if (!flag4)
		{
			exitCallback?.Invoke();
		}
	}

	private void OnModeChanged(ECustomCameraMode newMode, ECustomCameraMode? oldMode, string cameraName)
	{
		if (DisplayComponent == null || cameraName != CameraModelInstanceInternal?.CameraName || newMode == oldMode)
		{
			return;
		}
		if (newMode == ECustomCameraMode.Scene)
		{
			SyncPlotFilter();
			if (DisplayComponent.IsIdle())
			{
				Log.Instance.Info((ELogModule)28, (ELogAuthor)46, "SceneCameraPlayerComponent无有效申请，退出Scene相机", default(ReadOnlySpan<(string, object)>));
				ShownCamera = null;
				CameraController.Instance.ExitCameraMode(ECustomCameraMode.Scene, 1f, (EViewTargetBlendFunction)0, 0f, null, CameraModelInstanceInternal.CameraName);
				return;
			}
			ShownCamera = DisplayComponent.CurSceneSubCamera;
			if (HasOwnedRequests())
			{
				DisableCsmStable();
			}
		}
		else if (oldMode == ECustomCameraMode.Scene)
		{
			ShownCamera = null;
			RestoreCsmStable();
		}
	}

	private void SyncPlotFilter()
	{
		IsPlotFilterActive = ShouldFilterSceneForPlot();
		DisplayComponent.SetPlotFilterActive(IsPlotFilterActive);
	}

	private static bool ShouldFilterSceneForPlot()
	{
		PlotModel instance = PlotModel.Instance;
		if (instance == null || !instance.IsInHighLevelPlot())
		{
			return false;
		}
		PlotConfig plotConfig = instance.PlotConfig;
		if (plotConfig.PlotLevel == EPlotLevel.LevelC)
		{
			return plotConfig.UseFlowCamera == true;
		}
		return false;
	}

	private static bool IsInHighLevelPlot()
	{
		return PlotModel.Instance?.IsInHighLevelPlot() ?? false;
	}

	private bool HasOwnedRequests()
	{
		List<SceneSubCamera>? fixSceneSubCameraList = FixSceneSubCameraList;
		if (fixSceneSubCameraList == null || fixSceneSubCameraList.Count <= 0)
		{
			return GameplaySceneSubCameraList.Count > 0;
		}
		return true;
	}

	private void HandOverYawToFightCamera(SceneSubCamera? departing)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		FightCameraLogicComponent fightCameraLogicComponent = CameraModelInstanceInternal?.FightCamera?.LogicComponent;
		BP_CineCamera_C bP_CineCamera_C = departing?.Camera;
		if (fightCameraLogicComponent != null && bP_CineCamera_C != null && ((UnrealObject)bP_CineCamera_C).IsValid())
		{
			fightCameraLogicComponent.SetRotation(new FRotator(fightCameraLogicComponent.CameraRotation.Pitch, ((AActor)bP_CineCamera_C).K2_GetActorRotation().Yaw, fightCameraLogicComponent.CameraRotation.Roll));
		}
	}

	private void DisableCsmStable()
	{
		if (!IsCsmStableDisabled)
		{
			IsCsmStableDisabled = true;
			CsmStableValueBeforeDisable = UKismetSystemLibrary.GetConsoleVariableIntValue("r.Shadow.EnableCSMStable");
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.EnableCSMStable 0", (APlayerController)null);
		}
	}

	private void RestoreCsmStable(bool toDefault = false)
	{
		if (IsCsmStableDisabled)
		{
			IsCsmStableDisabled = false;
			int value = (toDefault ? 1 : CsmStableValueBeforeDisable);
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, $"{"r.Shadow.EnableCSMStable"} {value}", (APlayerController)null);
		}
	}

	private static Action WrapRecycle(List<SceneSubCamera>? removed, Action? callback)
	{
		return () =>
		{
			RecycleSceneCameras(removed);
			callback?.Invoke();
		};
	}

	private static void RecycleSceneCameras(List<SceneSubCamera>? cameras)
	{
		if (cameras == null)
		{
			return;
		}
		foreach (SceneSubCamera camera in cameras)
		{
			camera.Clear();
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
		if (sceneCameraPlayerComponent.ShownCamera == null)
		{
			ShownCamera = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ShownCamera), "ShownCamera"))
		{
			return false;
		}
		IsPlotFilterActive = sceneCameraPlayerComponent.IsPlotFilterActive;
		IsCsmStableDisabled = sceneCameraPlayerComponent.IsCsmStableDisabled;
		CsmStableValueBeforeDisable = sceneCameraPlayerComponent.CsmStableValueBeforeDisable;
		return true;
	}
}
