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

	private long NextQueueOrder;

	private bool IsPlotFilterActive;

	private SceneSubCamera? CandidateScanResult;

	private Func<SceneSubCamera, bool>? CandidateScanVisitor;

	private int UiInActiveCount;

	private float SelfCenteredTimeDilation = 1f;

	public BP_CineCamera_C? CineCamera => CurSceneSubCamera?.Camera;

	public SceneSubCamera? CurSceneSubCamera
	{
		get
		{
			object obj;
			if (CameraQueue != null)
			{
				obj = FindCandidate();
				if (obj == null)
				{
					return DefaultCamera;
				}
			}
			else
			{
				obj = null;
			}
			return (SceneSubCamera?)obj;
		}
	}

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
		CandidateScanVisitor = VisitCandidate;
		DefaultCamera = new SceneSubCamera();
		DefaultCamera.Camera = CameraController.Instance.SpawnCineCamera();
		DefaultCamera.Type = ESceneSubCameraType.Default;
		CameraQueue.Push(DefaultCamera);
		DefaultCineCameraInternal = DefaultCamera.Camera;
		SelfCenteredTimeDilation = 1f;
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Add<ESelfCenteredMode, float>(EEventName.OnSwitchSelfCenteredMode, OnSwitchSelfCenteredMode);
		return DefaultCineCameraInternal != null;
	}

	protected void OnWorldDone()
	{
		DefaultCamera.Camera = CameraController.Instance.SpawnCineCamera();
		DefaultCineCameraInternal = DefaultCamera.Camera;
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
		if (DefaultCamera != null)
		{
			DefaultCamera.Camera = null;
		}
		CameraQueue?.ForEach((Func<SceneSubCamera, bool>)((SceneSubCamera subCamera) =>
		{
			subCamera.Clear();
			return true;
		}));
		CameraQueue?.Clear();
		if (RemoveCameraList != null)
		{
			ClearRemovedSceneCamera();
		}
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
			DefaultCamera.QueueOrder = ++NextQueueOrder;
			CameraQueue.Update(DefaultCamera);
			return DefaultCamera;
		}
		SceneSubCamera sceneSubCamera = new SceneSubCamera();
		sceneSubCamera.Camera = CameraController.Instance.SpawnCineCamera();
		sceneSubCamera.Type = type;
		sceneSubCamera.QueueOrder = ++NextQueueOrder;
		CameraQueue.Push(sceneSubCamera);
		return sceneSubCamera;
	}

	public void RemoveBoundSceneCamera(SceneSubCamera? camera)
	{
		if (!CameraQueue.Empty && camera != null)
		{
			if (DefaultCamera == camera)
			{
				camera.IsBinding = false;
				RestDefaultSubSceneCamera();
				CameraQueue.Update(DefaultCamera);
			}
			else if (CameraQueue.Has(camera))
			{
				camera.IsBinding = false;
				CameraQueue.Remove(camera);
				RemoveCameraList.Add(camera);
			}
		}
	}

	public void RemoveAllBoundSceneCameras()
	{
		List<SceneSubCamera> extraCameras = new List<SceneSubCamera>();
		CameraQueue?.ForEach((Func<SceneSubCamera, bool>)((SceneSubCamera subCamera) =>
		{
			if (subCamera != DefaultCamera)
			{
				extraCameras.Add(subCamera);
			}
			return true;
		}));
		foreach (SceneSubCamera item in extraCameras)
		{
			RemoveBoundSceneCamera(item);
		}
		RemoveBoundSceneCamera(DefaultCamera);
	}

	public void SetPlotFilterActive(bool isActive)
	{
		IsPlotFilterActive = isActive;
	}

	public bool IsIdle()
	{
		return FindCandidate() == null;
	}

	private SceneSubCamera? FindCandidate()
	{
		if (CameraQueue == null || CameraQueue.Empty)
		{
			return null;
		}
		SceneSubCamera top = CameraQueue.Top;
		if (IsCandidate(top))
		{
			return top;
		}
		CandidateScanResult = null;
		CameraQueue.ForEach(CandidateScanVisitor);
		SceneSubCamera? candidateScanResult = CandidateScanResult;
		CandidateScanResult = null;
		return candidateScanResult;
	}

	private bool VisitCandidate(SceneSubCamera subCamera)
	{
		if (IsCandidate(subCamera) && (CandidateScanResult == null || SceneSubCamera.Compare(subCamera, CandidateScanResult) < 0))
		{
			CandidateScanResult = subCamera;
		}
		return true;
	}

	private bool IsCandidate(SceneSubCamera subCamera)
	{
		if (subCamera == DefaultCamera && !DefaultCamera.IsBinding)
		{
			return false;
		}
		if (IsPlotFilterActive)
		{
			return subCamera.EnableInPlotMode;
		}
		return true;
	}

	public void ClearRemovedSceneCamera()
	{
		foreach (SceneSubCamera removeCamera in RemoveCameraList)
		{
			removeCamera.Clear();
		}
		RemoveCameraList.Clear();
	}

	public List<SceneSubCamera>? TakeRemovedSceneCameras()
	{
		if (RemoveCameraList.Count == 0)
		{
			return null;
		}
		List<SceneSubCamera> result = new List<SceneSubCamera>(RemoveCameraList);
		RemoveCameraList.Clear();
		return result;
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
		DefaultCamera.EnableInPlotMode = false;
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
		NextQueueOrder = sceneCameraDisplayComponent.NextQueueOrder;
		IsPlotFilterActive = sceneCameraDisplayComponent.IsPlotFilterActive;
		if (sceneCameraDisplayComponent.CandidateScanResult == null)
		{
			CandidateScanResult = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CandidateScanResult), "CandidateScanResult"))
		{
			return false;
		}
		if (sceneCameraDisplayComponent.CandidateScanVisitor == null)
		{
			CandidateScanVisitor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CandidateScanVisitor), "CandidateScanVisitor"))
		{
			return false;
		}
		UiInActiveCount = sceneCameraDisplayComponent.UiInActiveCount;
		SelfCenteredTimeDilation = sceneCameraDisplayComponent.SelfCenteredTimeDilation;
		return true;
	}
}
