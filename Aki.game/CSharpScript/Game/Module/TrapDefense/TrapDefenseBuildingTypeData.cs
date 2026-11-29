using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingTypeData
{
	public bool IsInDungeon;

	public ETrapDefenseMachineType Type;

	public ETrapDefensePlacementType PlacementType;

	protected List<TrapDefenseBuildingDevelopItemData> DataList = new List<TrapDefenseBuildingDevelopItemData>();

	protected Dictionary<int, TrapDefenseBuildingDevelopItemData> DataMap = new Dictionary<int, TrapDefenseBuildingDevelopItemData>();

	public TrapDefenseBuildingDevelopItemData? CurSelectedData;

	public TrapDefenseBuildingDevelopItemData? TempSelectedData;

	public static TrapDefenseBuildingTypeData Create(ETrapDefenseMachineType type, bool isInDungeon, List<TrapDefenseBuildingDevelopItemData> haveList, ETrapDefensePlacementType? placementType = null)
	{
		TrapDefenseBuildingTypeData trapDefenseBuildingTypeData = new TrapDefenseBuildingTypeData(type, isInDungeon, placementType);
		if (!trapDefenseBuildingTypeData.Init(haveList))
		{
			return null;
		}
		return trapDefenseBuildingTypeData;
	}

	private TrapDefenseBuildingTypeData(ETrapDefenseMachineType type, bool isInDungeon, ETrapDefensePlacementType? placementType = null)
	{
		Type = type;
		PlacementType = placementType.GetValueOrDefault();
		IsInDungeon = isInDungeon;
	}

	public string GetTitleId()
	{
		if (Type == ETrapDefenseMachineType.Auxiliary)
		{
			if (!IsInDungeon)
			{
				return "TowerDefense_Building_AuxiliaryType_Text";
			}
			return "TowerDefense_Building_AuxiliaryTypeDungeon_Text";
		}
		if (PlacementType == ETrapDefensePlacementType.Floor)
		{
			return "TowerDefense_Building_FloorBuildingType_Text";
		}
		if (PlacementType == ETrapDefensePlacementType.Wall)
		{
			return "TowerDefense_Building_WallBuildingType_Text";
		}
		return "TowerDefense_Building_TopBuildingType_Text";
	}

	private bool Init(List<TrapDefenseBuildingDevelopItemData> haveList)
	{
		if (!IsInDungeon)
		{
			return InitNotInDungeon(haveList);
		}
		return InitInDungeon();
	}

	private bool InitNotInDungeon(List<TrapDefenseBuildingDevelopItemData> haveList)
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		foreach (TrapDefenseBuildingDevelopItemData have in haveList)
		{
			hashSet.Add(have.GetDataType());
			DataList.Add(have);
			DataMap[have.GetDataType()] = have;
		}
		if (Type == ETrapDefenseMachineType.Auxiliary)
		{
			foreach (TrapDefenseAuxiliaryType allAuxiliaryType in TrapDefenseConfig.Instance.GetAllAuxiliaryTypeList())
			{
				TrapDefenseAuxiliaryType current2 = allAuxiliaryType;
				if (!hashSet.Contains(current2.Id))
				{
					ITrapDefenseMachineIdInfo info = new ITrapDefenseMachineIdInfo
					{
						MachineType = Type,
						DataType = current2.Id,
						Level = 1,
						Branch = 0
					};
					TrapDefenseBuildingDevelopItemData trapDefenseBuildingDevelopItemData = TrapDefenseBuildingDevelopItemData.Create(TrapDefenseModel.Instance.ComposeMachineId(info), Type);
					trapDefenseBuildingDevelopItemData.SetIsUnLock(isUnlock: false);
					DataList.Add(trapDefenseBuildingDevelopItemData);
					DataMap[current2.Id] = trapDefenseBuildingDevelopItemData;
				}
			}
		}
		else
		{
			foreach (TrapDefenseBuildingType allBuildingType in TrapDefenseConfig.Instance.GetAllBuildingTypeList())
			{
				TrapDefenseBuildingType current3 = allBuildingType;
				if (Type == ETrapDefenseMachineType.Building)
				{
					TrapDefenseBuildingType val = current3;
					if (PlacementType != (ETrapDefensePlacementType)val.PlacementType)
					{
						continue;
					}
				}
				if (!hashSet.Contains(current3.Id))
				{
					ITrapDefenseMachineIdInfo info2 = new ITrapDefenseMachineIdInfo
					{
						MachineType = Type,
						DataType = current3.Id,
						Level = 1,
						Branch = 0
					};
					TrapDefenseBuildingDevelopItemData trapDefenseBuildingDevelopItemData2 = TrapDefenseBuildingDevelopItemData.Create(TrapDefenseModel.Instance.ComposeMachineId(info2), Type);
					trapDefenseBuildingDevelopItemData2.SetIsUnLock(isUnlock: false);
					DataList.Add(trapDefenseBuildingDevelopItemData2);
					DataMap[current3.Id] = trapDefenseBuildingDevelopItemData2;
				}
			}
		}
		SortList();
		return DataList.Count > 0;
	}

	private bool InitInDungeon()
	{
		DataList = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetInBattleDataByType(PlacementType);
		return DataList.Count > 0;
	}

	public List<TrapDefenseBuildingDevelopItemData> GetDataList()
	{
		return DataList;
	}

	public Dictionary<int, TrapDefenseBuildingDevelopItemData> GetDataMap()
	{
		return DataMap;
	}

	public void UpdateItemData(int id, bool needEmit = true)
	{
		ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(id);
		if (!DataMap.ContainsKey(trapDefenseMachineIdInfo.DataType))
		{
			Log.Instance.Error((ELogModule)175, (ELogAuthor)78, "机关养成更新无效", new ReadOnlySpan<(string, object)>(("ID", (object)id)));
			return;
		}
		TrapDefenseBuildingDevelopItemData p = DataMap[trapDefenseMachineIdInfo.DataType];
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.TrapDefenseOnDevelopUpdate, p);
		}
	}

	protected void SortList()
	{
		DataList.Sort((TrapDefenseBuildingDevelopItemData a, TrapDefenseBuildingDevelopItemData b) => a.GetSortId() - b.GetSortId());
	}
}
