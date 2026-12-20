using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class SkillButtonConfig : ConfigBase
{
	private static SkillButtonConfig? _Instance;

	public static SkillButtonConfig Instance => _Instance;

	public IReadOnlyList<SkillButton>? GetAllSkillButtonConfig(int roleId)
	{
		return ConfigSkillButtonByRoleId.GetConfigList(roleId, true);
	}

	public IReadOnlyList<SkillCommonButton>? GetAllSkillCommonButtonConfig()
	{
		return ConfigSkillCommonButtonAll.GetConfigList(true);
	}

	public IReadOnlyList<SkillFollowerButton>? GetAllSkillFollowerButtonConfig(int pbDataId)
	{
		return ConfigSkillFollowerButtonByPbDataId.GetConfigList(pbDataId, true);
	}

	public IReadOnlyList<SkillVehicleButton>? GetAllSkillVehicleButtonConfig(int templateId)
	{
		return ConfigSkillVehicleButtonByTemplateId.GetConfigList(templateId, true);
	}

	public IReadOnlyList<SkillPriorityButton>? GetAllSkillPriorityButtonConfig()
	{
		return ConfigSkillPriorityButtonAll.GetConfigList(true);
	}

	public Nullable GetSkillIndexConfig(int id)
	{
		return ConfigSkillButtonIndexById.GetConfig(id, true);
	}

	public IReadOnlyList<SkillButtonIndex>? GetSkillIndexConfigListByRoleType(int roleType)
	{
		return ConfigSkillButtonIndexByRoleType.GetConfigList(roleType, true);
	}

	public Nullable GetSkillIconConfigByTag(int tagId)
	{
		return ConfigSkillIconByTag.GetConfig(tagId, true);
	}

	public Nullable GetSkillButtonEffectConfig(int configId)
	{
		return ConfigSkillButtonEffectById.GetConfig(configId, true);
	}

	public IReadOnlyList<BehaviorCommonButton>? GetAllBehaviorCommonButtonConfig()
	{
		return ConfigBehaviorCommonButtonAll.GetConfigList(true);
	}

	public Nullable GetBehaviorCommonButtonConfig(int configId)
	{
		return ConfigBehaviorCommonButtonById.GetConfig(configId, true);
	}

	public IReadOnlyList<GamepadCustomButton>? GetAllGamepadCustomButtonConfig()
	{
		return ConfigGamepadCustomButtonAll.GetConfigList(true);
	}

	public static SkillButtonConfig GetOrCreateInstance()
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
		_Instance = new SkillButtonConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SkillButtonConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
