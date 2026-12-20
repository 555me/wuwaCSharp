using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Ui;
using UnrealEngine;

[StaticVariableRuleIgnore]
public class KeySettingViewModel
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Comparison<KeySetting> _003C_003E9__63_0;

		public static Comparison<KeySetting> _003C_003E9__64_0;

		public static TTimerAction _003C_003E9__67_0;

		internal int _003CInitializeKeyBoardSettingRowData_003Eb__63_0(KeySetting aConfig, KeySetting bConfig)
		{
			if (aConfig.SortId == bConfig.SortId)
			{
				return aConfig.Id - bConfig.Id;
			}
			return aConfig.SortId - bConfig.SortId;
		}

		internal int _003CInitializeXboxKeySettingRowData_003Eb__64_0(KeySetting aConfig, KeySetting bConfig)
		{
			if (aConfig.SortId == bConfig.SortId)
			{
				return aConfig.Id - bConfig.Id;
			}
			return aConfig.SortId - bConfig.SortId;
		}

		internal void _003CBeginEditKey_003Eb__67_0(float _)
		{
			Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]当等待键盘输入改键时25", default(ReadOnlySpan<(string, object)>));
			RemoveEditKeyTimerHandle();
			SetInputDisable(isDisable: true);
			NotifyOnBeginEditKey();
			IsEditingInternal = true;
		}
	}

	private static readonly List<Action<KeySettingRowData, IKeySettingItem>> DelegatesOnWaitKeySetting = new List<Action<KeySettingRowData, IKeySettingItem>>();

	private static readonly List<Action<KeySettingRowData, EInputControllerType>> DelegatesOnKeyChange = new List<Action<KeySettingRowData, EInputControllerType>>();

	private static readonly List<Action<KeySettingRowData?>> DelegatesOnKeySelected = new List<Action<KeySettingRowData>>();

	private static readonly List<Action> DelegatesOnBeforeBeginEditKey = new List<Action>();

	private static readonly List<Action> DelegatesOnBeginEditKey = new List<Action>();

	private static readonly List<Action> DelegatesOnFinishEditKey = new List<Action>();

	private static readonly List<Action<KeySettingRowData>> DelegatesOnKeyHover = new List<Action<KeySettingRowData>>();

	private static readonly List<Action<KeySettingRowData>> DelegatesOnKeyUnHover = new List<Action<KeySettingRowData>>();

	private static KeySettingRowData? WaitKeySettingRowData;

	private static readonly List<string> EditKeyNameList = new List<string>();

	private static readonly List<KeySettingRowData> GamepadKeySettingRowDataList = new List<KeySettingRowData>();

	private static readonly List<KeySettingRowData> HiddenGamepadKeySettingRowDataList = new List<KeySettingRowData>();

	private static readonly List<KeySettingRowData> KeyBoardSettingRowDataList = new List<KeySettingRowData>();

	private static readonly List<KeySettingRowData> HiddenKeyBoardSettingRowDataList = new List<KeySettingRowData>();

	private static readonly Dictionary<int, KeySettingRowData> KeySettingRowDataMap = new Dictionary<int, KeySettingRowData>();

	private static readonly Dictionary<int, KeySettingRowData> HiddenKeySettingRowDataMap = new Dictionary<int, KeySettingRowData>();

	private static EInputControllerType InputControllerTypeInternal = EInputControllerType.None;

	private static bool IsEditingInternal = false;

	private static TimerHandle? EditKeyTimerHandle;

	public static bool IsEditing => IsEditingInternal;

	public static EInputControllerType InputControllerType
	{
		get
		{
			return InputControllerTypeInternal;
		}
		set
		{
			InputControllerTypeInternal = value;
		}
	}

	public static EKeySettingDeviceType CurrentDeviceType => InputControllerType switch
	{
		EInputControllerType.Keyboard => EKeySettingDeviceType.Keyboard, 
		EInputControllerType.Gamepad => EKeySettingDeviceType.Gamepad, 
		_ => EKeySettingDeviceType.None, 
	};

	public static void OnViewStart()
	{
		AddEvents();
		if (Info.Instance.IsInKeyBoard())
		{
			InputControllerType = EInputControllerType.Keyboard;
		}
		else if (Info.Instance.IsInGamepad())
		{
			InputControllerType = EInputControllerType.Gamepad;
		}
	}

	public static void InitData(EKeySettingExclusiveType type = EKeySettingExclusiveType.None)
	{
		IReadOnlyList<KeyType> allKeyTypeConfig = MenuBaseConfig.Instance.GetAllKeyTypeConfig();
		if (allKeyTypeConfig != null)
		{
			KeySettingRowDataMap.Clear();
			HiddenKeySettingRowDataMap.Clear();
			InitializeKeyBoardSettingRowData(allKeyTypeConfig, type);
			InitializeXboxKeySettingRowData(allKeyTypeConfig, type);
		}
	}

	public static List<KeySettingRowData> GetKeySettingDataList()
	{
		if (InputControllerType == EInputControllerType.Keyboard)
		{
			return KeyBoardSettingRowDataList;
		}
		if (InputControllerType == EInputControllerType.Gamepad)
		{
			return GamepadKeySettingRowDataList;
		}
		return new List<KeySettingRowData>();
	}

	public static void OnViewDestroy()
	{
		Clear();
	}

	public static void ResetSettings()
	{
		foreach (KeySettingRowData keyBoardSettingRowData in KeyBoardSettingRowDataList)
		{
			keyBoardSettingRowData.ResetKey(EInputControllerType.Keyboard);
		}
		foreach (KeySettingRowData hiddenKeyBoardSettingRowData in HiddenKeyBoardSettingRowDataList)
		{
			hiddenKeyBoardSettingRowData.ResetKey(EInputControllerType.Keyboard);
		}
		foreach (KeySettingRowData gamepadKeySettingRowData in GamepadKeySettingRowDataList)
		{
			gamepadKeySettingRowData.ResetKey(EInputControllerType.Gamepad);
		}
		foreach (KeySettingRowData hiddenGamepadKeySettingRowData in HiddenGamepadKeySettingRowDataList)
		{
			hiddenGamepadKeySettingRowData.ResetKey(EInputControllerType.Gamepad);
		}
		InputSettingsManager.Instance.RebuildCurrentCombinationRuntimeMappings();
	}

	public static void ExternalFinishEditKey()
	{
		FinishEditKey();
	}

	public static void WaitKeySetting(KeySettingRowData data, IKeySettingItem item)
	{
		WaitKeySettingRowData = data;
		SelectKey(data);
		NotifyOnWaitKeySetting(data, item);
		EKeySettingOpenViewType openViewType = data.OpenViewType;
		if (openViewType != EKeySettingOpenViewType.None)
		{
			switch (openViewType)
			{
			case EKeySettingOpenViewType.OpenAssemblyView:
				RouletteController.Instance.OpenAssemblyView(ERouletteType.Function);
				break;
			case EKeySettingOpenViewType.OpenChangeLockView:
				MenuController.Instance.OpenChangeLockView();
				break;
			}
			FinishEditKey();
			return;
		}
		if (data.IsLock)
		{
			GenericPromptController.Instance.ShowPromptByCode("KeyLock");
			FinishEditKey();
			return;
		}
		WaitKeySettingRowData = data;
		if (data.BothActionName != null && data.BothActionName.Count == 2)
		{
			ChangeActionInfo param = new ChangeActionInfo
			{
				InputControllerType = InputControllerType,
				KeySettingRowData = data,
				OnConfirmCallback = OnConfirmChangeBothAction
			};
			UiManager.Instance.OpenView(EUiViewName.ChangeActionTipsView, param);
			FinishEditKey();
		}
		else
		{
			BeginEditKey();
		}
	}

	public static void SelectKey(KeySettingRowData? data)
	{
		NotifyOnKeySelected(data);
	}

	public static void HoverKey(KeySettingRowData data)
	{
		NotifyOnKeyHover(data);
	}

	public static void UnHoverKey(KeySettingRowData data)
	{
		NotifyOnKeyUnHover(data);
	}

	public static void AddOnWaitKeySettingDelegate(Action<KeySettingRowData, IKeySettingItem> d)
	{
		if (!DelegatesOnWaitKeySetting.Contains(d))
		{
			DelegatesOnWaitKeySetting.Add(d);
		}
	}

	public static void RemoveOnWaitKeySettingDelegate(Action<KeySettingRowData, IKeySettingItem> d)
	{
		int num = DelegatesOnWaitKeySetting.IndexOf(d);
		if (num != -1)
		{
			DelegatesOnWaitKeySetting.RemoveAt(num);
		}
	}

	public static void AddOnKeyChangeDelegate(Action<KeySettingRowData, EInputControllerType> d)
	{
		if (!DelegatesOnKeyChange.Contains(d))
		{
			DelegatesOnKeyChange.Add(d);
		}
	}

	public static void RemoveOnKeyChangeDelegate(Action<KeySettingRowData, EInputControllerType> d)
	{
		int num = DelegatesOnKeyChange.IndexOf(d);
		if (num != -1)
		{
			DelegatesOnKeyChange.RemoveAt(num);
		}
	}

	public static void AddOnKeySelectedDelegate(Action<KeySettingRowData?> d)
	{
		if (!DelegatesOnKeySelected.Contains(d))
		{
			DelegatesOnKeySelected.Add(d);
		}
	}

	public static void RemoveOnKeySelectedDelegate(Action<KeySettingRowData?> d)
	{
		int num = DelegatesOnKeySelected.IndexOf(d);
		if (num != -1)
		{
			DelegatesOnKeySelected.RemoveAt(num);
		}
	}

	public static void AddOnBeforeBeginEditKeyDelegate(Action d)
	{
		if (!DelegatesOnBeforeBeginEditKey.Contains(d))
		{
			DelegatesOnBeforeBeginEditKey.Add(d);
		}
	}

	public static void RemoveOnBeforeBeginEditKeyDelegate(Action d)
	{
		int num = DelegatesOnBeforeBeginEditKey.IndexOf(d);
		if (num != -1)
		{
			DelegatesOnBeforeBeginEditKey.RemoveAt(num);
		}
	}

	public static void AddOnBeginEditKeyDelegate(Action d)
	{
		if (!DelegatesOnBeginEditKey.Contains(d))
		{
			DelegatesOnBeginEditKey.Add(d);
		}
	}

	public static void RemoveOnBeginEditKeyDelegate(Action d)
	{
		int num = DelegatesOnBeginEditKey.IndexOf(d);
		if (num != -1)
		{
			DelegatesOnBeginEditKey.RemoveAt(num);
		}
	}

	public static void AddOnFinishEditKeyDelegate(Action d)
	{
		if (!DelegatesOnFinishEditKey.Contains(d))
		{
			DelegatesOnFinishEditKey.Add(d);
		}
	}

	public static void RemoveOnFinishEditKeyDelegate(Action d)
	{
		int num = DelegatesOnFinishEditKey.IndexOf(d);
		if (num != -1)
		{
			DelegatesOnFinishEditKey.RemoveAt(num);
		}
	}

	public static void AddOnKeyHoverDelegate(Action<KeySettingRowData> d)
	{
		if (!DelegatesOnKeyHover.Contains(d))
		{
			DelegatesOnKeyHover.Add(d);
		}
	}

	public static void RemoveOnKeyHoverDelegate(Action<KeySettingRowData> d)
	{
		int num = DelegatesOnKeyHover.IndexOf(d);
		if (num != -1)
		{
			DelegatesOnKeyHover.RemoveAt(num);
		}
	}

	public static void AddOnKeyUnHoverDelegate(Action<KeySettingRowData> d)
	{
		if (!DelegatesOnKeyUnHover.Contains(d))
		{
			DelegatesOnKeyUnHover.Add(d);
		}
	}

	public static void RemoveOnKeyUnHoverDelegate(Action<KeySettingRowData> d)
	{
		int num = DelegatesOnKeyUnHover.IndexOf(d);
		if (num != -1)
		{
			DelegatesOnKeyUnHover.RemoveAt(num);
		}
	}

	private static void NotifyOnWaitKeySetting(KeySettingRowData data, IKeySettingItem item)
	{
		foreach (Action<KeySettingRowData, IKeySettingItem> item2 in DelegatesOnWaitKeySetting)
		{
			item2(data, item);
		}
	}

	private static void NotifyOnKeyChange(KeySettingRowData data, EInputControllerType inputControllerType)
	{
		foreach (Action<KeySettingRowData, EInputControllerType> item in DelegatesOnKeyChange)
		{
			item(data, inputControllerType);
		}
		EventSystem.Instance.Emit(EEventName.OnCommonKeySettingKeyChange, data, inputControllerType);
	}

	private static void NotifyOnKeySelected(KeySettingRowData? data)
	{
		foreach (Action<KeySettingRowData> item in DelegatesOnKeySelected)
		{
			item(data);
		}
	}

	private static void NotifyOnBeforeBeginEditKey()
	{
		foreach (Action item in DelegatesOnBeforeBeginEditKey)
		{
			item();
		}
	}

	private static void NotifyOnBeginEditKey()
	{
		foreach (Action item in DelegatesOnBeginEditKey)
		{
			item();
		}
	}

	private static void NotifyOnFinishEditKey()
	{
		foreach (Action item in DelegatesOnFinishEditKey)
		{
			item();
		}
	}

	private static void NotifyOnKeyHover(KeySettingRowData data)
	{
		foreach (Action<KeySettingRowData> item in DelegatesOnKeyHover)
		{
			item(data);
		}
	}

	private static void NotifyOnKeyUnHover(KeySettingRowData data)
	{
		foreach (Action<KeySettingRowData> item in DelegatesOnKeyUnHover)
		{
			item(data);
		}
	}

	private static void AddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
	}

	private static void RemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
	}

	private static void Clear()
	{
		DelegatesOnWaitKeySetting.Clear();
		DelegatesOnKeyChange.Clear();
		DelegatesOnKeySelected.Clear();
		DelegatesOnBeforeBeginEditKey.Clear();
		DelegatesOnBeginEditKey.Clear();
		DelegatesOnFinishEditKey.Clear();
		DelegatesOnKeyHover.Clear();
		DelegatesOnKeyUnHover.Clear();
		WaitKeySettingRowData = null;
		EditKeyNameList.Clear();
		GamepadKeySettingRowDataList.Clear();
		KeyBoardSettingRowDataList.Clear();
		KeySettingRowDataMap.Clear();
		HiddenKeySettingRowDataMap.Clear();
		InputControllerType = EInputControllerType.None;
		RemoveEditKeyTimerHandle();
		RemoveEvents();
	}

	private static void InitializeKeyBoardSettingRowData(IReadOnlyList<KeyType> keyTypeConfigList, EKeySettingExclusiveType exclusiveType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		KeyBoardSettingRowDataList.Clear();
		MenuBaseConfig instance = MenuBaseConfig.Instance;
		foreach (KeyType keyTypeConfig in keyTypeConfigList)
		{
			KeyType current = keyTypeConfig;
			int typeId = current.TypeId;
			IReadOnlyList<KeySetting> collection = instance.GetExclusiveKeySettingConfigByTypeIdAndInputControllerType(typeId, 1, exclusiveType) ?? new List<KeySetting>();
			IReadOnlyList<KeySetting> collection2 = instance.GetExclusiveKeySettingConfigByTypeIdAndInputControllerType(typeId, 0, exclusiveType) ?? new List<KeySetting>();
			List<KeySetting> list = new List<KeySetting>();
			list.AddRange(collection);
			list.AddRange(collection2);
			if (list.Count <= 0)
			{
				continue;
			}
			KeySettingRowData keySettingRowData = new KeySettingRowData();
			keySettingRowData.InitializeKeyType(current);
			if (exclusiveType == EKeySettingExclusiveType.RhythmShip)
			{
				keySettingRowData.HelpBtnCallBack = RhythmShipModel.Instance.OpenKeyHelpView;
			}
			KeyBoardSettingRowDataList.Add(keySettingRowData);
			list.Sort((KeySetting aConfig, KeySetting bConfig) => (aConfig.SortId == bConfig.SortId) ? (aConfig.Id - bConfig.Id) : (aConfig.SortId - bConfig.SortId));
			foreach (KeySetting item in list)
			{
				KeySetting current2 = item;
				KeySettingRowData keySettingRowData2 = new KeySettingRowData();
				keySettingRowData2.InitializeKeySetting(current2);
				if (current2.OnlyWorkNotShow)
				{
					HiddenKeySettingRowDataMap[current2.Id] = keySettingRowData2;
					continue;
				}
				KeyBoardSettingRowDataList.Add(keySettingRowData2);
				KeySettingRowDataMap[current2.Id] = keySettingRowData2;
			}
		}
	}

	private static void InitializeXboxKeySettingRowData(IReadOnlyList<KeyType> keyTypeConfigList, EKeySettingExclusiveType exclusiveType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		GamepadKeySettingRowDataList.Clear();
		MenuBaseConfig instance = MenuBaseConfig.Instance;
		foreach (KeyType keyTypeConfig in keyTypeConfigList)
		{
			KeyType current = keyTypeConfig;
			int typeId = current.TypeId;
			IReadOnlyList<KeySetting> collection = instance.GetExclusiveKeySettingConfigByTypeIdAndInputControllerType(typeId, 2, exclusiveType) ?? new List<KeySetting>();
			IReadOnlyList<KeySetting> collection2 = instance.GetExclusiveKeySettingConfigByTypeIdAndInputControllerType(typeId, 0, exclusiveType) ?? new List<KeySetting>();
			List<KeySetting> list = new List<KeySetting>();
			list.AddRange(collection);
			list.AddRange(collection2);
			if (list.Count <= 0)
			{
				continue;
			}
			KeySettingRowData keySettingRowData = new KeySettingRowData();
			keySettingRowData.InitializeKeyType(current);
			if (exclusiveType == EKeySettingExclusiveType.RhythmShip)
			{
				keySettingRowData.HelpBtnCallBack = RhythmShipModel.Instance.OpenKeyHelpView;
			}
			GamepadKeySettingRowDataList.Add(keySettingRowData);
			list.Sort((KeySetting aConfig, KeySetting bConfig) => (aConfig.SortId == bConfig.SortId) ? (aConfig.Id - bConfig.Id) : (aConfig.SortId - bConfig.SortId));
			foreach (KeySetting item in list)
			{
				KeySetting current2 = item;
				KeySettingRowData keySettingRowData2 = new KeySettingRowData();
				keySettingRowData2.InitializeKeySetting(current2);
				if (current2.OnlyWorkNotShow)
				{
					HiddenKeySettingRowDataMap[current2.Id] = keySettingRowData2;
					continue;
				}
				GamepadKeySettingRowDataList.Add(keySettingRowData2);
				KeySettingRowDataMap[current2.Id] = keySettingRowData2;
			}
		}
	}

	private static void RecordEditKey(string keyName)
	{
		EditKeyNameList.Add(keyName);
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]记录要设置的按键", new ReadOnlySpan<(string, object)>(("EditKeyNameList", (object)new List<string>(EditKeyNameList))));
	}

	private static void ClearEditKeyNameList()
	{
		EditKeyNameList.Clear();
	}

	private static void BeginEditKey()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		NotifyOnBeforeBeginEditKey();
		TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
		TTimerAction val = _003C_003Ec._003C_003E9__67_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]当等待键盘输入改键时25", default(ReadOnlySpan<(string, object)>));
				RemoveEditKeyTimerHandle();
				SetInputDisable(isDisable: true);
				NotifyOnBeginEditKey();
				IsEditingInternal = true;
			};
			_003C_003Ec._003C_003E9__67_0 = val2;
			val = val2;
		}
		EditKeyTimerHandle = gameplayTimeInstance.Next(val, (Stat)null, (string)null);
	}

	private static void FinishEditKey()
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]当输入改键结束时", default(ReadOnlySpan<(string, object)>));
		SetInputDisable(isDisable: false);
		RemoveEditKeyTimerHandle();
		SelectKey(null);
		UiLayer.Instance.SetShowMaskLayer("KeySettingMask", show: false);
		NotifyOnFinishEditKey();
		IsEditingInternal = false;
	}

	private static void SetInputDisable(bool isDisable)
	{
		Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]设置是否允许输入", new ReadOnlySpan<(string, object)>(("isWait", (object)isDisable)));
		ClearEditKeyNameList();
		MenuModel.Instance.IsWaitForKeyInput = isDisable;
		InputDistributeController.Instance.RefreshInputTag();
		UiLayer.Instance.SetShowMaskLayer("KeySettingMask", isDisable);
	}

	private static void RemoveEditKeyTimerHandle()
	{
		if (EditKeyTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(EditKeyTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(EditKeyTimerHandle);
			EditKeyTimerHandle = null;
		}
	}

	private static KeySettingRowData? GetSameKeySettingRowData(List<KeySettingRowData> keySettingRowDataList, List<string> checkKeyNameList, KeySettingRowData? filterKeyRowData)
	{
		if (checkKeyNameList == null || checkKeyNameList.Count <= 0)
		{
			return null;
		}
		foreach (KeySettingRowData keySettingRowData in keySettingRowDataList)
		{
			if (keySettingRowData != filterKeyRowData && keySettingRowData.HasKey(checkKeyNameList, InputControllerType))
			{
				return keySettingRowData;
			}
		}
		return null;
	}

	private static List<KeySettingRowData> SetConnectedKey(KeySettingRowData keySettingRawData, List<string> keyNameList)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		List<KeySettingRowData> list = new List<KeySettingRowData>();
		foreach (int linkedTarget in InputSettingsManager.Instance.GetLinkedTargets(keySettingRawData.ConfigId))
		{
			KeySettingRowData value = null;
			Nullable config = ConfigKeySettingById.GetConfig(linkedTarget, true);
			if (!config.HasValue)
			{
				continue;
			}
			KeySetting value2 = config.Value;
			if (value2.InputControllerType != 0)
			{
				value2 = config.Value;
				if (value2.InputControllerType != (int)InputControllerType)
				{
					continue;
				}
			}
			value2 = config.Value;
			if (value2.OnlyWorkNotShow)
			{
				HiddenKeySettingRowDataMap.TryGetValue(linkedTarget, out value);
			}
			else
			{
				KeySettingRowDataMap.TryGetValue(linkedTarget, out value);
			}
			bool flag = value != null;
			if (value == null)
			{
				value = new KeySettingRowData();
				value.InitializeKeySetting(config.Value);
			}
			if (value.SetKey(keyNameList, InputControllerType) & flag)
			{
				list.Add(value);
			}
		}
		return list;
	}

	private static void SetAndRefreshConnectedKey(KeySettingRowData keySettingRawData, List<string> keyNameList)
	{
		foreach (KeySettingRowData item in SetConnectedKey(keySettingRawData, keyNameList))
		{
			NotifyOnKeyChange(item, InputControllerType);
		}
	}

	private static void OnInputAnyKey(bool bPress, FKey key)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (UiManager.Instance.IsViewOpen(EUiViewName.RepeatKeyTipsView) || MenuModel.Instance == null || !MenuModel.Instance.IsWaitForKeyInput)
		{
			return;
		}
		string keyName = ((object)key.KeyName/*cast due to constrained. prefix*/).ToString();
		InputActionBinding actionBinding = InputSettingsManager.Instance.GetActionBinding("放弃改键");
		if (actionBinding != null && actionBinding.HasKey(keyName))
		{
			FinishEditKey();
			return;
		}
		if (WaitKeySettingRowData == null)
		{
			FinishEditKey();
			return;
		}
		if (WaitKeySettingRowData.IsLock)
		{
			GenericPromptController.Instance.ShowPromptByCode("KeyLock");
			FinishEditKey();
			return;
		}
		if (bPress)
		{
			RecordEditKey(keyName);
			return;
		}
		if (EditKeyNameList.Count > 1)
		{
			if (!WaitKeySettingRowData.CanCombination)
			{
				Log.Instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]改键失败，原因：该输入在配置上不允许修改成组合键", new ReadOnlySpan<(string, object)>(("ActionOrAxisName", (object)WaitKeySettingRowData.GetActionOrAxisName())));
				GenericPromptController.Instance.ShowPromptByCode("ErrorKey");
				ClearEditKeyNameList();
				return;
			}
			if (!WaitKeySettingRowData.IsAllowCombinationKey(EditKeyNameList[0], EditKeyNameList[1]))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ActionOrAxisName", WaitKeySettingRowData.GetActionOrAxisName());
				buffer[1] = ("MainKey", EditKeyNameList[0]);
				buffer[2] = ("SecondKey", EditKeyNameList[1]);
				instance.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]改键失败，原因：尝试修改为组合输入，但不在允许设置的组合按键范围配置里内", (ReadOnlySpan<(string, object)>)buffer);
				GenericPromptController.Instance.ShowPromptByCode("ErrorKey");
				ClearEditKeyNameList();
				return;
			}
		}
		else
		{
			if (!WaitKeySettingRowData.IsAllowKey(EditKeyNameList[0]))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("ActionOrAxisName", WaitKeySettingRowData.GetActionOrAxisName());
				buffer2[1] = ("this.EditKeyNameList[0]", EditKeyNameList[0]);
				instance2.Info((ELogModule)32, (ELogAuthor)10, "[KeySetting]改键失败，原因：不在允许设置的组合按键范围配置里内", (ReadOnlySpan<(string, object)>)buffer2);
				GenericPromptController.Instance.ShowPromptByCode("ErrorKey");
				ClearEditKeyNameList();
				return;
			}
			if (!MenuController.Instance.IsInputControllerTypeIncludeKey(InputControllerType, EditKeyNameList[0]))
			{
				GenericPromptController.Instance.ShowPromptByCode("ErrorKey");
				ClearEditKeyNameList();
				return;
			}
		}
		List<KeySettingRowData> keySettingRowDataList = GamepadKeySettingRowDataList;
		if (InputSettings.Instance.IsKeyboardKey(keyName) || InputSettings.Instance.IsMouseButton(keyName))
		{
			keySettingRowDataList = KeyBoardSettingRowDataList;
		}
		KeySettingRowData sameKeySettingRowData = GetSameKeySettingRowData(keySettingRowDataList, EditKeyNameList, WaitKeySettingRowData);
		if (sameKeySettingRowData != null && sameKeySettingRowData.IsCheckSameKey)
		{
			List<string> editKeyNameList = new List<string> { EditKeyNameList[0] };
			if (EditKeyNameList.Count > 1 && EditKeyNameList[1] != null)
			{
				editKeyNameList.Add(EditKeyNameList[1]);
			}
			RepeatKeyInfo param = new RepeatKeyInfo
			{
				InputControllerType = InputControllerType,
				CurrentKeySettingRowData = WaitKeySettingRowData,
				RepeatKeySettingRowData = sameKeySettingRowData,
				OnCloseCallback = (bool bConfirm) =>
				{
					if (!bConfirm)
					{
						SetInputDisable(isDisable: true);
					}
					else
					{
						FinishEditKey();
						List<string> currentKeyName = WaitKeySettingRowData.GetCurrentKeyName(InputControllerType);
						if (currentKeyName != null)
						{
							if (!sameKeySettingRowData.IsActionOrAxis && !WaitKeySettingRowData.IsActionOrAxis && sameKeySettingRowData.GetActionOrAxisName() == WaitKeySettingRowData.GetActionOrAxisName() && !sameKeySettingRowData.IsCombination(InputControllerType) && !WaitKeySettingRowData.IsCombination(InputControllerType))
							{
								Dictionary<string, float> axisKeyScaleMap = WaitKeySettingRowData.GetAxisKeyScaleMap();
								string key2 = editKeyNameList[0];
								string key3 = currentKeyName[0];
								axisKeyScaleMap.TryGetValue(key2, out var value);
								axisKeyScaleMap.TryGetValue(key3, out var value2);
								if (value2 != 0f)
								{
									axisKeyScaleMap[key2] = value2;
								}
								if (value != 0f)
								{
									axisKeyScaleMap[key3] = value;
								}
								WaitKeySettingRowData.SetAxisBindingKeys(axisKeyScaleMap, WaitKeySettingRowData.BindingType);
							}
							else
							{
								sameKeySettingRowData.SetKey(currentKeyName, InputControllerType);
								WaitKeySettingRowData.SetKey(editKeyNameList, InputControllerType);
							}
							NotifyOnKeyChange(WaitKeySettingRowData, InputControllerType);
							NotifyOnKeyChange(sameKeySettingRowData, InputControllerType);
							SetAndRefreshConnectedKey(WaitKeySettingRowData, editKeyNameList);
							SetAndRefreshConnectedKey(sameKeySettingRowData, currentKeyName);
							InputSettingsController.Instance.InputSettingUpdateRequest();
							InputSettings.Instance.SaveKeyMappings();
						}
					}
				}
			};
			SetInputDisable(isDisable: false);
			UiManager.Instance.OpenView(EUiViewName.RepeatKeyTipsView, param);
		}
		else if (EditKeyNameList.Count > 0)
		{
			WaitKeySettingRowData.SetKey(EditKeyNameList, InputControllerType);
			NotifyOnKeyChange(WaitKeySettingRowData, InputControllerType);
			SetAndRefreshConnectedKey(WaitKeySettingRowData, EditKeyNameList);
			InputSettingsController.Instance.InputSettingUpdateRequest();
			InputSettings.Instance.SaveKeyMappings();
			FinishEditKey();
		}
	}

	private static void OnConfirmChangeBothAction(bool bRevert)
	{
		if (WaitKeySettingRowData == null)
		{
			FinishEditKey();
			return;
		}
		if (bRevert)
		{
			WaitKeySettingRowData.ChangeBothAction(InputControllerType);
			NotifyOnKeyChange(WaitKeySettingRowData, InputControllerType);
			InputSettingsController.Instance.InputSettingUpdateRequest();
			InputSettings.Instance.SaveKeyMappings();
		}
		FinishEditKey();
	}
}
