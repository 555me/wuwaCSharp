using System;
using System.Collections.Generic;
using System.Linq;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;

[Config(0)]
public class MechaSystemConfig : ConfigBase
{
	private readonly Dictionary<int, HashSet<int>> ConflictGroupMap = new Dictionary<int, HashSet<int>>();

	private readonly HashSet<int> SelfExclusiveGroups = new HashSet<int>();

	private readonly HashSet<int> PartDefaultDyeColorIds = new HashSet<int>();

	private readonly HashSet<int> PartDefaultChromaIds = new HashSet<int>();

	private readonly Dictionary<int, int> BindRoleToModelIdMap = new Dictionary<int, int>();

	private static MechaSystemConfig? _Instance;

	public int ExpItemId { get; private set; }

	public int ExpItemDailyLimit { get; private set; }

	public bool PaintChromaEnabled { get; private set; }

	public static MechaSystemConfig Instance => _Instance;

	protected override bool OnInit()
	{
		BuildConflictGroupIndex();
		BuildPartDefaultPaintIndex();
		BuildBindRoleModelIndex();
		ExpItemId = ConfigCommonParamById.GetIntConfig("MechaExpItemId").GetValueOrDefault();
		ExpItemDailyLimit = ConfigCommonParamById.GetIntConfig("MechaExpItemDailyLimit").GetValueOrDefault();
		PaintChromaEnabled = ConfigCommonParamById.GetBoolConfig("MechaPaintChromaEnabled") == true;
		return true;
	}

	protected override bool OnClear()
	{
		ConflictGroupMap.Clear();
		SelfExclusiveGroups.Clear();
		PartDefaultDyeColorIds.Clear();
		PartDefaultChromaIds.Clear();
		BindRoleToModelIdMap.Clear();
		return true;
	}

	public Nullable GetMechaSceneConfig(int sceneId)
	{
		return ConfigMechaSceneById.GetConfig(sceneId, true);
	}

	public IReadOnlyList<MechaScene>? GetMechaSceneConfigList()
	{
		return ConfigMechaSceneAll.GetConfigList(true);
	}

	public string? GetDiyCaptionIconPath()
	{
		return ConfigCommonParamById.GetStringConfig("MechaDiyIconPath");
	}

	public Nullable GetMechaModelConfig(int mechaConfigId)
	{
		return ConfigMechaModelById.GetConfig(mechaConfigId, true);
	}

	public IReadOnlyList<MechaModel>? GetMechaModelConfigList()
	{
		return ConfigMechaModelAll.GetConfigList(true);
	}

	public Nullable GetMechaModelStuntInfo(int mechaConfigId)
	{
		return ConfigMechaModelStuntInfoById.GetConfig(mechaConfigId, true);
	}

	public Nullable GetMechaCameraConfig(int cameraId)
	{
		return ConfigMechaCameraById.GetConfig(cameraId, true);
	}

	public Nullable GetMechaLevelConfig(int modelId, int level)
	{
		return ConfigMechaLevelByModelIdAndLevel.GetConfig(modelId, level, true);
	}

	public IReadOnlyList<MechaLevel>? GetMechaLevelConfigList(int modelId)
	{
		return ConfigMechaLevelByModelId.GetConfigList(modelId, true);
	}

	public IReadOnlyList<MechaAttr>? GetMechaAttrConfigList()
	{
		return ConfigMechaAttrAll.GetConfigList(true);
	}

	public Nullable GetMechaAttrConfig(int attrId)
	{
		return ConfigMechaAttrById.GetConfig(attrId, true);
	}

	public IReadOnlyList<MechaAttrDisplayInfo> GetMechaAttrDisplayInfoList(EMechaAttrDisplayMode displayMode)
	{
		List<MechaAttrDisplayInfo> list = ((displayMode switch
		{
			EMechaAttrDisplayMode.AttrTabView => ConfigMechaAttrDisplayInfoForAttrTabView.GetConfigList(true), 
			EMechaAttrDisplayMode.AttrDetailView => ConfigMechaAttrDisplayInfoForAttrDetailView.GetConfigList(true), 
			EMechaAttrDisplayMode.LevelUpView => ConfigMechaAttrDisplayInfoForLevelUpView.GetConfigList(true), 
			_ => Array.Empty<MechaAttrDisplayInfo>(), 
		}) ?? Array.Empty<MechaAttrDisplayInfo>()).ToList();
		switch (displayMode)
		{
		case EMechaAttrDisplayMode.AttrTabView:
			list.Sort(MechaAttrDisplayInfoForAttrTabViewComparison);
			break;
		case EMechaAttrDisplayMode.AttrDetailView:
			list.Sort(MechaAttrDisplayInfoForAttrDetailViewComparison);
			break;
		case EMechaAttrDisplayMode.LevelUpView:
			list.Sort(MechaAttrDisplayInfoForLevelUpViewComparison);
			break;
		}
		return list;
	}

