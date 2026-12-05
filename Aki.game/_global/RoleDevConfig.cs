using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using Google.Protobuf.Collections;

[Config(0)]
public class RoleDevConfig : ConfigBase
{
	private readonly Dictionary<long, IRoleDevProsConfig> DevProsListMap = new Dictionary<long, IRoleDevProsConfig>();

	private readonly Dictionary<long, IRoleDevProsProjectConfig> DevPropsProjectMap = new Dictionary<long, IRoleDevProsProjectConfig>();

	private static RoleDevConfig? _Instance;

	public static RoleDevConfig Instance => _Instance;

	public void UpdateDevProsListConfig(RepeatedField<RoleDevPropsConfig> devPropsLists)
	{
		DevProsListMap.Clear();
		foreach (RoleDevPropsConfig devPropsList in devPropsLists)
		{
			List<IRoleDevProsSpecialGachaConfig> list = new List<IRoleDevProsSpecialGachaConfig>();
			foreach (SpecialGachaPair item in devPropsList.SpecialGachaPair)
			{
				list.Add(new RoleDevProsSpecialGachaConfig(item.TypeId, item.GachaId));
			}
			RoleDevProsConfig value = new RoleDevProsConfig
			{
				Id = devPropsList.Id,
				ProspectBeginTime = MathUtils.Instance.LongToBigInt(devPropsList.ProspectBeginTime) / TimeUtil.Instance.InverseMillisecond,
				ProspectEndTime = MathUtils.Instance.LongToBigInt(devPropsList.ProspectEndTime) / TimeUtil.Instance.InverseMillisecond,
				TypeId = devPropsList.TypeId,
				GachaId = devPropsList.GachaId,
				SpecialGachaId = list,
				SortId = devPropsList.SortId
			};
			DevProsListMap[devPropsList.Id] = value;
		}
	}

	public void UpdateDevPropsProjectConfig(RepeatedField<RoleDevPropsProjectConfig> devPropsProjects)
	{
		DevPropsProjectMap.Clear();
		foreach (RoleDevPropsProjectConfig devPropsProject in devPropsProjects)
		{
			RoleDevProsProjectConfig value = new RoleDevProsProjectConfig
			{
				Id = devPropsProject.Id,
				ElementId = devPropsProject.ElementId,
				RoleName = devPropsProject.RoleName,
				RoleExperience = devPropsProject.RoleExperience,
				RoleGoalLevel = devPropsProject.RoleGoalLevel,
				WeaponGoalLevel = devPropsProject.WeaponGoalLevel,
				WeaponExperience = devPropsProject.WeaponExperience,
				RoleItemGroup = new List<int>((IEnumerable<int>)devPropsProject.RoleItemGroup),
				WeaponBreachItemGroup = new List<int>((IEnumerable<int>)devPropsProject.WeaponBreachItemGroup),
				WeaponType = devPropsProject.WeaponType,
				SkillItemGroup = new List<int>((IEnumerable<int>)devPropsProject.SkillItemGroup),
				PrefectSkillLevel = new List<int>((IEnumerable<int>)devPropsProject.PrefectSkillLevel),
				RoleHeadIcon = devPropsProject.RoleHeadIcon,
				RoleHeadIconSmall = devPropsProject.RoleHeadIconSmall,
				FormationRoleCard = devPropsProject.FormationRoleCard
			};
			DevPropsProjectMap[devPropsProject.Id] = value;
		}
	}

	public Nullable GetRoleDevProjectConfig(int roleId)
	{
		Nullable config = ConfigRoleDevProjectByRoleId.GetConfig(roleId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevProject表无效roleId", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return null;
		}
		return config;
	}

