using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Skin;

[Config(0)]
public class SkinConfig : ConfigBase
{
	private static SkinConfig? _Instance;

	public static SkinConfig Instance => _Instance;

	public WeaponSkin GetWeaponSkinConfig(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigWeaponSkinById.GetConfig(id, true).Value;
	}

	public IReadOnlyList<WeaponSkin> GetWeaponSkinConfigListByType(int type)
	{
		return ConfigWeaponSkinByType.GetConfigList(type, true);
	}

	public string GetDefaultWeaponSkinIconPath()
	{
		return ConfigCommonParamById.GetStringConfig("OriginalWeaponSkinIcon");
	}

	public string GetDefaultWeaponSkinName()
	{
		return ConfigCommonParamById.GetStringConfig("OriginalWeaponSkinName");
	}

	public string GetDefaultWeaponSkinDescription()
	{
		return ConfigCommonParamById.GetStringConfig("OriginalWeaponSkinDescription");
	}

	public string GetDefaultFlySkinIconPath(EFlySkinType skinType)
	{
		return skinType switch
		{
			EFlySkinType.Paragliding => ConfigCommonParamById.GetStringConfig("OriginalParaglidingSkinIcon"), 
			EFlySkinType.SoarWing => ConfigCommonParamById.GetStringConfig("OriginalSoarWingIcon"), 
			_ => "", 
		};
	}

	public string GetDefaultFlySkinName(EFlySkinType skinType)
	{
		return skinType switch
		{
			EFlySkinType.Paragliding => ConfigCommonParamById.GetStringConfig("OriginalParaglidingSkinName"), 
			EFlySkinType.SoarWing => ConfigCommonParamById.GetStringConfig("OriginalSoarWingSkinName"), 
			_ => "", 
		};
	}

	public string GetDefaultFlySkinDescription(EFlySkinType skinType)
	{
		return skinType switch
		{
			EFlySkinType.Paragliding => ConfigCommonParamById.GetStringConfig("OriginalParaglidingSkinDescription"), 
			EFlySkinType.SoarWing => ConfigCommonParamById.GetStringConfig("OriginalSoarWingSkinDescription"), 
			_ => "", 
		};
	}

	public string GetDefaultFlySkinTypeDescription(EFlySkinType skinType)
	{
		return skinType switch
		{
			EFlySkinType.Paragliding => ConfigCommonParamById.GetStringConfig("OriginalParaglidingSkinTypeDesc"), 
			EFlySkinType.SoarWing => ConfigCommonParamById.GetStringConfig("OriginalSoarWingSkinTypeDesc"), 
			_ => "", 
		};
	}

	public string GetDefaultFlySkinStandAnimPath(EFlySkinType skinType)
	{
		return skinType switch
		{
			EFlySkinType.Paragliding => ConfigCommonParamById.GetStringConfig("OriginalParaglidingSkinStandAnim"), 
			EFlySkinType.SoarWing => ConfigCommonParamById.GetStringConfig("OriginalSoarWingSkinStandAnim"), 
			_ => "", 
		};
	}

	public int GetDefaultFlySkinModelId(EFlySkinType skinType)
	{
		return skinType switch
		{
			EFlySkinType.Paragliding => ConfigCommonParamById.GetIntConfig("OriginalParaglidingSkinModelId").Value, 
			EFlySkinType.SoarWing => ConfigCommonParamById.GetIntConfig("OriginalSoarWingSkinModelId").Value, 
			_ => 0, 
		};
	}

	public float[]? GetFlySkinModelOffsetTransform(EFlySkinType skinType)
	{
		switch (skinType)
		{
		case EFlySkinType.Paragliding:
		{
			IReadOnlyList<float> floatArrayConfig2 = ConfigCommonParamById.GetFloatArrayConfig("ParaglidingSkinOffsetTransform");
			if (floatArrayConfig2 != null)
			{
				return NoLinq.ToArray<float>((IEnumerable<float>)floatArrayConfig2);
			}
			return null;
		}
		case EFlySkinType.SoarWing:
		{
			IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("SoarWingSkinOffsetTransform");
			if (floatArrayConfig != null)
			{
				return NoLinq.ToArray<float>((IEnumerable<float>)floatArrayConfig);
			}
			return null;
		}
		default:
			return null;
		}
	}

