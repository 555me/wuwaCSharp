using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.InputSetting;

public class InputCombinationAxisMapping
{
	private readonly Dictionary<string, InputCombinationAxisBinding> CombinationAxisBindingMap = new Dictionary<string, InputCombinationAxisBinding>();

	private readonly Dictionary<string, Dictionary<string, List<InputCombinationAxisBinding>>> CombinationAxisBindingKeyMap = new Dictionary<string, Dictionary<string, List<InputCombinationAxisBinding>>>();

	private readonly HashSet<string> MainKeySet = new HashSet<string>();

	public void Clear()
	{
		foreach (InputCombinationAxisBinding value in CombinationAxisBindingMap.Values)
		{
			value.Clear();
		}
		CombinationAxisBindingMap.Clear();
		CombinationAxisBindingKeyMap.Clear();
		MainKeySet.Clear();
	}

	public void ClearKeyNameIndex()
	{
		CombinationAxisBindingKeyMap.Clear();
		MainKeySet.Clear();
	}

	public void AddKeyNameIndex(InputCombinationAxisBinding combinationAxisBinding, string secondaryKeyName, string mainKeyName)
	{
		if (!CombinationAxisBindingKeyMap.TryGetValue(mainKeyName, out Dictionary<string, List<InputCombinationAxisBinding>> value))
		{
			value = new Dictionary<string, List<InputCombinationAxisBinding>>();
			CombinationAxisBindingKeyMap[mainKeyName] = value;
		}
		if (!value.TryGetValue(secondaryKeyName, out var value2))
		{
			value2 = (value[secondaryKeyName] = new List<InputCombinationAxisBinding>());
		}
		if (!value2.Contains(combinationAxisBinding))
		{
			value2.Add(combinationAxisBinding);
		}
		MainKeySet.Add(mainKeyName);
	}

	public void NewCombinationAxisBinding(CombinationAxis config)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		string axisName = config.AxisName;
		InputCombinationAxisBinding inputCombinationAxisBinding = new InputCombinationAxisBinding();
		inputCombinationAxisBinding.Initialize(config);
		CombinationAxisBindingMap[axisName] = inputCombinationAxisBinding;
		EInputBindingType currentBindingType = inputCombinationAxisBinding.CurrentBindingType;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		inputCombinationAxisBinding.GetPcKeyNameMap(dictionary, currentBindingType);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
		inputCombinationAxisBinding.GetGamepadKeyNameMap(dictionary2, currentBindingType);
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			string key = item.Key;
			string value = item.Value;
			AddKeyMap(inputCombinationAxisBinding, key, value, currentBindingType);
		}
		foreach (KeyValuePair<string, string> item2 in dictionary2)
		{
			string key2 = item2.Key;
			string value2 = item2.Value;
			AddKeyMap(inputCombinationAxisBinding, key2, value2, currentBindingType);
		}
	}

	public void AddKeyMap(InputCombinationAxisBinding combinationAxisBinding, string secondaryKeyName, string mainKeyName, EInputBindingType bindingType)
	{
		if (!CombinationAxisBindingKeyMap.TryGetValue(mainKeyName, out Dictionary<string, List<InputCombinationAxisBinding>> value))
		{
			value = new Dictionary<string, List<InputCombinationAxisBinding>>();
			CombinationAxisBindingKeyMap[mainKeyName] = value;
		}
		if (!value.TryGetValue(secondaryKeyName, out var value2))
		{
			value2 = (value[secondaryKeyName] = new List<InputCombinationAxisBinding>());
		}
		value2.Add(combinationAxisBinding);
		combinationAxisBinding.AddKey(secondaryKeyName, mainKeyName, bindingType);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("mainKeyName", mainKeyName);
		buffer[1] = ("secondaryKeyName", secondaryKeyName);
		buffer[2] = ("MainKeySet", MainKeySet);
		instance.Info((ELogModule)32, (ELogAuthor)10, "[AddKeyMap]", (ReadOnlySpan<(string, object)>)buffer);
		MainKeySet.Add(mainKeyName);
	}

	public void RemoveKeyMap(InputCombinationAxisBinding combinationAxisBinding, string mainKeyName, string secondaryKeyName, EInputBindingType bindingType)
	{
		combinationAxisBinding.RemoveKey(secondaryKeyName, bindingType);
		string axisName = combinationAxisBinding.GetAxisName();
		if (CombinationAxisBindingKeyMap.TryGetValue(mainKeyName, out Dictionary<string, List<InputCombinationAxisBinding>> value))
		{
			if (value.TryGetValue(secondaryKeyName, out var value2))
			{
				int num = value2.IndexOf(combinationAxisBinding);
				if (num >= 0)
				{
					value2.RemoveAt(num);
				}
				if (value2.Count <= 0)
				{
					value.Remove(secondaryKeyName);
				}
				if (value.Count <= 0)
				{
					CombinationAxisBindingKeyMap.Remove(mainKeyName);
					MainKeySet.Remove(mainKeyName);
				}
			}
		}
		else
		{
			MainKeySet.Remove(mainKeyName);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		combinationAxisBinding.GetKeyMap(dictionary, bindingType);
		if (dictionary.Count <= 0)
		{
			CombinationAxisBindingMap.Remove(axisName);
		}
	}

	public Dictionary<string, List<InputCombinationAxisBinding>>? GetCombinationAxisBindingMapByMainKeyName(string mainKeyName)
	{
		if (CombinationAxisBindingKeyMap.TryGetValue(mainKeyName, out Dictionary<string, List<InputCombinationAxisBinding>> value))
		{
			return value;
		}
		return null;
	}

	public List<InputCombinationAxisBinding>? GetCombinationAxisBindingByKeyName(string mainKeyName, string secondaryKeyName)
	{
		if (!CombinationAxisBindingKeyMap.TryGetValue(mainKeyName, out Dictionary<string, List<InputCombinationAxisBinding>> value))
		{
			return null;
		}
		if (value.TryGetValue(secondaryKeyName, out var value2))
		{
			return value2;
		}
		return null;
	}

	public InputCombinationAxisBinding? GetCombinationAxisBindingByAxisName(string actionName)
	{
		if (CombinationAxisBindingMap.TryGetValue(actionName, out InputCombinationAxisBinding value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<string, InputCombinationAxisBinding> GetCombinationAxisBindingMap()
	{
		return CombinationAxisBindingMap;
	}

	public bool IsMainKey(string keyName)
	{
		return MainKeySet.Contains(keyName);
	}

	public void SwitchKeysByBindingType(EInputBindingType bindingType)
	{
		foreach (InputCombinationAxisBinding value in CombinationAxisBindingMap.Values)
		{
			value.SwitchKeysByBindingType(bindingType);
		}
	}
}
