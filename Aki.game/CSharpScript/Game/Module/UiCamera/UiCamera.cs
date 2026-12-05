using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiCamera;

public class UiCamera
{
	private readonly Dictionary<EUiCameraMode, UiCameraModeBase> Modes = new Dictionary<EUiCameraMode, UiCameraModeBase>();

	public EUiCameraMode CurrentMode { get; private set; }

	public UiCameraModel Model { get; private set; }

	public BP_CineCamera_C? CameraActor { get; private set; }

	public UCineCameraComponent? CineCameraComponent { get; private set; }

	public bool IsEntered { get; private set; }

	private UiCameraModeBase CurrentModeInstance => Modes[CurrentMode];

	public void Initialize(UiCameraModel model)
	{
		Model = model;
		RefreshCameraActor();
		AddMode(EUiCameraMode.Normal, new UiCameraNormalMode());
		AddMode(EUiCameraMode.Photographer, new UiCameraPhotographerMode());
		CurrentMode = EUiCameraMode.Normal;
		CurrentModeInstance.Enter();
	}

	public void SwitchMode(EUiCameraMode mode)
	{
		if (CurrentMode != mode && Modes.TryGetValue(mode, out UiCameraModeBase value))
		{
			CurrentModeInstance.Exit();
			RefreshCameraActor();
			CurrentMode = mode;
			value.Enter();
		}
	}

	private void AddMode(EUiCameraMode modeType, UiCameraModeBase mode)
	{
		mode.Initialize(this);
		Modes.Add(modeType, mode);
	}

	public T GetMode<T>() where T : UiCameraModeBase
	{
		foreach (UiCameraModeBase value in Modes.Values)
		{
			if (value is T result)
			{
				return result;
			}
		}
		throw new InvalidOperationException("UiCamera mode " + typeof(T).Name + " is not registered.");
	}

	public T GetComponent<T>() where T : UiCameraComponent
	{
		return CurrentModeInstance.GetComponent<T>();
	}

	public T? GetUiCameraComponent<T>() where T : UiCameraComponent
	{
		return CurrentModeInstance.TryGetComponent<T>();
	}

	public BP_CineCamera_C? GetCameraActor()
	{
		return CameraActor;
	}

	public bool RefreshCameraActor()
	{
		WidgetCamera widgetCamera = CameraController.Instance.MainModel.WidgetCamera;
		WidgetCameraDisplayComponent widgetCameraDisplayComponent = widgetCamera?.DisplayComponent ?? ((widgetCamera != null) ? ((Entity)widgetCamera).GetComponent<WidgetCameraDisplayComponent>() : null);
		if (widgetCameraDisplayComponent == null)
		{
			CameraActor = null;
			CineCameraComponent = null;
			return false;
		}
		if (!widgetCameraDisplayComponent.RefreshCineCamera())
		{
			CameraActor = null;
			CineCameraComponent = null;
			return false;
		}
		BP_CineCamera_C cineCamera = widgetCameraDisplayComponent.CineCamera;
		if (cineCamera == null || !((UnrealObject)cineCamera).IsValid())
		{
			CameraActor = null;
			CineCameraComponent = null;
			return false;
		}
		UCineCameraComponent cineCameraComponent = ((ACineCameraActor)cineCamera).GetCineCameraComponent();
		CameraActor = cineCamera;
		CineCameraComponent = cineCameraComponent;
		((AActor)cineCamera).SetTickableWhenPaused(true);
		if (cineCameraComponent != null)
		{
			((UActorComponent)cineCameraComponent).SetTickableWhenPaused(true);
		}
		return true;
	}

	public void Enter(float blendTime = 0f, EViewTargetBlendFunction blendFunction = (EViewTargetBlendFunction)0, float blendExp = 0f, Action? callback = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.EnterCameraMode(ECustomCameraMode.Widget, blendTime, blendFunction, blendExp, callback);
		IsEntered = true;
	}

	public void Exit(float blendTime = 0f, EViewTargetBlendFunction blendFunction = (EViewTargetBlendFunction)0, float blendExp = 0f)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (CameraModel.Instance.MainModel.LogicHideHeadEnabled)
		{
			blendTime = 0f;
			blendFunction = (EViewTargetBlendFunction)0;
			blendExp = 0f;
		}
		CameraController.Instance.ExitCameraMode(ECustomCameraMode.Widget, blendTime, blendFunction, blendExp);
		IsEntered = false;
	}

	public void SetWorldLocation(FVectorDouble location)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentModeInstance is UiCameraNormalMode uiCameraNormalMode)
		{
			uiCameraNormalMode.SetWorldLocation(location);
			return;
		}
		FHitResult val = new FHitResult();
		BP_CineCamera_C? cameraActor = CameraActor;
		if (cameraActor != null)
		{
			((AActor)cameraActor).D_K2_SetActorLocation(location, false, ref val, false);
		}
	}

	public void SetWorldRotation(FRotator rotation)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentModeInstance is UiCameraNormalMode uiCameraNormalMode)
		{
			uiCameraNormalMode.SetWorldRotation(rotation);
			return;
		}
		BP_CineCamera_C? cameraActor = CameraActor;
		if (cameraActor != null)
		{
			((AActor)cameraActor).K2_SetActorRotation(rotation, false);
		}
	}

	public void Apply(UiCameraHandleData data)
	{
		if (!data.ShouldSkipApply())
		{
			CurrentModeInstance.Apply(data);
		}
	}

	public void Tick(float deltaTime)
	{
		CurrentModeInstance.Tick(deltaTime);
	}

	public void Clear()
	{
		if (IsEntered)
		{
			Exit(0f, (EViewTargetBlendFunction)0);
		}
		foreach (UiCameraModeBase value in Modes.Values)
		{
			value.Clear();
		}
		Modes.Clear();
		CameraActor = null;
		CineCameraComponent = null;
		IsEntered = false;
	}
}
