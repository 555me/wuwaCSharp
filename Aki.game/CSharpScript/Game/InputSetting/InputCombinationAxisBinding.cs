using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.KeySetting;
using CSharpScript.Game.Module.Menu;

namespace CSharpScript.Game.InputSetting;

public class InputCombinationAxisBinding
{
	private int ConfigId;

	private readonly Dictionary<string, string> PcKeyMap = new Dictionary<string, string>();

	private readonly Dictionary<string, string> GamepadKeyMap = new Dictionary<string, string>();

	private Dictionary<string, string> KeyMap = new Dictionary<string, string>();

	private string? AxisName;

	private Nullable Config;

	private ECombinationAxisMappingType AxisMappingType;

	protected Dictionary<string, float>? SecondaryKeyScaleMap;

	private readonly Dictionary<EKeySettingExclusiveType, int> KeyboardVersionMap = new Dictionary<EKeySettingExclusiveType, int>();

	private readonly Dictionary<EKeySettingExclusiveType, int> GamepadVersionMap = new Dictionary<EKeySettingExclusiveType, int>();

	private readonly HashSet<string> BlockInputKeySet = new HashSet<string>();

	private readonly Dictionary<EInputBindingType, Dictionary<string, string>> KeyMapToBindingTypeMap = new Dictionary<EInputBindingType, Dictionary<string, string>>();

	private readonly Dictionary<EInputBindingType, Dictionary<string, string>> PcKeysMapToBindingTypeMap = new Dictionary<EInputBindingType, Dictionary<string, string>>();

	private readonly Dictionary<EInputBindingType, Dictionary<string, string>> GamepadKeysMapToBindingTypeMap = new Dictionary<EInputBindingType, Dictionary<string, string>>();

	private readonly Dictionary<EInputBindingType, Dictionary<string, float>> SecondaryKeyScaleMapToBindingTypeMap = new Dictionary<EInputBindingType, Dictionary<string, float>>();

	public EInputBindingType CurrentBindingType;

