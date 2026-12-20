using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class InputActionMapping
{
	private readonly Dictionary<string, InputActionBinding> ActionBindingMap = new Dictionary<string, InputActionBinding>();

	private readonly Dictionary<int, InputActionBinding> ActionBindingIdMapping = new Dictionary<int, InputActionBinding>();

	private readonly Dictionary<EActionMappingType, HashSet<InputActionBinding>> ActionBindingTypeMapping = new Dictionary<EActionMappingType, HashSet<InputActionBinding>>();

	public void Initialize()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ActionMapping> allActionMappingConfig = InputSettingsConfig.Instance.GetAllActionMappingConfig();
		if (allActionMappingConfig != null)
		{
			for (int i = 0; i < allActionMappingConfig.Count; i++)
			{
				ActionMapping config = allActionMappingConfig[i];
				NewActionBinding(config);
			}
		}
	}

	public void Clear()
	{
		foreach (InputActionBinding value in ActionBindingMap.Values)
		{
			value.Clear();
		}
		ActionBindingMap.Clear();
		ActionBindingIdMapping.Clear();
		ActionBindingTypeMapping.Clear();
	}

	public void NewActionBinding(ActionMapping config)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		string actionName = config.ActionName;
		InputActionBinding inputActionBinding = new InputActionBinding();
		inputActionBinding.Initialize(config);
		int configId = inputActionBinding.GetConfigId();
		ActionBindingMap[actionName] = inputActionBinding;
		ActionBindingIdMapping[configId] = inputActionBinding;
		EActionMappingType actionMappingType = inputActionBinding.GetActionMappingType();
		if (!ActionBindingTypeMapping.TryGetValue(actionMappingType, out HashSet<InputActionBinding> value))
		{
			value = new HashSet<InputActionBinding>();
			ActionBindingTypeMapping[actionMappingType] = value;
		}
		value.Add(inputActionBinding);
	}

	public void RemoveActionBinding(string actionName)
	{
		if (ActionBindingMap.TryGetValue(actionName, out InputActionBinding value))
		{
			int configId = value.GetConfigId();
			EActionMappingType actionMappingType = value.GetActionMappingType();
			if (ActionBindingTypeMapping.TryGetValue(actionMappingType, out HashSet<InputActionBinding> value2))
			{
				value2.Remove(value);
			}
			ActionBindingMap.Remove(actionName);
			ActionBindingIdMapping.Remove(configId);
			value.Clear();
		}
	}

	public void ClearAllActionKeys()
	{
		foreach (InputActionBinding value in ActionBindingMap.Values)
		{
			value.ClearAllKeys();
		}
	}

	public InputActionBinding? GetActionBinding(string actionName)
	{
		if (ActionBindingMap.TryGetValue(actionName, out InputActionBinding value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<string, InputActionBinding> GetActionBindingMap()
	{
		return ActionBindingMap;
	}

	public InputActionBinding? GetActionBindingByConfigId(int configId)
	{
		if (ActionBindingIdMapping.TryGetValue(configId, out InputActionBinding value))
		{
			return value;
		}
		return null;
	}

	public HashSet<InputActionBinding>? GetActionBindingByActionMappingType(EActionMappingType actionMappingType)
	{
		if (ActionBindingTypeMapping.TryGetValue(actionMappingType, out HashSet<InputActionBinding> value))
		{
			return value;
		}
		return null;
	}

	public void SetKeys(string actionName, List<string> keys, EInputBindingType bindingType)
	{
		if (!ActionBindingMap.TryGetValue(actionName, out InputActionBinding value))
		{
			Log.Instance.Warn((ELogModule)32, (ELogAuthor)10, "设置Action按键时，找不到对应Action", new ReadOnlySpan<(string, object)>(("ActionName", (object)actionName)));
			return;
		}
		value.SetKeys(keys, bindingType);
		EventSystem.Instance.Emit(EEventName.OnChangedActionKeys, actionName, value);
	}

	public void RefreshKeysByActionMappings(string actionName, TArray<FInputActionKeyMapping> actionMappings, EInputBindingType bindingType)
	{
		if (!ActionBindingMap.TryGetValue(actionName, out InputActionBinding value))
		{
			Log.Instance.Warn((ELogModule)32, (ELogAuthor)10, "设置Action按键时，找不到对应Action", new ReadOnlySpan<(string, object)>(("ActionName", (object)actionName)));
			return;
		}
		value.RefreshKeysByActionMappings(actionMappings, bindingType);
		EventSystem.Instance.Emit(EEventName.OnChangedActionKeys, actionName, value);
	}

	public void ResetAllActionBindingStates()
	{
		foreach (InputActionBinding value in ActionBindingMap.Values)
		{
			value.ResetKeyStateToConfigBaseline();
		}
	}

	public void SwitchKeysByBindingType(EInputBindingType bindingType, bool allowDiff, HashSet<string> combinationChangedActionNames)
	{
		using InputActionKeyChangeBatch.Scope scope = InputActionKeyChangeBatch.Begin();
		foreach (InputActionBinding value in ActionBindingMap.Values)
		{
			value.SwitchKeysByBindingType(bindingType, allowDiff, combinationChangedActionNames);
		}
		scope.Complete();
	}
}
