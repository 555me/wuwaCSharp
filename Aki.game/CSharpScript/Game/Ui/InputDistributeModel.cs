using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Input.BattleInputData;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.LevelGamePlay.Common;

namespace CSharpScript.Game.Ui;

[Model(0)]
public class InputDistributeModel : ModelBase
{
	private const float EMIT_EVENT_AXIS_DELTA = 0.05f;

	private List<InputDistributeTag> InputDistributeTags = new List<InputDistributeTag>();

	private List<InputDistributeTag> LastInputDistributeTags = new List<InputDistributeTag>();

	private readonly HashSet<string> LimitInputDistributeActionSet = new HashSet<string>();

	private readonly List<InputDistributeSetup> InputDistributeSetups = new List<InputDistributeSetup>();

	private readonly Dictionary<string, InputDistributeTag> InputDistributeTagMap = new Dictionary<string, InputDistributeTag>();

	private readonly Dictionary<string, InputDistributeDelay> InputDistributeDelayMap = new Dictionary<string, InputDistributeDelay>();

	private readonly Dictionary<string, InputKeyHandle> InputKeyHandleMap = new Dictionary<string, InputKeyHandle>();

	private readonly Dictionary<string, InputActionHandle> InputActionHandleMap = new Dictionary<string, InputActionHandle>();

	private readonly Dictionary<string, InputAxisHandle> InputAxisHandleMap = new Dictionary<string, InputAxisHandle>();

	private readonly Dictionary<int, InputTouchHandle> InputTouchHandleMap = new Dictionary<int, InputTouchHandle>();

	private readonly HashSet<EUiViewName> NotAllowFightInputViewNameSet = new HashSet<EUiViewName>();

	private string? CurrentActionName;

	private string? CurrentAxisName;

	private readonly Dictionary<string, HashSet<TInputTagChangedCallback>> TagChangedCallbacks = new Dictionary<string, HashSet<TInputTagChangedCallback>>();

	private float LastAxisValue;

	private bool PreventIgnoredActionEnabled;

	private readonly HashSet<string> PreventIgnoredActionSet = new HashSet<string>();

	private static InputDistributeModel? _Instance;

	internal IReadOnlySet<string>? ProtectedHeldActions { get; set; }

	public static InputDistributeModel Instance => _Instance;

	protected override bool OnInit()
	{
		InitializeInputDistributeTags();
		InitializeActionHandles();
		InitializeAxisHandles();
		InitializeTouchHandles();
		InitializeKeyHandles();
		InitializeInputDistributeSetup();
		SetInputDistributeTag("FightInputRoot");
		return true;
	}

	protected override bool OnClear()
	{
		ProtectedHeldActions = null;
		ClearAllNotAllowFightInputViewNames();
		InputDistributeTagMap.Clear();
		InputDistributeSetups.Clear();
		foreach (InputActionHandle value in InputActionHandleMap.Values)
		{
			value.Reset();
		}
		InputActionHandleMap.Clear();
		foreach (InputAxisHandle value2 in InputAxisHandleMap.Values)
		{
			value2.Reset();
		}
		InputAxisHandleMap.Clear();
		foreach (InputKeyHandle value3 in InputKeyHandleMap.Values)
		{
			value3.Reset();
		}
		InputKeyHandleMap.Clear();
		TagChangedCallbacks.Clear();
		return true;
	}

	private void InitializeInputDistributeSetup()
	{
		Type[] inputDistributeSetups = InputDistributeSetupDefine.inputDistributeSetups;
		for (int i = 0; i < inputDistributeSetups.Length; i++)
		{
			object obj = Activator.CreateInstance(inputDistributeSetups[i]);
			InputDistributeSetups.Add((InputDistributeSetup)obj);
		}
	}

	public void RefreshInputDistributeTag()
	{
		using List<InputDistributeSetup>.Enumerator enumerator = InputDistributeSetups.GetEnumerator();
		while (enumerator.MoveNext() && !enumerator.Current.OnRefresh())
		{
		}
	}