	public IReadOnlyList<MechaAttrDisplayInfo> GetAllMechaAttrDisplayInfoList(bool shouldSort)
	{
		List<MechaAttrDisplayInfo> list = (ConfigMechaAttrDisplayInfoAll.GetConfigList(true) ?? Array.Empty<MechaAttrDisplayInfo>()).ToList();
		if (shouldSort)
		{
			list.Sort(MechaAttrDisplayInfoForAttrDetailViewComparison);
		}
		return list;
	}

	internal static int MechaAttrDisplayInfoForAttrTabViewComparison(MechaAttrDisplayInfo x, MechaAttrDisplayInfo y)
	{
		return x.AttrTabViewDisplayPriority - y.AttrTabViewDisplayPriority;
	}

	private static int MechaAttrDisplayInfoForAttrDetailViewComparison(MechaAttrDisplayInfo x, MechaAttrDisplayInfo y)
	{
		return x.AttrDetailViewDisplayPriority - y.AttrDetailViewDisplayPriority;
	}

	private static int MechaAttrDisplayInfoForLevelUpViewComparison(MechaAttrDisplayInfo x, MechaAttrDisplayInfo y)
	{
		return x.LevelUpViewDisplayPriority - y.LevelUpViewDisplayPriority;
	}

	public Nullable GetPropertyGrowthConfig(int levelCap)
	{
		return ConfigMechaPropertyGrowthById.GetConfig(levelCap, true);
	}

