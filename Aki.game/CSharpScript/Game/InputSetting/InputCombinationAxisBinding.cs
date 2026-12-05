using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.KeySetting;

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
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = config.Id;
		AxisName = config.AxisName;
		Config = config;
		CombinationAxis value = Config.Value;
		AxisMappingType = (ECombinationAxisMappingType)value.AxisType;
		value = Config.Value;
		CurrentBindingType = (EInputBindingType)value.ExclusiveType;
		value = Config.Value;
		Dictionary<string, string> orCreateKeyMap = GetOrCreateKeyMap((EInputBindingType)value.ExclusiveType);
		value = Config.Value;
		Dictionary<string, string> orCreatePcKeyMap = GetOrCreatePcKeyMap((EInputBindingType)value.ExclusiveType);
		value = Config.Value;
		Dictionary<string, string> orCreateGamepadKeyMap = GetOrCreateGamepadKeyMap((EInputBindingType)value.ExclusiveType);
		value = Config.Value;
		Dictionary<string, float> orCreateSecondaryKeyScaleMap = GetOrCreateSecondaryKeyScaleMap((EInputBindingType)value.ExclusiveType);
		DicStringString value2;
		for (int i = 0; i < config.PcKeyMapLength; i++)
		{
			Nullable val = config.PcKeyMap(i);
			value2 = val.Value;
			string key = value2.Key;
			value2 = val.Value;
			orCreatePcKeyMap[key] = value2.Value;
			value2 = val.Value;
			string key2 = value2.Key;
			value2 = val.Value;
			orCreateKeyMap[key2] = value2.Value;
		}
		for (int j = 0; j < config.GamepadKeyMapLength; j++)
		{
			Nullable val2 = config.GamepadKeyMap(j);
			value2 = val2.Value;
			string key3 = value2.Key;
			value2 = val2.Value;
			orCreateGamepadKeyMap[key3] = value2.Value;
			value2 = val2.Value;
			string key4 = value2.Key;
			value2 = val2.Value;
			orCreateKeyMap[key4] = value2.Value;
		}
		for (int k = 0; k < config.SecondaryKeyScaleMapLength; k++)
		{
			Nullable val3 = config.SecondaryKeyScaleMap(k);
			DicStringFloat value3 = val3.Value;
			string key5 = value3.Key;
			value3 = val3.Value;
			orCreateSecondaryKeyScaleMap[key5] = value3.Value;
		}
		KeyMap = orCreateKeyMap;
		SecondaryKeyScaleMap = orCreateSecondaryKeyScaleMap;
		DicIntInt value4;
		for (int l = 0; l < config.KeyboardVersionMapLength; l++)
		{
			Nullable val4 = config.KeyboardVersionMap(l);
			Dictionary<EKeySettingExclusiveType, int> keyboardVersionMap = KeyboardVersionMap;
			value4 = val4.Value;
			int key6 = value4.Key;
			value4 = val4.Value;
			keyboardVersionMap[(EKeySettingExclusiveType)key6] = value4.Value;
		}
		for (int m = 0; m < config.GamepadVersionMapLength; m++)
		{
			Nullable val5 = config.GamepadVersionMap(m);
			Dictionary<EKeySettingExclusiveType, int> gamepadVersionMap = GamepadVersionMap;
			value4 = val5.Value;
			int key7 = value4.Key;
			value4 = val5.Value;
			gamepadVersionMap[(EKeySettingExclusiveType)key7] = value4.Value;
		}
		for (int n = 0; n < config.BlockInputLength; n++)
		{
			BlockInputKeySet.Add(config.BlockInput(n));
		}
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
