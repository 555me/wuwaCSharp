using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.InputSetting;

public class InputAxisMapping
{
	private readonly Dictionary<string, InputAxisBinding> AxisBindingMap = new Dictionary<string, InputAxisBinding>();

	private readonly Dictionary<EAxisMappingType, HashSet<InputAxisBinding>> AxisBindingTypeMapping = new Dictionary<EAxisMappingType, HashSet<InputAxisBinding>>();

	public void Initialize()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AxisMapping> allAxisMappingConfig = InputSettingsConfig.Instance.GetAllAxisMappingConfig();
		if (allAxisMappingConfig != null)
		{
			for (int i = 0; i < allAxisMappingConfig.Count; i++)
			{
				AxisMapping config = allAxisMappingConfig[i];
				NewAxisBinding(config);
			}
		}
	}

	public void Clear()
	{
		foreach (InputAxisBinding value in AxisBindingMap.Values)
		{
			value.Clear();
		}
		AxisBindingMap.Clear();
		AxisBindingTypeMapping.Clear();
	}

	public void NewAxisBinding(AxisMapping config)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		string axisName = config.AxisName;
		InputAxisBinding inputAxisBinding = new InputAxisBinding();
		inputAxisBinding.Initialize(config);
		AxisBindingMap[axisName] = inputAxisBinding;
		EAxisMappingType axisMappingType = inputAxisBinding.GetAxisMappingType();
		if (!AxisBindingTypeMapping.TryGetValue(axisMappingType, out HashSet<InputAxisBinding> value))
		{
			value = new HashSet<InputAxisBinding>();
			AxisBindingTypeMapping[axisMappingType] = value;
		}
		value.Add(inputAxisBinding);
	}

	public void RemoveAxisBinding(string axisName)
	{
		if (AxisBindingMap.TryGetValue(axisName, out InputAxisBinding value))
		{
			EAxisMappingType axisMappingType = value.GetAxisMappingType();
			if (AxisBindingTypeMapping.TryGetValue(axisMappingType, out HashSet<InputAxisBinding> value2))
			{
				value2.Remove(value);
			}
			AxisBindingMap.Remove(axisName);
			value.Clear();
		}
	}

	public void ClearAllAxisKeys()
	{
		foreach (InputAxisBinding value in AxisBindingMap.Values)
		{
			value.ClearAllKeys();
		}
	}

	public InputAxisBinding? GetAxisBinding(string actionName)
	{
		if (AxisBindingMap.TryGetValue(actionName, out InputAxisBinding value))
		{
			return value;
		}
		return null;
	}

	public Dictionary<string, InputAxisBinding> GetAxisBindingMap()
	{
		return AxisBindingMap;
	}

	public HashSet<InputAxisBinding>? GetAxisBindingByAxisMappingType(EAxisMappingType axisMappingType)
	{
		if (AxisBindingTypeMapping.TryGetValue(axisMappingType, out HashSet<InputAxisBinding> value))
		{
			return value;
		}
		return null;
	}

	public void SetKeys(string axisName, Dictionary<string, float> keyScaleMap, EInputBindingType bindingType)
	{
		if (!AxisBindingMap.TryGetValue(axisName, out InputAxisBinding value))
		{
			Log.Instance.Warn((ELogModule)32, (ELogAuthor)10, "设置Axis按键时，找不到对应Axis", new ReadOnlySpan<(string, object)>(("AxisName", (object)axisName)));
			return;
		}
		value.SetKeys(keyScaleMap, bindingType);
		EventSystem.Instance.Emit(EEventName.OnChangedAxisKeys, axisName, value);
	}

	public void RefreshKeys(string axisName, TArray<FInputAxisKeyMapping> axisMappings, EInputBindingType bindingType)
	{
		if (!AxisBindingMap.TryGetValue(axisName, out InputAxisBinding value))
		{
			Log.Instance.Warn((ELogModule)32, (ELogAuthor)10, "设置Axis按键时，找不到对应Axis", new ReadOnlySpan<(string, object)>(("AxisName", (object)axisName)));
			return;
		}
		value.RefreshKeys(axisMappings, bindingType);
		EventSystem.Instance.Emit(EEventName.OnChangedAxisKeys, axisName, value);
	}

	public void ResetAllAxisBindingStates()
	{
		foreach (InputAxisBinding value in AxisBindingMap.Values)
		{
			value.ResetKeyStateToConfigBaseline();
		}
	}

	public void SwitchKeysByBindingType(EInputBindingType bindingType, bool allowDiff)
	{
		foreach (InputAxisBinding value in AxisBindingMap.Values)
		{
			value.SwitchKeysByBindingType(bindingType, allowDiff);
		}
	}
}