	public Nullable GetCultivateProjectConfig(int cultivateProjectId)
	{
		Nullable config = ConfigRoleDevCultivateProjectByProjectProjectId.GetConfig(cultivateProjectId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevCultivateProject表无效cultivateProjectId", new ReadOnlySpan<(string, object)>(("cultivateProjectId", (object)cultivateProjectId)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<RoleDevLevelLimit> GetLevelLimitConfigList()
	{
		IReadOnlyList<RoleDevLevelLimit> configList = ConfigRoleDevLevelLimitAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevLevelLimit表获取失败", default(ReadOnlySpan<(string, object)>));
			return new List<RoleDevLevelLimit>();
		}
		return configList;
	}

	public Nullable GetItemJumpGroupConfig(int itemId)
	{
		Nullable config = ConfigRoleDevItemJumpGroupByItemId.GetConfig(itemId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevItemJumpGroup表无效itemId", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<RoleDevItemJumpGroup>? GetAllItemJumpGroupConfigs()
	{
		return ConfigRoleDevItemJumpGroupAll.GetConfigList(true);
	}

	public Nullable GetTypeManageConfig(int type)
	{
		Nullable config = ConfigRoleDevTypeManageByItemType.GetConfig(type, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevTypeManage表无效type", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return null;
		}
		return config;
	}

	public Nullable GetPhantomJumpGroupConfig(int fetterGroupId)
	{
		Nullable config = ConfigRoleDevPhantomJumpGroupByPhantomId.GetConfig(fetterGroupId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevPhantomJumpGroup表无效fetterGroupId", new ReadOnlySpan<(string, object)>(("fetterGroupId", (object)fetterGroupId)));
			return null;
		}
		return config;
	}

	public Nullable GetPropertyIndexConfigByIndex(int index)
	{
		Nullable config = ConfigPropertyIndexById.GetConfig(index, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "PropertyIndex表无效index", new ReadOnlySpan<(string, object)>(("index", (object)index)));
			return null;
		}
		return config;
	}

	public int[] GetWeaponRecommendListConfig(int roleId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRoleDevProjectByRoleId.GetConfig(roleId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevProject表无效roleId", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return new int[0];
		}
		RoleDevProject value = config.Value;
		return value.RecommandWeapon();
	}

	public Nullable GetWeaponJumpGroupConfigByWeaponId(int weaponId)
	{
		Nullable config = ConfigRoleDevWeaponJumpGroupByWeaponId.GetConfig(weaponId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevWeaponJumpGroup表无效weaponId", new ReadOnlySpan<(string, object)>(("weaponId", (object)weaponId)));
			return null;
		}
		return config;
	}

	public bool HasRoleDevProsListConfig(int roleId)
	{
		return DevProsListMap.ContainsKey(roleId);
	}

	public IRoleDevProsConfig? GetRoleDevProsListConfig(int roleId)
	{
		if (!DevProsListMap.TryGetValue(roleId, out IRoleDevProsConfig value))
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)98, "服务器DevPropsList无效roleId", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return null;
		}
		return value;
	}

	public IReadOnlyList<IRoleDevProsConfig>? GetAllRoleDevProsListConfig()
	{
		return new List<IRoleDevProsConfig>(DevProsListMap.Values);
	}

	public IRoleDevProsProjectConfig? GetRoleDevProsProjectConfig(int roleId)
	{
		if (!DevPropsProjectMap.TryGetValue(roleId, out IRoleDevProsProjectConfig value))
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)98, "服务器DevPropsProjectList无效roleId", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
			return null;
		}
		return value;
	}

	public Nullable GetRoleDevProsRoleItemConfig(int itemGroupId)
	{
		Nullable config = ConfigRoleDevProsRoleItemByItemGroupId.GetConfig(itemGroupId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevProsRoleItem表无效itemGroupId", new ReadOnlySpan<(string, object)>(("itemGroupId", (object)itemGroupId)));
			return null;
		}
		return config;
	}

	public Nullable GetRoleDevWeaponItemConfig(int weaponType)
	{
		Nullable config = ConfigRoleDevWeaponItemByWeaponType.GetConfig(weaponType, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevWeaponItem表无效weaponType", new ReadOnlySpan<(string, object)>(("weaponType", (object)weaponType)));
			return null;
		}
		return config;
	}

	public Nullable GetRoleDevStaticConfig()
	{
		Nullable config = ConfigRoleDevCulProjectConfigById.GetConfig(1, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)89, "RoleDevStatic表无效configId", new ReadOnlySpan<(string, object)>(("configId", (object)1)));
			return null;
		}
		return config;
	}

	public int[] GetCanLevelUpSkillNodeIndexList()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleDevCanLevelUpSkillNodeIndexList");
		int[] array = new int[intArrayConfig.Count];
		for (int i = 0; i < intArrayConfig.Count; i++)
		{
			array[i] = intArrayConfig[i];
		}
		return array;
	}

	public int GetDefaultSkillNodeIndex()
	{
		int[] canLevelUpSkillNodeIndexList = GetCanLevelUpSkillNodeIndexList();
		if (canLevelUpSkillNodeIndexList.Length == 0)
		{
			return 0;
		}
		return canLevelUpSkillNodeIndexList[0];
	}

	public static RoleDevConfig GetOrCreateInstance()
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
		_Instance = new RoleDevConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleDevConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
