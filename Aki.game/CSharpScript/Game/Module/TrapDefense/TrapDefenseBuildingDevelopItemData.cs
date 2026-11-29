using System;
using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopItemData
{
	public int Id;

	public ETrapDefenseMachineType Type;

	public bool IsInDungeon;

	private int DataType = -1;

	private int MaxLevel = -1;

	private int CurMaxLevel = -1;

	private int SellPrice;

	private readonly List<ITrapDefenseBuildingDevelopAttrInfo> AttrItems = new List<ITrapDefenseBuildingDevelopAttrInfo>();

	private bool IsUnlock = true;

	private bool NeedLockInBattle;

	private Nullable AuxiliaryConfig;

	private Nullable AuxiliaryTypeConfig;

	private Nullable BuildingConfig;

	private Nullable BuildingTypeConfig;

	private int BuildingCostPriceDiscount = -1;

	public bool IsBuilding => Type == ETrapDefenseMachineType.Building;

	public static TrapDefenseBuildingDevelopItemData Create(int id, ETrapDefenseMachineType type)
	{
		TrapDefenseBuildingDevelopItemData trapDefenseBuildingDevelopItemData = new TrapDefenseBuildingDevelopItemData(id, type);
		trapDefenseBuildingDevelopItemData.UpdateConfig();
		return trapDefenseBuildingDevelopItemData;
	}

	private TrapDefenseBuildingDevelopItemData(int id, ETrapDefenseMachineType type)
	{
		Id = id;
		Type = type;
	}

	private void UpdateConfig()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (IsBuilding)
		{
			BuildingConfig = TrapDefenseConfig.Instance.GetBuildingById(Id);
			TrapDefenseConfig instance = TrapDefenseConfig.Instance;
			TrapDefenseBuilding value = BuildingConfig.Value;
			BuildingTypeConfig = instance.GetBuildingTypeById(value.BuildingType);
		}
		else
		{
			AuxiliaryConfig = TrapDefenseConfig.Instance.GetAuxiliaryById(Id);
			TrapDefenseConfig instance2 = TrapDefenseConfig.Instance;
			TrapDefenseAuxiliary value2 = AuxiliaryConfig.Value;
			AuxiliaryTypeConfig = instance2.GetAuxiliaryTypeById(value2.AuxiliaryType);
		}
	}

	public string GetIconPath()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBuilding)
		{
			TrapDefenseAuxiliaryType value = AuxiliaryTypeConfig.Value;
			return value.Icon;
		}
		TrapDefenseBuildingType value2 = BuildingTypeConfig.Value;
		return value2.Icon;
	}

	public string GetName()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBuilding)
		{
			TrapDefenseAuxiliaryType value = AuxiliaryTypeConfig.Value;
			return value.Name;
		}
		TrapDefenseBuildingType value2 = BuildingTypeConfig.Value;
		return value2.Name;
	}

	public (string, string[]) GetDesc()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (IsBuilding)
		{
			TrapDefenseBuilding value = BuildingConfig.Value;
			string desc = value.Desc;
			value = BuildingConfig.Value;
			return (desc, value.DescArgs());
		}
		TrapDefenseAuxiliary value2 = AuxiliaryConfig.Value;
		string desc2 = value2.Desc;
		value2 = AuxiliaryConfig.Value;
		return (desc2, value2.DescArgs());
	}

	public (string, string) GetVideo()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (IsBuilding)
		{
			TrapDefenseBuildingType value = BuildingTypeConfig.Value;
			string videoName = value.VideoName;
			value = BuildingTypeConfig.Value;
			return (videoName, value.VideoPath);
		}
		TrapDefenseAuxiliaryType value2 = AuxiliaryTypeConfig.Value;
		string videoName2 = value2.VideoName;
		value2 = AuxiliaryTypeConfig.Value;
		return (videoName2, value2.VideoPath);
	}

	public void SetIsUnLock(bool isUnlock)
	{
		IsUnlock = isUnlock;
	}

	public int GetLevel()
	{
		return TrapDefenseModel.Instance.DecomposeMachineId(Id).Level;
	}

	public ETrapDefensePlacementType GetPlacementType()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBuilding)
		{
			return ETrapDefensePlacementType.None;
		}
		TrapDefenseBuildingType value = BuildingTypeConfig.Value;
		return (ETrapDefensePlacementType)value.PlacementType;
	}

	public int GetUpgradeCost()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBuilding)
		{
			TrapDefenseAuxiliary value = AuxiliaryConfig.Value;
			return value.UpgradeCost;
		}
		TrapDefenseBuilding value2 = BuildingConfig.Value;
		return value2.UpgradeCost;
	}

	public int GetBuildingCost(bool isDynamic)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBuilding)
		{
			return 0;
		}
		if (isDynamic && BuildingCostPriceDiscount != -1)
		{
			return BuildingCostPriceDiscount;
		}
		TrapDefenseBuilding value = BuildingConfig.Value;
		return value.ConstructDefaultCost;
	}

	public float GetCoolDown()
	{
		if (!IsBuilding)
		{
			return TowerDefensePlayerController.GetFollowerSkillCD(Id);
		}
		return 0f;
	}

	public float GetRemainCd()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (IsBuilding)
		{
			return 0f;
		}
		TrapDefenseAuxiliary value = AuxiliaryConfig.Value;
		if (value.CDSkill == 0)
		{
			return 0f;
		}
		float followerSkillRemainCD = TowerDefensePlayerController.GetFollowerSkillRemainCD(Id);
		if (followerSkillRemainCD != 0f && !float.IsNaN(followerSkillRemainCD))
		{
			return followerSkillRemainCD;
		}
		return 0f;
	}

	public bool GetIsMaxLevel(bool needCur)
	{
		int num = (needCur ? CurMaxLevel : GetMaxLevel());
		int level = GetLevel();
		return num == level;
	}

	public void SetBuildingPrice(int origin, int discount)
	{
		BuildingCostPriceDiscount = discount;
	}

	public void SetCurMaxLevel(int max)
	{
		CurMaxLevel = max;
	}

	public int GetCurMaxLevel()
	{
		return CurMaxLevel;
	}

	public int GetMaxLevel()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (MaxLevel >= 0)
		{
			return MaxLevel;
		}
		if (IsBuilding)
		{
			TrapDefenseBuildingType value = BuildingTypeConfig.Value;
			MaxLevel = value.MaxLevel;
			return MaxLevel;
		}
		TrapDefenseAuxiliaryType value2 = AuxiliaryTypeConfig.Value;
		MaxLevel = value2.MaxLevel;
		return MaxLevel;
	}

	public bool GetIsUnlock()
	{
		return IsUnlock;
	}

	public bool GetHasBranch()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (IsBuilding)
		{
			Nullable buildingConfig = BuildingConfig;
			Nullable buildingTypeConfig = BuildingTypeConfig;
			TrapDefenseBuilding value = buildingConfig.Value;
			int level = value.Level;
			TrapDefenseBuildingType value2 = buildingTypeConfig.Value;
			if (level == value2.MaxLevel)
			{
				value2 = buildingTypeConfig.Value;
				return value2.BranchCount > 1;
			}
			return false;
		}
		Nullable auxiliaryConfig = AuxiliaryConfig;
		Nullable auxiliaryTypeConfig = AuxiliaryTypeConfig;
		TrapDefenseAuxiliary value3 = auxiliaryConfig.Value;
		int level2 = value3.Level;
		TrapDefenseAuxiliaryType value4 = auxiliaryTypeConfig.Value;
		if (level2 == value4.MaxLevel)
		{
			value4 = auxiliaryTypeConfig.Value;
			return value4.BranchCount > 1;
		}
		return false;
	}

	public int GetBranchCount()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBuilding)
		{
			TrapDefenseAuxiliaryType value = AuxiliaryTypeConfig.Value;
			return value.BranchCount;
		}
		TrapDefenseBuildingType value2 = BuildingTypeConfig.Value;
		return value2.BranchCount;
	}

	public List<ITrapDefenseBuildingDevelopAttrInfo> GetAttrItem()
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		if (AttrItems.Count > 0)
		{
			return AttrItems;
		}
		if (IsBuilding)
		{
			string icon = TrapDefenseBuildingDevelopDataDefine.placementAttrIcon[GetPlacementType()];
			ITrapDefenseBuildingDevelopAttrInfo item = new ITrapDefenseBuildingDevelopAttrInfo
			{
				Name = "TowerDefense_BuildingAttr_Type",
				Icon = icon,
				Value = GetPlacementId(),
				MultiTxt = true
			};
			AttrItems.Add(item);
			ITrapDefenseBuildingDevelopAttrInfo item2 = new ITrapDefenseBuildingDevelopAttrInfo
			{
				Name = "TowerDefense_BuildingAttr_Cost",
				Icon = "/Game/Aki/UI/UIResources/Common/Image/IconAttribute/T_RogueSkill_Coin_UI.T_RogueSkill_Coin_UI",
				Value = $"{GetBuildingCost(isDynamic: false)}"
			};
			AttrItems.Add(item2);
		}
		TrapDefenseAttributeShow value3;
		if (IsBuilding)
		{
			Nullable buildingConfig = BuildingConfig;
			Nullable buildingTypeConfig = BuildingTypeConfig;
			TrapDefenseBuildingDevelopViewModel viewModelBuildingDevelop = TrapDefenseModel.Instance.ViewModelBuildingDevelop;
			TrapDefenseBuildingType value = buildingTypeConfig.Value;
			int templateId = value.TemplateId;
			TrapDefenseBuilding value2 = buildingConfig.Value;
			Nullable buffData = viewModelBuildingDevelop.GetBuffData(templateId, value2.SimpleCombatSubtypeIds(0));
			if (!buffData.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("机关ID", Id);
				ref(string, object) reference = ref buffer[1];
				value = buildingTypeConfig.Value;
				reference = ("模板ID", value.TemplateId);
				instance.Error((ELogModule)175, (ELogAuthor)78, "无法获得Buff模板", (ReadOnlySpan<(string, object)>)buffer);
				return AttrItems;
			}
			KSCBaseProperty valueOrDefault = buffData.GetValueOrDefault();
			value = buildingTypeConfig.Value;
			int num = default;
			foreach (int item5 in value.AttrShowIter())
			{
				Nullable attrShow = TrapDefenseConfig.Instance.GetAttrShow(item5);
				if (!attrShow.HasValue)
				{
					Log.Instance.Error((ELogModule)175, (ELogAuthor)78, "缺少属性字段配置", new ReadOnlySpan<(string, object)>(("属性ID", (object)item5)));
					continue;
				}
				value3 = attrShow.Value;
				if (!valueOrDefault.TryGetMember(value3.Key, ref num))
				{
					num = 0;
				}
				string empty = string.Empty;
				value3 = attrShow.Value;
				if (value3.Key == "SkillCoolDown")
				{
					float num2 = (float)num / 10000f;
					empty = ((num2 % 1f == 0f) ? $"{num2:F0}" : $"{num2:F1}");
				}
				else
				{
					empty = num.ToString();
				}
				ITrapDefenseBuildingDevelopAttrInfo trapDefenseBuildingDevelopAttrInfo = new ITrapDefenseBuildingDevelopAttrInfo();
				value3 = attrShow.Value;
				trapDefenseBuildingDevelopAttrInfo.Name = value3.Name;
				value3 = attrShow.Value;
				trapDefenseBuildingDevelopAttrInfo.Icon = value3.Icon;
				trapDefenseBuildingDevelopAttrInfo.Value = empty;
				ITrapDefenseBuildingDevelopAttrInfo item3 = trapDefenseBuildingDevelopAttrInfo;
				AttrItems.Add(item3);
			}
		}
		else
		{
			Nullable auxiliaryTypeConfig = AuxiliaryTypeConfig;
			Dictionary<EKSC_AttrType, float> followerAttrsByProxy = KscUtil.GetFollowerAttrsByProxy(Id);
			if (followerAttrsByProxy == null)
			{
				Log.Instance.Error((ELogModule)175, (ELogAuthor)78, "无法读取辅助机属性", new ReadOnlySpan<(string, object)>(("AttrID", (object)Id)));
				return AttrItems;
			}
			TrapDefenseAuxiliaryType value4 = auxiliaryTypeConfig.Value;
			foreach (int item6 in value4.AttrShowIter())
			{
				Nullable attrShow2 = TrapDefenseConfig.Instance.GetAttrShow(item6);
				if (!attrShow2.HasValue)
				{
					Log.Instance.Error((ELogModule)175, (ELogAuthor)78, "数据库未找到属性键", new ReadOnlySpan<(string, object)>(("AttrID", (object)item6)));
					continue;
				}
				if (!followerAttrsByProxy.TryGetValue((EKSC_AttrType)(byte)item6, out var _))
				{
					Log.Instance.Error((ELogModule)175, (ELogAuthor)78, "属性值Map未找到键", new ReadOnlySpan<(string, object)>(("AttrID", (object)item6)));
					continue;
				}
				float num3 = followerAttrsByProxy[(EKSC_AttrType)(byte)item6];
				string empty2 = string.Empty;
				value3 = attrShow2.Value;
				if (value3.Key == "SkillCoolDown")
				{
					float num4 = num3 / 10000f;
					empty2 = ((num4 % 1f == 0f) ? $"{num4:F0}" : $"{num4:F1}");
				}
				else
				{
					empty2 = $"{num3}";
				}
				ITrapDefenseBuildingDevelopAttrInfo trapDefenseBuildingDevelopAttrInfo2 = new ITrapDefenseBuildingDevelopAttrInfo();
				value3 = attrShow2.Value;
				trapDefenseBuildingDevelopAttrInfo2.Name = value3.Name;
				value3 = attrShow2.Value;
				trapDefenseBuildingDevelopAttrInfo2.Icon = value3.Icon;
				trapDefenseBuildingDevelopAttrInfo2.Value = empty2;
				ITrapDefenseBuildingDevelopAttrInfo item4 = trapDefenseBuildingDevelopAttrInfo2;
				AttrItems.Add(item4);
			}
		}
		return AttrItems;
	}

	public int GetBranch()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBuilding)
		{
			TrapDefenseAuxiliary value = AuxiliaryConfig.Value;
			return value.Branch;
		}
		TrapDefenseBuilding value2 = BuildingConfig.Value;
		return value2.Branch;
	}

	public string GetBranchDesc()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBuilding)
		{
			TrapDefenseAuxiliary value = AuxiliaryConfig.Value;
			return value.BranchDesc;
		}
		TrapDefenseBuilding value2 = BuildingConfig.Value;
		return value2.BranchDesc;
	}

	public string[] GetBranchDescArgs()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBuilding)
		{
			TrapDefenseAuxiliary value = AuxiliaryConfig.Value;
			return value.BranchDescArgs();
		}
		TrapDefenseBuilding value2 = BuildingConfig.Value;
		return value2.BranchDescArgs();
	}

	public bool CheckNeedRedDot()
	{
		if (!GetIsMaxLevel(needCur: false))
		{
			return false;
		}
		if (GetBranchCount() <= 1)
		{
			return false;
		}
		return TrapDefenseModel.Instance.DecomposeMachineId(Id).Branch == 0;
	}

	public void UpdateId(int newId)
	{
		Id = newId;
		AttrItems.Clear();
		UpdateConfig();
	}

	public int GetDataType()
	{
		if (DataType != -1)
		{
			return DataType;
		}
		ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(Id);
		DataType = trapDefenseMachineIdInfo.DataType;
		return DataType;
	}

	public int GetSortId()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBuilding)
		{
			TrapDefenseAuxiliaryType value = AuxiliaryTypeConfig.Value;
			return value.SortId;
		}
		TrapDefenseBuildingType value2 = BuildingTypeConfig.Value;
		return value2.SortId;
	}

	public string GetPlacementId()
	{
		if (Type == ETrapDefenseMachineType.Auxiliary)
		{
			return "TowerDefense_Building_AuxiliaryType_Text";
		}
		return GetPlacementType() switch
		{
			ETrapDefensePlacementType.Floor => "TowerDefense_Building_FloorBuildingType_Text", 
			ETrapDefensePlacementType.Wall => "TowerDefense_Building_WallBuildingType_Text", 
			_ => "TowerDefense_Building_TopBuildingType_Text", 
		};
	}

	public void SetLockInBattle(bool isLocked)
	{
		NeedLockInBattle = isLocked;
	}

	public bool GetLockInBattle()
	{
		return NeedLockInBattle;
	}

	public void SetSellPrice(int price)
	{
		SellPrice = price;
	}

	public int GetSellPrice()
	{
		return SellPrice;
	}
}
