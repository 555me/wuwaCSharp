using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class SceneCameraDisplayComponent : EntityComponent
{
	private CameraModelInstance? CameraModelInstanceInternal;

	private BP_CineCamera_C? DefaultCineCameraInternal;

	private PriorityQueue<SceneSubCamera>? CameraQueue;

	private List<SceneSubCamera>? RemoveCameraList;

	private SceneSubCamera? DefaultCamera;

	private int UiInActiveCount;

	private float SelfCenteredTimeDilation = 1f;

	public BP_CineCamera_C? CineCamera => CameraQueue.Top?.Camera;

	public SceneSubCamera? CurSceneSubCamera => CameraQueue?.Top;

	public SceneSubCamera? DefaultSceneSubCamera => DefaultCamera;

	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedAfterTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		CameraModelInstanceInternal = ((args != null) ? args.GetP1<CameraModelInstance>() : null);
		return ((EntityComponent)this).OnCreate(args);
	}

	protected override bool OnInit()
	{
		CameraQueue = new PriorityQueue<SceneSubCamera>((Comparison<SceneSubCamera>)SceneSubCamera.Compare);
		RemoveCameraList = new List<SceneSubCamera>();
		DefaultCamera = new SceneSubCamera();
		DefaultCamera.Camera = CameraController.Instance.SpawnCineCamera();
		DefaultCamera.Type = ESceneSubCameraType.Default;
		CameraQueue.Push(DefaultCamera);
		DefaultCineCameraInternal = DefaultCamera.Camera;
		SelfCenteredTimeDilation = 1f;
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Add<ESelfCenteredMode, float>(EEventName.OnSwitchSelfCenteredMode, OnSwitchSelfCenteredMode);
		AddEvents();
		return DefaultCineCameraInternal != null;
	}

	private void AddEvents()
	{
		if (!EventSystem.Instance.Has<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnModeChanged))
		{
			EventSystem.Instance.Add<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnModeChanged);
		}
	}

	private void RemoveEvents()
	{
		if (EventSystem.Instance.Has<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnModeChanged))
		{
			EventSystem.Instance.Remove<ECustomCameraMode, ECustomCameraMode?, string>(EEventName.CameraModeChanged, OnModeChanged);
		}
	}

	protected void OnModeChanged(ECustomCameraMode newMode, ECustomCameraMode? oldMode, string cameraName)
	{
		if (cameraName != CameraModelInstanceInternal?.CameraName)
		{
			return;
		}
		if (newMode == ECustomCameraMode.Scene && IsIdle())
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)46, "SceneCameraDisplayComponent退出Scene相机", default(ReadOnlySpan<(string, object)>));
			CameraController.Instance.ExitCameraMode(ECustomCameraMode.Scene, 1f, (EViewTargetBlendFunction)0, 0f, () =>
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "r.Shadow.EnableCSMStable 1", (APlayerController)null);
			}, CameraModelInstanceInternal.CameraName);
			ClearRemovedSceneCamera();
		}
		else if (oldMode == ECustomCameraMode.Scene && newMode != oldMode)
		{
			ClearRemovedSceneCamera();
		}
	}

	protected void OnWorldDone()
	{
		DefaultCamera.Camera = CameraController.Instance.SpawnCineCamera();
		DefaultCineCameraInternal = DefaultCamera.Camera;
		if (CameraModelInstanceInternal.CameraMode == ECustomCameraMode.Scene)
		{
			CameraController.Instance.SetViewTarget((AActor?)(object)DefaultCineCameraInternal, "SceneCamera.OnWorldDone", 0f, (EViewTargetBlendFunction)0, 0f, false, false, CameraModelInstanceInternal.CameraName);
		}
	}

	protected void OnClearWorld()
	{
		if (DefaultCamera != null)
		{
			ActorSystem.Instance.Put("SceneCameraDisplayComponent.OnClearWorld", (AActor)(object)DefaultCineCameraInternal, (TClearFunction)null);
			DefaultCamera.Camera = null;
			DefaultCineCameraInternal = null;
		}
		UiInActiveCount = 0;
		ClearRemovedSceneCamera();
	}

	protected override bool OnClear()
	{
		if (DefaultCineCameraInternal != null)
		{
			ActorSystem.Instance.Put("SceneCameraDisplayComponent.OnClear", (AActor)(object)DefaultCineCameraInternal, (TClearFunction)null);
			DefaultCineCameraInternal = null;
		}
		RemoveEvents();
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Remove<ESelfCenteredMode, float>(EEventName.OnSwitchSelfCenteredMode, OnSwitchSelfCenteredMode);
		CameraModelInstanceInternal = null;
		return true;
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		BP_CineCamera_C? defaultCineCameraInternal = DefaultCineCameraInternal;
		if (defaultCineCameraInternal != null && ((UnrealObject)defaultCineCameraInternal).IsValid())
		{
			((AActor)DefaultCineCameraInternal).CustomTimeDilation = timeDilation;
		}
	}

	public SceneSubCamera? GetUnBoundSceneCamera(ESceneSubCameraType type)
	{
		if (CameraQueue.Empty)
		{
			return null;
		}
		if (!DefaultCamera.IsBinding)
		{
			RestDefaultSubSceneCamera();
			DefaultCamera.Type = type;
			DefaultCamera.IsBinding = true;
			CameraQueue.Update(DefaultCamera);
			return DefaultCamera;
		}
		SceneSubCamera sceneSubCamera = new SceneSubCamera();
		sceneSubCamera.Camera = CameraController.Instance.SpawnCineCamera();
		sceneSubCamera.Type = type;
		CameraQueue.Push(sceneSubCamera);
		return sceneSubCamera;
	}

	public void RemoveBoundSceneCamera(SceneSubCamera? camera)
	{
		if (CameraQueue.Empty || camera == null)
		{
			return;
		}
		camera.IsBinding = false;
		if (DefaultCamera == camera)
		{
			RestDefaultSubSceneCamera();
			CameraQueue.Update(DefaultCamera);
			return;
		}
		CameraQueue.Remove(camera);
		RemoveCameraList.Add(camera);
		if (IsIdle())
		{
			DefaultCamera.CopyData(camera);
		}
	}

	public bool IsIdle()
	{
		if (CameraQueue.Empty)
		{
			return false;
		}
		if (CameraQueue.Top == DefaultCamera)
		{
			return !DefaultCamera.IsBinding;
		}
		return false;
	}

	public void ClearRemovedSceneCamera()
	{
		foreach (SceneSubCamera removeCamera in RemoveCameraList)
		{
			removeCamera.Clear();
		}
		RemoveCameraList.Clear();
	}

	public void UpdateViewTarget(float? fadeIn = null, Action? callback = null)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (fadeIn.HasValue)
		{
			CameraController.Instance.SetViewTarget((AActor?)(object)CurSceneSubCamera.Camera, "SceneCamera.UpdateViewTarget", fadeIn.Value, (EViewTargetBlendFunction)0, 0f, true, true, CameraModelInstanceInternal.CameraName, callback);
		}
		else
		{
			CameraController.Instance.SetViewTarget((AActor?)(object)CurSceneSubCamera.Camera, "SceneCamera.UpdateViewTarget2", CurSceneSubCamera.FadeIn, CurSceneSubCamera.FadeInFunc, CurSceneSubCamera.FadeInExp, true, true, CameraModelInstanceInternal.CameraName, callback, CurSceneSubCamera.FadeInCurve);
		}
	}

	public void EnableExtraCameraAction()
	{
		EnablePerspectiveToOrthographicView();
	}

	public void EnablePerspectiveToOrthographicView(Action? callback = null)
	{
		if (CurSceneSubCamera.IsCameraAberrationEnable && CurSceneSubCamera.CameraAberrationView != null)
		{
			CurSceneSubCamera.CameraAberrationView.EnablePerspectiveToOrthographicView(CurSceneSubCamera.Camera, callback);
		}
	}

	public void EnableOrthographicToPerspectiveView(Action? callback = null)
	{
		if (CurSceneSubCamera.IsCameraAberrationEnable && CurSceneSubCamera.CameraAberrationView != null)
		{
			CurSceneSubCamera.IsCameraAberrationEnable = false;
			CurSceneSubCamera.CameraAberrationView.EnableOrthographicToPerspectiveToView(CurSceneSubCamera.Camera, callback);
		}
		else
		{
			callback?.Invoke();
		}
	}

	protected override void OnAfterTick(float deltaTime)
	{
		float second = deltaTime * 0.001f * SelfCenteredTimeDilation;
		if (CurSceneSubCamera?.CameraAberrationView != null)
		{
			CurSceneSubCamera.CameraAberrationView.Update(second);
		}
	}

	private void RestDefaultSubSceneCamera()
	{
		DefaultCamera.IsBinding = false;
		BP_CineCamera_C camera = DefaultCamera.Camera;
		if (camera != null && ((UnrealObject)camera).IsValid())
		{
			((ACameraActor)camera).CameraComponent.bConstrainAspectRatio = false;
		}
		DefaultCamera.Type = ESceneSubCameraType.Default;
		DefaultCamera.IsKeepUi = true;
		DefaultCamera.CanAcceptInput = false;
		DefaultCamera.FixInputData = null;
		DefaultCamera.FollowConfig = null;
	}

	public void SetUiActive(bool isActive)
	{
		if (isActive)
		{
			if (UiInActiveCount > 0)
			{
				UiInActiveCount--;
			}
		}
		else
		{
			UiInActiveCount++;
		}
		if (!((UiInActiveCount != 0) & isActive) && (UiInActiveCount <= 1 || isActive))
		{
			UiLayer.Instance.SetLayerActive(ELayerType.Pop, isActive);
			UiLayer.Instance.SetLayerActive(ELayerType.Float, isActive);
			if (isActive)
			{
				BattleUiModel.Instance.ChildViewData.ShowBattleView(EBattleUiVisibleReason.CameraSeq);
				InputDistributeModel.Instance.RemoveInputDistributeTag("BlockAllInputTag");
				InputDistributeController.Instance.RefreshInputTag();
				UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("SceneCameraDisplayComponent.SetUiActive");
			}
			else
			{
				BattleUiModel.Instance.ChildViewData.HideBattleView(EBattleUiVisibleReason.CameraSeq);
				InputDistributeModel.Instance.SetInputDistributeTag("BlockAllInputTag");
				UiTimeDilation.Instance.AddWaitSetTimeDilationTag("SceneCameraDisplayComponent.SetUiActive");
			}
		}
	}

	private void OnSwitchSelfCenteredMode(ESelfCenteredMode selfCenterMode, float globalTimeDilation)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			SelfCenteredTimeDilation = CharacterModel.Instance.InverseSelfCenteredTimeDilation;
		}), (Stat)null, (string)null);
	}

	protected override bool OnEnd()
	{
		SelfCenteredTimeDilation = 1f;
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneCameraDisplayComponent sceneCameraDisplayComponent = (SceneCameraDisplayComponent)(object)componentTemplate;
		if (sceneCameraDisplayComponent.CameraModelInstanceInternal == null)
		{
			CameraModelInstanceInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraModelInstanceInternal), "CameraModelInstanceInternal"))
		{
			return false;
		}
		if (sceneCameraDisplayComponent.DefaultCineCameraInternal == null)
		{
			DefaultCineCameraInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultCineCameraInternal), "DefaultCineCameraInternal"))
		{
			return false;
		}
		if (sceneCameraDisplayComponent.CameraQueue == null)
		{
			CameraQueue = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraQueue), "CameraQueue"))
		{
			return false;
		}
		if (sceneCameraDisplayComponent.RemoveCameraList == null)
		{
			RemoveCameraList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RemoveCameraList), "RemoveCameraList"))
		{
			return false;
		}
		if (sceneCameraDisplayComponent.DefaultCamera == null)
		{
			DefaultCamera = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultCamera), "DefaultCamera"))
		{
			return false;
		}
		UiInActiveCount = sceneCameraDisplayComponent.UiInActiveCount;
		SelfCenteredTimeDilation = sceneCameraDisplayComponent.SelfCenteredTimeDilation;
		return true;
	}
}
