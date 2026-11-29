using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

[Controller(0)]
public class UiCameraController : ControllerBase
{
	private string? DelayViewName;

	private int? DelayViewId;

	private EUiTabViewName? DelayTabViewName;

	private TimerHandle? DelayPushTimer;

	private static UiCameraController? _Instance;

	private UiCameraModel Model => UiCameraModel.Instance;

	public static UiCameraController Instance => _Instance;

	protected override bool OnInit()
	{
		RegisterEvents();
		return true;
	}

	protected override bool OnClear()
	{
		UnregisterEvents();
		Model.ClearDisplay();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ResetDelayPush();
		Model.ClearDisplay();
		return true;
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType = EUiCameraHandleOperationType.Blend)
	{
		if (operationType == EUiCameraHandleOperationType.Delete)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ViewName", viewName);
			buffer[1] = ("ViewId", viewId);
			instance.Error((ELogModule)69, (ELogAuthor)59, "PushCameraHandleByOpenView不支持Delete操作", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (viewName == UiModel.Instance.MainViewName)
		{
			if (Model.IsActivate())
			{
				Model.ClearDisplay();
			}
		}
		else if (Model.CanPushCameraHandle(viewName.ToString()))
		{
			int uiCameraDelayTime = UiCameraConfig.Instance.GetUiCameraDelayTime(viewName.ToString());
			if (uiCameraDelayTime > 0 && operationType == EUiCameraHandleOperationType.Blend)
			{
				DelayPush(uiCameraDelayTime, viewName.ToString(), viewId);
				return;
			}
			ResetDelayPush();
			Model.PushCameraHandleByOpenView(viewName, viewId, operationType);
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType = EUiCameraHandleOperationType.Blend)
	{
		ResetDelayPush();
		string blendName = UiCameraConfig.Instance?.GetBlendName(viewName.ToString(), nextViewName?.ToString());
		Model.PopCameraHandleByCloseView(closeViewId, operationType, blendName);
	}

	public void EnterUiCameraMode()
	{
		if (!Model.RestoreCameraHandle())
		{
			Log instance = Log.Instance;
			(string, object) reference = ("CurrentHandleData", Model.CurrentHandle?.ToString());
			instance.Info((ELogModule)69, (ELogAuthor)59, "恢复Ui相机模式时没有可激活的镜头状态，保持当前相机模式", new ReadOnlySpan<(string, object)>(in reference));
		}
	}

	public void ExitUiCameraMode()
	{
		Model.Camera?.Exit(0f, (EViewTargetBlendFunction)0);
	}

	public void DeepCopyCamera(ACameraActor cameraActor, bool copyCameraSettings = false)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		UiCamera orCreateCamera = Model.GetOrCreateCamera();
		orCreateCamera.SetWorldLocation(((AActor)cameraActor).D_K2_GetActorLocation());
		orCreateCamera.SetWorldRotation(((AActor)cameraActor).K2_GetActorRotation());
		if (!copyCameraSettings)
		{
			return;
		}
		UCameraComponent cameraComponent = cameraActor.CameraComponent;
		UCineCameraComponent cineCameraComponent = orCreateCamera.CineCameraComponent;
		if (cameraComponent == null || !((UnrealObject)cameraComponent).IsValid() || cineCameraComponent == null || !((UnrealObject)cineCameraComponent).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("SourceCamera", ((UnrealUObject)cameraActor).GetPathName());
			buffer[1] = ("SourceComponentValid", cameraComponent != null && ((UnrealObject)cameraComponent).IsValid());
			buffer[2] = ("TargetComponentValid", cineCameraComponent != null && ((UnrealObject)cineCameraComponent).IsValid());
			instance.Error((ELogModule)69, (ELogAuthor)59, "复制Ui相机镜头参数失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		UiCameraDisplayComponent uiCameraComponent = orCreateCamera.GetUiCameraComponent<UiCameraDisplayComponent>();
		if (uiCameraComponent != null)
		{
			uiCameraComponent.SetCameraFieldOfView(cameraComponent.FieldOfView);
			uiCameraComponent.SetCameraPostProcessBlendWeight(cameraComponent.PostProcessBlendWeight);
		}
		else
		{
			((UCameraComponent)cineCameraComponent).SetFieldOfView(cameraComponent.FieldOfView);
			((UCameraComponent)cineCameraComponent).SetPostProcessBlendWeight(cameraComponent.PostProcessBlendWeight);
		}
		((UCameraComponent)cineCameraComponent).ProjectionMode = cameraComponent.ProjectionMode;
		((UCameraComponent)cineCameraComponent).OrthoWidth = cameraComponent.OrthoWidth;
		((UCameraComponent)cineCameraComponent).AspectRatio = cameraComponent.AspectRatio;
		((UCameraComponent)cineCameraComponent).bConstrainAspectRatio = cameraComponent.bConstrainAspectRatio;
		((UCameraComponent)cineCameraComponent).PostProcessSettings = cameraComponent.PostProcessSettings;
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer2 = default;
		buffer2[0] = ("SourceCamera", ((UnrealUObject)cameraActor).GetPathName());
		buffer2[1] = ("SourceFieldOfView", cameraComponent.FieldOfView);
		buffer2[2] = ("TargetFieldOfView", ((UCameraComponent)cineCameraComponent).FieldOfView);
		buffer2[3] = ("ProjectionMode", cameraComponent.ProjectionMode);
		buffer2[4] = ("AspectRatio", cameraComponent.AspectRatio);
		buffer2[5] = ("ConstrainAspectRatio", cameraComponent.bConstrainAspectRatio);
		buffer2[6] = ("PostProcessBlendWeight", cameraComponent.PostProcessBlendWeight);
		instance2.Info((ELogModule)69, (ELogAuthor)59, "复制Ui相机镜头参数完成", (ReadOnlySpan<(string, object)>)buffer2);
	}

	private void RegisterEvents()
	{
		EventSystem.Instance.Add<EUiTabViewName?, UiTabViewBase>(EEventName.OpenTabView, OnOpenTabView);
		EventSystem.Instance.Add<EUiViewName>(EEventName.OnViewLoadCompleted, OnViewLoadCompleted);
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Add(EEventName.ResetModuleAfterResetToBattleView, (Action)OnResetToBattleView);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Add(EEventName.DestroyAllUiCameraAnimationHandles, (Action)OnDestroyAllHandles);
		EventSystem.Instance.Add<ERemoveEntityType, EntityHandle>(EEventName.RemoveEntity, OnRemoveEntity);
		EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnAddEntity);
		EventSystem.Instance.Add(EEventName.OnSelectedRoleChanged, (Action)OnTargetChanged);
		EventSystem.Instance.Add(EEventName.OnRoleMorphTypeChanged, (Action)OnTargetChanged);
		EventSystem.Instance.Add(EEventName.OnUiScenePostLoaded, (Action)OnTargetChanged);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
	}

	private void UnregisterEvents()
	{
		EventSystem.Instance.Remove(EEventName.OpenTabView, (Delegate)new Action<EUiTabViewName?, UiTabViewBase>(OnOpenTabView));
		EventSystem.Instance.Remove(EEventName.OnViewLoadCompleted, (Delegate)new Action<EUiViewName>(OnViewLoadCompleted));
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Remove(EEventName.ResetModuleAfterResetToBattleView, (Action)OnResetToBattleView);
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Remove(EEventName.DestroyAllUiCameraAnimationHandles, (Action)OnDestroyAllHandles);
		EventSystem.Instance.Remove(EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		EventSystem.Instance.Remove(EEventName.AddEntity, (Delegate)new Action<EAddEntityType, EntityHandle, AActor>(OnAddEntity));
		EventSystem.Instance.Remove(EEventName.OnSelectedRoleChanged, (Action)OnTargetChanged);
		EventSystem.Instance.Remove(EEventName.OnRoleMorphTypeChanged, (Action)OnTargetChanged);
		EventSystem.Instance.Remove(EEventName.OnUiScenePostLoaded, (Action)OnTargetChanged);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		ResetDelayPush();
	}

	private void OnOpenTabView(EUiTabViewName? tabViewName, UiTabViewBase view)
	{
		if (!tabViewName.HasValue)
		{
			return;
		}
		string viewName = tabViewName.Value.ToString();
		if (Model.CanPushCameraHandle(viewName))
		{
			int uiCameraDelayTime = UiCameraConfig.Instance.GetUiCameraDelayTime(viewName);
			if (uiCameraDelayTime > 0)
			{
				float delayTime = uiCameraDelayTime;
				EUiTabViewName? tabViewName2 = tabViewName.Value;
				DelayPush(delayTime, viewName, null, tabViewName2);
			}
			else
			{
				ResetDelayPush();
				Model.PushCameraHandleByOpenTab(tabViewName.Value);
			}
		}
	}

	private void OnViewLoadCompleted(EUiViewName viewName)
	{
		if (Model.CurrentHandle?.GetViewName() == viewName.ToString() && Model.IsLoadingCameraEffectActive())
		{
			Model.ReactivateCameraHandle();
		}
	}

	private void OnBeforeLoadMap()
	{
		ResetDelayPush();
		Model.ClearDisplay();
	}

	private void OnActiveBattleView()
	{
		ResetDelayPush();
	}

	private void OnResetToBattleView()
	{
		ResetDelayPush();
		Model.ClearDisplay();
		CameraController.Instance.ExitCameraMode(ECustomCameraMode.Widget, 0f, (EViewTargetBlendFunction)0);
	}

	private void OnDestroyAllHandles()
	{
		OnResetToBattleView();
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (SceneTeamModel.Instance.GetCurrentEntity?.Id == handle.Id)
		{
			(Model.Camera?.GetMode<UiCameraNormalMode>())?.SetActive(active: false);
		}
	}

	private void OnAddEntity(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		if (SceneTeamModel.Instance.GetCurrentEntity?.Id == handle.Id)
		{
			Model.ReactivateCameraHandle();
		}
	}

	private void OnTargetChanged()
	{
		Model.ReactivateCameraHandle();
	}

	private void OnWorldDone()
	{
		Model.ReactivateCameraHandle();
	}

	private void DelayPush(float delayTime, string viewName, int? viewId = null, EUiTabViewName? tabViewName = null)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		ResetDelayPush();
		DelayViewName = viewName;
		DelayViewId = viewId;
		DelayTabViewName = tabViewName;
		DelayPushTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)OnDelayPushFinished, delayTime, (Stat)null, (string)null, true, 1f);
	}

	private void OnDelayPushFinished(float deltaTime)
	{
		string delayViewName = DelayViewName;
		int? delayViewId = DelayViewId;
		EUiTabViewName? delayTabViewName = DelayTabViewName;
		ResetDelayPush();
		if (!string.IsNullOrEmpty(delayViewName))
		{
			if (delayTabViewName.HasValue)
			{
				Model.PushCameraHandleByOpenTab(delayTabViewName.Value);
			}
			else if (delayViewId.HasValue)
			{
				Model.PushCameraHandleByOpenView(delayViewName, delayViewId.Value);
			}
		}
	}

	private void ResetDelayPush()
	{
		if (TimerSystem.GameplayTimeInstance.Has(DelayPushTimer))
		{
			TimerSystem.GameplayTimeInstance.Remove(DelayPushTimer);
		}
		DelayPushTimer = null;
		DelayViewName = null;
		DelayViewId = null;
		DelayTabViewName = null;
	}

	public static UiCameraController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new UiCameraController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static UiCameraController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
