using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;

[Config(0)]
public class AchievementConfig : ConfigBase
{
	private static AchievementConfig? _Instance;

	public static AchievementConfig Instance => _Instance;

	public Nullable GetAchievementConfig(int achievementId)
	{
		return ConfigAchievementById.GetConfig(achievementId, true);
	}

	public IReadOnlyList<Achievement>? GetAchievementGroupAchievementList(int groupId)
	{
		return ConfigAchievementByGroupId.GetConfigList(groupId, true);
	}

	public Nullable GetAchievementStarLevelConfig(int level)
	{
		return ConfigAchievementStarLevelByLevel.GetConfig(level, true);
	}

	public Nullable GetAchievementGroupConfig(int achievementGroupId)
	{
		return ConfigAchievementGroupById.GetConfig(achievementGroupId, true);
	}

	public Nullable GetAchievementCategory(int categoryId)
	{
		return ConfigAchievementCategoryById.GetConfig(categoryId, true);
	}

	public IReadOnlyList<AchievementCategory>? GetAllAchievementCategory()
	{
		return ConfigAchievementCategoryAll.GetConfigList(true);
	}

	public IReadOnlyList<AchievementGroup>? GetAchievementCategoryGroups(int categoryId)
	{
		return ConfigAchievementGroupByCategory.GetConfigList(categoryId, true);
	}

	public string GetAchievementTitle(int achievementId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Achievement value = GetAchievementConfig(achievementId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
	}

	public string GetAchievementDesc(int achievementId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Achievement value = GetAchievementConfig(achievementId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Desc, (string)null);
	}

	public bool GetAchievementHiddenState(int achievementId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Achievement value = GetAchievementConfig(achievementId).Value;
		return value.Hidden;
	}

	public int GetAchievementNextLink(int achievementId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementConfig = GetAchievementConfig(achievementId);
		if (!achievementConfig.HasValue)
		{
			return 0;
		}
		Achievement value = achievementConfig.Value;
		return value.NextLink;
	}

	public int GetThirdPartyTrophyId(int achievementId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementConfig = GetAchievementConfig(achievementId);
		if (!achievementConfig.HasValue)
		{
			return 0;
		}
		Achievement value = achievementConfig.Value;
		return value.ThirdPartyTrophyId;
	}

	public string GetExternalTrophyId(int achievementId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementConfig = GetAchievementConfig(achievementId);
		if (!achievementConfig.HasValue)
		{
			return string.Empty;
		}
		Achievement value = achievementConfig.Value;
		return value.ExternalTrophyId;
	}

	public string GetXSXExternalTrophyId(int achievementId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementConfig = GetAchievementConfig(achievementId);
		if (!achievementConfig.HasValue)
		{
			return string.Empty;
		}
		Achievement value = achievementConfig.Value;
		return value.XSXExternalTrophyId;
	}

	public int GetAchievementLevel(int achievementId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementConfig = GetAchievementConfig(achievementId);
		if (!achievementConfig.HasValue)
		{
			return 0;
		}
		Achievement value = achievementConfig.Value;
		return value.Level;
	}

	public int GetAchievementGroup(int achievementId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementConfig = GetAchievementConfig(achievementId);
		if (!achievementConfig.HasValue)
		{
			return 0;
		}
		Achievement value = achievementConfig.Value;
		return value.GroupId;
	}

	public string GetAchievementIcon(int achievementId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementConfig = GetAchievementConfig(achievementId);
		if (!achievementConfig.HasValue)
		{
			return string.Empty;
		}
		Achievement value = achievementConfig.Value;
		return value.IconPath;
	}

	public Nullable GetAchievementReward(int achievementId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Achievement value = GetAchievementConfig(achievementId).Value;
		int overrideDropId = value.OverrideDropId;
		if (overrideDropId > 0)
		{
			return RewardConfig.Instance.GetDropPackage(overrideDropId);
		}
		AchievementStarLevel value2 = GetAchievementStarLevelConfig(GetAchievementLevel(achievementId)).Value;
		overrideDropId = value2.DropId;
		return RewardConfig.Instance.GetDropPackage(overrideDropId);
	}

	public string GetAchievementGroupTitleId(int groupId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementGroupConfig = GetAchievementGroupConfig(groupId);
		object obj;
		if (!achievementGroupConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			AchievementGroup valueOrDefault = achievementGroupConfig.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetAchievementGroupTitle(int groupId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(GetAchievementGroupTitleId(groupId), (string)null);
	}

	public int GetAchievementGroupSort(int groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AchievementGroup value = GetAchievementGroupConfig(groupId).Value;
		return value.Sort;
	}

	public string GetAchievementGroupIcon(int groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AchievementGroup value = GetAchievementGroupConfig(groupId).Value;
		return value.Icon;
	}

	public string GetAchievementGroupSmallIcon(int groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AchievementGroup value = GetAchievementGroupConfig(groupId).Value;
		return value.SmallIcon;
	}

	public string GetAchievementGroupBackgroundIcon(int groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AchievementGroup value = GetAchievementGroupConfig(groupId).Value;
		return value.BackgroundIcon;
	}

	public bool GetAchievementGroupEnable(int groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AchievementGroup value = GetAchievementGroupConfig(groupId).Value;
		return value.Enable;
	}

	public Nullable GetAchievementGroupReward(int groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementGroupConfig = GetAchievementGroupConfig(groupId);
		AchievementGroup value = achievementGroupConfig.Value;
		if (value.DropId == 0)
		{
			return null;
		}
		RewardConfig instance = RewardConfig.Instance;
		value = achievementGroupConfig.Value;
		return instance.GetDropPackage(value.DropId);
	}

	public int GetAchievementGroupCategory(int groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AchievementGroup value = GetAchievementGroupConfig(groupId).Value;
		return value.Category;
	}

	public string GetCategoryOriginalTitle(int categoryId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementCategory = GetAchievementCategory(categoryId);
		object obj;
		if (!achievementCategory.HasValue)
		{
			obj = null;
		}
		else
		{
			AchievementCategory valueOrDefault = achievementCategory.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetCategoryTitle(int categoryId)
	{
		return ConfigMultiTextLang.GetLocalTextNew(GetCategoryOriginalTitle(categoryId), (string)null);
	}

	public string GetCategoryTexture(int categoryId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementCategory = GetAchievementCategory(categoryId);
		object obj;
		if (!achievementCategory.HasValue)
		{
			obj = null;
		}
		else
		{
			AchievementCategory valueOrDefault = achievementCategory.GetValueOrDefault();
			obj = valueOrDefault.TexturePath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetCategorySprite(int categoryId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable achievementCategory = GetAchievementCategory(categoryId);
		object obj;
		if (!achievementCategory.HasValue)
		{
			obj = null;
		}
		else
		{
			AchievementCategory valueOrDefault = achievementCategory.GetValueOrDefault();
			obj = valueOrDefault.SpritePath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public int GetCategoryFunctionType(int groupId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		AchievementCategory value = GetAchievementCategory(groupId).Value;
		return value.FunctionType;
	}

	public static AchievementConfig GetOrCreateInstance()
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
		_Instance = new AchievementConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AchievementConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
