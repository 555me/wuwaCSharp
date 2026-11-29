using System;
using System.Collections.Generic;
using System.Reflection;
using Aki.Config;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMonsterData
{
	public int Id;

	public string IconPath = "";

	public int QualityId;

	public string NameKey = "";

	public TrapDefenseMonster Config;

	public TrapDefenseMonsterType ConfigType;

	public bool InTheInstance;

	public int SortId;

	public static TrapDefenseMonsterData Create(TrapDefenseMonster config)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseMonsterData trapDefenseMonsterData = new TrapDefenseMonsterData(config.Id);
		trapDefenseMonsterData.Config = config;
		trapDefenseMonsterData.Init();
		return trapDefenseMonsterData;
	}

	private TrapDefenseMonsterData(int id)
	{
		Id = id;
	}

	private void Init()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		ConfigType = TrapDefenseConfig.Instance.GetMonsterTypeConfigById(Config.MonsterType).Value;
		IconPath = ConfigType.Icon;
		NameKey = Config.Name;
		SortId = Config.Sort;
	}

	public string GetShowActorLabelStr()
	{
		int id = Id;
		int simpleCombatSubtypeId = Config.SimpleCombatSubtypeId;
		int templateId = ConfigType.TemplateId;
		return $"Monster_{id}_tId-{templateId}_subId-{simpleCombatSubtypeId}_inInst-{InTheInstance}";
	}

	public string GetQualityPathDesc()
	{
		TrapDefenseMonsterTypeData? riskData = GetRiskData();
		return ((riskData != null) ? riskData.Config.DescQualityPath : null) ?? $"RiskType-QualityDesc-{ConfigType.RiskType}";
	}

	public string GetQualityPathGrid()
	{
		TrapDefenseMonsterTypeData? riskData = GetRiskData();
		return ((riskData != null) ? riskData.Config.GridQualityPath : null) ?? $"RiskType-QualityGrid-{ConfigType.RiskType}";
	}

	public TrapDefenseMonsterTypeData? GetRiskData()
	{
		int riskType = ConfigType.RiskType;
		return TrapDefenseModel.Instance.ViewModelMonster.MonsterTypeDataMap.GetValueOrDefault(riskType);
	}

	public bool IsBoss()
	{
		return ConfigType.RiskType == 3;
	}

	public string GetRiskTypeNameKey()
	{
		TrapDefenseMonsterTypeData? riskData = GetRiskData();
		return ((riskData != null) ? riskData.Config.Name : null) ?? $"RiskType-Name-{ConfigType.RiskType}";
	}

	public string GetBodyTypeNameKey()
	{
		Dictionary<int, TrapDefenseMonsterBody> monsterBodyMap = TrapDefenseModel.Instance.ViewModelMonster.GetMonsterBodyMap();
		int bodyType = ConfigType.BodyType;
		if (!monsterBodyMap.TryGetValue(bodyType, out var value))
		{
			return $"BodyType-Name-{bodyType}";
		}
		return value.Name;
	}

	public List<ITrapDefenseAttrItemData> GetAttrDataShowList()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		int simpleCombatSubtypeId = Config.SimpleCombatSubtypeId;
		int templateId = ConfigType.TemplateId;
		Nullable buffData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetBuffData(templateId, simpleCombatSubtypeId);
		if (buffData.HasValue)
		{
			KSCBaseProperty valueOrDefault = buffData.GetValueOrDefault();
			List<ITrapDefenseAttrItemData> list = new List<ITrapDefenseAttrItemData>();
			{
				int num = default;
				foreach (int item in Config.AttrShowIter())
				{
					Nullable attrShow = TrapDefenseConfig.Instance.GetAttrShow(item);
					TrapDefenseAttributeShow value = attrShow.Value;
					if (!StringUtils.IsEmpty(value.ToMonster))
					{
						Type type = ((object)Config).GetType();
						value = attrShow.Value;
						PropertyInfo property = type.GetProperty(value.ToMonster, BindingFlags.Instance | BindingFlags.Public);
						string text;
						if (!(property != null))
						{
							value = attrShow.Value;
							text = "UnFind-" + value.ToMonster;
						}
						else
						{
							text = property.GetValue(Config)?.ToString();
							if (text == null)
							{
								value = attrShow.Value;
								text = "UnFind-" + value.ToMonster;
							}
						}
						string value2 = text;
						TrapDefenseAttrItemData trapDefenseAttrItemData = new TrapDefenseAttrItemData();
						value = attrShow.Value;
						trapDefenseAttrItemData.NameKey = value.Name;
						value = attrShow.Value;
						trapDefenseAttrItemData.IconPath = value.Icon;
						trapDefenseAttrItemData.Value = value2;
						list.Add(trapDefenseAttrItemData);
						return list;
					}
					value = attrShow.Value;
					string text2;
					if (!valueOrDefault.TryGetMember(value.Key, ref num))
					{
						value = attrShow.Value;
						text2 = "UnFind-" + value.Key;
					}
					else
					{
						text2 = num.ToString();
					}
					string value3 = text2;
					TrapDefenseAttrItemData trapDefenseAttrItemData2 = new TrapDefenseAttrItemData();
					value = attrShow.Value;
					trapDefenseAttrItemData2.NameKey = value.Name;
					value = attrShow.Value;
					trapDefenseAttrItemData2.IconPath = value.Icon;
					trapDefenseAttrItemData2.Value = value3;
					list.Add(trapDefenseAttrItemData2);
				}
				return list;
			}
		}
		return new List<ITrapDefenseAttrItemData>();
	}

	public List<ITrapDefenseAttrItemData> GetTagDataShowList()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, TrapDefenseMonsterTag> monsterTagMap = TrapDefenseModel.Instance.ViewModelMonster.GetMonsterTagMap();
		List<ITrapDefenseAttrItemData> list = new List<ITrapDefenseAttrItemData>();
		for (int i = 0; i < Config.TagLength; i++)
		{
			TrapDefenseMonsterTag val = monsterTagMap[Config.Tag(i)];
			TrapDefenseAttrItemData item = new TrapDefenseAttrItemData
			{
				IconPath = val.Icon,
				NameKey = val.Name,
				Value = Config.TagDesc(i)
			};
			list.Add(item);
		}
		return list;
	}

	public List<string> GetGridTagPathList()
	{
		List<ITrapDefenseAttrItemData> tagDataShowList = GetTagDataShowList();
		if (tagDataShowList.Count > 0)
		{
			List<string> list = new List<string>();
			{
				foreach (ITrapDefenseAttrItemData item2 in tagDataShowList)
				{
					list.Add(item2.IconPath);
				}
				return list;
			}
		}
		string item = UiResourceConfig.Instance?.GetResourcePath(ETrapDefenseResKey.MonsterTagUnStateIcon.ToString()) ?? ETrapDefenseResKey.MonsterTagUnStateIcon.ToString();
		return new List<string> { item };
	}

	public void SetIsInTheInstance(bool isIn)
	{
		InTheInstance = isIn;
	}
}
