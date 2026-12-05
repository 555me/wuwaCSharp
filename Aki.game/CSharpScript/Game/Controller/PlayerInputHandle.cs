using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Controller;

public class PlayerInputHandle
{
	private readonly Dictionary<int, Vector> TouchVectorMap = new Dictionary<int, Vector>();

	public bool IsPrintKeyName;

	public bool IsRecording;

	private CombinationActionHandle? CombinationActionHandle;

	private CombinationAxisHandle? CombinationAxisHandle;

	private readonly Dictionary<string, float> AlwaysTickAxisValueMap = new Dictionary<string, float>();

	private readonly Dictionary<string, float> OptimizeTickAxisValueMap = new Dictionary<string, float>();

	private readonly CustomKeyActionData CustomKeyActionData = new CustomKeyActionData();

	private bool LastShowMouseCursor;

	private bool LastFrameShowMouseCursor;

	private readonly List<string> BlockCheckKeyNameList = new List<string>();

	public void Initialize()
	{
		CombinationActionHandle = new CombinationActionHandle();
		CombinationAxisHandle = new CombinationAxisHandle();
		if (Info.Instance.AxisInputOptimize)
		{
			EventSystem.Instance.Add<bool>(EEventName.OnShowMouseCursor, OnShowMouseCursor);
		}
		EventSystem.Instance.Add(EEventName.MobileGamepadDisconnect, (Action)OnMobileGamepadDisconnect);
		EventSystem.Instance.Add<string>(EEventName.ClearAxisInputCache, OnClearAxisInputCache);
		EventSystem.Instance.Add(EEventName.DisableCustomInputData, (Delegate)new Action<string>(OnDisableCustomInputData));
		EventSystem.Instance.Add(EEventName.EnableCacheCustomInputData, (Delegate)new Action<string>(OnEnableCacheCustomInputData));
		EventSystem.Instance.Add(EEventName.EnableActionRecord, (Delegate)new Action<bool>(OnEnableActionRecord));
	}

	public void Clear()
	{
		CombinationActionHandle?.Clear();
		CombinationActionHandle = null;
		CombinationAxisHandle?.Clear();
		CombinationAxisHandle = null;
		AlwaysTickAxisValueMap.Clear();
		CustomKeyActionData.Clear();
		if (Info.Instance.AxisInputOptimize)
		{
			EventSystem.Instance.Remove(EEventName.OnShowMouseCursor, (Delegate)new Action<bool>(OnShowMouseCursor));
		}
		EventSystem.Instance.Remove(EEventName.MobileGamepadDisconnect, (Action)OnMobileGamepadDisconnect);
		EventSystem.Instance.Remove(EEventName.ClearAxisInputCache, (Delegate)new Action<string>(OnClearAxisInputCache));
		EventSystem.Instance.Remove(EEventName.DisableCustomInputData, (Delegate)new Action<string>(OnDisableCustomInputData));
		EventSystem.Instance.Remove(EEventName.EnableCacheCustomInputData, (Delegate)new Action<string>(OnEnableCacheCustomInputData));
		EventSystem.Instance.Remove(EEventName.EnableActionRecord, (Delegate)new Action<bool>(OnEnableActionRecord));
	}

	private void OnShowMouseCursor(bool value)
	{
		if (LastShowMouseCursor != value)
		{
			LastShowMouseCursor = value;
			if (value)
			{
				LastFrameShowMouseCursor = true;
			}
		}
	}

	private void OnMobileGamepadDisconnect()
	{
		Log.Instance.Info((ELogModule)248, (ELogAuthor)10, "手柄断开,清理输入缓存", default(ReadOnlySpan<(string, object)>));
		foreach (KeyValuePair<string, float> item in AlwaysTickAxisValueMap)
		{
			InputDistributeController.Instance.InputAxis(item.Key, 0f);
		}
		AlwaysTickAxisValueMap.Clear();
		foreach (KeyValuePair<string, float> item2 in OptimizeTickAxisValueMap)
		{
			InputDistributeController.Instance.InputAxis(item2.Key, 0f);
		}
		OptimizeTickAxisValueMap.Clear();
	}

	private void OnClearAxisInputCache(string axisName)
	{
		AlwaysTickAxisValueMap.Remove(axisName);
		OptimizeTickAxisValueMap.Remove(axisName);
		InputDistributeController.Instance.InputAxis(axisName, 0f, force: true);
	}

