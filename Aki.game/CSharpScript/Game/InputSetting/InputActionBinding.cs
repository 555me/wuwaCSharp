using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Module.Menu;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class InputActionBinding
{
	private string? ActionName;

	private int ConfigId;

	private Nullable Config;

	private EActionMappingType ActionMappingType;

	private List<string> PcKeys = new List<string>();

	private List<string> GamepadKeys = new List<string>();

	private List<string> KeyNameList = new List<string>();

	private readonly Dictionary<EKeySettingExclusiveType, int> KeyboardVersionMap = new Dictionary<EKeySettingExclusiveType, int>();

	private readonly Dictionary<EKeySettingExclusiveType, int> GamepadVersionMap = new Dictionary<EKeySettingExclusiveType, int>();

	private readonly Dictionary<EInputBindingType, List<string>> KeyNameListToBindingTypeMap = new Dictionary<EInputBindingType, List<string>>();

	private readonly Dictionary<EInputBindingType, List<string>> PcKeysToBindingTypeMap = new Dictionary<EInputBindingType, List<string>>();

	private readonly Dictionary<EInputBindingType, List<string>> GamepadKeysToBindingTypeMap = new Dictionary<EInputBindingType, List<string>>();

	private EInputBindingType LastBindingType;

	public EInputBindingType CurrentBindingType;

	public void Initialize(ActionMapping config)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		ActionName = config.ActionName;
		Config = config;
		ActionMapping value = Config.Value;
		ConfigId = value.Id;
		value = Config.Value;
		ActionMappingType = (EActionMappingType)value.ActionType;
		CurrentBindingType = (EInputBindingType)NoLinq.FirstOrDefault<int>((IEnumerable<int>)config.GetExclusiveTypeListArray());
		LastBindingType = CurrentBindingType;
		DicIntInt value2;
		for (int i = 0; i < config.KeyboardVersionMapLength; i++)
		{
			Nullable val = config.KeyboardVersionMap(i);
			Dictionary<EKeySettingExclusiveType, int> keyboardVersionMap = KeyboardVersionMap;
			value2 = val.Value;
			int key = value2.Key;
			value2 = val.Value;
			keyboardVersionMap[(EKeySettingExclusiveType)key] = value2.Value;
		}
		for (int j = 0; j < config.GamepadVersionMapLength; j++)
		{
			Nullable val2 = config.GamepadVersionMap(j);
			Dictionary<EKeySettingExclusiveType, int> gamepadVersionMap = GamepadVersionMap;
			value2 = val2.Value;
			int key2 = value2.Key;
			value2 = val2.Value;
			gamepadVersionMap[(EKeySettingExclusiveType)key2] = value2.Value;
		}
	}

	public void Clear()
	{
		ActionName = null;
		ActionMappingType = EActionMappingType.None;
		Config = null;
		PcKeys.Clear();
		GamepadKeys.Clear();
		KeyNameList.Clear();
		KeyNameListToBindingTypeMap.Clear();
		PcKeysToBindingTypeMap.Clear();
		GamepadKeysToBindingTypeMap.Clear();
	}

	public string? GetActionName()
	{
		return ActionName;
	}

	public void SetKeyboardVersion(int version, EKeySettingExclusiveType type)
	{
		KeyboardVersionMap[type] = version;
	}

	public int GetKeyboardVersion(EKeySettingExclusiveType type)
	{
		return KeyboardVersionMap.GetValueOrDefault(type, 0);
	}

	public void SetGamepadVersion(int version, EKeySettingExclusiveType type)
	{
		GamepadVersionMap[type] = version;
	}

	public int GetGamepadVersion(EKeySettingExclusiveType type)
	{
		if (GamepadVersionMap.TryGetValue(type, out var value))
		{
			return value;
		}
		return 0;
	}

	public InputActionKey? GetCurrentPlatformKeyByIndex(int index)
	{
		if (Info.Instance.IsInKeyBoard())
		{
			return GetPcKeyByIndex(index);
		}
		if (Info.Instance.IsInGamepad())
		{
			return GetGamepadKeyByIndex(index);
		}
		return null;
	}

	public InputKey? GetCurrentPlatformKey()
	{
		if (Info.Instance.IsInKeyBoard())
		{
			return GetPcKey();
		}
		if (Info.Instance.IsInGamepad())
		{
			return GetGamepadKey();
		}
		return null;
	}

	public InputActionKey? GetPcKeyByIndex(int index)
	{
		if (index < 0 || index >= PcKeys.Count)
		{
			return null;
		}
		return InputSettings.Instance.GetInputActionKey(ActionName, PcKeys[index], CurrentBindingType);
	}

	public InputKey? GetPcKey()
	{
		if (PcKeys.Count == 0)
		{
			return null;
		}
		string key = PcKeys[0];
		return InputSettings.Instance.GetKey(key);
	}

	public InputActionKey? GetGamepadKeyByIndex(int index)
	{
		if (index < 0 || index >= GamepadKeys.Count)
		{
			return null;
		}
		return InputSettings.Instance.GetInputActionKey(ActionName, GamepadKeys[index], CurrentBindingType);
	}

	public InputKey? GetGamepadKey()
	{
		if (GamepadKeys.Count == 0)
		{
			return null;
		}
		string key = GamepadKeys[0];
		return InputSettings.Instance.GetKey(key);
	}

	public void GetAllPcKeyNameMap(Dictionary<EInputBindingType, List<string>> keyMapRef)
	{
		foreach (KeyValuePair<EInputBindingType, List<string>> item in PcKeysToBindingTypeMap)
		{
			keyMapRef[item.Key] = item.Value;
		}
	}

	public void GetPcKeyNameList(List<string> keyListRef)
	{
		foreach (string pcKey in PcKeys)
		{
			keyListRef.Add(pcKey);
		}
	}

	public IReadOnlyList<string> GetPcKeyNameList()
	{
		return PcKeys;
	}

	public void GetPcKeyNameListByBindingType(List<string> keyListRef, EInputBindingType bindingType, bool fallbackToOriginal = false)
	{
		if (!PcKeysToBindingTypeMap.TryGetValue(bindingType, out List<string> value) & fallbackToOriginal)
		{
			PcKeysToBindingTypeMap.TryGetValue(EInputBindingType.Original, out value);
		}
		if (value == null)
		{
			return;
		}
		foreach (string item in value)
		{
			keyListRef.Add(item);
		}
	}

	public IReadOnlyList<string> GetPcKeyNameListReadonly()
	{
		return PcKeys;
	}

	public void GetAllGamepadKeyNameMap(Dictionary<EInputBindingType, List<string>> keyMapRef)
	{
		foreach (KeyValuePair<EInputBindingType, List<string>> item in GamepadKeysToBindingTypeMap)
		{
			keyMapRef[item.Key] = item.Value;
		}
	}

	public void GetGamepadKeyNameList(List<string> keyListRef)
	{
		foreach (string gamepadKey in GamepadKeys)
		{
			keyListRef.Add(gamepadKey);
		}
	}

	public IReadOnlyList<string> GetGamepadKeyNameList()
	{
		return GamepadKeys;
	}

	public void GetGamepadKeyNameListByBindingType(List<string> keyListRef, EInputBindingType bindingType, bool fallbackToOriginal = false)
	{
		if (!GamepadKeysToBindingTypeMap.TryGetValue(bindingType, out List<string> value) & fallbackToOriginal)
		{
			GamepadKeysToBindingTypeMap.TryGetValue(EInputBindingType.Original, out value);
		}
		if (value == null)
		{
			return;
		}
		foreach (string item in value)
		{
			keyListRef.Add(item);
		}
	}

	public IReadOnlyList<string> GetGamepadKeyNameListReadonly()
	{
		return GamepadKeys;
	}

	public void GetKeyNameList(List<string> keyListRef)
	{
		foreach (string keyName in KeyNameList)
		{
			keyListRef.Add(keyName);
		}
	}

	public IReadOnlyList<string> GetKeyNameList()
	{
		return KeyNameList;
	}

	public void GetKeyNameListByBindingType(List<string> keyListRef, EInputBindingType bindingType)
	{
		if (KeyNameListToBindingTypeMap.TryGetValue(bindingType, out List<string> value))
		{
			keyListRef.AddRange(value);
		}
	}

	public void GetCurrentPlatformKeyNameList(List<string> keyListRef)
	{
		if (Info.Instance.IsInKeyBoard())
		{
			GetPcKeyNameList(keyListRef);
		}
		else if (Info.Instance.IsInGamepad())
		{
			GetGamepadKeyNameList(keyListRef);
		}
	}

	public IReadOnlyList<string> GetCurrentPlatformKeyNameList()
	{
		if (Info.Instance.IsInKeyBoard())
		{
			return GetPcKeyNameList();
		}
		if (Info.Instance.IsInGamepad())
		{
			return GetGamepadKeyNameList();
		}
		return Array.Empty<string>();
	}

	public void GetCurrentGamepadKeyNameList(List<string> keyListRef)
	{
		GetGamepadKeyNameList(keyListRef);
	}

	public IReadOnlyList<string> GetCurrentGamepadKeyNameList()
	{
		return GetGamepadKeyNameList();
	}

	public bool HasKey(string keyName)
	{
		return InputSettings.Instance.GetInputActionKeyMapByBindingType(ActionName, CurrentBindingType)?.ContainsKey(keyName) ?? false;
	}

	public bool HasAnyKey()
	{
		return KeyNameList.Count > 0;
	}

	public void SwitchKeysByBindingType(EInputBindingType bindingType, bool allowDiff, HashSet<string> combinationChangedActionNames)
	{
		List<string> list = PcKeysToBindingTypeMap.GetValueOrDefault(bindingType) ?? PcKeysToBindingTypeMap.GetValueOrDefault(EInputBindingType.Original);
		List<string> list2 = GamepadKeysToBindingTypeMap.GetValueOrDefault(bindingType) ?? GamepadKeysToBindingTypeMap.GetValueOrDefault(EInputBindingType.Original);
		if (list == null && list2 == null)
		{
			return;
		}
		if (allowDiff && KeyNameListEqualsConcat(KeyNameList, list, list2))
		{
			if (!TryReuseCachedState(bindingType))
			{
				List<string> list3 = ConcatKeyNameList(list, list2);
				InputSettings.Instance.SetActionMappingApplyInputSettings(ActionName, list3, bindingType, applyRemoveInputSettings: false, applyAddInputSettings: false);
				KeyNameListToBindingTypeMap[bindingType] = list3;
				CurrentBindingType = bindingType;
				KeyNameList = list3;
				RefreshKeyList();
			}
			LastBindingType = bindingType;
			if (combinationChangedActionNames.Contains(ActionName))
			{
				InputActionKeyChangeBatch.Notify(ActionName);
			}
		}
		else
		{
			CurrentBindingType = bindingType;
			SetKeys(ConcatKeyNameList(list, list2), bindingType);
			LastBindingType = CurrentBindingType;
		}
	}

	private bool TryReuseCachedState(EInputBindingType bindingType)
	{
		if (!KeyNameListToBindingTypeMap.TryGetValue(bindingType, out List<string> value) || !PcKeysToBindingTypeMap.TryGetValue(bindingType, out List<string> value2) || !GamepadKeysToBindingTypeMap.TryGetValue(bindingType, out List<string> value3))
		{
			return false;
		}
		if (!KeyNameListEqualsConcat(value, value2, value3))
		{
			return false;
		}
		Dictionary<string, InputActionKey> inputActionKeyMapByBindingType = InputSettings.Instance.GetInputActionKeyMapByBindingType(ActionName, bindingType);
		if (inputActionKeyMapByBindingType == null || inputActionKeyMapByBindingType.Count != value.Count)
		{
			return false;
		}
		foreach (string item in value)
		{
			if (!inputActionKeyMapByBindingType.ContainsKey(item))
			{
				return false;
			}
		}
		CurrentBindingType = bindingType;
		KeyNameList = value;
		PcKeys = value2;
		GamepadKeys = value3;
		return true;
	}

	private static List<string> ConcatKeyNameList(List<string>? pcKeys, List<string>? gamepadKeys)
	{
		List<string> list = new List<string>((pcKeys?.Count ?? 0) + (gamepadKeys?.Count ?? 0));
		if (pcKeys != null)
		{
			list.AddRange(pcKeys);
		}
		if (gamepadKeys != null)
		{
			list.AddRange(gamepadKeys);
		}
		return list;
	}

	private static bool KeyNameListEqualsConcat(List<string> keyNameList, List<string>? pcKeys, List<string>? gamepadKeys)
	{
		int num = pcKeys?.Count ?? 0;
		int num2 = gamepadKeys?.Count ?? 0;
		if (keyNameList.Count != num + num2)
		{
			return false;
		}
		for (int i = 0; i < num; i++)
		{
			if (keyNameList[i] != pcKeys[i])
			{
				return false;
			}
		}
		for (int j = 0; j < num2; j++)
		{
			if (keyNameList[num + j] != gamepadKeys[j])
			{
				return false;
			}
		}
		return true;
	}

	public void SetKeys(List<string> keys, EInputBindingType bindingType)
	{
		KeyNameListToBindingTypeMap[bindingType] = keys;
		if (CurrentBindingType == bindingType)
		{
			InputSettings.Instance.SetActionMapping(ActionName, keys, LastBindingType, bindingType);
			KeyNameList = keys;
			RefreshKeyList();
			InputActionKeyChangeBatch.Notify(ActionName);
		}
		else
		{
			InputSettings.Instance.SetActionMappingApplyInputSettings(ActionName, keys, bindingType, applyRemoveInputSettings: false, applyAddInputSettings: false);
			RefreshKeyListByBindingType(bindingType);
		}
	}

	public void SetDeviceKeys(IReadOnlyList<string> pcKeys, IReadOnlyList<string> gamepadKeys, EInputBindingType bindingType)
	{
		PcKeysToBindingTypeMap[bindingType] = new List<string>(pcKeys);
		GamepadKeysToBindingTypeMap[bindingType] = new List<string>(gamepadKeys);
		List<string> list = new List<string>(pcKeys);
		list.AddRange(gamepadKeys);
		SetKeys(list, bindingType);
	}

	public void SetKeyboardKeys(IReadOnlyList<string> keyboardKeys, EInputBindingType bindingType)
	{
		List<string> list = new List<string>(keyboardKeys);
		if (GamepadKeysToBindingTypeMap.TryGetValue(bindingType, out List<string> value))
		{
			list.AddRange(value);
		}
		SetKeys(list, bindingType);
	}

	public void SetKeyboardKeysWithoutOriginal(IReadOnlyList<string> keyboardKeys)
	{
		EInputBindingType[] inputBindingTypesArray = InputBindingDefine.inputBindingTypesArray;
		foreach (EInputBindingType eInputBindingType in inputBindingTypesArray)
		{
			if (eInputBindingType != EInputBindingType.Original)
			{
				SetKeyboardKeys(keyboardKeys, eInputBindingType);
			}
		}
	}

	public void SetGamepadKeys(IReadOnlyList<string> gamepadKeys, EInputBindingType bindingType)
	{
		List<string> list = new List<string>();
		if (PcKeysToBindingTypeMap.TryGetValue(bindingType, out List<string> value))
		{
			list.AddRange(value);
		}
		list.AddRange(gamepadKeys);
		SetKeys(list, bindingType);
	}

	public void SetGamepadKeysWithoutOriginal(IReadOnlyList<string> gamepadKeys)
	{
		foreach (EInputBindingType key in PcKeysToBindingTypeMap.Keys)
		{
			if (key != EInputBindingType.Original)
			{
				SetGamepadKeys(gamepadKeys, key);
			}
		}
	}

	public void RefreshKeysByActionMappings(TArray<FInputActionKeyMapping> actionMappings, EInputBindingType bindingType)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<string> orCreateKeyNameList = GetOrCreateKeyNameList(bindingType);
		orCreateKeyNameList.Clear();
		for (int num = actionMappings.Num() - 1; num >= 0; num--)
		{
			string item = ((object)actionMappings.Get(num).Key.KeyName/*cast due to constrained. prefix*/).ToString();
			orCreateKeyNameList.Add(item);
		}
		if (CurrentBindingType == bindingType)
		{
			KeyNameList = orCreateKeyNameList;
			RefreshKeyList();
			InputActionKeyChangeBatch.Notify(ActionName);
		}
		else
		{
			RefreshKeyListByBindingType(bindingType);
		}
	}

	public void AddKeys(Span<string> keys, EInputBindingType bindingType)
	{
		List<string> orCreateKeyNameList = GetOrCreateKeyNameList(bindingType);
		Span<string> span = keys;
		for (int i = 0; i < span.Length; i++)
		{
			string item = span[i];
			if (!orCreateKeyNameList.Contains(item))
			{
				orCreateKeyNameList.Add(item);
			}
		}
		if (CurrentBindingType == bindingType)
		{
			span = keys;
			for (int i = 0; i < span.Length; i++)
			{
				string keyName = span[i];
				InputSettings.Instance.AddActionMapping(ActionName, keyName, bindingType, needApply: true);
			}
			KeyNameList = orCreateKeyNameList;
			RefreshKeyList();
		}
		else
		{
			RefreshKeyListByBindingType(bindingType);
		}
	}

	public void RemoveKeys(Span<string> keys, EInputBindingType bindingType)
	{
		List<string> orCreateKeyNameList = GetOrCreateKeyNameList(bindingType);
		Span<string> span = keys;
		for (int i = 0; i < span.Length; i++)
		{
			string item = span[i];
			orCreateKeyNameList.Remove(item);
		}
		if (CurrentBindingType == bindingType)
		{
			span = keys;
			for (int i = 0; i < span.Length; i++)
			{
				string keyName = span[i];
				InputSettings.Instance.RemoveActionMapping(ActionName, keyName, bindingType, applyInputSettings: true, rebuildKeyMaps: true);
			}
			KeyNameList = orCreateKeyNameList;
			RefreshKeyList();
		}
		else
		{
			RefreshKeyListByBindingType(bindingType);
		}
	}

	public void ClearAllKeys()
	{
		PcKeys.Clear();
		GamepadKeys.Clear();
		KeyNameList.Clear();
		InputSettings.Instance.ClearActionMapping(ActionName);
	}

	public void ResetKeyStateToConfigBaseline()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		PcKeys.Clear();
		GamepadKeys.Clear();
		KeyNameList.Clear();
		KeyNameListToBindingTypeMap.Clear();
		PcKeysToBindingTypeMap.Clear();
		GamepadKeysToBindingTypeMap.Clear();
		Nullable config = Config;
		int currentBindingType;
		if (config.HasValue)
		{
			ActionMapping valueOrDefault = config.GetValueOrDefault();
			currentBindingType = NoLinq.FirstOrDefault<int>((IEnumerable<int>)valueOrDefault.GetExclusiveTypeListArray());
		}
		else
		{
			currentBindingType = 0;
		}
		CurrentBindingType = (EInputBindingType)currentBindingType;
		LastBindingType = CurrentBindingType;
		ResetVersionMapsFromConfig();
		InputSettings.Instance.ClearActionMapping(ActionName);
	}

	public void ResetVersionMapsFromConfig()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		KeyboardVersionMap.Clear();
		GamepadVersionMap.Clear();
		if (Config.HasValue)
		{
			ActionMapping value = Config.Value;
			DicIntInt value2;
			for (int i = 0; i < value.KeyboardVersionMapLength; i++)
			{
				Nullable val = value.KeyboardVersionMap(i);
				Dictionary<EKeySettingExclusiveType, int> keyboardVersionMap = KeyboardVersionMap;
				value2 = val.Value;
				int key = value2.Key;
				value2 = val.Value;
				keyboardVersionMap[(EKeySettingExclusiveType)key] = value2.Value;
			}
			for (int j = 0; j < value.GamepadVersionMapLength; j++)
			{
				Nullable val2 = value.GamepadVersionMap(j);
				Dictionary<EKeySettingExclusiveType, int> gamepadVersionMap = GamepadVersionMap;
				value2 = val2.Value;
				int key2 = value2.Key;
				value2 = val2.Value;
				gamepadVersionMap[(EKeySettingExclusiveType)key2] = value2.Value;
			}
		}
	}

	public Nullable GetActionMappingConfig()
	{
		return Config;
	}

	public int GetConfigId()
	{
		return ConfigId;
	}

	public EActionMappingType GetActionMappingType()
	{
		return ActionMappingType;
	}

	private void RefreshKeyListByBindingType(EInputBindingType bindingType)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (KeyNameListToBindingTypeMap.TryGetValue(bindingType, out List<string> value))
		{
			foreach (string item in value)
			{
				InputKey key = InputSettings.Instance.GetKey(item);
				if (key != null)
				{
					if (key.IsKeyboardKey || key.IsMouseButton)
					{
						list.Add(item);
					}
					else if (key.IsGamepadKey)
					{
						list2.Add(item);
					}
					else if (key.IsPcPsTouchPadKey)
					{
						list2.Add(item);
					}
				}
			}
		}
		if (list.Count == 0 && !PcKeysToBindingTypeMap.ContainsKey(bindingType) && PcKeysToBindingTypeMap.TryGetValue(EInputBindingType.Original, out List<string> value2))
		{
			list = value2;
		}
		if (list2.Count == 0 && !GamepadKeysToBindingTypeMap.ContainsKey(bindingType) && GamepadKeysToBindingTypeMap.TryGetValue(EInputBindingType.Original, out List<string> value3))
		{
			list2 = value3;
		}
		if (CurrentBindingType == bindingType)
		{
			PcKeys = list;
			GamepadKeys = list2;
		}
		PcKeysToBindingTypeMap[bindingType] = list;
		GamepadKeysToBindingTypeMap[bindingType] = list2;
	}

	private void RefreshKeyList()
	{
		RefreshKeyListByBindingType(CurrentBindingType);
	}

	public void ConvertSort()
	{
		InputSettingsManager instance = InputSettingsManager.Instance;
		List<string> configPcKeys;
		(configPcKeys, _) = instance.ReadEffectiveActionDefaults(ActionName, CurrentBindingType, EInputControllerType.Keyboard, instance.CurrentDeviceLang);
		KeyNameList.Sort((string aKeyName, string bKeyName) =>
		{
			bool flag = InputSettings.Instance.IsKeyboardKey(aKeyName) || InputSettings.Instance.IsMouseButton(aKeyName);
			bool flag2 = InputSettings.Instance.IsKeyboardKey(bKeyName) || InputSettings.Instance.IsMouseButton(bKeyName);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			if (flag == flag2)
			{
				int num = configPcKeys.IndexOf(aKeyName);
				int num2 = configPcKeys.IndexOf(bKeyName);
				if (num != -1 && num2 != -1)
				{
					if (num >= num2)
					{
						return 1;
					}
					return -1;
				}
			}
			bool flag3 = InputSettings.Instance.IsGamepadKey(aKeyName);
			bool flag4 = InputSettings.Instance.IsGamepadKey(bKeyName);
			return (flag3 != flag4) ? ((!flag3) ? 1 : (-1)) : 0;
		});
		SetKeys(KeyNameList, CurrentBindingType);
	}

	public Dictionary<EInputBindingType, List<string>> GetKeyNameListToBindingTypeMap()
	{
		return KeyNameListToBindingTypeMap;
	}

	public Dictionary<EInputBindingType, List<string>> GetCopyKeyNameListToBindingTypeMap()
	{
		return new Dictionary<EInputBindingType, List<string>>(KeyNameListToBindingTypeMap);
	}

	private List<string> GetOrCreateKeyNameList(EInputBindingType bindingType)
	{
		if (!KeyNameListToBindingTypeMap.TryGetValue(bindingType, out List<string> value))
		{
			value = (KeyNameListToBindingTypeMap[bindingType] = new List<string>());
		}
		return value;
	}
}
