using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.KeySetting;

namespace CSharpScript.Game.InputSetting;

public class InputCombinationActionBinding
{
	private readonly Dictionary<string, string> PcKeyMap = new Dictionary<string, string>();

	private readonly Dictionary<string, string> GamepadKeyMap = new Dictionary<string, string>();

	private readonly Dictionary<string, string> KeyMap = new Dictionary<string, string>();

	private float SecondaryKeyValidTime;

	private string? ActionName;

	private readonly Dictionary<EKeySettingExclusiveType, int> KeyboardVersionMap = new Dictionary<EKeySettingExclusiveType, int>();

	private readonly Dictionary<EKeySettingExclusiveType, int> GamepadVersionMap = new Dictionary<EKeySettingExclusiveType, int>();

	private readonly Dictionary<EInputBindingType, Dictionary<string, string>> KeyMapToBindingTypeMap = new Dictionary<EInputBindingType, Dictionary<string, string>>();

	private readonly Dictionary<EInputBindingType, Dictionary<string, string>> PcKeysMapToBindingTypeMap = new Dictionary<EInputBindingType, Dictionary<string, string>>();

	private readonly Dictionary<EInputBindingType, Dictionary<string, string>> GamepadKeysMapToBindingTypeMap = new Dictionary<EInputBindingType, Dictionary<string, string>>();

	private readonly HashSet<string> BlockInputKeySet = new HashSet<string>();

	public EInputBindingType ConfigBindingType;

	public EInputBindingType CurrentBindingType;

