using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.InputSetting;

[Config(0)]
public class InputSettingsConfig : ConfigBase
{
	private static InputSettingsConfig? _Instance;

	public static InputSettingsConfig Instance => _Instance;

	public IReadOnlyList<ActionDefaultKeys>? GetAllActionDefaultKeysConfig()
	{
		return ConfigActionDefaultKeysAll.GetConfigList(true);
	}

	public IReadOnlyList<ActionMapping>? GetAllActionMappingConfig()
	{
		return ConfigActionMappingAll.GetConfigList(true);
	}

	public IReadOnlyList<ActionMapping>? GetActionMappingConfigByActionType(int actionType)
	{
		return ConfigActionMappingByActionType.GetConfigList(actionType, true);
	}

	public Nullable GetActionMappingConfigByActionName(string actionName)
	{
		return ConfigActionMappingByActionName.GetConfig(actionName, true);
	}

	public IReadOnlyList<AxisMapping>? GetAllAxisMappingConfig()
	{
		return ConfigAxisMappingAll.GetConfigList(true);
	}

	public IReadOnlyList<AxisMapping>? GetAxisMappingConfigByActionType(int axisType)
	{
		return ConfigAxisMappingByAxisType.GetConfigList(axisType, true);
	}

	public Nullable GetAxisMappingConfigByAxisName(string axisName)
	{
		return ConfigAxisMappingByAxisName.GetConfig(axisName, true);
	}

	public IReadOnlyList<CombinationAction>? GetAllCombinationActionConfig()
	{
		return ConfigCombinationActionAll.GetConfigList(true);
	}

	public Nullable GetCombinationActionConfigByActionName(string actionName)
	{
		return ConfigCombinationActionByActionName.GetConfig(actionName, true);
	}

	public Nullable GetCombinationActionConfigByActionNameInList(string actionName)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<CombinationAction> allCombinationActionConfig = GetAllCombinationActionConfig();
		if (allCombinationActionConfig != null)
		{
			foreach (CombinationAction item in allCombinationActionConfig)
			{
				CombinationAction current = item;
				if (current.ActionName == actionName)
				{
					return current;
				}
			}
		}
		return null;
	}

	public IReadOnlyList<CombinationAction>? GetCombinationActionConfigByActionType(int actionType)
	{
		return ConfigCombinationActionByActionType.GetConfigList(actionType, true);
	}

	public IReadOnlyList<CombinationAxis>? GetAllCombinationAxisConfig()
	{
		return ConfigCombinationAxisAll.GetConfigList(true);
	}

	public Nullable GetCombinationAxisConfigByAxisName(string axisName)
	{
		return ConfigCombinationAxisByAxisName.GetConfig(axisName, true);
	}

	public Nullable GetPcKeyConfig(string keyName)
	{
		return ConfigPcKeyByKeyName.GetConfig(keyName, true);
	}

	public IReadOnlyList<PcKey>? GetPcKeyConfigList()
	{
		return ConfigPcKeyAll.GetConfigList(true);
	}

	public Nullable GetPcKeyConfigById(int configId)
	{
		return ConfigPcKeyById.GetConfig(configId, true);
	}

	public Nullable GetGamepadKeyConfig(string keyName)
	{
		return ConfigGamepadKeyByKeyName.GetConfig(keyName, true);
	}

	public Nullable GetGamepadKeyConfigById(int configId)
	{
		return ConfigGamepadKeyById.GetConfig(configId, true);
	}

	public Nullable GetPlatformIconConfig(int configId)
	{
		return ConfigPlatformIconById.GetConfig(configId, true);
	}

	public static InputSettingsConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new InputSettingsConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InputSettingsConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
