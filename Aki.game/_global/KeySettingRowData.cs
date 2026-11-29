using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Module.Menu;

public class KeySettingRowData
{
	private Nullable KeyTypeConfig;

	private Nullable KeySettingConfig;

	private EKeySettingRowType KeySettingRowType;

	public bool IsExpandDetail;

	private string SettingName = "";

	private string ActionOrAxisName = "";

	private readonly HashSet<EInputControllerType> IsOriginalCombinationActionSet = new HashSet<EInputControllerType>();

	public bool IsActionOrAxis = true;

	public InputActionBinding? ActionBinding;

	public InputAxisBinding? AxisBinding;

	public InputCombinationAxisBinding? CombinationAxisBinding;

	public InputActionBinding? OneActionBinding;

	public InputActionBinding? TwoActionBinding;

	private int PcKeyIndex;

	private int GamepadKeyIndex;

	private float PcAxisValue;

	private float GamepadAxisValue;

	public bool IsLock;

	private string AllowKeysPool = "";

	private string AllowMainKeysPool = "";

	private string AllowSecondKeysPool = "";

	public string KeyTypeName = "";

	public string KeyTypeIconSpritePath = "";

	public string DetailTextId = "";

	public bool ShowLongPress;

	public int ConfigId;

	public int SortId;

	public List<string> BothActionName = new List<string>();

	public bool BothActionSyncAllExclusive;

	public bool CanCombination;

	public EKeySettingOpenViewType OpenViewType;

	public bool IsCheckSameKey = true;

	public string? ButtonTextId;

	public bool CanDisable;

	public EInputBindingType BindingType;

	public KeySettingRowData? SubRowData;

	public Action? HelpBtnCallBack;

