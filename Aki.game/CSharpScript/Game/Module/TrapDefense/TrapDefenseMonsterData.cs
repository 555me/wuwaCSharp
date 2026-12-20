using System;
using System.Collections.Generic;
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
		int simpleCombatSubtypeId = Config.SimpleCombatSubtypeId;
		int templateId = ConfigType.TemplateId;
		Nullable buffData = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetBuffData(templateId, simpleCombatSubtypeId);
		if (buffData.HasValue)
		{
			KSCBaseProperty valueOrDefault = buffData.GetValueOrDefault();
			List<ITrapDefenseAttrItemData> list = new List<ITrapDefenseAttrItemData>();
			{
				int num = default;
				int num2 = default;
				foreach (int item in Config.AttrShowIter())
				{
					TrapDefenseAttributeShow value = TrapDefenseConfig.Instance.GetAttrShow(item).Value;
					string toMonster = value.ToMonster;
					if (!StringUtils.IsEmpty(toMonster))
					{
						string value2 = (Config.TryGetMember(toMonster, ref num) ? num.ToString() : ("UnFind-" + toMonster));
						list.Add(new TrapDefenseAttrItemData
						{
							NameKey = value.Name,
							IconPath = value.Icon,
							Value = value2
						});
						return list;
					}
					string key = value.Key;
					string value3 = (valueOrDefault.TryGetMember(key, ref num2) ? num2.ToString() : ("UnFind-" + key));
					list.Add(new TrapDefenseAttrItemData
					{
						NameKey = value.Name,
						IconPath = value.Icon,
						Value = value3
					});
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