	public string GetFlySkinModelCameraId(EFlySkinType skinType)
	{
		return skinType switch
		{
			EFlySkinType.Paragliding => ConfigCommonParamById.GetStringConfig("ParaglidingSkinCameraId"), 
			EFlySkinType.SoarWing => ConfigCommonParamById.GetStringConfig("SoarWingSkinCameraId"), 
			_ => "", 
		};
	}

	public string GetFlySkinTabName(EFlySkinType skinType)
	{
		return skinType switch
		{
			EFlySkinType.Paragliding => "Text_ParaglidingSkinTab_Text", 
			EFlySkinType.SoarWing => "Text_SoarWingSkinTab_Text", 
			_ => "", 
		};
	}

	public string GetFlySkinBottomIconResourceId(EFlySkinType skinType)
	{
		return skinType switch
		{
			EFlySkinType.Paragliding => "T_IconParagliding", 
			EFlySkinType.SoarWing => "T_IconSoarWing", 
			_ => "", 
		};
	}

	public string GetFlySkinEquipBtnTextId(EFlySkinType skinType, bool canEquip)
	{
		switch (skinType)
		{
		case EFlySkinType.Paragliding:
			if (!canEquip)
			{
				return "GliderSkin_EquipmentStatus_IsEquipped";
			}
			return "GliderSkin_EquipmentStatus_Equip";
		case EFlySkinType.SoarWing:
			if (!canEquip)
			{
				return "SoarWingSkin_EquipmentStatus_IsEquipped";
			}
			return "SoarWingSkin_EquipmentStatus_Equip";
		default:
			return "";
		}
	}

	public string GetFlySkinSpawnEffectId(EFlySkinType skinType)
	{
		return skinType switch
		{
			EFlySkinType.Paragliding => "GliderEffect", 
			EFlySkinType.SoarWing => "SoarWingEffect", 
			_ => "", 
		};
	}

	public string GetFlySkinSpawnMaterialController(EFlySkinType skinType)
	{
		return skinType switch
		{
			EFlySkinType.Paragliding => "GliderMaterialController", 
			EFlySkinType.SoarWing => "SoarWingMaterialController", 
			_ => "", 
		};
	}

	public Nullable GetRoleSkinConfig(int itemId)
	{
		return ConfigRoleSkinById.GetConfig(itemId, true);
	}