	public void Tick(float delta)
	{
		CombinationAxisHandle?.Tick(delta);
		if (!Info.Instance.AxisInputOptimize)
		{
			return;
		}
		if (LastFrameShowMouseCursor)
		{
			LastFrameShowMouseCursor = false;
			foreach (KeyValuePair<string, float> item in AlwaysTickAxisValueMap)
			{
				InputDistributeController.Instance.InputAxis(item.Key, 0f);
			}
			{
				foreach (KeyValuePair<string, float> item2 in OptimizeTickAxisValueMap)
				{
					InputDistributeController.Instance.InputAxis(item2.Key, 0f);
				}
				return;
			}
		}
		foreach (KeyValuePair<string, float> item3 in AlwaysTickAxisValueMap)
		{
			InputDistributeController.Instance.InputAxis(item3.Key, item3.Value);
		}
		if (!InputModel.GetOrCreateInstance().LastClearAxisValue)
		{
			return;
		}
		foreach (KeyValuePair<string, float> item4 in OptimizeTickAxisValueMap)
		{
			InputDistributeController.Instance.InputAxis(item4.Key, item4.Value, force: true);
		}
		InputModel.Instance.ResetLastTemporaryClearAxisValues();
	}

	public void InputAction(string actionName, bool bPress, FKey key)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = actionName == "通用交互" && Info.Instance.IsInGamepad();
		if (!CustomKeyActionData.IsActionEnable(actionName))
		{
			if (flag)
			{
				Log.Instance.Info((ELogModule)31, (ELogAuthor)17, "[破弱排查]1 通用交互被拦截: CustomKeyActionData.IsActionEnable为false", new ReadOnlySpan<(string, object)>(("bPress", (object)bPress)));
			}
			return;
		}
		string text = ((object)key.KeyName/*cast due to constrained. prefix*/).ToString();
		if (!CanInputActionOnMobilePlatform(text))
		{
			if (flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("bPress", bPress);
				buffer[1] = ("key", text);
				instance.Info((ELogModule)31, (ELogAuthor)17, "[破弱排查]2 通用交互被拦截: CanInputActionOnMobilePlatform为false", (ReadOnlySpan<(string, object)>)buffer);
			}
			return;
		}
		if (!IsInputActionSameAsInputType(text))
		{
			if (flag)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("bPress", bPress);
				buffer2[1] = ("key", text);
				instance2.Info((ELogModule)31, (ELogAuthor)17, "[破弱排查]2 通用交互被拦截: IsInputActionSameAsInputType为false(按键与当前输入设备类型不一致)", (ReadOnlySpan<(string, object)>)buffer2);
			}
			return;
		}
		if (IsRecording)
		{
			EventSystem.Instance.Emit<string, bool, FKey>(EEventName.CharInputAction, actionName, bPress, key);
		}
		if (!CheckCombinationAction(actionName) || IsKeyBlockedByCombination(text))
		{
			if (flag)
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
				buffer3[0] = ("bPress", bPress);
				buffer3[1] = ("key", text);
				buffer3[2] = ("CheckCombinationAction", CheckCombinationAction(actionName));
				buffer3[3] = ("IsKeyBlockedByCombination", IsKeyBlockedByCombination(text));
				instance3.Info((ELogModule)31, (ELogAuthor)17, "[破弱排查]3 通用交互被组合键拦截", (ReadOnlySpan<(string, object)>)buffer3);
			}
			HandleInputActionInCombinationAction(actionName, bPress);
		}
		else
		{
			if (flag)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("bPress", bPress);
				buffer4[1] = ("key", text);
				instance4.Info((ELogModule)31, (ELogAuthor)17, "[破弱排查]通用交互进入InputDistribute", (ReadOnlySpan<(string, object)>)buffer4);
			}
			InputDistributeController.Instance.InputAction(actionName, bPress);
		}
	}

	public void InputAxis(string axisName, float value, bool alwaysTick = false)
	{
		if (Info.Instance.IsMobileInputModel() && Info.Instance.IsInTouch())
		{
			return;
		}
		CombinationAxisHandle? combinationAxisHandle = CombinationAxisHandle;
		if (combinationAxisHandle == null || combinationAxisHandle.CheckCombinationAxis(axisName))
		{
			CombinationActionHandle? combinationActionHandle = CombinationActionHandle;
			if ((combinationActionHandle == null || combinationActionHandle.CheckCombinationActionByAxisName(axisName)) && !IsAxisBlockedByCombination(axisName))
			{
				if (Info.Instance.AxisInputOptimize)
				{
					if (alwaysTick)
					{
						AlwaysTickAxisValueMap[axisName] = value;
						return;
					}
					OptimizeTickAxisValueMap[axisName] = value;
					InputDistributeController.Instance.InputAxis(axisName, value);
				}
				else
				{
					InputDistributeController.Instance.InputAxis(axisName, value);
				}
				return;
			}
		}
		HandleInputAxisInCombinationAxis(axisName, value, alwaysTick);
	}

	public void TouchBegin(ETouchIndex touchIndex, FVector position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)touchIndex;
		Vector touchPosition = SetTouchVector(num, position);
		InputDistributeDefine.TouchData touchData = new InputDistributeDefine.TouchData
		{
			TouchType = InputDistributeDefine.ETouchType.TouchBegin,
			TouchId = num,
			TouchPosition = touchPosition
		};
		TouchFingerManager.Instance.StartTouch((EFingerIndex)num, position);
		LguiEventSystemManager.Instance.InputTouchTrigger(bTouchPress: true, num, position);
		InputDistributeController.Instance.InputTouch(num, touchData);
	}

	public void TouchEnd(ETouchIndex touchIndex, FVector position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)touchIndex;
		Vector touchPosition = SetTouchVector(num, position);
		InputDistributeDefine.TouchData touchData = new InputDistributeDefine.TouchData
		{
			TouchType = InputDistributeDefine.ETouchType.TouchEnd,
			TouchId = num,
			TouchPosition = touchPosition
		};
		TouchFingerManager.Instance.EndTouch((EFingerIndex)num);
		LguiEventSystemManager.Instance.InputTouchTrigger(bTouchPress: false, num, position);
		InputDistributeController.Instance.InputTouch(num, touchData);
	}

	public void TouchMove(ETouchIndex touchIndex, FVector position)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Expected I4, but got Unknown
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		int num = (int)touchIndex;
		Vector touchPosition = SetTouchVector(num, position);
		InputDistributeDefine.TouchData touchData = new InputDistributeDefine.TouchData
		{
			TouchType = InputDistributeDefine.ETouchType.TouchMove,
			TouchId = num,
			TouchPosition = touchPosition
		};
		TouchFingerManager.Instance.MoveTouch((EFingerIndex)num, position);
		LguiEventSystemManager.Instance.InputLguiTouchMove(num, position);
		InputDistributeController.Instance.InputTouch(num, touchData);
	}

	public void PressAnyKey(FKey key)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsMobileInputModel() || !Info.Instance.IsInTouch() || !PlatformModel.Instance.IsKeyFromGamepadKey(((object)key.KeyName/*cast due to constrained. prefix*/).ToString()))
		{
			string text = ((object)key.KeyName/*cast due to constrained. prefix*/).ToString();
			CombinationActionHandle?.PressAnyKey(text);
			CombinationAxisHandle?.PressAnyKey(text);
			TryInputCustomAction(text, bPress: true);
			if (IsPrintKeyName)
			{
				Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "按下按键", new ReadOnlySpan<(string, object)>(("KeyName", (object)text)));
			}
			InputDistributeController.Instance.InputKey(text, bPress: true);
			EventSystem.Instance.Emit<bool, FKey>(EEventName.OnInputAnyKey, p1: true, key);
		}
	}

	public void ReleaseAnyKey(FKey key)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.IsMobileInputModel() || !Info.Instance.IsInTouch() || !PlatformModel.Instance.IsKeyFromGamepadKey(((object)key.KeyName/*cast due to constrained. prefix*/).ToString()))
		{
			string text = ((object)key.KeyName/*cast due to constrained. prefix*/).ToString();
			CombinationActionHandle?.ReleaseAnyKey(text);
			CombinationAxisHandle?.ReleaseAnyKey(text);
			TryInputCustomAction(text, bPress: false);
			if (IsPrintKeyName)
			{
				Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "抬起按键", new ReadOnlySpan<(string, object)>(("KeyName", (object)text)));
			}
			InputDistributeController.Instance.InputKey(text, bPress: false);
			EventSystem.Instance.Emit<bool, FKey>(EEventName.OnInputAnyKey, p1: false, key);
		}
	}

	private void TryInputCustomAction(string keyName, bool bPress)
	{
		IReadOnlySet<string> customActionName = CustomKeyActionData.GetCustomActionName(keyName);
		if (customActionName == null || !CanInputActionOnMobilePlatform(keyName) || !IsInputActionSameAsInputType(keyName) || (bPress && IsKeyBlockedByCombination(keyName)))
		{
			return;
		}
		foreach (string item in customActionName)
		{
			if (!CheckCombinationAction(item) & bPress)
			{
				break;
			}
			InputDistributeController.Instance.InputAction(item, bPress);
		}
	}

	private void OnDisableCustomInputData(string reason)
	{
		CustomKeyActionData.DisableCustomInputData(reason);
	}

	private void OnEnableCacheCustomInputData(string reason)
	{
		CustomKeyActionData.EnableCustomInputData(reason);
	}

	private void OnEnableActionRecord(bool isRecording)
	{
		IsRecording = isRecording;
	}

	private bool CanInputActionOnMobilePlatform(string keyName)
	{
		if (Info.Instance.IsMobileInputModel())
		{
			if (InputSettings.Instance.IsKeyboardKey(keyName) || InputSettings.Instance.IsMouseButton(keyName))
			{
				return false;
			}
			if (Info.Instance.IsInTouch() && PlatformModel.Instance.IsKeyFromGamepadKey(keyName))
			{
				return false;
			}
			if (Info.Instance.IsInGamepad() && !PlatformModel.Instance.IsKeyFromGamepadKey(keyName))
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckCombinationAction(string actionName)
	{
		return CombinationActionHandle?.CheckCombinationAction(actionName) ?? true;
	}

	private bool IsKeyBlockedByCombination(string keyName)
	{
		if (!CombinationActionHandle.GetBlockInputKeySet().Contains(keyName))
		{
			return CombinationAxisHandle.GetBlockInputKeySet().Contains(keyName);
		}
		return true;
	}

	private bool IsAxisBlockedByCombination(string axisName)
	{
		IReadOnlySet<string> blockInputKeySet = CombinationActionHandle.GetBlockInputKeySet();
		IReadOnlySet<string> blockInputKeySet2 = CombinationAxisHandle.GetBlockInputKeySet();
		if (blockInputKeySet.Count <= 0 && blockInputKeySet2.Count <= 0)
		{
			return false;
		}
		InputAxisBinding axisBinding = InputSettingsManager.Instance.GetAxisBinding(axisName);
		if (axisBinding == null)
		{
			return false;
		}
		BlockCheckKeyNameList.Clear();
		axisBinding.GetKeyNameList(BlockCheckKeyNameList);
		foreach (string blockCheckKeyName in BlockCheckKeyNameList)
		{
			if (blockInputKeySet.Contains(blockCheckKeyName) || blockInputKeySet2.Contains(blockCheckKeyName))
			{
				return true;
			}
		}
		return false;
	}

	private void HandleInputActionInCombinationAction(string actionName, bool bPress)
	{
		if (!bPress && InputDistributeModel.Instance.IsActionInPress(actionName))
		{
			InputDistributeController.Instance.InputAction(actionName, bPress: false);
		}
	}

	private void HandleInputAxisInCombinationAxis(string axisName, float value, bool alwaysTick)
	{
		if (value == 0f || !InputDistributeModel.Instance.IsAxisInPress(axisName))
		{
			return;
		}
		if (Info.Instance.AxisInputOptimize)
		{
			if (alwaysTick)
			{
				AlwaysTickAxisValueMap[axisName] = 0f;
				return;
			}
			OptimizeTickAxisValueMap[axisName] = 0f;
			InputDistributeController.Instance.InputAxis(axisName, 0f);
		}
		else
		{
			InputDistributeController.Instance.InputAxis(axisName, 0f);
		}
	}

	private Vector? GetTouchVector(int touchId)
	{
		if (!TouchVectorMap.TryGetValue(touchId, out Vector value))
		{
			return null;
		}
		return value;
	}

	private Vector SetTouchVector(int touchId, FVector ueVector)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Vector touchVector = GetTouchVector(touchId);
		if (touchVector != null)
		{
			touchVector.Set((double)ueVector.X, (double)ueVector.Y, (double)ueVector.Z);
			return touchVector;
		}
		return NewTouchVector(touchId, ueVector);
	}

	private Vector NewTouchVector(int touchId, FVector ueVector)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		Vector val = Vector.Create((IVector)(object)ueVector);
		TouchVectorMap[touchId] = val;
		return val;
	}

	private bool IsInputActionSameAsInputType(string keyName)
	{
		if (Info.Instance.IsGmLockGamepad)
		{
			return true;
		}
		if (Info.Instance.IsInGamepad() && InputSettings.Instance.IsKeyboardKey(keyName))
		{
			return false;
		}
		if (Info.Instance.IsInKeyBoard() && InputSettings.Instance.IsGamepadKey(keyName))
		{
			return false;
		}
		return true;
	}

	public void SetCustomAction(string keyName, string actionName)
	{
		CustomKeyActionData.SetCustomAction(keyName, actionName);
	}

	public void ResetAllCustomAction(string keyName)
	{
		TryInputCustomAction(keyName, bPress: false);
		CustomKeyActionData.ResetAllCustomAction(keyName);
	}

	public void ResetCustomAction(string keyName, string actionName)
	{
		CustomKeyActionData.ResetCustomAction(keyName, actionName);
	}

	public List<string>? GetCurrentPlatformCustomActionKeyNameList(string actionName)
	{
		return CustomKeyActionData.GetCurrentPlatformCustomActionKeyNameList(actionName);
	}

	public void SetActionEnable(string actionName, bool bEnable)
	{
		CustomKeyActionData.SetActionEnable(actionName, bEnable);
	}
}