	public Nullable GetPropertyGrowthConfigByLv(int lv)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MechaPropertyGrowth> configList = ConfigMechaPropertyGrowthByLv.GetConfigList(lv, true);
		if (configList == null || configList.Count == 0)
		{
			return null;
		}
		MechaPropertyGrowth value = configList[0];
		for (int i = 1; i < configList.Count; i++)
		{
			MechaPropertyGrowth val = configList[i];
			if (val.Id < value.Id)
			{
				value = configList[i];
			}
		}
		return value;
	}

	public IReadOnlyList<MechaPreset>? GetRecommendPresetConfigList(int modelId)
	{
		return ConfigMechaPresetByModelId.GetConfigList(modelId, true);
	}

	public IReadOnlyList<MechaPreset>? GetAllRecommendPresetConfigs()
	{
		return ConfigMechaPresetAll.GetConfigList(true);
	}

	public IReadOnlyList<MechaPresetPart>? GetPresetPartConfigList(int presetId)
	{
		return ConfigMechaPresetPartByPresetId.GetConfigList(presetId, true);
	}

	public Nullable GetMechaPresetConfig(int presetId)
	{
		return ConfigMechaPresetById.GetConfig(presetId, true);
	}

	public Nullable GetTrialMechaConfig(int trialId)
	{
		return ConfigTrialMechaById.GetConfig(trialId, true);
	}

	public Nullable GetTrialMechaConfigByRoleId(int trialRoleId)
	{
		if (!RoleUtils.IsTrialRole(trialRoleId))
		{
			return null;
		}
		return ConfigTrialMechaByBindToTrialRole.GetConfig(trialRoleId, true);
	}

	public int GetModelIdByBindRoleId(int roleId)
	{
		return BindRoleToModelIdMap.GetValueOrDefault(roleId, 0);
	}

	public IReadOnlyList<TrialMechaPart>? GetTrialMechaPartConfigList(int trialId)
	{
		return ConfigTrialMechaPartByTrialMechaId.GetConfigList(trialId, true);
	}

	public IReadOnlyList<MechaPart>? GetPartConfigListByPartType(int partTypeId)
	{
		return ConfigMechaPartByPartTypeId.GetConfigList(partTypeId, true);
	}

	public Nullable GetPartConfig(int partId)
	{
		return ConfigMechaPartById.GetConfig(partId, true);
	}

	public Nullable GetPartTypeConfig(int partTypeId)
	{
		return ConfigMechaPartTypeById.GetConfig(partTypeId, true);
	}

	public int GetDefaultPartId(int modelId, int partTypeId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = GetMechaModelConfig(modelId);
		if (!mechaModelConfig.HasValue)
		{
			return 0;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			MechaModel value = mechaModelConfig.Value;
			if (num2 >= value.DefaultPartItemLength)
			{
				break;
			}
			value = mechaModelConfig.Value;
			Nullable val = value.DefaultPartItem(num);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				if (value2.Key == partTypeId)
				{
					value2 = val.Value;
					return value2.Value;
				}
			}
			num++;
		}
		return 0;
	}

	public Nullable GetDyeColorConfig(int dyeColorId)
	{
		return ConfigMechaDyeColorById.GetConfig(dyeColorId, true);
	}

	public IReadOnlyList<MechaDyeColor>? GetDyeColorConfigList(int partTypeId, int zoneId)
	{
		return ConfigMechaDyeColorByPartTypeIdAndZoneId.GetConfigList(partTypeId, zoneId, true);
	}

	public Nullable GetDyeZoneConfig(int zoneId)
	{
		return ConfigMechaDyeZoneById.GetConfig(zoneId, true);
	}

	public IReadOnlyList<MechaDyeZone>? GetDyeZoneConfigList()
	{
		return ConfigMechaDyeZoneAll.GetConfigList(true);
	}

	public Nullable GetChromaConfig(int chromaId)
	{
		return ConfigMechaChromaById.GetConfig(chromaId, true);
	}

	public IReadOnlyList<MechaChroma>? GetChromaConfigList()
	{
		return ConfigMechaChromaAll.GetConfigList(true);
	}

	public Nullable GetBasePropertyConfig(int propertyId)
	{
		return ConfigBasePropertyById.GetConfig(propertyId, true);
	}

	public Nullable GetRoleInfoConfig(int roleId)
	{
		return ConfigRoleInfoById.GetConfig(roleId, true);
	}

	public bool IsGroupSelfExclusive(int groupId)
	{
		return SelfExclusiveGroups.Contains(groupId);
	}

	public bool IsGroupConflict(int groupId, int otherGroupId)
	{
		if (ConflictGroupMap.TryGetValue(groupId, out HashSet<int> value))
		{
			return value.Contains(otherGroupId);
		}
		return false;
	}

	public bool IsAnyPartDefaultDyeColor(int dyeColorId)
	{
		return PartDefaultDyeColorIds.Contains(dyeColorId);
	}

	public bool IsAnyPartDefaultChroma(int chromaId)
	{
		return PartDefaultChromaIds.Contains(chromaId);
	}

	private void BuildPartDefaultPaintIndex()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		PartDefaultDyeColorIds.Clear();
		PartDefaultChromaIds.Clear();
		IReadOnlyList<MechaPart> configList = ConfigMechaPartAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		for (int i = 0; i < configList.Count; i++)
		{
			MechaPart val = configList[i];
			for (int j = 0; j < val.DefaultDyeColorsLength; j++)
			{
				int num = val.DefaultDyeColors(j);
				if (num != 0)
				{
					PartDefaultDyeColorIds.Add(num);
				}
			}
			if (val.DefaultChroma != 0)
			{
				PartDefaultChromaIds.Add(val.DefaultChroma);
			}
		}
	}

	private void BuildBindRoleModelIndex()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		BindRoleToModelIdMap.Clear();
		IReadOnlyList<MechaModel> configList = ConfigMechaModelAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		for (int i = 0; i < configList.Count; i++)
		{
			MechaModel val = configList[i];
			if (val.BindToRole > 0)
			{
				BindRoleToModelIdMap[val.BindToRole] = val.Id;
			}
		}
	}

	private void BuildConflictGroupIndex()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		ConflictGroupMap.Clear();
		SelfExclusiveGroups.Clear();
		IReadOnlyList<MechaConflictGroup> configList = ConfigMechaConflictGroupAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		for (int i = 0; i < configList.Count; i++)
		{
			MechaConflictGroup val = configList[i];
			if (val.SelfExclusive)
			{
				SelfExclusiveGroups.Add(val.Id);
			}
			for (int j = 0; j < val.ConflictGroupIdsLength; j++)
			{
				int num = val.ConflictGroupIds(j);
				if (num != 0)
				{
					AddConflictGroup(val.Id, num);
					AddConflictGroup(num, val.Id);
				}
			}
		}
	}

	private void AddConflictGroup(int groupId, int otherGroupId)
	{
		if (!ConflictGroupMap.TryGetValue(groupId, out HashSet<int> value))
		{
			value = new HashSet<int>();
			ConflictGroupMap[groupId] = value;
		}
		value.Add(otherGroupId);
	}

	public Nullable GetDynamicStuntConfig(int dynamicStuntId)
	{
		return ConfigMechaDynamicStuntById.GetConfig(dynamicStuntId, true);
	}

	public Nullable GetDynamicStuntTypeConfig(int dynamicStuntTypeId)
	{
		return ConfigMechaDynamicStuntTypeById.GetConfig(dynamicStuntTypeId, true);
	}

	public int GetBindRoleId(int modelId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = GetMechaModelConfig(modelId);
		if (!mechaModelConfig.HasValue)
		{
			return 0;
		}
		MechaModel value = mechaModelConfig.Value;
		int bindToRole = value.BindToRole;
		if (bindToRole == 0)
		{
			Log.Instance.Error((ELogModule)65, (ELogAuthor)113, "机甲未配置绑定角色 BindToRole", new ReadOnlySpan<(string, object)>(("modelId", (object)modelId)));
		}
		return bindToRole;
	}

	public int GetMechaSkillGroupId(int modelId)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		int bindRoleId = GetBindRoleId(modelId);
		if (bindRoleId == 0)
		{
			return 0;
		}
		Nullable roleInfoConfig = GetRoleInfoConfig(bindRoleId);
		if (!roleInfoConfig.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("modelId", modelId);
			buffer[1] = ("roleId", bindRoleId);
			instance.Error((ELogModule)65, (ELogAuthor)113, "机甲绑定角色配置为空", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		RoleInfo value = roleInfoConfig.Value;
		return value.SkillId;
	}

	public IReadOnlyList<Skill>? GetMechaSkillList(int modelId)
	{
		int mechaSkillGroupId = GetMechaSkillGroupId(modelId);
		if (mechaSkillGroupId == 0)
		{
			return null;
		}
		return RoleSkillConfig.Instance.GetSkillList(mechaSkillGroupId);
	}

	public Nullable GetMechaSkillConfig(int skillId)
	{
		return RoleSkillConfig.Instance.GetSkillConfigById(skillId);
	}

	public Nullable GetMechaSkillLevelConfig(int skillLevelGroupId, int level)
	{
		return RoleSkillConfig.Instance.GetSkillLevelConfigByGroupIdAndLevel(skillLevelGroupId, level);
	}

	public bool TryGetMechaSkillRequiredLevel(int conditionGroupId, out int requiredLevel)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		requiredLevel = 0;
		if (conditionGroupId == 0)
		{
			return true;
		}
		Nullable config = ConfigConditionGroupById.GetConfig(conditionGroupId, true);
		if (config.HasValue)
		{
			ConditionGroup value = config.Value;
			if (value.GroupIdLength > 0)
			{
				value = config.Value;
				Nullable config2 = ConfigConditionById.GetConfig(value.GroupId(0), true);
				if (config2.HasValue)
				{
					Condition value2 = config2.Value;
					if (int.TryParse(value2.GetLimitParams("Level"), out requiredLevel))
					{
						return requiredLevel > 0;
					}
				}
				return false;
			}
		}
		return false;
	}

	public IEnumerable<int> GetMechaStuntIds(int modelId, EMechaStuntType stuntType)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelStuntInfo = GetMechaModelStuntInfo(modelId);
		if (mechaModelStuntInfo.HasValue)
		{
			MechaModelStuntInfo valueOrDefault = mechaModelStuntInfo.GetValueOrDefault();
			return stuntType switch
			{
				EMechaStuntType.FreeStunt => valueOrDefault.FreeStuntsIter(), 
				EMechaStuntType.DynamicStunt => valueOrDefault.DynamicStuntsIter(), 
				_ => Array.Empty<int>(), 
			};
		}
		return Array.Empty<int>();
	}

	public string? GetLevelUpCameraViewName(int modelId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable mechaModelConfig = GetMechaModelConfig(modelId);
		if (mechaModelConfig.HasValue)
		{
			MechaModel valueOrDefault = mechaModelConfig.GetValueOrDefault();
			return valueOrDefault.LevelUpCameraViewName;
		}
		return null;
	}

	public static MechaSystemConfig GetOrCreateInstance()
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
		_Instance = new MechaSystemConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechaSystemConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
