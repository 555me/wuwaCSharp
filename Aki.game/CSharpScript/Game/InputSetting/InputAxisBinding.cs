using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.KeySetting;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class InputAxisBinding
{
	private string? AxisName;

	private Nullable Config;

	private EAxisMappingType AxisMappingType;

	private readonly List<string> PcKeys = new List<string>();

	private readonly List<string> GamepadKeys = new List<string>();

	private List<string> KeyNameList = new List<string>();

	private readonly Dictionary<EKeySettingExclusiveType, int> KeyboardVersionMap = new Dictionary<EKeySettingExclusiveType, int>();

	private readonly Dictionary<EKeySettingExclusiveType, int> GamepadVersionMap = new Dictionary<EKeySettingExclusiveType, int>();

	private readonly Dictionary<EInputBindingType, Dictionary<string, float>> KeyNameListToBindingTypeMap = new Dictionary<EInputBindingType, Dictionary<string, float>>();

	private readonly Dictionary<EInputBindingType, Dictionary<string, float>> PcKeysToBindingTypeMap = new Dictionary<EInputBindingType, Dictionary<string, float>>();

	private readonly Dictionary<EInputBindingType, Dictionary<string, float>> GamepadKeysToBindingTypeMap = new Dictionary<EInputBindingType, Dictionary<string, float>>();

	private EInputBindingType LastBindingType;

	private EInputBindingType CurrentBindingType;

	public void Initialize(AxisMapping config)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		AxisName = config.AxisName;
		Config = config;
		AxisMapping value = Config.Value;
		AxisMappingType = (EAxisMappingType)value.AxisType;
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
		AxisName = null;
		AxisMappingType = EAxisMappingType.None;
		Config = null;
		PcKeysToBindingTypeMap.Clear();
		GamepadKeysToBindingTypeMap.Clear();
	}

	public string? GetAxisName()
	{
		return AxisName;
	}

	public void SetKeyboardVersion(int version, EKeySettingExclusiveType type)
	{
		KeyboardVersionMap[type] = version;
	}

	public int GetKeyboardVersion(EKeySettingExclusiveType type)
	{
		if (KeyboardVersionMap.TryGetValue(type, out var value))
		{
			return value;
		}
		return 0;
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

	public Dictionary<EInputBindingType, Dictionary<string, InputAxisKey>>? GetAllInputAxisKeyMap()
	{
		return InputSettings.Instance.GetInputAxisKeyMapByBindingType(AxisName);
	}

	public Dictionary<string, InputAxisKey>? GetInputAxisKeyMap(EInputBindingType bindingType)
	{
		return InputSettings.Instance.GetInputAxisKeyMap(AxisName, bindingType);
	}

	public InputAxisKey? GetCurrentPlatformKey()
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

	public InputAxisKey? GetCurrentPlatformKeyByIndex(int index)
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

	public InputAxisKey? GetPcKeyByIndex(int index)
	{
		if (index >= PcKeys.Count)
		{
			return null;
		}
		return InputSettings.Instance.GetInputAxisKey(AxisName, PcKeys[index], CurrentBindingType);
	}

	public InputAxisKey? GetPcKey()
	{
		int num = 0;
		if (num < PcKeys.Count)
		{
			string keyName = PcKeys[num];
			return InputSettings.Instance.GetInputAxisKey(AxisName, keyName, CurrentBindingType);
		}
		return null;
	}

	public InputAxisKey? GetGamepadKeyByIndex(int index)
	{
		if (index >= GamepadKeys.Count)
		{
			return null;
		}
		return InputSettings.Instance.GetInputAxisKey(AxisName, GamepadKeys[index], CurrentBindingType);
	}

	public InputAxisKey? GetGamepadKey()
	{
		int num = 0;
		if (num < GamepadKeys.Count)
		{
			string keyName = GamepadKeys[num];
			return InputSettings.Instance.GetInputAxisKey(AxisName, keyName, CurrentBindingType);
		}
		return null;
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

	public void GetPcKeyNameMapByBindingType(Dictionary<string, float> keyMapRef, EInputBindingType bindingType)
	{
		Dictionary<string, float> value = null;
		if (!PcKeysToBindingTypeMap.TryGetValue(bindingType, out value))
		{
			value = new Dictionary<string, float>();
		}
		foreach (KeyValuePair<string, float> item in value)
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

	public void GetGamepadKeyNameMapByBindingType(Dictionary<string, float> keyMapRef, EInputBindingType bindingType)
	{
		if (GamepadKeysToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, float> value))
		{
			DictionaryExtension.AddRange<string, float>((IDictionary<string, float>)keyMapRef, (IEnumerable<KeyValuePair<string, float>>)value);
		}
	}

	public void GetAllPcKeyScaleMap(Dictionary<EInputBindingType, Dictionary<string, float>> keyMapRef)
	{
		DictionaryExtension.AddRange<EInputBindingType, Dictionary<string, float>>((IDictionary<EInputBindingType, Dictionary<string, float>>)keyMapRef, (IEnumerable<KeyValuePair<EInputBindingType, Dictionary<string, float>>>)PcKeysToBindingTypeMap);
	}

	public IReadOnlyDictionary<EInputBindingType, Dictionary<string, float>> GetAllPcKeyScaleMap()
	{
		return PcKeysToBindingTypeMap;
	}

	public Dictionary<string, float> GetPcKeyScaleMap(Dictionary<string, float> keyScaleMapRef, EInputBindingType bindingType)
	{
		Dictionary<string, float> value = null;
		if (!PcKeysToBindingTypeMap.TryGetValue(bindingType, out value))
		{
			value = new Dictionary<string, float>();
		}
		foreach (KeyValuePair<string, float> item in value)
		{
			keyScaleMapRef[item.Key] = item.Value;
		}
		return keyScaleMapRef;
	}

	public void GetAllGamepadKeyScaleMap(Dictionary<EInputBindingType, Dictionary<string, float>> keyMapRef)
	{
		foreach (KeyValuePair<EInputBindingType, Dictionary<string, float>> item in GamepadKeysToBindingTypeMap)
		{
			keyMapRef[item.Key] = item.Value;
		}
	}

	public IReadOnlyDictionary<EInputBindingType, Dictionary<string, float>> GetAllGamepadKeyScaleMap()
	{
		return GamepadKeysToBindingTypeMap;
	}

	public Dictionary<string, float> GetGamepadKeyScaleMap(Dictionary<string, float> keyScaleMapRef, EInputBindingType bindingType)
	{
		Dictionary<string, float> value = null;
		if (!GamepadKeysToBindingTypeMap.TryGetValue(bindingType, out value))
		{
			value = new Dictionary<string, float>();
		}
		foreach (KeyValuePair<string, float> item in value)
		{
			keyScaleMapRef[item.Key] = item.Value;
		}
		return keyScaleMapRef;
	}

	public void GetKeyNameList(List<string> keyListRef)
	{
		foreach (string keyName in KeyNameList)
		{
			keyListRef.Add(keyName);
		}
	}

	public void GetKeyNameListByBindingType(List<string> keyListRef, EInputBindingType bindingType)
	{
		Dictionary<string, float> value = null;
		if (!KeyNameListToBindingTypeMap.TryGetValue(bindingType, out value))
		{
			value = new Dictionary<string, float>();
		}
		foreach (string key in value.Keys)
		{
			keyListRef.Add(key);
		}
	}

	public bool HasKey(string keyName)
	{
		return InputSettings.Instance.GetInputAxisKeyMap(AxisName, CurrentBindingType)?.ContainsKey(keyName) ?? false;
	}

	public bool HasAnyKey()
	{
		return KeyNameList.Count > 0;
	}

	public InputAxisKey[] GetKey(float axisValue, EInputBindingType bindingType)
	{
		List<InputAxisKey> list = new List<InputAxisKey>();
		Dictionary<string, InputAxisKey> inputAxisKeyMap = InputSettings.Instance.GetInputAxisKeyMap(AxisName, bindingType);
		if (inputAxisKeyMap == null)
		{
			return new InputAxisKey[0];
		}
		foreach (InputAxisKey value in inputAxisKeyMap.Values)
		{
			if (value.Scale == axisValue)
			{
				list.Add(value);
			}
		}
		InputAxisKey[] array = new InputAxisKey[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = list[i];
		}
		return array;
	}

	public void SwitchKeysByBindingType(EInputBindingType bindingType, bool allowDiff)
	{
		Dictionary<string, float> value = null;
		if (!PcKeysToBindingTypeMap.TryGetValue(bindingType, out value))
		{
			PcKeysToBindingTypeMap.TryGetValue(EInputBindingType.Original, out value);
		}
		Dictionary<string, float> value2 = null;
		if (!GamepadKeysToBindingTypeMap.TryGetValue(bindingType, out value2))
		{
			GamepadKeysToBindingTypeMap.TryGetValue(EInputBindingType.Original, out value2);
		}
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		if (value != null)
		{
			foreach (KeyValuePair<string, float> item in value)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		if (value2 != null)
		{
			foreach (KeyValuePair<string, float> item2 in value2)
			{
				dictionary[item2.Key] = item2.Value;
			}
		}
		if (dictionary.Count <= 0)
		{
			return;
		}
		if (allowDiff && AxisKeyScaleMapsEqual(dictionary, KeyNameListToBindingTypeMap.GetValueOrDefault(CurrentBindingType)))
		{
			InputSettings.Instance.SetAxisMappingWithoutInputSettings(AxisName, dictionary, bindingType);
			KeyNameListToBindingTypeMap[bindingType] = dictionary;
			CurrentBindingType = bindingType;
			LastBindingType = bindingType;
			List<string> list = new List<string>(dictionary.Count);
			foreach (string key in dictionary.Keys)
			{
				list.Add(key);
			}
			KeyNameList = list;
			RefreshKeyList();
		}
		else
		{
			CurrentBindingType = bindingType;
			SetKeys(dictionary, bindingType);
			LastBindingType = CurrentBindingType;
		}
	}

	private static bool AxisKeyScaleMapsEqual(Dictionary<string, float> a, Dictionary<string, float>? b)
	{
		if (b == null || a.Count != b.Count)
		{
			return false;
		}
		foreach (KeyValuePair<string, float> item in a)
		{
			if (!b.TryGetValue(item.Key, out var value) || value != item.Value)
			{
				return false;
			}
		}
		return true;
	}

	public void SetKeys(Dictionary<string, float> keyScaleMap, EInputBindingType bindingType)
	{
		KeyNameListToBindingTypeMap[bindingType] = keyScaleMap;
		if (CurrentBindingType == bindingType)
		{
			InputSettings.Instance.SetAxisMapping(AxisName, keyScaleMap, LastBindingType, bindingType);
			List<string> list = new List<string>();
			foreach (string key in keyScaleMap.Keys)
			{
				list.Add(key);
			}
			KeyNameList = list;
			RefreshKeyList();
		}
		else
		{
			InputSettings.Instance.SetAxisMappingWithoutInputSettings(AxisName, keyScaleMap, bindingType);
			RefreshKeyListByBindingType(bindingType);
		}
	}

	public void SetAllKeys(Dictionary<string, float> keyScaleMap)
	{
		foreach (EInputBindingType key in KeyNameListToBindingTypeMap.Keys)
		{
			SetKeys(keyScaleMap, key);
		}
	}

	public void SetKeyboardKeys(Dictionary<string, float> keyboardScaleMap, EInputBindingType bindingType)
	{
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		foreach (KeyValuePair<string, float> item in keyboardScaleMap)
		{
			dictionary[item.Key] = item.Value;
		}
		GetGamepadKeyScaleMap(dictionary, bindingType);
		SetKeys(dictionary, bindingType);
	}

	public void SetKeyboardKeysWithoutOriginal(Dictionary<string, float> keyboardScaleMap)
	{
		for (int i = 0; i < InputBindingDefine.inputBindingTypesArray.Length; i++)
		{
			EInputBindingType eInputBindingType = InputBindingDefine.inputBindingTypesArray[i];
			if (eInputBindingType != EInputBindingType.Original)
			{
				SetKeyboardKeys(keyboardScaleMap, eInputBindingType);
			}
		}
	}

	public void SetGamepadKeys(Dictionary<string, float> gamepadScaleMap, EInputBindingType bindingType)
	{
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		foreach (KeyValuePair<string, float> item in gamepadScaleMap)
		{
			dictionary[item.Key] = item.Value;
		}
		GetPcKeyScaleMap(dictionary, bindingType);
		SetKeys(dictionary, bindingType);
	}

	public void SetGamepadKeysWithoutOriginal(Dictionary<string, float> gamepadScaleMap)
	{
		foreach (EInputBindingType key in PcKeysToBindingTypeMap.Keys)
		{
			if (key != EInputBindingType.Original)
			{
				SetGamepadKeys(gamepadScaleMap, key);
			}
		}
	}

	public void RefreshKeys(TArray<FInputAxisKeyMapping> axisMappings, EInputBindingType bindingType)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, float> orCreateKeyNameMap = GetOrCreateKeyNameMap(bindingType);
		orCreateKeyNameMap.Clear();
		for (int num = axisMappings.Num() - 1; num >= 0; num--)
		{
			FInputAxisKeyMapping val = axisMappings.Get(num);
			string key = ((object)val.Key.KeyName/*cast due to constrained. prefix*/).ToString();
			orCreateKeyNameMap[key] = val.Scale;
		}
		if (CurrentBindingType == bindingType)
		{
			List<string> list = new List<string>();
			foreach (string key2 in orCreateKeyNameMap.Keys)
			{
				list.Add(key2);
			}
			KeyNameList = list;
			RefreshKeyList();
			EventSystem.Instance.Emit(EEventName.OnAxisKeyChanged, AxisName);
		}
		else
		{
			RefreshKeyListByBindingType(bindingType);
		}
	}

	public void ClearAllKeys()
	{
		if (PcKeys != null)
		{
			PcKeys.Clear();
		}
		if (GamepadKeys != null)
		{
			GamepadKeys.Clear();
		}
		if (KeyNameList != null)
		{
			KeyNameList.Clear();
		}
		InputSettings.Instance.ClearAxisMapping(AxisName);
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
			AxisMapping valueOrDefault = config.GetValueOrDefault();
			currentBindingType = NoLinq.FirstOrDefault<int>((IEnumerable<int>)valueOrDefault.GetExclusiveTypeListArray());
		}
		else
		{
			currentBindingType = 0;
		}
		CurrentBindingType = (EInputBindingType)currentBindingType;
		LastBindingType = CurrentBindingType;
		ResetVersionMapsFromConfig();
		InputSettings.Instance.ClearAxisMapping(AxisName);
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
			AxisMapping value = Config.Value;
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

	public Nullable GetAxisMappingConfig()
	{
		return Config;
	}

	public EAxisMappingType GetAxisMappingType()
	{
		return AxisMappingType;
	}

	public Dictionary<EInputBindingType, Dictionary<string, float>> GetKeyNameListToBindingTypeMap()
	{
		return KeyNameListToBindingTypeMap;
	}

	public Dictionary<EInputBindingType, Dictionary<string, float>> GetCopyKeyNameListToBindingTypeMap()
	{
		Dictionary<EInputBindingType, Dictionary<string, float>> dictionary = new Dictionary<EInputBindingType, Dictionary<string, float>>();
		foreach (KeyValuePair<EInputBindingType, Dictionary<string, float>> item in KeyNameListToBindingTypeMap)
		{
			Dictionary<string, float> dictionary2 = new Dictionary<string, float>();
			foreach (KeyValuePair<string, float> item2 in item.Value)
			{
				dictionary2[item2.Key] = item2.Value;
			}
			dictionary[item.Key] = dictionary2;
		}
		return dictionary;
	}

	private void RefreshKeyListByBindingType(EInputBindingType bindingType)
	{
		Dictionary<string, float> dictionary = new Dictionary<string, float>();
		Dictionary<string, float> dictionary2 = new Dictionary<string, float>();
		Dictionary<string, float> value = null;
		if (!KeyNameListToBindingTypeMap.TryGetValue(bindingType, out value))
		{
			return;
		}
		foreach (KeyValuePair<string, float> item in value)
		{
			string key = item.Key;
			float value2 = item.Value;
			InputKey key2 = InputSettings.Instance.GetKey(key);
			if (key2 != null)
			{
				if (key2.IsKeyboardKey || key2.IsMouseButton)
				{
					dictionary[key] = value2;
				}
				else if (key2.IsGamepadKey)
				{
					dictionary2[key] = value2;
				}
				else if (key2.IsPcPsTouchPadKey)
				{
					dictionary2[key] = value2;
				}
			}
		}
		if (!PcKeysToBindingTypeMap.ContainsKey(bindingType) && dictionary.Count == 0 && PcKeysToBindingTypeMap.TryGetValue(EInputBindingType.Original, out Dictionary<string, float> value3))
		{
			dictionary = new Dictionary<string, float>(value3);
		}
		if (!GamepadKeysToBindingTypeMap.ContainsKey(bindingType) && dictionary2.Count == 0 && GamepadKeysToBindingTypeMap.TryGetValue(EInputBindingType.Original, out Dictionary<string, float> value4))
		{
			dictionary2 = new Dictionary<string, float>(value4);
		}
		if (CurrentBindingType == bindingType)
		{
			PcKeys.Clear();
			foreach (string key3 in dictionary.Keys)
			{
				PcKeys.Add(key3);
			}
			GamepadKeys.Clear();
			foreach (string key4 in dictionary2.Keys)
			{
				GamepadKeys.Add(key4);
			}
		}
		PcKeysToBindingTypeMap[bindingType] = dictionary;
		GamepadKeysToBindingTypeMap[bindingType] = dictionary2;
	}

	private void RefreshKeyList()
	{
		RefreshKeyListByBindingType(CurrentBindingType);
	}

	private Dictionary<string, float> GetOrCreateKeyNameMap(EInputBindingType bindingType)
	{
		if (!KeyNameListToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, float> value))
		{
			value = new Dictionary<string, float>();
			KeyNameListToBindingTypeMap[bindingType] = value;
		}
		return value;
	}
}