	public string? GetRoleSkinConfigValueByParam(int itemId, string? param, string tag)
	{
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSkinConfig = GetRoleSkinConfig(itemId);
		if (!roleSkinConfig.HasValue || string.IsNullOrEmpty(param))
		{
			return null;
		}
		RoleSkin value;
		switch (param)
		{
		case "RoleHeadIcon":
			value = roleSkinConfig.Value;
			return value.RoleHeadIcon;
		case "Card":
			value = roleSkinConfig.Value;
			return value.Card;
		case "FormationRoleCard":
			value = roleSkinConfig.Value;
			return value.FormationRoleCard;
		case "RoleStand":
			value = roleSkinConfig.Value;
			return value.RoleStand;
		case "RoleHeadIconBig":
			value = roleSkinConfig.Value;
			return value.RoleHeadIconBig;
		case "RoleHeadIconLarge":
			value = roleSkinConfig.Value;
			return value.RoleHeadIconLarge;
		case "RoleHeadIconCircle":
			value = roleSkinConfig.Value;
			return value.RoleHeadIconCircle;
		default:
			Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "配置的表格字段查询到的资源路径不是字符串类型", new ReadOnlySpan<(string, object)>(("配置的表格字段", (object)tag)));
			return null;
		}
	}

	public IReadOnlyList<RoleSkin>? GetRoleSkinConfigList(int roleId)
	{
		return ConfigRoleSkinByRoleId.GetConfigList(roleId, true);
	}

	public int GetSkinDetailButtonGap()
	{
		return ConfigCommonParamById.GetIntConfig("SkinDetailButtonGap").Value;
	}

	public int GetSkinDetailButtonSwitchGap()
	{
		return ConfigCommonParamById.GetIntConfig("SkinDetailButtonSwitchGap").Value;
	}

	public Nullable GetSkinConfigByRoleIdAndGroupId(int roleId, int groupId)
	{
		return ConfigRoleSkinByRoleIdAndGroupId.GetConfig(roleId, groupId, true);
	}

	public Nullable GetFlySkinConfig(int itemId)
	{
		return ConfigFlySkinConfigById.GetConfig(itemId, true);
	}

	public IReadOnlyList<FlySkinConfig> GetFlySkinConfigListByType(EFlySkinType type)
	{
		return ConfigFlySkinConfigByType.GetConfigList((int)type, true);
	}

	public IReadOnlyList<RoleSkin>? GetSkinGroupList(int skinGroupId)
	{
		return ConfigRoleSkinByGroupId.GetConfigList(skinGroupId, true);
	}

	public CalabashSkin GetCalabashSkinConfig(int itemId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigCalabashSkinById.GetConfig(itemId, true).Value;
	}

	public IReadOnlyList<CalabashSkin> GetCalabashSkinConfigList()
	{
		return ConfigCalabashSkinAll.GetConfigList(true);
	}

	public string GetDefaultCalabashSkinIconPath()
	{
		return ConfigCommonParamById.GetStringConfig("OriginalCalabashSkinIcon");
	}

	public string GetDefaultCalabashSkinName()
	{
		return ConfigCommonParamById.GetStringConfig("OriginalCalabashSkinName");
	}

	public string GetDefaultCalabashSkinDescription()
	{
		return ConfigCommonParamById.GetStringConfig("OriginalCalabashSkinDescription");
	}

	public CalabashTransform GetCalabashTransformById(int transformId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return ConfigCalabashTransformById.GetConfig(transformId, true).Value;
	}

	public int GetCalabashSkinFailRequestCd()
	{
		return ConfigCommonParamById.GetIntConfig("CalabashSkinFailRequestCd").Value;
	}

	public bool GetCalabashSkinNeedStopRotate()
	{
		return ConfigCommonParamById.GetBoolConfig("CalabashSkinNeedStopRotate").Value;
	}

	public Nullable GetMotorSkinShowConfig(int id)
	{
		return ConfigMotorSkinShowById.GetConfig(id, true);
	}

	public Nullable GetMotorSkinGiftQualityConfig(int qualityId)
	{
		return ConfigMotorGiftQualityByQualityId.GetConfig(qualityId, true);
	}

	public Nullable GetMechaSkinShowConfig(int id)
	{
		return ConfigMechaSkinShowById.GetConfig(id, true);
	}

	public Nullable GetMechaSkinGiftQualityConfig(int qualityId)
	{
		return ConfigMechaGiftQualityByQualityId.GetConfig(qualityId, true);
	}

	public Nullable GetMechaGiftDescriptionConfig(int id)
	{
		return ConfigMechaGiftDescriptionById.GetConfig(id, true);
	}

	public bool IsMechaGiftPackage(int giftPackageId)
	{
		IReadOnlyList<MechaGiftDescription> configList = ConfigMechaGiftDescriptionById.GetConfigList(giftPackageId, true);
		if (configList == null)
		{
			return false;
		}
		return configList.Count > 0;
	}

	public string? GetGiftTipsKey(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigGiftTipsKeyByTypeId.GetConfig(id, true);
		if (!config.HasValue)
		{
			return null;
		}
		GiftTipsKey valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.Description;
	}

	public static SkinConfig GetOrCreateInstance()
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
		_Instance = new SkinConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SkinConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