	public void Initialize(CombinationAxis config)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = config.Id;
		AxisName = config.AxisName;
		Config = config;
		CombinationAxis value = Config.Value;
		AxisMappingType = (ECombinationAxisMappingType)value.AxisType;
		int[] exclusiveTypeListArray = config.GetExclusiveTypeListArray();
		CurrentBindingType = (EInputBindingType)NoLinq.FirstOrDefault<int>((IEnumerable<int>)exclusiveTypeListArray);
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
		for (int k = 0; k < config.BlockInputLength; k++)
		{
			BlockInputKeySet.Add(config.BlockInput(k));
		}
	}

	public void RestoreDefaultKeys()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = Config;
		if (!config.HasValue)
		{
			return;
		}
		CombinationAxis valueOrDefault = config.GetValueOrDefault();
		PcKeyMap.Clear();
		GamepadKeyMap.Clear();
		KeyMap.Clear();
		KeyMapToBindingTypeMap.Clear();
		PcKeysMapToBindingTypeMap.Clear();
		GamepadKeysMapToBindingTypeMap.Clear();
		SecondaryKeyScaleMapToBindingTypeMap.Clear();
		Dictionary<string, string> dictionary = InputSettingsManager.ReadCombinationAxisDefaultKeys(valueOrDefault, EInputControllerType.Keyboard);
		Dictionary<string, string> dictionary2 = InputSettingsManager.ReadCombinationAxisDefaultKeys(valueOrDefault, EInputControllerType.Gamepad);
		Dictionary<string, string> dictionary3 = new Dictionary<string, string>(dictionary);
		Dictionary<string, float> dictionary4 = new Dictionary<string, float>();
		foreach (var (key, value) in dictionary2)
		{
			dictionary3[key] = value;
		}
		for (int i = 0; i < valueOrDefault.SecondaryKeyScaleMapLength; i++)
		{
			Nullable val = valueOrDefault.SecondaryKeyScaleMap(i);
			DicStringFloat value2 = val.Value;
			string key2 = value2.Key;
			value2 = val.Value;
			dictionary4[key2] = value2.Value;
		}
		int[] exclusiveTypeListArray = valueOrDefault.GetExclusiveTypeListArray();
		for (int j = 0; j < exclusiveTypeListArray.Length; j++)
		{
			EInputBindingType key3 = (EInputBindingType)exclusiveTypeListArray[j];
			KeyMapToBindingTypeMap[key3] = new Dictionary<string, string>(dictionary3);
			PcKeysMapToBindingTypeMap[key3] = new Dictionary<string, string>(dictionary);
			GamepadKeysMapToBindingTypeMap[key3] = new Dictionary<string, string>(dictionary2);
			SecondaryKeyScaleMapToBindingTypeMap[key3] = new Dictionary<string, float>(dictionary4);
		}
		KeyMap = GetOrCreateKeyMap(CurrentBindingType);
		SecondaryKeyScaleMap = GetOrCreateSecondaryKeyScaleMap(CurrentBindingType);
		RefreshKeyMap();
	}

	public void Clear()
	{
		PcKeyMap.Clear();
		GamepadKeyMap.Clear();
		KeyMap.Clear();
		AxisName = null;
		AxisMappingType = ECombinationAxisMappingType.None;
		Config = null;
		KeyboardVersionMap.Clear();
		GamepadVersionMap.Clear();
		KeyMapToBindingTypeMap.Clear();
		PcKeysMapToBindingTypeMap.Clear();
		GamepadKeysMapToBindingTypeMap.Clear();
		SecondaryKeyScaleMapToBindingTypeMap.Clear();
		BlockInputKeySet.Clear();
	}

	public IReadOnlySet<string> GetBlockInputKeySet()
	{
		return BlockInputKeySet;
	}

	private void RefreshKeyMap()
	{
		PcKeyMap.Clear();
		GamepadKeyMap.Clear();
		foreach (KeyValuePair<string, string> item in KeyMap)
		{
			string key = item.Key;
			string value = item.Value;
			InputKey key2 = InputSettings.Instance.GetKey(value);
			if (key2 != null)
			{
				if (key2.IsKeyboardKey || key2.IsMouseButton)
				{
					PcKeyMap[key] = value;
				}
				if (key2.IsGamepadKey)
				{
					GamepadKeyMap[key] = value;
				}
			}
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
		if (CurrentBindingType == bindingType)
		{
			KeyMap = orCreateKeyMap;
			RefreshKeyMap();
		}
	}

	public void SwitchKeysByBindingType(EInputBindingType bindingType)
	{
		Dictionary<string, string> value = null;
		if (!PcKeysMapToBindingTypeMap.TryGetValue(bindingType, out value) && PcKeysMapToBindingTypeMap.TryGetValue(EInputBindingType.Original, out Dictionary<string, string> value2))
		{
			value = value2;
		}
		Dictionary<string, string> value3 = null;
		if (!GamepadKeysMapToBindingTypeMap.TryGetValue(bindingType, out value3) && GamepadKeysMapToBindingTypeMap.TryGetValue(EInputBindingType.Original, out Dictionary<string, string> value4))
		{
			value3 = value4;
		}
		Dictionary<string, float> value5 = null;
		if (!SecondaryKeyScaleMapToBindingTypeMap.TryGetValue(bindingType, out value5) && SecondaryKeyScaleMapToBindingTypeMap.TryGetValue(EInputBindingType.Original, out Dictionary<string, float> value6))
		{
			value5 = value6;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (value != null)
		{
			foreach (KeyValuePair<string, string> item in value)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		if (value3 != null)
		{
			foreach (KeyValuePair<string, string> item2 in value3)
			{
				dictionary[item2.Key] = item2.Value;
			}
		}
		if (value5 != null)
		{
			SecondaryKeyScaleMapToBindingTypeMap[bindingType] = value5;
		}
		CurrentBindingType = bindingType;
		KeyMap = GetOrCreateKeyMap(bindingType);
		KeyMap.Clear();
		PcKeyMap.Clear();
		GamepadKeyMap.Clear();
		foreach (KeyValuePair<string, string> item3 in dictionary)
		{
			AddKey(item3.Key, item3.Value, bindingType);
		}
	}

	public void AddKey(string secondaryKeyName, string mainKeyName, EInputBindingType bindingType)
	{
		GetOrCreateKeyMap(bindingType)[secondaryKeyName] = mainKeyName;
		if (CurrentBindingType == bindingType)
		{
			KeyMap[secondaryKeyName] = mainKeyName;
		}
		InputKey key = InputSettings.Instance.GetKey(mainKeyName);
		if (key == null)
		{
			return;
		}
		if (key.IsKeyboardKey || key.IsMouseButton)
		{
			GetOrCreatePcKeyMap(bindingType)[secondaryKeyName] = mainKeyName;
			if (CurrentBindingType == bindingType)
			{
				PcKeyMap[secondaryKeyName] = mainKeyName;
			}
		}
		if (key.IsGamepadKey)
		{
			GetOrCreateGamepadKeyMap(bindingType)[secondaryKeyName] = mainKeyName;
			if (CurrentBindingType == bindingType)
			{
				GamepadKeyMap[secondaryKeyName] = mainKeyName;
			}
		}
	}

	public void RemoveKey(string secondaryKeyName, EInputBindingType bindingType)
	{
		GetOrCreateKeyMap(bindingType).Remove(secondaryKeyName);
		GetOrCreatePcKeyMap(bindingType).Remove(secondaryKeyName);
		GetOrCreateGamepadKeyMap(bindingType).Remove(secondaryKeyName);
		if (CurrentBindingType == bindingType)
		{
			KeyMap.Remove(secondaryKeyName);
			PcKeyMap.Remove(secondaryKeyName);
			GamepadKeyMap.Remove(secondaryKeyName);
		}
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

	public Dictionary<string, IList<InputCombinationAxisKey>>? GetCombinationAxisKeyMap()
	{
		return InputSettings.Instance.GetCombinationAxisKeyMap(AxisName);
	}

	public bool HasKeyboardCombinationAxis(EInputBindingType bindingType)
	{
		return GetOrCreatePcKeyMap(bindingType).Count > 0;
	}

	public bool HasGamepadCombinationAxis(EInputBindingType bindingType)
	{
		return GetOrCreateGamepadKeyMap(bindingType).Count > 0;
	}

	public ECombinationAxisMappingType GetAxisMappingType()
	{
		return AxisMappingType;
	}

	public float? GetSourceAxisValue(string secondaryKeyName)
	{
		Dictionary<string, float> value = null;
		if (!SecondaryKeyScaleMapToBindingTypeMap.TryGetValue(CurrentBindingType, out value) && SecondaryKeyScaleMapToBindingTypeMap.TryGetValue(EInputBindingType.Original, out Dictionary<string, float> value2))
		{
			value = value2;
		}
		if (value == null)
		{
			return null;
		}
		if (value.TryGetValue(secondaryKeyName, out var value3))
		{
			return value3;
		}
		return null;
	}

	public bool TryGetSourceAxisValueByBindingType(string secondaryKeyName, EInputBindingType bindingType, out float scale)
	{
		if (SecondaryKeyScaleMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, float> value) && value.TryGetValue(secondaryKeyName, out scale))
		{
			return float.IsFinite(scale);
		}
		if (SecondaryKeyScaleMapToBindingTypeMap.TryGetValue(EInputBindingType.Original, out Dictionary<string, float> value2) && value2.TryGetValue(secondaryKeyName, out scale))
		{
			return float.IsFinite(scale);
		}
		scale = 0f;
		return false;
	}

	public int GetConfigId()
	{
		return ConfigId;
	}

	public void GetAllPcKeyNameMap(Dictionary<EInputBindingType, Dictionary<string, string>> keyMapRef)
	{
		foreach (KeyValuePair<EInputBindingType, Dictionary<string, string>> item in PcKeysMapToBindingTypeMap)
		{
			keyMapRef[item.Key] = item.Value;
		}
	}

	public void GetPcKeyNameMap(Dictionary<string, string> keyMapRef, EInputBindingType bindingType)
	{
		foreach (KeyValuePair<string, string> item in GetOrCreatePcKeyMap(bindingType))
		{
			keyMapRef[item.Key] = item.Value;
		}
	}

	public void GetAllGamepadKeyNameMap(Dictionary<EInputBindingType, Dictionary<string, string>> keyMapRef)
	{
		foreach (KeyValuePair<EInputBindingType, Dictionary<string, string>> item in GamepadKeysMapToBindingTypeMap)
		{
			keyMapRef[item.Key] = item.Value;
		}
	}

	public void GetGamepadKeyNameMap(Dictionary<string, string> keyMapRef, EInputBindingType bindingType)
	{
		foreach (KeyValuePair<string, string> item in GetOrCreateGamepadKeyMap(bindingType))
		{
			keyMapRef[item.Key] = item.Value;
		}
	}

	public void GetKeyMap(Dictionary<string, string> keyMapRef, EInputBindingType bindingType)
	{
		foreach (KeyValuePair<string, string> item in GetOrCreateKeyMap(bindingType))
		{
			keyMapRef[item.Key] = item.Value;
		}
	}

	public Dictionary<EInputBindingType, Dictionary<string, string>> GetCopyKeyMapToBindingTypeMap()
	{
		Dictionary<EInputBindingType, Dictionary<string, string>> dictionary = new Dictionary<EInputBindingType, Dictionary<string, string>>();
		foreach (KeyValuePair<EInputBindingType, Dictionary<string, string>> item in KeyMapToBindingTypeMap)
		{
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> item2 in item.Value)
			{
				dictionary2[item2.Key] = item2.Value;
			}
			dictionary[item.Key] = dictionary2;
		}
		return dictionary;
	}

	public void GetCurrentPlatformKeyNameMap(Dictionary<string, string> keyMapRef)
	{
		if (Info.Instance.IsInKeyBoard())
		{
			GetPcKeyNameMap(keyMapRef, CurrentBindingType);
		}
		else if (Info.Instance.IsInGamepad())
		{
			GetGamepadKeyNameMap(keyMapRef, CurrentBindingType);
		}
	}

	public bool HasKey(string secondaryKeyName, string mainKeyName, EInputBindingType bindingType)
	{
		if (!GetOrCreateKeyMap(bindingType).TryGetValue(secondaryKeyName, out string value))
		{
			return false;
		}
		return value == mainKeyName;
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

	private Dictionary<string, float> GetOrCreateSecondaryKeyScaleMap(EInputBindingType bindingType)
	{
		if (!SecondaryKeyScaleMapToBindingTypeMap.TryGetValue(bindingType, out Dictionary<string, float> value))
		{
			value = new Dictionary<string, float>();
			SecondaryKeyScaleMapToBindingTypeMap[bindingType] = value;
		}
		return value;
	}
}