	private void InitBindingTypeDataByCombinationAction(string actionName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		Nullable combinationActionConfigByActionName = InputSettingsConfig.Instance.GetCombinationActionConfigByActionName(actionName);
		if (!combinationActionConfigByActionName.HasValue)
		{
			return;
		}
		CombinationAction value = combinationActionConfigByActionName.Value;
		ConfigBindingType = (EInputBindingType)value.ExclusiveType;
		value = combinationActionConfigByActionName.Value;
		CurrentBindingType = (EInputBindingType)value.ExclusiveType;
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = combinationActionConfigByActionName.Value;
			if (num2 >= value.BlockInputLength)
			{
				break;
			}
			HashSet<string> blockInputKeySet = BlockInputKeySet;
			value = combinationActionConfigByActionName.Value;
			blockInputKeySet.Add(value.BlockInput(num));
			num++;
		}
		DicStringString value2;
		if (ConfigBindingType == EInputBindingType.Original)
		{
			for (int i = 0; i < InputBindingDefine.inputBindingTypesArray.Length; i++)
			{
				EInputBindingType key = InputBindingDefine.inputBindingTypesArray[i];
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
				Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					value = combinationActionConfigByActionName.Value;
					if (num4 >= value.PcKeysLength)
					{
						break;
					}
					value = combinationActionConfigByActionName.Value;
					Nullable val = value.PcKeys(num3);
					value2 = val.Value;
					string key2 = value2.Key;
					value2 = val.Value;
					string value3 = (dictionary[key2] = value2.Value);
					dictionary3[key2] = value3;
					num3++;
				}
				PcKeysMapToBindingTypeMap[key] = dictionary;
				int num5 = 0;
				while (true)
				{
					int num6 = num5;
					value = combinationActionConfigByActionName.Value;
					if (num6 >= value.GamepadKeysLength)
					{
						break;
					}
					value = combinationActionConfigByActionName.Value;
					Nullable val2 = value.GamepadKeys(num5);
					value2 = val2.Value;
					string key3 = value2.Key;
					value2 = val2.Value;
					string value5 = (dictionary2[key3] = value2.Value);
					dictionary3[key3] = value5;
					num5++;
				}
				GamepadKeysMapToBindingTypeMap[key] = dictionary2;
				KeyMapToBindingTypeMap[key] = dictionary3;
			}
			return;
		}
		Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
		Dictionary<string, string> dictionary5 = new Dictionary<string, string>();
		Dictionary<string, string> dictionary6 = new Dictionary<string, string>();
		int num7 = 0;
		while (true)
		{
			int num8 = num7;
			value = combinationActionConfigByActionName.Value;
			if (num8 >= value.PcKeysLength)
			{
				break;
			}
			value = combinationActionConfigByActionName.Value;
			Nullable val3 = value.PcKeys(num7);
			value2 = val3.Value;
			string key4 = value2.Key;
			value2 = val3.Value;
			string value7 = (dictionary4[key4] = value2.Value);
			dictionary6[key4] = value7;
			num7++;
		}
		PcKeysMapToBindingTypeMap[ConfigBindingType] = dictionary4;
		int num9 = 0;
		while (true)
		{
			int num10 = num9;
			value = combinationActionConfigByActionName.Value;
			if (num10 >= value.GamepadKeysLength)
			{
				break;
			}
			value = combinationActionConfigByActionName.Value;
			Nullable val4 = value.GamepadKeys(num9);
			value2 = val4.Value;
			string key5 = value2.Key;
			value2 = val4.Value;
			string value9 = (dictionary5[key5] = value2.Value);
			dictionary6[key5] = value9;
			num9++;
		}
		GamepadKeysMapToBindingTypeMap[ConfigBindingType] = dictionary5;
		KeyMapToBindingTypeMap[ConfigBindingType] = dictionary6;
	}

	private void InitBindingTypeDataByAction(string actionName)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable actionMappingConfigByActionName = InputSettingsConfig.Instance.GetActionMappingConfigByActionName(actionName);
		int configBindingType;
		ActionMapping value;
		if (!actionMappingConfigByActionName.HasValue)
		{
			configBindingType = 0;
		}
		else
		{
			value = actionMappingConfigByActionName.Value;
			configBindingType = value.ExclusiveType;
		}
		ConfigBindingType = (EInputBindingType)configBindingType;
		int currentBindingType;
		if (!actionMappingConfigByActionName.HasValue)
		{
			currentBindingType = 0;
		}
		else
		{
			value = actionMappingConfigByActionName.Value;
			currentBindingType = value.ExclusiveType;
		}
		CurrentBindingType = (EInputBindingType)currentBindingType;
		if (ConfigBindingType == EInputBindingType.Original)
		{
			for (int i = 0; i < InputBindingDefine.inputBindingTypesArray.Length; i++)
			{
				EInputBindingType key = InputBindingDefine.inputBindingTypesArray[i];
				PcKeysMapToBindingTypeMap[key] = new Dictionary<string, string>();
				GamepadKeysMapToBindingTypeMap[key] = new Dictionary<string, string>();
				KeyMapToBindingTypeMap[key] = new Dictionary<string, string>();
			}
		}
		else
		{
			PcKeysMapToBindingTypeMap[ConfigBindingType] = new Dictionary<string, string>();
			GamepadKeysMapToBindingTypeMap[ConfigBindingType] = new Dictionary<string, string>();
			KeyMapToBindingTypeMap[ConfigBindingType] = new Dictionary<string, string>();
		}
	}

	public void Initialize(string actionName, int secondaryKeyValidTime, bool isOriginalCombinationAction)
	{
		ActionName = actionName;
		SecondaryKeyValidTime = secondaryKeyValidTime;
		if (isOriginalCombinationAction)
		{
			InitBindingTypeDataByCombinationAction(actionName);
		}
		else
		{
			InitBindingTypeDataByAction(actionName);
		}
	}

	public void InitializeBindingType(EInputBindingType bindingType)
	{
		CurrentBindingType = bindingType;
	}

	public void Clear()
	{
		PcKeyMap.Clear();
		GamepadKeyMap.Clear();
		KeyMap.Clear();
		ActionName = null;
		KeyMapToBindingTypeMap.Clear();
		PcKeysMapToBindingTypeMap.Clear();
		GamepadKeysMapToBindingTypeMap.Clear();
		BlockInputKeySet.Clear();
	}

	public IReadOnlySet<string> GetBlockInputKeySet()
	{
		return BlockInputKeySet;
	}

	public void SwitchKeysByBindingType(EInputBindingType bindingType)
	{
		Dictionary<string, string> dictionary = null;
		if (PcKeysMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, string> value))
		{
			dictionary = value;
		}
		if (dictionary == null && PcKeysMapToBindingTypeMap.TryGetValue(EInputBindingType.Original, out Dictionary<string, string> value2))
		{
			dictionary = value2;
		}
		Dictionary<string, string> dictionary2 = null;
		if (GamepadKeysMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, string> value3))
		{
			dictionary2 = value3;
		}
		if (dictionary2 == null && GamepadKeysMapToBindingTypeMap.TryGetValue(EInputBindingType.Original, out Dictionary<string, string> value4))
		{
			dictionary2 = value4;
		}
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
		if (dictionary != null)
		{
			foreach (KeyValuePair<string, string> item in dictionary)
			{
				string key = item.Key;
				string value5 = item.Value;
				dictionary3[key] = value5;
			}
		}
		if (dictionary2 != null)
		{
			foreach (KeyValuePair<string, string> item2 in dictionary2)
			{
				string key2 = item2.Key;
				string value6 = item2.Value;
				dictionary3[key2] = value6;
			}
		}
		if (dictionary3 == null)
		{
			return;
		}
		CurrentBindingType = bindingType;
		KeyMap.Clear();
		PcKeyMap.Clear();
		GamepadKeyMap.Clear();
		foreach (KeyValuePair<string, string> item3 in dictionary3)
		{
			string key3 = item3.Key;
			string value7 = item3.Value;
			AddKey(key3, value7, bindingType);
		}
	}

	public void AddKey(string mainKeyName, string secondaryKeyName, EInputBindingType bindingType)
	{
		GetOrCreateKeyMap(bindingType)[mainKeyName] = secondaryKeyName;
		if (CurrentBindingType == bindingType)
		{
			KeyMap[mainKeyName] = secondaryKeyName;
		}
		InputKey key = InputSettings.Instance.GetKey(mainKeyName);
		if (key == null)
		{
			return;
		}
		if (key.IsKeyboardKey || key.IsMouseButton)
		{
			GetOrCreatePcKeyMap(bindingType)[mainKeyName] = secondaryKeyName;
			if (CurrentBindingType == bindingType)
			{
				PcKeyMap[mainKeyName] = secondaryKeyName;
			}
		}
		if (key.IsGamepadKey)
		{
			GetOrCreateGamepadKeyMap(bindingType)[mainKeyName] = secondaryKeyName;
			if (CurrentBindingType == bindingType)
			{
				GamepadKeyMap[mainKeyName] = secondaryKeyName;
			}
		}
	}

	public void AddKeyEmptyData(EInputBindingType bindingType)
	{
		GetOrCreateKeyMap(bindingType).Clear();
		if (CurrentBindingType == bindingType)
		{
			KeyMap.Clear();
		}
		GetOrCreatePcKeyMap(bindingType).Clear();
		if (CurrentBindingType == bindingType)
		{
			PcKeyMap.Clear();
		}
		GetOrCreateGamepadKeyMap(bindingType).Clear();
		if (CurrentBindingType == bindingType)
		{
			GamepadKeyMap.Clear();
		}
	}

	public void ReplaceKeyboardKeyMap(EInputBindingType bindingType, IReadOnlyDictionary<string, string> keyMap)
	{
		Dictionary<string, string> orCreatePcKeyMap = GetOrCreatePcKeyMap(bindingType);
		orCreatePcKeyMap.Clear();
		foreach (var (key, value) in keyMap)
		{
			orCreatePcKeyMap[key] = value;
		}
		RefreshMergedKeyMapByBindingType(bindingType);
	}

	public void ReplaceGamepadKeyMap(EInputBindingType bindingType, IReadOnlyDictionary<string, string> keyMap)
	{
		Dictionary<string, string> orCreateGamepadKeyMap = GetOrCreateGamepadKeyMap(bindingType);
		orCreateGamepadKeyMap.Clear();
		foreach (var (key, value) in keyMap)
		{
			orCreateGamepadKeyMap[key] = value;
		}
		RefreshMergedKeyMapByBindingType(bindingType);
	}

	private void RefreshMergedKeyMapByBindingType(EInputBindingType bindingType)
	{
		Dictionary<string, string> orCreatePcKeyMap = GetOrCreatePcKeyMap(bindingType);
		Dictionary<string, string> orCreateGamepadKeyMap = GetOrCreateGamepadKeyMap(bindingType);
		Dictionary<string, string> orCreateKeyMap = GetOrCreateKeyMap(bindingType);
		orCreateKeyMap.Clear();
		string value;
		string key;
		foreach (KeyValuePair<string, string> item in orCreatePcKeyMap)
		{
			item.Deconstruct(out value, out key);
			string key2 = value;
			string value2 = key;
			orCreateKeyMap[key2] = value2;
		}
		foreach (KeyValuePair<string, string> item2 in orCreateGamepadKeyMap)
		{
			item2.Deconstruct(out key, out value);
			string key3 = key;
			string value3 = value;
			orCreateKeyMap[key3] = value3;
		}
		if (CurrentBindingType != bindingType)
		{
			return;
		}
		PcKeyMap.Clear();
		foreach (KeyValuePair<string, string> item3 in orCreatePcKeyMap)
		{
			item3.Deconstruct(out value, out key);
			string key4 = value;
			string value4 = key;
			PcKeyMap[key4] = value4;
		}
		GamepadKeyMap.Clear();
		foreach (KeyValuePair<string, string> item4 in orCreateGamepadKeyMap)
		{
			item4.Deconstruct(out key, out value);
			string key5 = key;
			string value5 = value;
			GamepadKeyMap[key5] = value5;
		}
		KeyMap.Clear();
		foreach (KeyValuePair<string, string> item5 in orCreateKeyMap)
		{
			item5.Deconstruct(out value, out key);
			string key6 = value;
			string value6 = key;
			KeyMap[key6] = value6;
		}
	}

	public bool RemoveKey(string mainKeyName, EInputBindingType bindingType)
	{
		if (KeyMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, string> value))
		{
			value?.Remove(mainKeyName);
		}
		if (PcKeysMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, string> value2))
		{
			value2?.Remove(mainKeyName);
		}
		if (GamepadKeysMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, string> value3))
		{
			value3?.Remove(mainKeyName);
		}
		if (CurrentBindingType == bindingType)
		{
			KeyMap.Remove(mainKeyName);
			PcKeyMap.Remove(mainKeyName);
			GamepadKeyMap.Remove(mainKeyName);
			return true;
		}
		return false;
	}

	public void GetKeyMapByBindingType(Dictionary<string, string> keyMapRef, EInputBindingType bindingType)
	{
		Dictionary<string, string> suitableKeyMap = GetSuitableKeyMap(bindingType);
		if (suitableKeyMap == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in suitableKeyMap)
		{
			string key = item.Key;
			string value = item.Value;
			keyMapRef[key] = value;
		}
	}

	public bool HasAnyKey()
	{
		foreach (Dictionary<string, string> value2 in KeyMapToBindingTypeMap.Values)
		{
			foreach (KeyValuePair<string, string> item in value2)
			{
				string key = item.Key;
				string value = item.Value;
				if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
				{
					return true;
				}
			}
		}
		return false;
	}

	public void GetKeyMap(Dictionary<string, string> keyMapRef)
	{
		Dictionary<string, string> suitableKeyMap = GetSuitableKeyMap(CurrentBindingType);
		if (suitableKeyMap != null)
		{
			DictionaryExtension.AddRange<string, string>((IDictionary<string, string>)keyMapRef, (IEnumerable<KeyValuePair<string, string>>)suitableKeyMap);
		}
	}

	public IReadOnlyDictionary<string, string>? GetKeyMap()
	{
		return GetSuitableKeyMap(CurrentBindingType);
	}

	public bool IsValid()
	{
		if (KeyMap == null)
		{
			return false;
		}
		return KeyMap.Count > 0;
	}

	public string? GetActionName()
	{
		return ActionName;
	}

	public void SetKeyboardVersion(int version, EKeySettingExclusiveType type)
	{
		KeyboardVersionMap[type] = version;
	}

	public void SetKeyboardVersionMap(Dictionary<EKeySettingExclusiveType, int> versionMap)
	{
		foreach (KeyValuePair<EKeySettingExclusiveType, int> item in versionMap)
		{
			EKeySettingExclusiveType key = item.Key;
			int value = item.Value;
			KeyboardVersionMap[key] = value;
		}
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

	public void SetGamepadVersionMap(Dictionary<EKeySettingExclusiveType, int> versionMap)
	{
		foreach (KeyValuePair<EKeySettingExclusiveType, int> item in versionMap)
		{
			EKeySettingExclusiveType key = item.Key;
			int value = item.Value;
			GamepadVersionMap[key] = value;
		}
	}

	public int GetGamepadVersion(EKeySettingExclusiveType type)
	{
		if (GamepadVersionMap.TryGetValue(type, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool HasKeyboardCombinationAction(EInputBindingType bindingType)
	{
		Dictionary<string, string> suitablePcKeyMap = GetSuitablePcKeyMap(bindingType);
		if (suitablePcKeyMap == null)
		{
			return false;
		}
		return suitablePcKeyMap.Count > 0;
	}

	public bool HasGamepadCombinationActionByBindingType(EInputBindingType bindingType)
	{
		Dictionary<string, string> suitableGamepadKeyMap = GetSuitableGamepadKeyMap(bindingType);
		if (suitableGamepadKeyMap == null)
		{
			return false;
		}
		return suitableGamepadKeyMap.Count > 0;
	}

	public bool HasGamepadCombinationAction()
	{
		Dictionary<string, string> suitableGamepadKeyMap = GetSuitableGamepadKeyMap(CurrentBindingType);
		if (suitableGamepadKeyMap == null)
		{
			return false;
		}
		return suitableGamepadKeyMap.Count > 0;
	}

	public bool HasCombinationAction(string mainKeyName, string secondaryKeyName)
	{
		return HasKey(mainKeyName, secondaryKeyName, CurrentBindingType);
	}

	public float GetSecondaryKeyValidTime()
	{
		return SecondaryKeyValidTime;
	}

	public void GetAllPcKeyNameMap(Dictionary<EInputBindingType, Dictionary<string, string>> keyMapRef)
	{
		foreach (var (key, dictionary2) in PcKeysMapToBindingTypeMap)
		{
			keyMapRef[key] = new Dictionary<string, string>(dictionary2);
		}
	}

	public void GetPcKeyNameMap(Dictionary<string, string> keyMapRef, EInputBindingType bindingType)
	{
		Dictionary<string, string> suitablePcKeyMap = GetSuitablePcKeyMap(bindingType);
		if (suitablePcKeyMap != null)
		{
			DictionaryExtension.AddRange<string, string>((IDictionary<string, string>)keyMapRef, (IEnumerable<KeyValuePair<string, string>>)suitablePcKeyMap);
		}
	}

	public IReadOnlyDictionary<string, string>? GetPcKeyNameMap(EInputBindingType bindingType)
	{
		return GetSuitablePcKeyMap(bindingType);
	}

	public void GetPcKeyNameList(List<string> keyListRef, EInputBindingType bindingType)
	{
		Dictionary<string, string> suitablePcKeyMap = GetSuitablePcKeyMap(bindingType);
		if (suitablePcKeyMap == null)
		{
			return;
		}
		keyListRef.EnsureCapacity(suitablePcKeyMap.Count * 2);
		foreach (var (item, item2) in suitablePcKeyMap)
		{
			keyListRef.Add(item);
			keyListRef.Add(item2);
		}
	}

	public void GetAllGamepadKeyNameMap(Dictionary<EInputBindingType, Dictionary<string, string>> keyMapRef)
	{
		foreach (var (key, dictionary2) in GamepadKeysMapToBindingTypeMap)
		{
			keyMapRef[key] = new Dictionary<string, string>(dictionary2);
		}
	}

	public void GetGamepadKeyNameMapByBindingType(Dictionary<string, string> keyMapRef, EInputBindingType bindingType)
	{
		Dictionary<string, string> suitableGamepadKeyMap = GetSuitableGamepadKeyMap(bindingType);
		if (suitableGamepadKeyMap != null)
		{
			DictionaryExtension.AddRange<string, string>((IDictionary<string, string>)keyMapRef, (IEnumerable<KeyValuePair<string, string>>)suitableGamepadKeyMap);
		}
	}

	public IReadOnlyDictionary<string, string>? GetGamepadKeyNameMapByBindingType(EInputBindingType bindingType)
	{
		return GetSuitableGamepadKeyMap(bindingType);
	}

	public void GetGamepadKeyNameMap(Dictionary<string, string> keyMapRef)
	{
		Dictionary<string, string> suitableGamepadKeyMap = GetSuitableGamepadKeyMap(CurrentBindingType);
		if (suitableGamepadKeyMap != null)
		{
			DictionaryExtension.AddRange<string, string>((IDictionary<string, string>)keyMapRef, (IEnumerable<KeyValuePair<string, string>>)suitableGamepadKeyMap);
		}
	}

	public IReadOnlyDictionary<string, string>? GetGamepadKeyNameMap()
	{
		return GetSuitableGamepadKeyMap(CurrentBindingType);
	}

	public void GetGamepadKeyNameList(List<string> keyListRef, EInputBindingType bindingType)
	{
		Dictionary<string, string> suitableGamepadKeyMap = GetSuitableGamepadKeyMap(bindingType);
		if (suitableGamepadKeyMap == null)
		{
			return;
		}
		keyListRef.EnsureCapacity(suitableGamepadKeyMap.Count * 2);
		foreach (KeyValuePair<string, string> item in suitableGamepadKeyMap)
		{
			string key = item.Key;
			string value = item.Value;
			keyListRef.Add(key);
			keyListRef.Add(value);
		}
	}

	public void GetCurrentPlatformKeyNameMap(Dictionary<string, string> keyMapRef)
	{
		if (Info.Instance.IsInKeyBoard())
		{
			GetPcKeyNameMap(keyMapRef, CurrentBindingType);
		}
		else if (Info.Instance.IsInGamepad())
		{
			GetGamepadKeyNameMapByBindingType(keyMapRef, CurrentBindingType);
		}
	}

	public void GetCurrentPlatformKeyNameList(List<string> keyListRef)
	{
		if (Info.Instance.IsInKeyBoard())
		{
			GetPcKeyNameList(keyListRef, CurrentBindingType);
		}
		else if (Info.Instance.IsInGamepad())
		{
			GetGamepadKeyNameList(keyListRef, CurrentBindingType);
		}
	}

	public void GetCurrentGamepadKeyNameList(List<string> keyListRef)
	{
		GetGamepadKeyNameList(keyListRef, CurrentBindingType);
	}

	public bool HasKey(string mainKeyName, string secondaryKeyName, EInputBindingType bindingType)
	{
		Dictionary<string, string> suitableKeyMap = GetSuitableKeyMap(bindingType);
		if (suitableKeyMap == null)
		{
			return false;
		}
		if (suitableKeyMap.TryGetValue(mainKeyName, out var value))
		{
			return value == secondaryKeyName;
		}
		return false;
	}

	public bool HasKeyByAll(string mainKeyName, string secondaryKeyName)
	{
		foreach (Dictionary<string, string> value2 in KeyMapToBindingTypeMap.Values)
		{
			if (value2.TryGetValue(mainKeyName, out var value) && value == secondaryKeyName)
			{
				return true;
			}
		}
		return false;
	}

	public string? GetSecondaryKeyNameByMainKey(string mainKeyName, EInputBindingType bindingType)
	{
		Dictionary<string, string> suitableKeyMap = GetSuitableKeyMap(bindingType);
		if (suitableKeyMap == null)
		{
			return null;
		}
		if (suitableKeyMap.TryGetValue(mainKeyName, out var value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<EInputBindingType, Dictionary<string, string>> GetKeyMapToBindingTypeMap()
	{
		return KeyMapToBindingTypeMap;
	}

	public Dictionary<string, string> GetCopyKeyMap()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (KeyMapToBindingTypeMap.TryGetValue(CurrentBindingType, out Dictionary<string, string> value))
		{
			foreach (KeyValuePair<string, string> item in value)
			{
				string key = item.Key;
				string value2 = item.Value;
				dictionary[key] = value2;
			}
		}
		return dictionary;
	}

	public Dictionary<EInputBindingType, Dictionary<string, string>> GetCopyKeyMapToBindingTypeMap()
	{
		Dictionary<EInputBindingType, Dictionary<string, string>> dictionary = new Dictionary<EInputBindingType, Dictionary<string, string>>();
		foreach (KeyValuePair<EInputBindingType, Dictionary<string, string>> item in KeyMapToBindingTypeMap)
		{
			EInputBindingType key = item.Key;
			Dictionary<string, string> value = item.Value;
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> item2 in value)
			{
				string key2 = item2.Key;
				string value2 = item2.Value;
				dictionary2[key2] = value2;
			}
			dictionary[key] = dictionary2;
		}
		return dictionary;
	}

	private Dictionary<string, string> GetOrCreateKeyMap(EInputBindingType bindingType)
	{
		if (!KeyMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, string> value))
		{
			value = new Dictionary<string, string>();
			KeyMapToBindingTypeMap[bindingType] = value;
		}
		return value;
	}

	private Dictionary<string, string> GetOrCreatePcKeyMap(EInputBindingType bindingType)
	{
		if (!PcKeysMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, string> value))
		{
			value = new Dictionary<string, string>();
			PcKeysMapToBindingTypeMap[bindingType] = value;
		}
		return value;
	}

	private Dictionary<string, string> GetOrCreateGamepadKeyMap(EInputBindingType bindingType)
	{
		if (!GamepadKeysMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, string> value))
		{
			value = new Dictionary<string, string>();
			GamepadKeysMapToBindingTypeMap[bindingType] = value;
		}
		return value;
	}

	private Dictionary<string, string>? GetSuitableKeyMap(EInputBindingType bindingType)
	{
		Dictionary<string, string> dictionary = null;
		if (KeyMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, string> value))
		{
			dictionary = value;
		}
		if (dictionary == null && ConfigBindingType == EInputBindingType.Original && KeyMapToBindingTypeMap.TryGetValue(ConfigBindingType, out Dictionary<string, string> value2))
		{
			dictionary = value2;
		}
		return dictionary;
	}

	private Dictionary<string, string>? GetSuitablePcKeyMap(EInputBindingType bindingType)
	{
		PcKeysMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, string> value);
		if (value == null && ConfigBindingType == EInputBindingType.Original)
		{
			PcKeysMapToBindingTypeMap.TryGetValue(ConfigBindingType, out value);
		}
		return value;
	}

	private Dictionary<string, string>? GetSuitableGamepadKeyMap(EInputBindingType bindingType)
	{
		GamepadKeysMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, string> value);
		if (value == null && ConfigBindingType == EInputBindingType.Original)
		{
			GamepadKeysMapToBindingTypeMap.TryGetValue(EInputBindingType.Original, out value);
		}
		return value;
	}
}
