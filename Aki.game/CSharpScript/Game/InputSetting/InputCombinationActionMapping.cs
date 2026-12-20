using System.Collections.Generic;

namespace CSharpScript.Game.InputSetting;

public class InputCombinationActionMapping
{
	private readonly Dictionary<string, InputCombinationActionBinding> CombinationActionBindingMap = new Dictionary<string, InputCombinationActionBinding>();

	private readonly Dictionary<string, Dictionary<string, Dictionary<string, InputCombinationActionBinding>>> CombinationActionBindingKeyMap = new Dictionary<string, Dictionary<string, Dictionary<string, InputCombinationActionBinding>>>();

	private readonly HashSet<string> MainKeySet = new HashSet<string>();

	public void Clear()
	{
		foreach (InputCombinationActionBinding value in CombinationActionBindingMap.Values)
		{
			value.Clear();
		}
		CombinationActionBindingMap.Clear();
		CombinationActionBindingKeyMap.Clear();
		MainKeySet.Clear();
	}

	public InputCombinationActionBinding NewCombinationActionBinding(string actionName, int secondaryKeyValidTime, bool isOriginalCombinationAction)
	{
		InputCombinationActionBinding inputCombinationActionBinding = new InputCombinationActionBinding();
		inputCombinationActionBinding.Initialize(actionName, secondaryKeyValidTime, isOriginalCombinationAction);
		CombinationActionBindingMap[actionName] = inputCombinationActionBinding;
		return inputCombinationActionBinding;
	}

	public void AddKey(InputCombinationActionBinding combinationActionBinding, string mainKeyName, string secondaryKeyName, EInputBindingType bindingType)
	{
		combinationActionBinding.AddKey(mainKeyName, secondaryKeyName, bindingType);
		if (!CombinationActionBindingKeyMap.TryGetValue(mainKeyName, out Dictionary<string, Dictionary<string, InputCombinationActionBinding>> value))
		{
			value = new Dictionary<string, Dictionary<string, InputCombinationActionBinding>>();
			CombinationActionBindingKeyMap[mainKeyName] = value;
		}
		if (!value.TryGetValue(secondaryKeyName, out var value2))
		{
			value2 = (value[secondaryKeyName] = new Dictionary<string, InputCombinationActionBinding>());
		}
		value2[combinationActionBinding.GetActionName()] = combinationActionBinding;
		MainKeySet.Add(mainKeyName);
	}

	public void ClearKeyNameIndex()
	{
		CombinationActionBindingKeyMap.Clear();
		MainKeySet.Clear();
	}

	public void AddKeyNameIndex(InputCombinationActionBinding combinationActionBinding, string mainKeyName, string secondaryKeyName)
	{
		if (!CombinationActionBindingKeyMap.TryGetValue(mainKeyName, out Dictionary<string, Dictionary<string, InputCombinationActionBinding>> value))
		{
			value = new Dictionary<string, Dictionary<string, InputCombinationActionBinding>>();
			CombinationActionBindingKeyMap[mainKeyName] = value;
		}
		if (!value.TryGetValue(secondaryKeyName, out var value2))
		{
			value2 = (value[secondaryKeyName] = new Dictionary<string, InputCombinationActionBinding>());
		}
		value2[combinationActionBinding.GetActionName()] = combinationActionBinding;
		MainKeySet.Add(mainKeyName);
	}

	public void RemoveKey(InputCombinationActionBinding combinationActionBinding, string mainKeyName, string secondaryKeyName, EInputBindingType bindingType)
	{
		combinationActionBinding.RemoveKey(mainKeyName, bindingType);
		string actionName = combinationActionBinding.GetActionName();
		if (CombinationActionBindingKeyMap.TryGetValue(mainKeyName, out Dictionary<string, Dictionary<string, InputCombinationActionBinding>> value))
		{
			if (value.TryGetValue(secondaryKeyName, out var value2))
			{
				if (!combinationActionBinding.HasKeyByAll(mainKeyName, secondaryKeyName))
				{
					value2.Remove(actionName);
				}
				if (value2.Count <= 0)
				{
					value.Remove(secondaryKeyName);
				}
				if (value.Count <= 0)
				{
					CombinationActionBindingKeyMap.Remove(mainKeyName);
					MainKeySet.Remove(mainKeyName);
				}
			}
		}
		else
		{
			MainKeySet.Remove(mainKeyName);
		}
		if (!combinationActionBinding.HasAnyKey())
		{
			CombinationActionBindingMap.Remove(actionName);
		}
	}

	public Dictionary<string, InputCombinationActionBinding>? GetCombinationActionBindingByKeyName(string mainKeyName, string secondaryKeyName)
	{
		if (!CombinationActionBindingKeyMap.TryGetValue(mainKeyName, out Dictionary<string, Dictionary<string, InputCombinationActionBinding>> value))
		{
			return null;
		}
		if (value.TryGetValue(secondaryKeyName, out var value2))
		{
			return value2;
		}
		return null;
	}

	public InputCombinationActionBinding? GetCombinationActionBindingByActionName(string actionName)
	{
		if (CombinationActionBindingMap.TryGetValue(actionName, out InputCombinationActionBinding value))
		{
			return value;
		}
		return null;
	}

	public IReadOnlyDictionary<string, InputCombinationActionBinding> GetCombinationActionBindingMap()
	{
		return CombinationActionBindingMap;
	}

	public bool IsMainKey(string keyName)
	{
		return MainKeySet.Contains(keyName);
	}

	public void SwitchKeysByBindingType(EInputBindingType bindingType, HashSet<string> changedActionNames)
	{
		foreach (KeyValuePair<string, InputCombinationActionBinding> item in CombinationActionBindingMap)
		{
			if (item.Value.SwitchKeysByBindingType(bindingType))
			{
				changedActionNames.Add(item.Key);
			}
		}
	}
}