	private List<string> AllowKeys
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if (AllowKeysPool == "")
			{
				return new List<string>();
			}
			Nullable config = ConfigKeyPoolById.GetConfig(AllowKeysPool, true);
			if (config.HasValue)
			{
				KeyPool value = config.Value;
				if (value.ValidKeys() != null)
				{
					value = config.Value;
					return new List<string>(value.ValidKeys());
				}
			}
			return new List<string>();
		}
	}

	private List<string> AllowMainKeys
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if (AllowMainKeysPool == "")
			{
				return new List<string>();
			}
			Nullable config = ConfigKeyPoolById.GetConfig(AllowMainKeysPool, true);
			if (config.HasValue)
			{
				KeyPool value = config.Value;
				if (value.ValidKeys() != null)
				{
					value = config.Value;
					return new List<string>(value.ValidKeys());
				}
			}
			return new List<string>();
		}
	}

	private List<string> AllowSecondKeys
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if (AllowSecondKeysPool == "")
			{
				return new List<string>();
			}
			Nullable config = ConfigKeyPoolById.GetConfig(AllowSecondKeysPool, true);
			if (config.HasValue)
			{
				KeyPool value = config.Value;
				if (value.ValidKeys() != null)
				{
					value = config.Value;
					return new List<string>(value.ValidKeys());
				}
			}
			return new List<string>();
		}
	}

	public EKeySettingExclusiveType ExclusiveType { get; private set; }

	public void InitializeKeyType(KeyType keyType)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = keyType.TypeId;
		KeyTypeConfig = keyType;
		KeySettingRowType = EKeySettingRowType.KeyType;
		KeyTypeName = keyType.Name;
		KeyTypeIconSpritePath = keyType.IconSpritePath;
	}

	public void InitializeKeySetting(KeySetting keySettingConfig)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = keySettingConfig.Id;
		SortId = keySettingConfig.SortId;
		KeySettingConfig = keySettingConfig;
		KeySettingRowType = EKeySettingRowType.KeySetting;
		SettingName = keySettingConfig.Name;
		ActionOrAxisName = keySettingConfig.ActionOrAxisName;
		IsActionOrAxis = keySettingConfig.ActionOrAxis == 1;
		PcKeyIndex = keySettingConfig.PcKeyIndex;
		GamepadKeyIndex = keySettingConfig.XBoxKeyIndex;
		PcAxisValue = keySettingConfig.PcAxisValue;
		GamepadAxisValue = keySettingConfig.XBoxAxisValue;
		IsLock = keySettingConfig.IsLock;
		DetailTextId = keySettingConfig.DetailTextId;
		ShowLongPress = keySettingConfig.ShowLongPress;
		BothActionName = new List<string>(keySettingConfig.BothActionName());
		BothActionSyncAllExclusive = keySettingConfig.BothActionSyncAllExclusive;
		CanCombination = keySettingConfig.CanCombination;
		OpenViewType = (EKeySettingOpenViewType)keySettingConfig.OpenViewType;
		IsCheckSameKey = keySettingConfig.IsCheckSameKey;
		ButtonTextId = keySettingConfig.ButtonTextId;
		CanDisable = keySettingConfig.CanDisable;
		AllowKeysPool = keySettingConfig.AllowKeysPool;
		AllowMainKeysPool = keySettingConfig.AllowMainKeysPool;
		AllowSecondKeysPool = keySettingConfig.AllowSecondKeysPool;
		ExclusiveType = (EKeySettingExclusiveType)keySettingConfig.ExclusiveType;
		BindingType = InputSettingsManager.Instance.GetBindTypeByExclusiveType(ExclusiveType);
		SubRowData = null;
		if (BothActionName != null && BothActionName.Count == 2)
		{
			string actionName = BothActionName[0];
			string actionName2 = BothActionName[1];
			OneActionBinding = InputSettingsManager.Instance.GetActionBinding(actionName);
			TwoActionBinding = InputSettingsManager.Instance.GetActionBinding(actionName2);
		}
		else if (IsActionOrAxis)
		{
			ActionBinding = InputSettingsManager.Instance.GetActionBinding(ActionOrAxisName);
		}
		else
		{
			CombinationAxisBinding = InputSettingsManager.Instance.GetCombinationAxisBindingByAxisName(ActionOrAxisName);
			AxisBinding = InputSettingsManager.Instance.GetAxisBinding(ActionOrAxisName);
		}
		InitIsOriginalCombinationActionSet();
	}

	private void InitIsOriginalCombinationActionSet()
	{
		IsOriginalCombinationActionSet.Clear();
		if (InputSettingsManager.Instance.IsOriginalCombinationActionName(ActionOrAxisName, EInputControllerType.Keyboard))
		{
			IsOriginalCombinationActionSet.Add(EInputControllerType.Keyboard);
		}
		if (InputSettingsManager.Instance.IsOriginalCombinationActionName(ActionOrAxisName, EInputControllerType.Gamepad))
		{
			IsOriginalCombinationActionSet.Add(EInputControllerType.Gamepad);
		}
	}

	public InputCombinationActionBinding? FindCombinationActionBinding()
	{
		return InputSettingsManager.Instance.GetCombinationActionBindingByActionName(ActionOrAxisName);
	}

	public void Clear()
	{
		SubRowData = null;
		ActionBinding = null;
		AxisBinding = null;
		CombinationAxisBinding = null;
		OneActionBinding = null;
		TwoActionBinding = null;
	}

	public EKeySettingRowType GetRowType()
	{
		return KeySettingRowType;
	}

	public Nullable GetKeyTypeConfig()
	{
		return KeyTypeConfig;
	}

	public Nullable GetKeySettingConfig()
	{
		return KeySettingConfig;
	}

	public string GetSettingName()
	{
		return SettingName;
	}

	public List<string>? GetDisplayKeyName(EInputControllerType inputControllerType)
	{
		if (OneActionBinding != null && TwoActionBinding != null)
		{
			return GetBothActionKeyName(OneActionBinding, TwoActionBinding, inputControllerType);
		}
		return GetCurrentKeyName(inputControllerType);
	}

	public List<string>? GetBothActionKeyName(InputActionBinding oneActionBinding, InputActionBinding twoActionBinding, EInputControllerType inputControllerType)
	{
		if (oneActionBinding == null || twoActionBinding == null)
		{
			return null;
		}
		List<string> actionSegmentKeys = GetActionSegmentKeys(oneActionBinding, inputControllerType, BindingType);
		List<string> actionSegmentKeys2 = GetActionSegmentKeys(twoActionBinding, inputControllerType, BindingType);
		return new List<string>
		{
			actionSegmentKeys[0],
			actionSegmentKeys2[0]
		};
	}

	private List<string> GetActionSegmentKeys(InputActionBinding actionBinding, EInputControllerType inputControllerType, EInputBindingType bindingType)
	{
		List<string> list = new List<string>();
		switch (inputControllerType)
		{
		case EInputControllerType.Keyboard:
			actionBinding.GetPcKeyNameListByBindingType(list, bindingType);
			break;
		case EInputControllerType.Gamepad:
			actionBinding.GetGamepadKeyNameListByBindingType(list, bindingType);
			break;
		}
		return list;
	}

	private void SetActionSegmentKeys(InputActionBinding actionBinding, EInputControllerType inputControllerType, List<string> segmentKeys, EInputBindingType bindingType)
	{
		switch (inputControllerType)
		{
		case EInputControllerType.Keyboard:
			actionBinding.SetKeyboardKeys(segmentKeys, bindingType);
			break;
		case EInputControllerType.Gamepad:
			actionBinding.SetGamepadKeys(segmentKeys, bindingType);
			break;
		}
	}

	public List<string>? GetCurrentKeyName(EInputControllerType inputControllerType)
	{
		if (IsActionOrAxis)
		{
			return GetCurrentActionName(inputControllerType);
		}
		return GetCurrentAxisName(inputControllerType);
	}

	public string GetCurrentKeyNameRichText(EInputControllerType inputControllerType, string linkString = "+")
	{
		List<string> displayKeyName = GetDisplayKeyName(inputControllerType);
		if (displayKeyName == null)
		{
			return "";
		}
		return GetKeyNameRichTextByKeyNameList(inputControllerType, displayKeyName, linkString);
	}

	public string GetKeyNameRichTextByKeyNameList(EInputControllerType inputControllerType, List<string> keyNameList, string linkString = "+")
	{
		if (keyNameList == null)
		{
			return "";
		}
		string text = "";
		for (int i = 0; i < keyNameList.Count; i++)
		{
			string keyName = keyNameList[i];
			string keyIconPath = GetKeyIconPath(keyName, inputControllerType);
			if (!string.IsNullOrEmpty(keyIconPath))
			{
				text = text + "<texture=" + keyIconPath + ">";
			}
			if (i < keyNameList.Count - 1)
			{
				text += linkString;
			}
		}
		return text;
	}

	public string? GetKeyIconPath(string keyName, EInputControllerType inputControllerType)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		InputSettingsConfig instance = InputSettingsConfig.Instance;
		switch (inputControllerType)
		{
		case EInputControllerType.Keyboard:
		{
			string pcKeyIconPathByCurrentPlatform = InputKeyUtils.GetPcKeyIconPathByCurrentPlatform(keyName);
			if (pcKeyIconPathByCurrentPlatform != null)
			{
				return pcKeyIconPathByCurrentPlatform;
			}
			break;
		}
		case EInputControllerType.Gamepad:
			if ((instance?.GetGamepadKeyConfig(keyName)).HasValue)
			{
				EInputControllerType lastGamepadEnum = InputKeyUtils.GetLastGamepadEnum();
				string gamepadKeyIconPathByType = InputKeyUtils.GetGamepadKeyIconPathByType(keyName, lastGamepadEnum);
				if (StringUtils.IsBlank(gamepadKeyIconPathByType))
				{
					return null;
				}
				return gamepadKeyIconPathByType;
			}
			break;
		default:
			return null;
		}
		return null;
	}

	private bool IsValidActionKey(EInputControllerType inputControllerType)
	{
		if (ActionBinding == null)
		{
			return false;
		}
		int keyIndex = GetKeyIndex(inputControllerType);
		List<string> list = new List<string>();
		ActionBinding.GetKeyNameListByBindingType(list, BindingType);
		string text = ((list.Count > keyIndex) ? list[keyIndex] : null);
		if (!string.IsNullOrEmpty(text))
		{
			return InputSettings.Instance.IsValidKey(text);
		}
		return false;
	}

	public bool IsCombination(EInputControllerType inputControllerType)
	{
		if (IsActionOrAxis)
		{
			InputCombinationActionBinding inputCombinationActionBinding = FindCombinationActionBinding();
			if (inputCombinationActionBinding == null && !IsValidActionKey(inputControllerType))
			{
				return false;
			}
			if (inputCombinationActionBinding != null)
			{
				switch (inputControllerType)
				{
				case EInputControllerType.Keyboard:
					return inputCombinationActionBinding.HasKeyboardCombinationAction(BindingType);
				case EInputControllerType.Gamepad:
					return inputCombinationActionBinding.HasGamepadCombinationActionByBindingType(BindingType);
				}
			}
			return false;
		}
		if (CombinationAxisBinding != null)
		{
			switch (inputControllerType)
			{
			case EInputControllerType.Keyboard:
				return CombinationAxisBinding.HasKeyboardCombinationAxis(BindingType);
			case EInputControllerType.Gamepad:
				return CombinationAxisBinding.HasGamepadCombinationAxis(BindingType);
			}
		}
		return false;
	}

	private List<string>? GetCurrentActionName(EInputControllerType inputControllerType)
	{
		if (IsCombination(inputControllerType))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			switch (inputControllerType)
			{
			case EInputControllerType.Keyboard:
				FindCombinationActionBinding()?.GetPcKeyNameMap(dictionary, BindingType);
				break;
			case EInputControllerType.Gamepad:
				FindCombinationActionBinding()?.GetGamepadKeyNameMapByBindingType(dictionary, BindingType);
				break;
			default:
				return null;
			}
			if (dictionary == null || dictionary.Count == 0)
			{
				return null;
			}
			using (Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<string, string> current = enumerator.Current;
					return new List<string> { current.Key, current.Value };
				}
			}
			return null;
		}
		if (ActionBinding == null)
		{
			return null;
		}
		List<string> list = new List<string>();
		ActionBinding?.GetKeyNameListByBindingType(list, BindingType);
		if (list == null || list.Count <= 0)
		{
			return null;
		}
		switch (inputControllerType)
		{
		case EInputControllerType.Keyboard:
			if (list.Count <= PcKeyIndex)
			{
				return null;
			}
			return new List<string> { list[PcKeyIndex] };
		case EInputControllerType.Gamepad:
			if (list.Count <= GamepadKeyIndex)
			{
				return null;
			}
			return new List<string> { list[GamepadKeyIndex] };
		default:
			return null;
		}
	}

	private List<string>? GetCurrentAxisName(EInputControllerType inputControllerType)
	{
		if (IsCombination(inputControllerType))
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			switch (inputControllerType)
			{
			case EInputControllerType.Keyboard:
				CombinationAxisBinding?.GetPcKeyNameMap(dictionary, BindingType);
				break;
			case EInputControllerType.Gamepad:
				CombinationAxisBinding?.GetGamepadKeyNameMap(dictionary, BindingType);
				break;
			default:
				return null;
			}
			if (dictionary == null || dictionary.Count == 0)
			{
				return null;
			}
			using (Dictionary<string, string>.Enumerator enumerator = dictionary.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					KeyValuePair<string, string> current = enumerator.Current;
					return new List<string> { current.Key, current.Value };
				}
			}
			return null;
		}
		string inputAxisKeyName = GetInputAxisKeyName(inputControllerType);
		if (string.IsNullOrEmpty(inputAxisKeyName))
		{
			return null;
		}
		return new List<string> { inputAxisKeyName };
	}

	private string? GetInputAxisKeyName(EInputControllerType inputControllerType)
	{
		Dictionary<string, InputAxisKey> dictionary = AxisBinding?.GetInputAxisKeyMap(BindingType);
		if (dictionary == null)
		{
			return null;
		}
		foreach (KeyValuePair<string, InputAxisKey> item in dictionary)
		{
			string key = item.Key;
			InputAxisKey value = item.Value;
			InputKey key2 = value.GetKey();
			if (key2 == null)
			{
				continue;
			}
			switch (inputControllerType)
			{
			case EInputControllerType.Keyboard:
				if ((key2.IsKeyboardKey || key2.IsMouseButton) && value.Scale == PcAxisValue)
				{
					return key;
				}
				break;
			case EInputControllerType.Gamepad:
				if (key2.IsGamepadKey && value.Scale == GamepadAxisValue)
				{
					return key;
				}
				break;
			default:
				return null;
			}
		}
		return null;
	}

	public void ChangeBothAction(EInputControllerType inputControllerType)
	{
		if (OneActionBinding == null || TwoActionBinding == null)
		{
			return;
		}
		List<string> actionSegmentKeys = GetActionSegmentKeys(OneActionBinding, inputControllerType, BindingType);
		List<string> actionSegmentKeys2 = GetActionSegmentKeys(TwoActionBinding, inputControllerType, BindingType);
		if (actionSegmentKeys.Count <= 0 || actionSegmentKeys2.Count <= 0)
		{
			return;
		}
		string value = actionSegmentKeys[0];
		actionSegmentKeys[0] = actionSegmentKeys2[0];
		actionSegmentKeys2[0] = value;
		if (!BothActionSyncAllExclusive)
		{
			SetActionSegmentKeys(OneActionBinding, inputControllerType, actionSegmentKeys, BindingType);
			SetActionSegmentKeys(TwoActionBinding, inputControllerType, actionSegmentKeys2, BindingType);
			return;
		}
		EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
		foreach (EInputBindingType bindingType in inputBindingTypesArray)
		{
			SetActionSegmentKeys(OneActionBinding, inputControllerType, actionSegmentKeys, bindingType);
			SetActionSegmentKeys(TwoActionBinding, inputControllerType, actionSegmentKeys2, bindingType);
		}
	}

	public bool IsBothAction()
	{
		if (OneActionBinding != null)
		{
			return TwoActionBinding != null;
		}
		return false;
	}

	private void DisableActionBindingKey(int keyIndex, EInputControllerType inputControllerType)
	{
		if (ActionBinding == null)
		{
			return;
		}
		List<string> list = new List<string>();
		ActionBinding.GetKeyNameListByBindingType(list, BindingType);
		if (keyIndex >= 0)
		{
			while (list.Count <= keyIndex)
			{
				list.Add(string.Empty);
			}
			list[keyIndex] = GetInvalidKey(inputControllerType);
			ActionBinding.SetKeys(list, BindingType);
		}
	}

	private EKey GetInvalidKey(EInputControllerType inputControllerType)
	{
		return inputControllerType switch
		{
			EInputControllerType.Keyboard => EKey.Keyboard_Invalid, 
			EInputControllerType.Gamepad => EKey.Gamepad_Invalid, 
			_ => EKey.Keyboard_Invalid, 
		};
	}

	private void DisableAxisBindingKey(EInputControllerType inputControllerType)
	{
		if (AxisBinding == null || AxisBinding.GetInputAxisKeyMap(BindingType) == null)
		{
			return;
		}
		string inputAxisKeyName = GetInputAxisKeyName(inputControllerType);
		if (!string.IsNullOrEmpty(inputAxisKeyName))
		{
			Dictionary<string, float> axisKeyScaleMap = GetAxisKeyScaleMap();
			if (axisKeyScaleMap.TryGetValue(inputAxisKeyName, out var value))
			{
				axisKeyScaleMap.Remove(inputAxisKeyName);
				string key = GetInvalidKey(inputControllerType);
				axisKeyScaleMap.Add(key, value);
			}
			AxisBinding.SetKeys(axisKeyScaleMap, BindingType);
		}
	}

	private void InsertDisableKeyName(List<string> keyNameList, EInputControllerType inputControllerType)
	{
		for (int i = 0; i < keyNameList.Count; i++)
		{
			if (string.IsNullOrEmpty((keyNameList.Count > i) ? keyNameList[i] : null))
			{
				keyNameList[i] = GetInvalidKey(inputControllerType);
			}
		}
	}

	public bool SetKey(List<string> keyNameList, EInputControllerType inputControllerType)
	{
		if (IsActionOrAxis)
		{
			return SetActionKey(keyNameList, inputControllerType);
		}
		if (IsCombination(inputControllerType))
		{
			return false;
		}
		if (keyNameList != null && keyNameList.Count > 0)
		{
			return SetAxisKey(keyNameList[0], inputControllerType);
		}
		return false;
	}

	public void DisableKey(EInputControllerType inputControllerType)
	{
		if (OneActionBinding == null || TwoActionBinding == null)
		{
			if (IsActionOrAxis)
			{
				DisableActionKey(inputControllerType);
			}
			else
			{
				DisableAxisKey(inputControllerType);
			}
		}
	}

	public string ConvertKeyToActionOrAxis(string keyName)
	{
		return InputKeyUtils.ConvertKeyToActionOrAxis(keyName, IsActionOrAxis);
	}

	private bool SetActionKey(List<string>? keyNameList, EInputControllerType inputControllerType)
	{
		if (keyNameList == null || keyNameList.Count <= 0)
		{
			if (ActionBinding != null)
			{
				int keyIndex = GetKeyIndex(inputControllerType);
				DisableActionBindingKey(keyIndex, inputControllerType);
			}
			InputSettingsManager.Instance.ClearCombinationActionKeyMap();
			return true;
		}
		List<string> currentKeyName = GetCurrentKeyName(inputControllerType);
		if (currentKeyName != null && currentKeyName.Count > 0 && currentKeyName[0] == keyNameList[0] && ((currentKeyName.Count > 1) ? currentKeyName[1] : null) == ((keyNameList.Count > 1) ? keyNameList[1] : null))
		{
			return true;
		}
		if (currentKeyName != null && currentKeyName.Count > 1)
		{
			InputSettingsManager.Instance.RemoveCombinationActionKeyMap(ActionOrAxisName, currentKeyName[0], (currentKeyName.Count > 1) ? currentKeyName[1] : "", BindingType);
		}
		if (keyNameList.Count == 1 || !CanCombination)
		{
			string value = ConvertKeyToActionOrAxis(keyNameList[0]);
			int keyIndex2 = GetKeyIndex(inputControllerType);
			if (keyIndex2 < 0)
			{
				return false;
			}
			if (ActionBinding != null)
			{
				List<string> list = new List<string>();
				ActionBinding.GetKeyNameListByBindingType(list, BindingType);
				if (list == null)
				{
					return false;
				}
				while (list.Count <= keyIndex2)
				{
					list.Add(string.Empty);
				}
				list[keyIndex2] = value;
				InsertDisableKeyName(list, inputControllerType);
				ActionBinding.SetKeys(list, BindingType);
				return true;
			}
		}
		else if (keyNameList.Count > 1)
		{
			InputSettingsManager.Instance.AddCombinationActionKeyMap(ActionOrAxisName, ConvertKeyToActionOrAxis(keyNameList[0]), (keyNameList.Count > 1) ? keyNameList[1] : "", BindingType);
			int keyIndex3 = GetKeyIndex(inputControllerType);
			DisableActionBindingKey(keyIndex3, inputControllerType);
		}
		return true;
	}

	private void DisableActionKey(EInputControllerType inputControllerType)
	{
		if (IsCombination(inputControllerType))
		{
			List<string> currentKeyName = GetCurrentKeyName(inputControllerType);
			if (currentKeyName != null && currentKeyName.Count > 1)
			{
				InputSettingsManager.Instance.RemoveCombinationActionKeyMap(ActionOrAxisName, currentKeyName[0], (currentKeyName.Count > 1) ? currentKeyName[1] : "", BindingType);
			}
		}
		else if (ActionBinding != null)
		{
			int keyIndex = GetKeyIndex(inputControllerType);
			DisableActionBindingKey(keyIndex, inputControllerType);
		}
	}

	private bool SetAxisKey(string? newKeyName, EInputControllerType inputControllerType)
	{
		if (AxisBinding == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(newKeyName) && AxisBinding != null)
		{
			Dictionary<string, float> keyScaleMap = new Dictionary<string, float>();
			AxisBinding.SetKeys(keyScaleMap, BindingType);
			return true;
		}
		string text = null;
		float? num = null;
		Dictionary<string, float> axisKeyScaleMap = GetAxisKeyScaleMap();
		foreach (KeyValuePair<string, float> item in axisKeyScaleMap)
		{
			string key = item.Key;
			float value = item.Value;
			InputKey key2 = InputSettings.Instance.GetKey(key);
			if (key2 != null)
			{
				if ((key2.IsKeyboardKey || key2.IsMouseButton) && inputControllerType == EInputControllerType.Keyboard && value == PcAxisValue)
				{
					text = key;
					num = value;
					break;
				}
				if (key2.IsGamepadKey && inputControllerType == EInputControllerType.Gamepad && value == GamepadAxisValue)
				{
					text = key;
					num = value;
					break;
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			axisKeyScaleMap.Remove(text);
		}
		if (num.HasValue && num.GetValueOrDefault() != 0f && !string.IsNullOrEmpty(newKeyName))
		{
			string key3 = ConvertKeyToActionOrAxis(newKeyName);
			if (axisKeyScaleMap.TryGetValue(key3, out var value2) && !string.IsNullOrEmpty(text))
			{
				axisKeyScaleMap[text] = value2;
			}
			axisKeyScaleMap[key3] = num.Value;
		}
		AxisBinding.SetKeys(axisKeyScaleMap, BindingType);
		return true;
	}

	private void DisableAxisKey(EInputControllerType inputControllerType)
	{
		if (!IsCombination(inputControllerType))
		{
			DisableAxisBindingKey(inputControllerType);
		}
	}

	public void SetAxisBindingKeys(Dictionary<string, float> keyScaleMap, EInputBindingType bindingType)
	{
		AxisBinding?.SetKeys(keyScaleMap, bindingType);
	}

	public Dictionary<string, float> GetAxisKeyScaleMap()
	{
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		if (AxisBinding == null)
		{
			return dictionary;
		}
		Dictionary<string, InputAxisKey> inputAxisKeyMap = AxisBinding.GetInputAxisKeyMap(BindingType);
		if (inputAxisKeyMap == null)
		{
			return dictionary;
		}
		foreach (KeyValuePair<string, InputAxisKey> item in inputAxisKeyMap)
		{
			string key = item.Key;
			InputAxisKey value = item.Value;
			dictionary.Add(key, value.Scale);
		}
		return dictionary;
	}

	public int GetKeyIndex(EInputControllerType inputControllerType)
	{
		return inputControllerType switch
		{
			EInputControllerType.Keyboard => PcKeyIndex, 
			EInputControllerType.Gamepad => GamepadKeyIndex, 
			_ => -1, 
		};
	}

	public float GetKeyScale(EInputControllerType inputControllerType)
	{
		return inputControllerType switch
		{
			EInputControllerType.Keyboard => PcAxisValue, 
			EInputControllerType.Gamepad => GamepadAxisValue, 
			_ => 0f, 
		};
	}

	public bool IsAllowKey(string keyName)
	{
		if (AllowKeys == null || AllowKeys.Count <= 0)
		{
			return true;
		}
		return AllowKeys.Contains(keyName);
	}

	public bool IsAllowCombinationKey(string mainKeyName, string secondKeyName)
	{
		bool flag = false;
		if (AllowMainKeys != null && AllowMainKeys.Count > 0 && !AllowMainKeys.Contains(mainKeyName))
		{
			return false;
		}
		bool flag2 = false;
		if (AllowSecondKeys == null || AllowSecondKeys.Count <= 0)
		{
			return true;
		}
		return AllowSecondKeys.Contains(secondKeyName);
	}

	private bool IsSameKey(string? keyName1, string? keyName2)
	{
		if (keyName1 == null || keyName2 == null)
		{
			return false;
		}
		if (keyName1 == keyName2)
		{
			return true;
		}
		if ((keyName1.Contains(EKey.Gamepad_LeftTrigger) && keyName2.Contains(EKey.Gamepad_LeftTrigger)) || (keyName1.Contains(EKey.Gamepad_RightTrigger) && keyName2.Contains(EKey.Gamepad_RightTrigger)))
		{
			return true;
		}
		return false;
	}

	public bool HasKey(List<string> keyNameList, EInputControllerType inputControllerType)
	{
		if (keyNameList.Count > 1)
		{
			if (IsCombination(inputControllerType))
			{
				InputCombinationActionBinding inputCombinationActionBinding = FindCombinationActionBinding();
				if (inputCombinationActionBinding != null)
				{
					return inputCombinationActionBinding.HasKey(keyNameList[0], (keyNameList.Count > 1) ? keyNameList[1] : "", BindingType);
				}
				if (CombinationAxisBinding != null)
				{
					return CombinationAxisBinding.HasKey(keyNameList[0], (keyNameList.Count > 1) ? keyNameList[1] : "", BindingType);
				}
			}
			return false;
		}
		string keyName = keyNameList[0];
		if (ActionBinding != null)
		{
			int keyIndex = GetKeyIndex(inputControllerType);
			List<string> list = new List<string>();
			ActionBinding.GetKeyNameListByBindingType(list, BindingType);
			if (list == null || list.Count == 0)
			{
				return false;
			}
			string keyName2 = ((list.Count > keyIndex) ? list[keyIndex] : null);
			return IsSameKey(keyName2, keyName);
		}
		if (AxisBinding != null)
		{
			float keyScale = GetKeyScale(inputControllerType);
			InputAxisKey[] key = AxisBinding.GetKey(keyScale, BindingType);
			foreach (InputAxisKey inputAxisKey in key)
			{
				if (IsSameKey(inputAxisKey.KeyName, keyName))
				{
					return true;
				}
			}
		}
		return false;
	}

	public string GetActionOrAxisName()
	{
		return ActionOrAxisName;
	}

	public void ResetKey(EInputControllerType inputControllerType)
	{
		if (ActionOrAxisName == null || ActionOrAxisName == "")
		{
			return;
		}
		if (BothActionName != null && BothActionName.Count == 2)
		{
			InputSettingsManager.Instance.ResetActionKeyByName(BothActionName[0], BindingType);
			InputSettingsManager.Instance.ResetActionKeyByName(BothActionName[1], BindingType);
			return;
		}
		bool flag = IsCombination(inputControllerType);
		bool flag2 = IsOriginalCombinationActionSet.Contains(inputControllerType);
		if (flag | flag2)
		{
			if (IsActionOrAxis)
			{
				InputSettingsManager.Instance.ResetCombinationActionKeyByName(ActionOrAxisName, inputControllerType, BindingType);
			}
			if (flag != flag2)
			{
				if (IsActionOrAxis)
				{
					InputSettingsManager.Instance.ResetActionKeyByName(ActionOrAxisName, BindingType);
				}
				else
				{
					InputSettingsManager.Instance.ResetAxisKeyByName(ActionOrAxisName, BindingType);
				}
			}
		}
		else if (IsActionOrAxis)
		{
			InputSettingsManager.Instance.ResetActionKeyByName(ActionOrAxisName, BindingType);
		}
		else
		{
			InputSettingsManager.Instance.ResetAxisKeyByName(ActionOrAxisName, BindingType);
		}
	}
}
