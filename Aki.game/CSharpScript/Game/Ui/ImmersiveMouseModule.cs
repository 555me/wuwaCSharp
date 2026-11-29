using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class ImmersiveMouseModule
{
	private bool ImmersiveModeEnabled;

	private float DeadZone = 0.1f;

	private int AutoHideMouseDelay = 3000;

	private float MouseIdleTime;

	private int TickId = -1;

	private readonly string[] MouseInputActionList = new string[2] { "UI左键点击", "UI右键点击" };

	private readonly ELayerType[] ImmersiveMouseViewLayerList = new ELayerType[4]
	{
		ELayerType.Pop,
		ELayerType.Loading,
		ELayerType.Plot,
		ELayerType.Normal
	};

	private readonly HashSet<EUiViewName> ImmersiveMouseViewSet = new HashSet<EUiViewName>();

	private bool IsInitialized;

	private EUiViewName? TopView;

	private readonly HashSet<EImmersiveMouseModeReason> PauseReasonSet = new HashSet<EImmersiveMouseModeReason>();

	private bool FunctionEnabled = true;

	private bool IsMouseInViewport;

	private EInputControllerMainType CurrentInputMainType;

	private bool IsGamepadInputBound;

	private bool IsTouchInputBound;

	private readonly HashSet<string> GamepadIgnoreKeySet = new HashSet<string>();

	public void Initialize()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (IsInitialized)
		{
			return;
		}
		IsInitialized = true;
		Reset();
		foreach (ImmersiveMouse item in ImmersiveMouseConfig.Instance.GetAllImmersiveMouseViewConfig())
		{
			ImmersiveMouse current = item;
			ImmersiveMouseViewSet.Add((EUiViewName)current.ViewName);
		}
		InitGamepadIgnoreKeys();
		EventSystem.Instance.Add<EInputControllerMainType, EInputControllerMainType>(EEventName.InputControllerMainTypeChange, OnInputControllerMainTypeChange);
		CurrentInputMainType = Info.Instance.InputControllerMainType;
		UpdateInputBindings();
	}

	private void InitGamepadIgnoreKeys()
	{
		GamepadIgnoreKeySet.Clear();
		string[] array = new string[2] { "UI键盘F手柄A", "UI返回" };
		foreach (string actionName in array)
		{
			foreach (string item in UiNavigationModel.Instance.GetGamepadKeyNameListByActionName(actionName))
			{
				GamepadIgnoreKeySet.Add(item);
			}
		}
	}

	public void EnableImmersiveMode()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (!ImmersiveModeEnabled && FunctionEnabled)
		{
			ImmersiveModeEnabled = true;
			Ticker val = TickSystem.Instance.Add((Action<float>)Tick, "ImmersiveMouseModule", (ETickingGroup)0, true, 0, true);
			TickId = val.Id;
			InputDistributeController.Instance.BindActions(MouseInputActionList, OnClickedMouse);
			IsMouseInViewport = CheckMouseInViewport();
			BindInputListeners();
			InputManager.Instance.SetImmersiveInputWakeState(CurrentInputMainType, isWake: true);
		}
	}

	public void DisableImmersiveMode()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (ImmersiveModeEnabled)
		{
			ImmersiveModeEnabled = false;
			Reset();
			if (TickId != -1)
			{
				TickSystem.Instance.Remove(TickId);
				TickId = -1;
			}
			InputDistributeController.Instance.UnBindActions(MouseInputActionList, OnClickedMouse);
			UnbindAllInputListeners();
			InputManager.Instance.SetImmersiveInputWakeState(CurrentInputMainType, isWake: false);
		}
	}

	public bool IsImmersiveModeEnabled()
	{
		return ImmersiveModeEnabled;
	}

	public bool IsImmersiveInputPaused()
	{
		return PauseReasonSet.Count > 0;
	}

	public void PauseImmersiveMode(EImmersiveMouseModeReason reason, bool bReset = true, bool bShowCursor = true)
	{
		PauseReasonSet.Add(reason);
		if (ImmersiveModeEnabled)
		{
			if (bReset)
			{
				Reset();
			}
			if (bShowCursor)
			{
				InputManager.Instance.SetShowCursor(value: true);
			}
			EventSystem.Instance.Emit(EEventName.RefreshCursor);
		}
	}

	public void ResumeImmersiveMode(EImmersiveMouseModeReason reason)
	{
		PauseReasonSet.Remove(reason);
		EventSystem.Instance.Emit(EEventName.RefreshCursor);
	}

	public void Tick(float deltaTime)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (!ImmersiveModeEnabled || PauseReasonSet.Count > 0)
		{
			return;
		}
		if ((int)CurrentInputMainType == 1)
		{
			bool isMouseInViewport = IsMouseInViewport;
			IsMouseInViewport = CheckMouseInViewport();
			if (!IsMouseInViewport)
			{
				MouseIdleTime = 0f;
				if (isMouseInViewport && !Global.PlayerController.bShowMouseCursor)
				{
					InputManager.Instance.SetShowCursor(value: true);
				}
				return;
			}
		}
		bool flag = HasAnyInput();
		if (InputManager.Instance.GetImmersiveInputWakeState())
		{
			if (flag)
			{
				MouseIdleTime = 0f;
				if (!Global.PlayerController.bShowMouseCursor)
				{
					InputManager.Instance.SetShowCursor(value: true);
				}
				return;
			}
			MouseIdleTime += deltaTime;
			if (MouseIdleTime >= (float)AutoHideMouseDelay)
			{
				InputManager.Instance.SetShowCursor(value: false);
				MouseIdleTime = 0f;
				InputManager.Instance.SetImmersiveInputWakeState(CurrentInputMainType, isWake: false);
			}
		}
		else if (flag)
		{
			InputManager.Instance.SetShowCursor(value: true);
			MouseIdleTime = 0f;
			InputManager.Instance.SetImmersiveInputWakeState(CurrentInputMainType, isWake: true);
		}
	}

	public void Reset()
	{
		MouseIdleTime = 0f;
	}

	private void OnClickedMouse(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (ImmersiveModeEnabled && (int)CurrentInputMainType == 1 && !InputManager.Instance.GetImmersiveInputWakeState())
		{
			InputManager.Instance.SetShowCursor(value: true);
			MouseIdleTime = 0f;
			InputManager.Instance.SetImmersiveInputWakeState(CurrentInputMainType, isWake: true);
		}
	}

	private bool CheckMousePress()
	{
		string[] mouseInputActionList = MouseInputActionList;
		foreach (string actionName in mouseInputActionList)
		{
			if (InputDistributeModel.Instance.IsActionInPress(actionName))
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckMouseInViewport()
	{
		float num = 0f;
		float num2 = 0f;
		return Global.PlayerController.GetMousePosition(ref num, ref num2);
	}

	public void RefreshMouseImmersiveMode()
	{
		UiViewBase uiViewBase = null;
		ELayerType[] immersiveMouseViewLayerList = ImmersiveMouseViewLayerList;
		foreach (ELayerType layer in immersiveMouseViewLayerList)
		{
			uiViewBase = UiModel.Instance.GetTopView(layer);
			if (uiViewBase != null)
			{
				break;
			}
		}
		if (uiViewBase == null)
		{
			return;
		}
		EUiViewName name = uiViewBase.ViewInfo.Name;
		EUiViewName value = name;
		EUiViewName? topView = TopView;
		if (value == topView)
		{
			return;
		}
		TopView = name;
		if (ImmersiveMouseViewSet.Contains(name))
		{
			ApplyImmersiveMouseConfig(name);
			if (!ImmersiveModeEnabled)
			{
				EnableImmersiveMode();
			}
		}
		else if (ImmersiveModeEnabled)
		{
			DisableImmersiveMode();
		}
	}

	private void ApplyImmersiveMouseConfig(EUiViewName viewName)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ImmersiveMouse immersiveMouseViewConfigByViewName = ImmersiveMouseConfig.Instance.GetImmersiveMouseViewConfigByViewName(viewName);
		AutoHideMouseDelay = immersiveMouseViewConfigByViewName.AutoHideTime;
		DeadZone = immersiveMouseViewConfigByViewName.DeadZone;
	}

	public void SetFunctionEnabled(bool bEnabled, bool bReset = true, bool bShowCursor = true)
	{
		FunctionEnabled = bEnabled;
		if (!FunctionEnabled)
		{
			DisableImmersiveMode();
			return;
		}
		if (bReset)
		{
			Reset();
		}
		if (bShowCursor)
		{
			InputManager.Instance.SetShowCursor(value: true);
		}
	}

	public bool IsFunctionEnabled()
	{
		return FunctionEnabled;
	}

	private void OnInputControllerMainTypeChange(EInputControllerMainType last, EInputControllerMainType now)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentInputMainType != now)
		{
			CurrentInputMainType = now;
			UpdateInputBindings();
		}
	}

	private void UpdateInputBindings()
	{
		if (ImmersiveModeEnabled)
		{
			UnbindAllInputListeners();
			BindInputListeners();
		}
	}

	private void BindInputListeners()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		if ((int)CurrentInputMainType == 2)
		{
			EventSystem.Instance.Add(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnGamepadAnyKey));
			IsGamepadInputBound = true;
		}
		else if ((int)CurrentInputMainType == 3)
		{
			InputDistributeController.Instance.BindTouch(0, OnTouchInput);
			IsTouchInputBound = true;
		}
	}

	private void UnbindAllInputListeners()
	{
		if (IsGamepadInputBound)
		{
			EventSystem.Instance.Remove(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnGamepadAnyKey));
			IsGamepadInputBound = false;
		}
		if (IsTouchInputBound)
		{
			InputDistributeController.Instance.UnBindTouch(0, OnTouchInput);
			IsTouchInputBound = false;
		}
	}

	private void OnGamepadAnyKey(bool bPress, FKey key)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (bPress && UKismetInputLibrary.Key_IsGamepadKey(ref key))
		{
			string text = ((object)key.KeyName/*cast due to constrained. prefix*/).ToString();
			if (string.IsNullOrEmpty(text) || !GamepadIgnoreKeySet.Contains(text))
			{
				OnAnyInput();
			}
		}
	}

	private void OnTouchInput(string arg1, InputDistributeDefine.ITouchData arg2, InputIdentification arg3)
	{
		OnAnyInput();
	}

	private void OnAnyInput()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (ImmersiveModeEnabled && PauseReasonSet.Count <= 0)
		{
			if (!InputManager.Instance.GetImmersiveInputWakeState())
			{
				InputManager.Instance.SetShowCursor(value: true);
				MouseIdleTime = 0f;
				InputManager.Instance.SetImmersiveInputWakeState(CurrentInputMainType, isWake: true);
			}
			else
			{
				MouseIdleTime = 0f;
			}
		}
	}

	private bool HasAnyInput()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)CurrentInputMainType == 1)
		{
			if (!CheckMousePress())
			{
				return CheckMouseMove();
			}
			return true;
		}
		return false;
	}

	private bool CheckMouseMove()
	{
		float value = 0f;
		float value2 = 0f;
		Global.PlayerController.GetInputMouseDelta(ref value, ref value2);
		return Math.Abs(value) + Math.Abs(value2) > DeadZone;
	}
}
