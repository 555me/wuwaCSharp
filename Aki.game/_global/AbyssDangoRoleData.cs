using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Google.Protobuf.Collections;

public class AbyssDangoRoleData
{
	private int Id;

	private int Level;

	private int[] EquipItems = Array.Empty<int>();

	private bool Lock = true;

	private readonly Dictionary<int, AbyssDangoRoleSlotData> PluginSlotDataMap = new Dictionary<int, AbyssDangoRoleSlotData>();

	public int GetId()
	{
		return Id;
	}

	public int GetLevel()
	{
		return Level;
	}

	public int[] GetEquipItems()
	{
		return EquipItems;
	}

	public int[] GetEquipItemConfigIdList()
	{
		List<int> list = new List<int>();
		int[] equipItems = EquipItems;
		foreach (int incId in equipItems)
		{
			AbyssPluginItemInfo pluginItemInfoById = DangoAbyssModel.Instance.GetPluginItemInfoById(incId);
			if (pluginItemInfoById != null)
			{
				list.Add(pluginItemInfoById.GetItemId());
			}
			else
			{
				list.Add(0);
			}
		}
		return list.ToArray();
	}

	public bool GetIfLock()
	{
		return Lock;
	}

	public string GetTexture()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		AbyssLittleRole value = GetConfig().Value;
		return value.Icon;
	}

	public string GetFormationIcon()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		AbyssLittleRole value = GetConfig().Value;
		return value.FormationIcon;
	}

	public int GetMeshId()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		int phantomId = GetPhantomId();
		PhantomItem value = PhantomBattleModel.Instance.GetPhantomInstanceByItemId(phantomId).PhantomItem.Value;
		return value.MeshId;
	}

	public int GetPhantomId()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		AbyssLittleRole value = GetConfig().Value;
		return value.PhantomItemId;
	}

	public void Init(AbyssLittleRole data)
	{
		Id = data.Id;
		Level = 1;
	}

	public void Phrase(AbyssRoleInfo data, int[] itemIdList)
	{
		Id = data.Id;
		Level = data.Level;
		RepeatedField<int> equipItems = data.EquipItems;
		int[] array = new int[equipItems.Count];
		equipItems.CopyTo(array, 0);
		EquipItems = array;
		Lock = false;
		PhraseSlotData((IReadOnlyList<int>)data.EquipItems, itemIdList);
	}

	public void PhraseSlotData(IReadOnlyList<int> incIdList, int[] itemIdList)
	{
		if (incIdList.Count < 9)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)76, "团子插槽信息不足", new ReadOnlySpan<(string, object)>(("dangoId", (object)Id)));
		}
		for (int i = 0; i < 9; i++)
		{
			int uniqueId = incIdList[i];
			int itemId = itemIdList[i];
			AbyssDangoRoleSlotData abyssDangoRoleSlotData = new AbyssDangoRoleSlotData();
			abyssDangoRoleSlotData.SetDangoRoleId(Id);
			abyssDangoRoleSlotData.Refresh(i, uniqueId, itemId);
			PluginSlotDataMap[i] = abyssDangoRoleSlotData;
		}
	}

	public int GetQuality()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		AbyssLittleRole value = GetConfig().Value;
		return value.Quality;
	}

	public string GetQualitySpritePath()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		AbyssQuality value = DangoAbyssConfig.Instance.GetAbyssQualityById(GetQuality()).Value;
		return value.Bg;
	}

	public Dictionary<int, int> GetEquipPluginMap()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < 9; i++)
		{
			dictionary[i] = 0;
		}
		foreach (KeyValuePair<int, AbyssDangoRoleSlotData> item in PluginSlotDataMap)
		{
			dictionary[item.Value.GetSlotIndex()] = item.Value.GetEquipId();
		}
		return dictionary;
	}

	public AbyssDangoRoleSlotData? GetPluginSlotData(int slot)
	{
		if (PluginSlotDataMap.TryGetValue(slot, out AbyssDangoRoleSlotData value))
		{
			return value;
		}
		return null;
	}

	public int GetCurrentPluginSlotNum()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		AbyssRoleLevel value = GetLevelConfig().Value;
		return value.PluginNum;
	}

	public string GetName()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		AbyssLittleRole value = GetConfig().Value;
		return value.Name;
	}

	public AbyssCastDesc GetCastTypeDesc()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		DangoAbyssConfig instance = DangoAbyssConfig.Instance;
		AbyssLittleRole value = GetConfig().Value;
		return instance.GetDangoCastDescById(value.CastType).Value;
	}

	public string GetSkillCastTypeName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		AbyssCastDesc castTypeDesc = GetCastTypeDesc();
		return castTypeDesc.Name;
	}

	public string GetSkillCastTypeIconPath()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		AbyssCastDesc castTypeDesc = GetCastTypeDesc();
		return castTypeDesc.Icon;
	}

	public Nullable GetConfig()
	{
		return DangoAbyssConfig.Instance.GetDangoRoleById(Id);
	}

	private int GetLevelGroupId()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		AbyssLittleRole value = GetConfig().Value;
		return value.LevelGroupId;
	}

	public IReadOnlyList<AbyssRoleLevel>? GetLevelGroupConfigs()
	{
		return DangoAbyssConfig.Instance.GetDangoLevelConfigByGroupId(GetLevelGroupId());
	}

	public int GetSkillId()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleModel instance = PhantomBattleModel.Instance;
		AbyssLittleRole value = GetConfig().Value;
		return instance.GetPhantomInstanceByItemId(value.PhantomItemId).GetPhantomSkillId().Value;
	}

	public Nullable GetSkillConfig()
	{
		return PhantomBattleConfig.Instance.GetPhantomSkillBySkillId(GetSkillId());
	}

	public string GetSkillDesc()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillConfig = GetSkillConfig();
		object obj;
		if (!skillConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			PhantomSkill valueOrDefault = skillConfig.GetValueOrDefault();
			obj = valueOrDefault.DescriptionEx;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string[] GetSkillDescAddition()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		int skillId = GetSkillId();
		PhantomBattleModel instance = PhantomBattleModel.Instance;
		AbyssLittleRole value = GetConfig().Value;
		PhantomItem value2 = instance.GetPhantomInstanceByItemId(value.PhantomItemId).PhantomItem.Value;
		int qualityId = value2.QualityId;
		return PhantomBattleConfig.Instance.GetPhantomSkillDescExBySkillIdAndQuality(skillId, qualityId);
	}

	public string[] GetEffectPassiveSkillDescList()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, AbyssDangoRoleSlotData> item in PluginSlotDataMap)
		{
			string passiveSkillDesc = item.Value.GetPassiveSkillDesc();
			if (passiveSkillDesc != "")
			{
				list.Add(passiveSkillDesc);
			}
		}
		return list.ToArray();
	}

	public Nullable GetLevelConfig()
	{
		return DangoAbyssConfig.Instance.GetDangoLevelConfigByLevelAndGroupId(Level, GetLevelGroupId());
	}

	public ICostData[] GetCurrentLevelUpConsume()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig();
		if (!levelConfig.HasValue)
		{
			return Array.Empty<ICostData>();
		}
		AbyssRoleLevel value = levelConfig.Value;
		Dictionary<int, int> dictionary = value.Consume();
		List<ICostData> list = new List<ICostData>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(item2.Key);
			CostData item = new CostData
			{
				ItemId = item2.Key,
				Cost = item2.Value,
				Count = itemCountByConfigId
			};
			list.Add(item);
		}
		return list.ToArray();
	}

	public bool GetIfLevelUpEnough()
	{
		ICostData[] currentLevelUpConsume = GetCurrentLevelUpConsume();
		foreach (ICostData costData in currentLevelUpConsume)
		{
			if (costData.Cost > costData.Count)
			{
				return false;
			}
		}
		return true;
	}

	public int GetMaxLevel()
	{
		return DangoAbyssConfig.Instance.GetDangoLevelConfigByGroupId(GetLevelGroupId()).Count;
	}

	public bool GetIfMaxLevel()
	{
		IReadOnlyList<AbyssRoleLevel> dangoLevelConfigByGroupId = DangoAbyssConfig.Instance.GetDangoLevelConfigByGroupId(GetLevelGroupId());
		return Level >= dangoLevelConfigByGroupId.Count;
	}

	public bool GetIfCanLevelUp()
	{
		bool ifLock = GetIfLock();
		bool ifMaxLevel = GetIfMaxLevel();
		if (!ifLock)
		{
			return !ifMaxLevel;
		}
		return false;
	}

	public AttrListScrollData[] GetLevelUpPreviewData(int targetLevel)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		AbyssRoleLevel value = DangoAbyssConfig.Instance.GetDangoLevelConfigByLevelAndGroupId(targetLevel - 1, GetLevelGroupId()).Value;
		ConfigPropValue[] array = value.Prop();
		for (int i = 0; i < array.Length; i++)
		{
			ConfigPropValue val = array[i];
			bool flag = false;
			foreach (AttrListScrollData item in list)
			{
				if (item.Id == val.Id && item.IsRatio == val.IsRatio)
				{
					item.BaseValue += val.Value;
					flag = true;
				}
			}
			if (!flag)
			{
				list.Add(new AttrListScrollData(val.Id, val.Value, 0.0, 0, val.IsRatio, CommonComponentDefine.EAttributeType.NormalType));
			}
		}
		if (targetLevel <= GetMaxLevel())
		{
			value = DangoAbyssConfig.Instance.GetDangoLevelConfigByLevelAndGroupId(targetLevel, GetLevelGroupId()).Value;
			array = value.Prop();
			for (int i = 0; i < array.Length; i++)
			{
				ConfigPropValue val2 = array[i];
				bool flag2 = false;
				foreach (AttrListScrollData item2 in list)
				{
					if (item2.Id == val2.Id && item2.IsRatio == val2.IsRatio)
					{
						item2.AddValue += val2.Value;
						flag2 = true;
					}
				}
				if (!flag2)
				{
					list.Add(new AttrListScrollData(val2.Id, 0.0, val2.Value, 0, val2.IsRatio, CommonComponentDefine.EAttributeType.NormalType));
				}
			}
		}
		return list.ToArray();
	}

	public int GetLevelUpPluginAddData(int newLevel)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoLevelConfigByLevelAndGroupId = DangoAbyssConfig.Instance.GetDangoLevelConfigByLevelAndGroupId(newLevel, GetLevelGroupId());
		Nullable dangoLevelConfigByLevelAndGroupId2 = DangoAbyssConfig.Instance.GetDangoLevelConfigByLevelAndGroupId(newLevel - 1, GetLevelGroupId());
		if (!dangoLevelConfigByLevelAndGroupId.HasValue || !dangoLevelConfigByLevelAndGroupId2.HasValue)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)76, "获取团子升级信息错误，检查配置表", new ReadOnlySpan<(string, object)>(("level", (object)newLevel)));
			return 0;
		}
		AbyssRoleLevel value = dangoLevelConfigByLevelAndGroupId.Value;
		int pluginNum = value.PluginNum;
		value = dangoLevelConfigByLevelAndGroupId2.Value;
		return pluginNum - value.PluginNum;
	}

	private string GetPropValueString(int indexId, double value, bool isRatio)
	{
		double propRatioValue = TipsDataTool.GetPropRatioValue(value, isRatio);
		return AttributeModel.Instance.GetFormatAttributeValueString(indexId, propRatioValue, isRatio);
	}

	public IAttributeInfo[] GetLevelUpViewAttributeInfo(int newLevel, bool? isMax = null)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		AttrListScrollData[] levelUpPreviewData = GetLevelUpPreviewData(newLevel);
		List<IAttributeInfo> list = new List<IAttributeInfo>();
		AttrListScrollData[] array = levelUpPreviewData;
		foreach (AttrListScrollData attrListScrollData in array)
		{
			PropertyIndex value = PropertyIndexConfig.Instance.GetPropertyIndexInfo(attrListScrollData.Id).Value;
			AttributeInfo attributeInfo = new AttributeInfo
			{
				Name = value.Name,
				IconPath = value.Icon,
				ShowArrow = !isMax,
				PreText = GetPropValueString(attrListScrollData.Id, attrListScrollData.BaseValue, attrListScrollData.IsRatio)
			};
			if (!isMax.HasValue || !isMax.Value)
			{
				attributeInfo.CurText = GetPropValueString(attrListScrollData.Id, attrListScrollData.AddValue, attrListScrollData.IsRatio);
			}
			list.Add(attributeInfo);
		}
		int levelUpPluginAddData = GetLevelUpPluginAddData(newLevel);
		if (levelUpPluginAddData <= 0 || (isMax.HasValue && isMax.Value))
		{
			return list.ToArray();
		}
		AttributeInfo attributeInfo2 = new AttributeInfo();
		attributeInfo2.Name = "Ayess_Chajiancao_Text";
		attributeInfo2.IconPath = null;
		attributeInfo2.ShowArrow = false;
		attributeInfo2.CurText = StringUtils.Format("+{0}", new string[1] { levelUpPluginAddData.ToString() });
		AttributeInfo item = attributeInfo2;
		list.Add(item);
		return list.ToArray();
	}

	public ILevelUpSuccessAttributeData GetLevelUpViewData(int newLevel)
	{
		LevelInfo levelInfo = new LevelInfo
		{
			PreUpgradeLv = newLevel - 1,
			UpgradeLv = newLevel,
			FormatStringId = "Text_LevelShow_Text",
			IsMaxLevel = (newLevel >= GetMaxLevel())
		};
		IAttributeInfo[] levelUpViewAttributeInfo = GetLevelUpViewAttributeInfo(newLevel);
		return new LevelUpSuccessAttributeData
		{
			LevelInfo = levelInfo,
			AttributeInfo = new List<IAttributeInfo>(levelUpViewAttributeInfo)
		};
	}
}