	private void InitializeActionHandles()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ActionMapping> allActionMappingConfig = InputSettingsConfig.Instance.GetAllActionMappingConfig();
		if (allActionMappingConfig != null)
		{
			foreach (ActionMapping item in allActionMappingConfig)
			{
				ActionMapping current = item;
				NewInputActionHandle(current.ActionName, current.InputTag);
			}
		}
		IReadOnlyList<CombinationAction> allCombinationActionConfig = InputSettingsConfig.Instance.GetAllCombinationActionConfig();
		if (allCombinationActionConfig == null)
		{
			return;
		}
		foreach (CombinationAction item2 in allCombinationActionConfig)
		{
			CombinationAction current2 = item2;
			NewInputActionHandle(current2.ActionName, current2.InputTag);
		}
	}

	private void InitializeAxisHandles()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AxisMapping> allAxisMappingConfig = InputSettingsConfig.Instance.GetAllAxisMappingConfig();
		if (allAxisMappingConfig != null)
		{
			foreach (AxisMapping item in allAxisMappingConfig)
			{
				AxisMapping current = item;
				NewInputAxisHandle(current.AxisName, current.InputTag);
			}
		}
		IReadOnlyList<CombinationAxis> allCombinationAxisConfig = InputSettingsConfig.Instance.GetAllCombinationAxisConfig();
		if (allCombinationAxisConfig == null)
		{
			return;
		}
		foreach (CombinationAxis item2 in allCombinationAxisConfig)
		{
			CombinationAxis current2 = item2;
			NewInputAxisHandle(current2.AxisName, current2.InputTag);
		}
	}

	private void InitializeTouchHandles()
	{
		foreach (KeyValuePair<int, string> item in InputDistributeDefine.touchTagMap)
		{
			int key = item.Key;
			string value = item.Value;
			NewInputTouchHandle(key, value);
		}
	}

	private void InitializeKeyHandles()
	{
		foreach (KeyValuePair<string, string> item in InputDistributeDefine.keyTagMap)
		{
			string key = item.Key;
			string value = item.Value;
			NewInputKeyHandle(key, value);
		}
	}

	public bool IsActionInPress(string actionName)
	{
		return GetInputActionHandle(actionName)?.GetIsPress() ?? false;
	}

	public bool IsAxisInPress(string axisName)
	{
		InputAxisHandle inputAxisHandle = GetInputAxisHandle(axisName);
		if (inputAxisHandle != null)
		{
			return inputAxisHandle.GetCacheAxisValue() != 0f;
		}
		return false;
	}

	public bool HasAxisBind(string axisName)
	{
		return GetInputAxisHandle(axisName)?.HasCallback() ?? false;
	}

	public bool HasActionBind(string actionName)
	{
		return GetInputActionHandle(actionName)?.HasCallback() ?? false;
	}

	public bool IsActionRespondable(string actionName)
	{
		InputActionHandle inputActionHandle = GetInputActionHandle(actionName);
		if (inputActionHandle == null)
		{
			return false;
		}
		BattleInputData battleInputData = InputModel.Instance?.GetCurrentInputData();
		if (battleInputData != null && !battleInputData.CheckActionInAllowFightActionNameList(actionName, inputActionHandle))
		{
			return false;
		}
		string inputDistributeTag = inputActionHandle.GetInputDistributeTag();
		if (!string.IsNullOrEmpty(inputDistributeTag) && !IsTagMatchAnyCurrentInputTag(inputDistributeTag))
		{
			return inputActionHandle.HasIgnoreLimit();
		}
		if (!CheckFightActionInputAllow(actionName, inputDistributeTag))
		{
			return false;
		}
		return true;
	}

	public bool InputAction(string actionName, bool bPress)
	{
		IReadOnlySet<string> protectedHeldActions = ProtectedHeldActions;
		if (protectedHeldActions != null && protectedHeldActions.Count > 0)
		{
			EInputAction? eInputAction = InputModel.Instance?.GetCurrentInputData()?.GetAction(actionName);
			if (protectedHeldActions.Contains(actionName) || (eInputAction.HasValue && protectedHeldActions.Contains(eInputAction.Value.Name)))
			{
				return false;
			}
		}
		return DispatchInputAction(actionName, bPress);
	}

	internal bool DispatchInputAction(string actionName, bool bPress)
	{
		InputActionHandle inputActionHandle = GetInputActionHandle(actionName);
		if (inputActionHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "输入Action时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
			return false;
		}
		bool flag = actionName == "通用交互" && Info.Instance.IsInGamepad();
		BattleInputData battleInputData = InputModel.Instance?.GetCurrentInputData();
		if (battleInputData != null && !battleInputData.CheckActionInAllowFightActionNameList(actionName, inputActionHandle))
		{
			if (flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("bPress", bPress);
				buffer[1] = ("inputData", battleInputData.GetType().Name);
				instance.Info((ELogModule)31, (ELogAuthor)17, "[破弱排查]4 通用交互被拦截: CheckActionInAllowFightActionNameList为false", (ReadOnlySpan<(string, object)>)buffer);
			}
			return false;
		}
		inputActionHandle.SetIsPress(bPress);
		if (Array.IndexOf(InputDistributeDelay.delayInput, actionName) >= 0)
		{
			InputDistributeDelay value = null;
			if (!InputDistributeDelayMap.ContainsKey(actionName))
			{
				value = new InputDistributeDelay();
				InputDistributeDelayMap[actionName] = value;
			}
			else
			{
				InputDistributeDelayMap.TryGetValue(actionName, out value);
			}
			if (value.CheckCondition(actionName, bPress))
			{
				value.StartDelay(LevelGamePlayConfig.Instance.InteractInputCacheTime, bPress);
			}
		}
		if (HasActionLimitSet())
		{
			if (!IsActionInLimitSet(actionName))
			{
				if (flag)
				{
					Log.Instance.Info((ELogModule)31, (ELogAuthor)17, "[破弱排查]5 通用交互被拦截: 存在引导限制ActionLimitSet且不包含通用交互", new ReadOnlySpan<(string, object)>(("bPress", (object)bPress)));
				}
				EventSystem.Instance.Emit(EEventName.GuideLimitActionInput, actionName, bPress);
				return false;
			}
		}
		else
		{
			string inputDistributeTag = inputActionHandle.GetInputDistributeTag();
			if (!string.IsNullOrEmpty(inputDistributeTag) && !IsTagMatchAnyCurrentInputTag(inputDistributeTag))
			{
				if (flag)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("bPress", bPress);
					buffer2[1] = ("actionTag", inputDistributeTag);
					instance2.Info((ELogModule)31, (ELogAuthor)17, "[破弱排查]6 通用交互被拦截: 输入分发Tag不匹配", (ReadOnlySpan<(string, object)>)buffer2);
				}
				if (!bPress)
				{
					inputActionHandle.TryReleaseActionIfLimitInputDistributeTag();
				}
				inputActionHandle.InputActionIgnoreLimit(bPress);
				return false;
			}
			if (!CheckFightActionInputAllow(actionName, inputDistributeTag))
			{
				if (flag)
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("bPress", bPress);
					buffer3[1] = ("actionTag", inputDistributeTag);
					instance3.Info((ELogModule)31, (ELogAuthor)17, "[破弱排查]7 通用交互被拦截: CheckFightActionInputAllow为false(与导航界面快捷键冲突)", (ReadOnlySpan<(string, object)>)buffer3);
				}
				return false;
			}
		}
		if (flag)
		{
			Log instance4 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("bPress", bPress);
			buffer4[1] = ("hasCallback", inputActionHandle.HasCallback());
			instance4.Info((ELogModule)31, (ELogAuthor)17, "[破弱排查]通用交互分发给回调", (ReadOnlySpan<(string, object)>)buffer4);
		}
		inputActionHandle.InputAction(bPress);
		inputActionHandle.InputActionIgnoreLimit(bPress);
		if (bPress)
		{
			CurrentActionName = actionName;
		}
		else if (CurrentActionName != null)
		{
			CurrentActionName = null;
		}
		EventSystem.Instance.Emit(EEventName.OnInputChangeForCond);
		return true;
	}

	private bool CheckFightActionInputAllow(string actionName, string? tag)
	{
		InputDistributeTag inputDistributeTag = GetInputDistributeTag(tag);
		if (inputDistributeTag == null)
		{
			return true;
		}
		if (inputDistributeTag.MatchTag("UiInputRoot.MouseInputTag") || inputDistributeTag.MatchTag("UiInputRoot.Navigation"))
		{
			return true;
		}
		UiNavigationModel instance = UiNavigationModel.Instance;
		if (instance == null)
		{
			return true;
		}
		return !instance.CheckActionNameListInNavigation(actionName);
	}

	private bool CheckFightAxisInputAllow(string axisName, string? tag)
	{
		InputDistributeTag inputDistributeTag = GetInputDistributeTag(tag);
		if (inputDistributeTag == null)
		{
			return true;
		}
		if (inputDistributeTag.MatchTag("UiInputRoot.MouseInputTag") || inputDistributeTag.MatchTag("UiInputRoot.Navigation"))
		{
			return true;
		}
		UiNavigationModel instance = UiNavigationModel.Instance;
		if (instance == null)
		{
			return true;
		}
		return !instance.CheckAxisNameListInNavigation(axisName);
	}

	public string? GetCurrentActionName()
	{
		return CurrentActionName;
	}

	public void InputCacheAxisValue(string axisName, float value)
	{
		GetInputAxisHandle(axisName)?.InputCacheAxisValue(value);
	}

	public void InputAxis(string axisName, float value, bool force = false)
	{
		InputAxisHandle inputAxisHandle = GetInputAxisHandle(axisName);
		if (inputAxisHandle == null)
		{
			return;
		}
		BattleInputData battleInputData = InputModel.Instance?.GetCurrentInputData();
		if (battleInputData != null && !battleInputData.CheckAxisInAllowFightAxisNameList(axisName, inputAxisHandle))
		{
			return;
		}
		if (HasActionLimitSet())
		{
			if (!IsActionInLimitSet(axisName))
			{
				if (Info.Instance.AxisInputOptimize && ((inputAxisHandle.GetCacheAxisValue() != 0f) | force))
				{
					inputAxisHandle.InputAxis(0f);
					inputAxisHandle.InputAxisIgnoreLimit(0f);
				}
				else
				{
					inputAxisHandle.InputAxisIgnoreLimit(value);
				}
				return;
			}
		}
		else
		{
			string inputDistributeTag = inputAxisHandle.GetInputDistributeTag();
			if (!string.IsNullOrEmpty(inputDistributeTag) && !IsTagMatchAnyCurrentInputTag(inputDistributeTag))
			{
				if (Info.Instance.AxisInputOptimize && ((inputAxisHandle.GetCacheAxisValue() != 0f) | force))
				{
					inputAxisHandle.InputAxis(0f);
					inputAxisHandle.InputAxisIgnoreLimit(0f);
				}
				else
				{
					inputAxisHandle.InputAxisIgnoreLimit(value);
				}
				return;
			}
			if (!CheckFightAxisInputAllow(axisName, inputDistributeTag))
			{
				if (Info.Instance.AxisInputOptimize && ((inputAxisHandle.GetCacheAxisValue() != 0f) | force))
				{
					inputAxisHandle.InputAxis(0f);
					inputAxisHandle.InputAxisIgnoreLimit(0f);
				}
				else
				{
					inputAxisHandle.InputAxisIgnoreLimit(value);
				}
				return;
			}
		}
		inputAxisHandle.InputAxis(value);
		inputAxisHandle.InputAxisIgnoreLimit(value);
		EmitAxisEventForCond(axisName, value);
		if (Math.Abs(value) > 0f)
		{
			CurrentAxisName = axisName;
		}
		else if (CurrentAxisName != null)
		{
			CurrentAxisName = null;
		}
	}

	private void EmitAxisEventForCond(string axisName, float value)
	{
		if (CurrentActionName != axisName)
		{
			LastAxisValue = 0f;
		}
		if (Math.Abs(value) != 0f && Math.Abs(value - LastAxisValue) > 0.05f)
		{
			CurrentActionName = axisName;
			EventSystem.Instance.Emit(EEventName.OnInputChangeForCond);
			LastAxisValue = value;
		}
	}

	public string? GetCurrentAxisName()
	{
		return CurrentAxisName;
	}

	public void InputTouch(int touchId, InputDistributeDefine.ITouchData touchData)
	{
		InputTouchHandle inputTouchHandle = GetInputTouchHandle(touchId);
		if (inputTouchHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "输入Action时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("touchId", (object)touchId)));
			return;
		}
		string inputDistributeTag = inputTouchHandle.GetInputDistributeTag();
		if (inputDistributeTag == null || IsTagMatchAnyCurrentInputTag(inputDistributeTag))
		{
			inputTouchHandle.InputTouch(touchData);
		}
	}

	public void BindAction(string actionName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputActionHandle inputActionHandle = GetInputActionHandle(actionName);
		if (inputActionHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "绑定Action回调时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
		}
		else
		{
			inputActionHandle.BindAction(actionCallback);
		}
	}

	public void ExecuteDelayInputAction(string actionName)
	{
		InputActionHandle inputActionHandle = GetInputActionHandle(actionName);
		if (inputActionHandle != null && InputDistributeDelayMap.ContainsKey(actionName))
		{
			InputDistributeDelayMap.TryGetValue(actionName, out InputDistributeDelay value);
			if (value.IsInputActive(bPress: false))
			{
				inputActionHandle.InputAction(bPress: false);
			}
		}
	}

	public void BindActions(IReadOnlyList<string> actionNames, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		foreach (string actionName in actionNames)
		{
			BindAction(actionName, actionCallback);
		}
	}

	public void UnBindAction(string actionName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputActionHandle inputActionHandle = GetInputActionHandle(actionName);
		if (inputActionHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "取消绑定Action回调时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
		}
		else
		{
			inputActionHandle.UnBindAction(actionCallback);
		}
	}

	public void UnBindActions(IReadOnlyList<string> actionNames, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		foreach (string actionName in actionNames)
		{
			UnBindAction(actionName, actionCallback);
		}
	}

	public void BindActionIgnoreLimit(string actionName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputActionHandle inputActionHandle = GetInputActionHandle(actionName);
		if (inputActionHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "绑定Action回调时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
		}
		else
		{
			inputActionHandle.BindActionIgnoreLimit(actionCallback);
		}
	}

	public void UnBindActionIgnoreLimit(string actionName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputActionHandle inputActionHandle = GetInputActionHandle(actionName);
		if (inputActionHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "取消绑定Action回调时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
		}
		else
		{
			inputActionHandle.UnBindActionIgnoreLimit(actionCallback);
		}
	}

	public void PreventIgnoredActionRelease(bool enable, string key)
	{
		if (enable)
		{
			PreventIgnoredActionSet.Add(key);
		}
		else
		{
			PreventIgnoredActionSet.Remove(key);
		}
		PreventIgnoredActionEnabled = PreventIgnoredActionSet.Count > 0;
	}

	public bool IsPreventIgnoredAction(string actionName)
	{
		if (!PreventIgnoredActionEnabled)
		{
			return false;
		}
		return GetInputActionHandle(actionName)?.HasIgnoreLimit() ?? false;
	}

	private InputActionHandle NewInputActionHandle(string actionName, string inputDistributeTag)
	{
		InputActionHandleMap.TryGetValue(actionName, out InputActionHandle value);
		if (value != null)
		{
			return value;
		}
		value = new InputActionHandle(inputDistributeTag, actionName);
		InputActionHandleMap[actionName] = value;
		return value;
	}

	private InputActionHandle? GetInputActionHandle(string actionName)
	{
		InputActionHandleMap.TryGetValue(actionName, out InputActionHandle value);
		return value;
	}

	public void BindAxis(string axisName, TInputHandle<float> axisCallback)
	{
		InputAxisHandle inputAxisHandle = GetInputAxisHandle(axisName);
		if (inputAxisHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "绑定Axis回调时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("axisName", (object)axisName)));
		}
		else
		{
			inputAxisHandle.BindAxis(axisCallback);
		}
	}

	public void BindAxes(IReadOnlyList<string> axisNames, TInputHandle<float> axisCallback)
	{
		foreach (string axisName in axisNames)
		{
			BindAxis(axisName, axisCallback);
		}
	}

	public float GetAxisValue(string axisName)
	{
		return GetInputAxisHandle(axisName)?.GetCacheAxisValue() ?? 0f;
	}

	public void UnBindAxis(string axisName, TInputHandle<float> axisCallback)
	{
		InputAxisHandle inputAxisHandle = GetInputAxisHandle(axisName);
		if (inputAxisHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "取消绑定Action回调时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("axisName", (object)axisName)));
		}
		else
		{
			inputAxisHandle.UnBindAxis(axisCallback);
		}
	}

	public void UnBindAxes(IReadOnlyList<string> axisNames, TInputHandle<float> axisCallback)
	{
		foreach (string axisName in axisNames)
		{
			UnBindAxis(axisName, axisCallback);
		}
	}

	public void BindAxisIgnoreLimit(string axisName, TInputHandle<float> axisCallback)
	{
		InputAxisHandle inputAxisHandle = GetInputAxisHandle(axisName);
		if (inputAxisHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "绑定Axis回调时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("axisName", (object)axisName)));
		}
		else
		{
			inputAxisHandle.BindAxisIgnoreLimit(axisCallback);
		}
	}

	public void UnBindAxisIgnoreLimit(string axisName, TInputHandle<float> axisCallback)
	{
		InputAxisHandle inputAxisHandle = GetInputAxisHandle(axisName);
		if (inputAxisHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "取消绑定Axis回调时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("axisName", (object)axisName)));
		}
		else
		{
			inputAxisHandle.UnBindAxisIgnoreLimit(axisCallback);
		}
	}

	public bool IsAxisRespondable(string axisName)
	{
		InputAxisHandle inputAxisHandle = GetInputAxisHandle(axisName);
		if (inputAxisHandle == null || !inputAxisHandle.HasCallback())
		{
			return false;
		}
		string inputDistributeTag = inputAxisHandle.GetInputDistributeTag();
		if (!string.IsNullOrEmpty(inputDistributeTag))
		{
			return IsTagMatchAnyCurrentInputTag(inputDistributeTag);
		}
		return true;
	}

	public void BindTouch(int touchId, TInputHandle<InputDistributeDefine.ITouchData> touchCallback)
	{
		InputTouchHandle inputTouchHandle = GetInputTouchHandle(touchId);
		if (inputTouchHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "绑定Touch回调时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("axisName", (object)touchId)));
		}
		else
		{
			inputTouchHandle.BindTouch(touchCallback);
		}
	}

	public void BindTouches(int[] touchIdList, TInputHandle<InputDistributeDefine.ITouchData> touchCallback)
	{
		foreach (int touchId in touchIdList)
		{
			BindTouch(touchId, touchCallback);
		}
	}

	public void UnBindTouch(int touchId, TInputHandle<InputDistributeDefine.ITouchData> touchCallback)
	{
		InputTouchHandle inputTouchHandle = GetInputTouchHandle(touchId);
		if (inputTouchHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "取消绑定Touch回调时，没有对应的ActionHandle", new ReadOnlySpan<(string, object)>(("axisName", (object)touchId)));
		}
		else
		{
			inputTouchHandle.UnBindTouch(touchCallback);
		}
	}

	public void UnBindTouches(IReadOnlyList<int> touchIdList, TInputHandle<InputDistributeDefine.ITouchData> touchCallback)
	{
		foreach (int touchId in touchIdList)
		{
			UnBindTouch(touchId, touchCallback);
		}
	}

	private InputAxisHandle NewInputAxisHandle(string actionName, string inputDistributeTag)
	{
		InputAxisHandleMap.TryGetValue(actionName, out InputAxisHandle value);
		if (value != null)
		{
			return value;
		}
		value = new InputAxisHandle(inputDistributeTag, actionName);
		InputAxisHandleMap[actionName] = value;
		return value;
	}

	private InputAxisHandle? GetInputAxisHandle(string actionName)
	{
		InputAxisHandleMap.TryGetValue(actionName, out InputAxisHandle value);
		return value;
	}

	private InputTouchHandle NewInputTouchHandle(int touchId, string inputDistributeTag)
	{
		InputTouchHandle inputTouchHandle = new InputTouchHandle(inputDistributeTag, touchId.ToString());
		InputTouchHandleMap[touchId] = inputTouchHandle;
		return inputTouchHandle;
	}

	private InputTouchHandle? GetInputTouchHandle(int touchId)
	{
		InputTouchHandleMap.TryGetValue(touchId, out InputTouchHandle value);
		return value;
	}

	private InputKeyHandle NewInputKeyHandle(string keyName, string inputDistributeTag)
	{
		InputKeyHandle inputKeyHandle = new InputKeyHandle(inputDistributeTag, keyName);
		InputKeyHandleMap[keyName] = inputKeyHandle;
		return inputKeyHandle;
	}

	private InputKeyHandle? GetInputKeyHandle(string keyName)
	{
		InputKeyHandleMap.TryGetValue(keyName, out InputKeyHandle value);
		return value;
	}

	public void BindKey(string keyName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputKeyHandle inputKeyHandle = GetInputKeyHandle(keyName);
		if (inputKeyHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "绑定Key回调时，没有对应的KeyHandle", new ReadOnlySpan<(string, object)>(("keyName", (object)keyName)));
		}
		else
		{
			inputKeyHandle.BindAction(actionCallback);
		}
	}

	public void UnBindKey(string keyName, TInputHandle<InputDistributeDefine.EActionType> actionCallback)
	{
		InputKeyHandle inputKeyHandle = GetInputKeyHandle(keyName);
		if (inputKeyHandle == null)
		{
			Log.Instance.Warn((ELogModule)31, (ELogAuthor)10, "取消绑定Key回调时，没有对应的KeyHandle", new ReadOnlySpan<(string, object)>(("keyName", (object)keyName)));
		}
		else
		{
			inputKeyHandle.UnBindAction(actionCallback);
		}
	}

	public void InputKey(string keyName, bool bPress)
	{
		InputKeyHandle inputKeyHandle = GetInputKeyHandle(keyName);
		if (inputKeyHandle != null)
		{
			string inputDistributeTag = inputKeyHandle.GetInputDistributeTag();
			if (inputDistributeTag == null || IsTagMatchAnyCurrentInputTag(inputDistributeTag))
			{
				inputKeyHandle.InputKey(bPress);
			}
		}
	}

	public bool HasAnyNotAllowFightInputViewIsOpen()
	{
		return NotAllowFightInputViewNameSet.Count > 0;
	}

	public bool HasNotAllowFightInputViewIsOpen(EUiViewName uiViewName)
	{
		return NotAllowFightInputViewNameSet.Contains(uiViewName);
	}

	public void AddNotAllowFightInputViewName(EUiViewName uiViewName)
	{
		NotAllowFightInputViewNameSet.Add(uiViewName);
	}

	public void RemoveNotAllowFightInputViewName(EUiViewName uiViewName)
	{
		NotAllowFightInputViewNameSet.Remove(uiViewName);
	}

	public void ClearAllNotAllowFightInputViewNames()
	{
		NotAllowFightInputViewNameSet.Clear();
	}

	public HashSet<EUiViewName> GetNotAllowFightInputViewNameSet()
	{
		return NotAllowFightInputViewNameSet;
	}

	private void InitializeInputDistributeTags()
	{
		foreach (var item3 in InputDistributeDefine.InitializeInputDistributeTagDefine)
		{
			string item = item3.Tag;
			string item2 = item3.ParentTag;
			InputDistributeTag inputDistributeTag = GetInputDistributeTag(item2);
			NewInputDistributeTag(item, inputDistributeTag);
		}
	}

	private InputDistributeTag NewInputDistributeTag(string tag, InputDistributeTag? parentTag = null)
	{
		InputDistributeTag inputDistributeTag = new InputDistributeTag(tag, parentTag);
		InputDistributeTagMap[tag] = inputDistributeTag;
		return inputDistributeTag;
	}

	public InputDistributeTag? GetInputDistributeTag(string? tag)
	{
		if (tag == null)
		{
			return null;
		}
		InputDistributeTagMap.TryGetValue(tag, out InputDistributeTag value);
		return value;
	}

	public bool MatchTag(string tag, InputDistributeTag inputDistributeTag, bool bExactMatch = false)
	{
		InputDistributeTag inputDistributeTag2 = GetInputDistributeTag(tag);
		if (inputDistributeTag == null)
		{
			return false;
		}
		return inputDistributeTag2.MatchTag(inputDistributeTag.TagName, bExactMatch);
	}

	public bool IsTagMatchAnyCurrentInputTag(string tag, bool bExactMatch = false)
	{
		return IsTagMatchAnyInputDistributeTags(tag, InputDistributeTags, bExactMatch);
	}

	public bool IsAnyInputDistributeTagsMatchTag(List<InputDistributeTag> inputDistributeTags, string tag, bool bExactMatch = false)
	{
		foreach (InputDistributeTag inputDistributeTag in inputDistributeTags)
		{
			if (inputDistributeTag.MatchTag(tag, bExactMatch))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsTagMatchAnyInputDistributeTags(string tag, List<InputDistributeTag> inputDistributeTags, bool bExactMatch = false)
	{
		InputDistributeTag inputDistributeTag = GetInputDistributeTag(tag);
		if (inputDistributeTag != null)
		{
			foreach (InputDistributeTag inputDistributeTag2 in inputDistributeTags)
			{
				if (inputDistributeTag.MatchTag(inputDistributeTag2.TagName, bExactMatch))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsTagMatchInputDistributeTags(string tag, string[] inputDistributeTags, bool bExactMatch = false)
	{
		InputDistributeTag inputDistributeTag = GetInputDistributeTag(tag);
		if (inputDistributeTag == null)
		{
			return false;
		}
		foreach (string tag2 in inputDistributeTags)
		{
			if (inputDistributeTag.MatchTag(tag2, bExactMatch))
			{
				return true;
			}
		}
		return false;
	}

	public void AddToLimitInputDistributeActions(string actionName)
	{
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]设置输入分发限制Action", new ReadOnlySpan<(string, object)>(("actionName", (object)actionName)));
		LimitInputDistributeActionSet.Add(actionName);
	}

	public void ClearLimitInputDistributeActions()
	{
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]清除输入分发限制Action", default(ReadOnlySpan<(string, object)>));
		LimitInputDistributeActionSet.Clear();
	}

	public bool HasActionLimitSet()
	{
		return LimitInputDistributeActionSet.Count > 0;
	}

	public bool IsActionInLimitSet(string actionName)
	{
		return LimitInputDistributeActionSet.Contains(actionName);
	}

	public void AddInputDistributeTag(string tagName)
	{
		if (AddInputDistributeTagInternal(tagName))
		{
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]添加输入分发Tag", new ReadOnlySpan<(string, object)>(("tagName", (object)tagName)));
			EventSystem.Instance.Emit(EEventName.OnInputDistributeTagChanged, (IReadOnlyList<InputDistributeTag>)InputDistributeTags);
			OnInputDistributeTagChanged();
		}
	}

	private bool AddInputDistributeTagInternal(string tagName)
	{
		InputDistributeTag inputDistributeTag = GetInputDistributeTag(tagName);
		if (inputDistributeTag == null)
		{
			return false;
		}
		InputDistributeTags.Add(inputDistributeTag);
		return true;
	}

	public void SetInputDistributeTag(string tagName)
	{
		InputDistributeTag inputDistributeTag = GetInputDistributeTag(tagName);
		if (inputDistributeTag != null)
		{
			InputDistributeTags = new List<InputDistributeTag> { inputDistributeTag };
			Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]设置输入分发Tag", new ReadOnlySpan<(string, object)>(("tagName", (object)tagName)));
			EventSystem.Instance.Emit(EEventName.OnInputDistributeTagChanged, (IReadOnlyList<InputDistributeTag>)InputDistributeTags);
			OnInputDistributeTagChanged();
		}
	}

	public void SetInputDistributeTags(IList<string> tagNames)
	{
		ClearInputDistributeTag();
		foreach (string tagName in tagNames)
		{
			AddInputDistributeTagInternal(tagName);
		}
		Log.Instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]设置输入分发Tag", new ReadOnlySpan<(string, object)>(("tagNames", (object)tagNames)));
		EventSystem.Instance.Emit(EEventName.OnInputDistributeTagChanged, (IReadOnlyList<InputDistributeTag>)InputDistributeTags);
		OnInputDistributeTagChanged();
	}

	public void RemoveInputDistributeTag(string tagName, bool bRemoveChild = false)
	{
		InputDistributeTag inputDistributeTag = GetInputDistributeTag(tagName);
		if (inputDistributeTag == null)
		{
			return;
		}
		if (bRemoveChild)
		{
			List<InputDistributeTag> list = new List<InputDistributeTag>();
			foreach (InputDistributeTag inputDistributeTag2 in InputDistributeTags)
			{
				if (inputDistributeTag2.MatchTag(inputDistributeTag.TagName))
				{
					list.Add(inputDistributeTag2);
				}
			}
			{
				foreach (InputDistributeTag item in list)
				{
					int num = InputDistributeTags.IndexOf(item);
					if (num >= 0)
					{
						InputDistributeTags.RemoveAt(num);
					}
				}
				return;
			}
		}
		int num2 = InputDistributeTags.IndexOf(inputDistributeTag);
		if (num2 >= 0)
		{
			InputDistributeTags.RemoveAt(num2);
		}
	}

	public void ClearInputDistributeTag()
	{
		InputDistributeTags.Clear();
	}

	private void OnInputDistributeTagChanged()
	{
		foreach (string key in TagChangedCallbacks.Keys)
		{
			TagChangedCallbacks.TryGetValue(key, out HashSet<TInputTagChangedCallback> value);
			if (value == null || value.Count == 0)
			{
				return;
			}
			bool flag = IsTagMatchAnyInputDistributeTags(key, LastInputDistributeTags);
			bool flag2 = IsTagMatchAnyInputDistributeTags(key, InputDistributeTags);
			if (flag != flag2)
			{
				EmitInputDistributeTagChanged(value, key, flag2);
			}
		}
		LastInputDistributeTags = new List<InputDistributeTag>(InputDistributeTags);
	}

	private void EmitInputDistributeTagChanged(HashSet<TInputTagChangedCallback> callbackSet, string tagName, bool isExist)
	{
		foreach (TInputTagChangedCallback item in callbackSet)
		{
			try
			{
				item(tagName, isExist);
			}
			catch (Exception ex)
			{
				if (ex != null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("tag", tagName);
					buffer[1] = ("error", ex.Message);
					instance.ErrorWithStack((ELogModule)31, (ELogAuthor)38, "[InputDistribute]Tag事件回调执行异常", ex, (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("tag", tagName);
					buffer2[1] = ("error", ex);
					instance2.Error((ELogModule)31, (ELogAuthor)38, "[InputDistribute]Tag事件回调执行异常", (ReadOnlySpan<(string, object)>)buffer2);
				}
			}
		}
	}

	public void AddInputDistributeTagChangedListener(string tagName, TInputTagChangedCallback callback)
	{
		if (tagName != null && callback != null)
		{
			HashSet<TInputTagChangedCallback> value = null;
			TagChangedCallbacks.TryGetValue(tagName, out value);
			if (value == null)
			{
				value = new HashSet<TInputTagChangedCallback>();
				TagChangedCallbacks[tagName] = value;
			}
			if (!value.Contains(callback))
			{
				value.Add(callback);
			}
		}
	}

	public void RemoveInputDistributeTagChangedListener(string tagName, TInputTagChangedCallback callback)
	{
		TagChangedCallbacks.TryGetValue(tagName, out HashSet<TInputTagChangedCallback> value);
		if (value != null)
		{
			value.Remove(callback);
			if (value.Count == 0)
			{
				TagChangedCallbacks.Remove(tagName);
			}
		}
	}

	public bool IsAllowFightInput()
	{
		return IsAnyInputDistributeTagsMatchTag(InputDistributeTags, "FightInputRoot");
	}

	public bool IsAllowFightMoveInput()
	{
		return IsTagMatchAnyInputDistributeTags("FightInputRoot.FightInput.AxisInput.MoveInput", InputDistributeTags);
	}

	public bool IsAllowFightActionInput()
	{
		return IsTagMatchAnyInputDistributeTags("FightInputRoot.FightInput.ActionInput", InputDistributeTags);
	}

	public bool IsAllowFightCameraRotationInput()
	{
		return IsTagMatchAnyInputDistributeTags("FightInputRoot.FightInput.AxisInput.CameraInput.CameraRotation", InputDistributeTags);
	}

	public bool IsAllowFightCameraZoomInput()
	{
		return IsTagMatchAnyInputDistributeTags("FightInputRoot.FightInput.AxisInput.CameraInput.CameraZoom", InputDistributeTags);
	}

	public bool IsAllowHeadRotation()
	{
		if (!IsAllowFightInput())
		{
			return IsTagMatchAnyInputDistributeTags("UiInputRoot.MouseInputTag", InputDistributeTags);
		}
		return true;
	}

	public bool IsAllowUiInput()
	{
		return IsTagMatchAnyInputDistributeTags("UiInputRoot", InputDistributeTags);
	}

	public string? GetActionInputDistributeTagName(string actionName)
	{
		InputActionHandleMap.TryGetValue(actionName, out InputActionHandle value);
		return value?.GetInputDistributeTag();
	}

	public string? GetAxisInputDistributeTagName(string axisName)
	{
		InputAxisHandleMap.TryGetValue(axisName, out InputAxisHandle value);
		return value?.GetInputDistributeTag();
	}

	public static InputDistributeModel GetOrCreateInstance()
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
		_Instance = new InputDistributeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InputDistributeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
