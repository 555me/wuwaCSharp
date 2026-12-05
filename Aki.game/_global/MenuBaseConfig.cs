using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.KeySetting;

[Config(0)]
public class MenuBaseConfig : ConfigBase
{
	private static MenuBaseConfig? _Instance;

	public static MenuBaseConfig Instance => _Instance;

	public IReadOnlyList<MenuConfig>? GetMenuBaseConfig()
	{
		IReadOnlyList<MenuConfig> configList = ConfigMenuConfigAll.GetConfigList(true);
		if (configList != null && configList.Count > 0)
		{
			return configList;
		}
		Log.Instance.Error((ELogModule)126, (ELogAuthor)65, "没有基础配置文件，请检查配置表是否缺失", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	public Dictionary<int, MainType>? GetMainConfig()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MainType> configList = ConfigMainTypeAll.GetConfigList(true);
		if (configList != null && configList.Count > 0)
		{
			Dictionary<int, MainType> dictionary = new Dictionary<int, MainType>();
			{
				foreach (MainType item in configList)
				{
					MainType current = item;
					dictionary[current.Id] = current;
				}
				return dictionary;
			}
		}
		Log.Instance.Error((ELogModule)126, (ELogAuthor)65, "没有对应的主类型基础配置，请检查配置表是否缺失", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	public Nullable GetMainTypeConfigById(int tabId)
	{
		return ConfigMainTypeById.GetConfig(tabId, true);
	}

	public Nullable GetMenuConfigByFunctionId(int functionId)
	{
		return ConfigMenuConfigByFunctionId.GetConfig(functionId, true);
	}

	public IReadOnlyList<MenuConfig>? GetMenuConfigListByFunctionId(int functionId)
	{
		return ConfigMenuConfigByFunctionId.GetConfigList(functionId, true);
	}

	public IReadOnlyList<KeyType>? GetAllKeyTypeConfig()
	{
		return ConfigKeyTypeAll.GetConfigList(true);
	}

	public IReadOnlyList<KeySetting>? GetKeySettingConfigListByTypeIdAndInputControllerType(int typeId, int inputControllerTypeId)
	{
		return ConfigKeySettingByTypeIdAndInputControllerType.GetConfigList(typeId, inputControllerTypeId, true);
	}

	public IReadOnlyList<AxisRevert>? GetAxisRevertConfigListByRevertType(int revertType)
	{
		return ConfigAxisRevertByRevertType.GetConfigList(revertType, true);
	}

	public IReadOnlyList<KeySetting>? GetExclusiveKeySettingConfigByTypeIdAndInputControllerType(int typeId, int inputControllerTypeId, EKeySettingExclusiveType exclusiveType)
	{
		return ConfigKeySettingByTypeIdAndInputControllerTypeExclusive.GetConfigList(typeId, inputControllerTypeId, (int)exclusiveType, true);
	}

	public Nullable GetExclusiveTypeConfigById(int typeId)
	{
		return ConfigKeyExclusiveTypeById.GetConfig(typeId, true);
	}

	public Nullable GetMenuDetailPopConfigById(int configId)
	{
		return ConfigMenuDetailPopById.GetConfig(configId, true);
	}

	public Nullable GetMenuDetailPopItemConfigById(int configId)
	{
		return ConfigMenuDetailPopItemById.GetConfig(configId, true);
	}

	public Nullable GetRoleLangCustomConfigById(int configId)
	{
		return ConfigRoleVoiceLanguageByLanguageId.GetConfig(configId, true);
	}

	public static MenuBaseConfig GetOrCreateInstance()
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
		_Instance = new MenuBaseConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MenuBaseConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
