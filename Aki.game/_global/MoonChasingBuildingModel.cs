using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;

[Model(0)]
public class MoonChasingBuildingModel : ModelBase
{
	private readonly Dictionary<int, BuildingData> BuildingDataMap = new Dictionary<int, BuildingData>();

	private MoonChasingPopularityUpData? PopularityUpData;

	private static MoonChasingBuildingModel? _Instance;

	public static MoonChasingBuildingModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Building> buildingAll = BuildingConfig.Instance.GetBuildingAll();
		if (buildingAll != null)
		{
			for (int i = 0; i < buildingAll.Count; i++)
			{
				Building val = buildingAll[i];
				BuildingData value = new BuildingData(val.Id);
				BuildingDataMap[val.Id] = value;
			}
		}
		return true;
	}

	public void SetAllBuildingData(IReadOnlyList<BuildingInfo> dataList)
	{
		for (int i = 0; i < dataList.Count; i++)
		{
			SetBuildingData(dataList[i]);
		}
		EventSystem.Instance.Emit(EEventName.TrackMoonHandbookUpdate);
	}

	public void SetBuildingData(BuildingInfo data)
	{
		BuildingData buildingData = BuildingDataMap[data.BuildingId];
		buildingData.IsUnlock = data.IsUnlock;
		buildingData.Level = data.Level;
		EventSystem.Instance.Emit(EEventName.MoonChasingRefreshBuildingRedDot);
	}

	public void ConditionUnlockBuildingData(BuildingInfo data)
	{
		SetBuildingData(data);
	}

	public void LevelUpBuildingData(BuildingInfo data, int lastPopularity, int curPopularity)
	{
		SetBuildingData(data);
		InitPopularityData(lastPopularity, curPopularity, isLevelUp: true);
	}

	public BuildingData GetBuildingDataById(int id)
	{
		return BuildingDataMap[id];
	}

	public void UnlockBuildingData(int buildingId, int lastPopularity, int curPopularity)
	{
		BuildingData buildingData = BuildingDataMap[buildingId];
		buildingData.IsUnlock = true;
		buildingData.Level = 1;
		InitPopularityData(lastPopularity, curPopularity, isLevelUp: false);
		EventSystem.Instance.Emit(EEventName.TrackMoonHandbookUpdate);
	}

	public int GetBuildingDataSize()
	{
		return BuildingDataMap.Count;
	}

	public List<BuildingData> GetAllBuildingData()
	{
		List<BuildingData> list = new List<BuildingData>();
		foreach (BuildingData value in BuildingDataMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public int GetBuiltBuildingCount()
	{
		int num = 0;
		foreach (BuildingData value in BuildingDataMap.Values)
		{
			if (value.IsBuild)
			{
				num++;
			}
		}
		return num;
	}

	public void InitPopularityData(int lastPopularity, int curPopularity, bool isLevelUp)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Popularity popularityConfigByValue = MoonChasingBusinessModel.Instance.GetPopularityConfigByValue(curPopularity);
		int playerRoleId = MoonChasingBusinessModel.Instance.GetPlayerRoleId();
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		string title = (isLevelUp ? "Moonfiesta_Title4" : "Moonfiesta_Title3");
		string dialogName = (flag ? (popularityConfigByValue.NpcDialog ?? "") : (popularityConfigByValue.NpcDialogGirl ?? ""));
		MoonChasingPopularityUpData popularityUpData = new MoonChasingPopularityUpData(playerRoleId, lastPopularity, curPopularity, dialogName, title);
		SetPopularityUpData(popularityUpData);
	}

	public void SetPopularityUpData(MoonChasingPopularityUpData? popularityUpData)
	{
		PopularityUpData = popularityUpData;
	}

	public MoonChasingPopularityUpData? GetPopularityUpData()
	{
		return PopularityUpData;
	}

	public bool CheckAllBuildingRedDotState()
	{
		foreach (BuildingData value in BuildingDataMap.Values)
		{
			if (CheckBuildingRedDotState(value))
			{
				return true;
			}
		}
		return false;
	}

	public BuildingData? GetFirstUnLockBuildingData()
	{
		foreach (BuildingData value in BuildingDataMap.Values)
		{
			if (value.IsUnlock && value.Level == 0 && value.IsCanLevelUp)
			{
				return value;
			}
		}
		return null;
	}

	public int? GetFirstCanLevelUpBuildingId()
	{
		foreach (BuildingData value in BuildingDataMap.Values)
		{
			if (value.IsAvailableLevelUp && CheckBuildingRedDotState(value))
			{
				return value.Id;
			}
		}
		return null;
	}

	public bool CheckBuildingRedDotState(BuildingData buildingData)
	{
		int coinValue = MoonChasingModel.Instance.GetCoinValue();
		if (!buildingData.IsUnlock)
		{
			return false;
		}
		if (buildingData.IsMax)
		{
			return false;
		}
		return coinValue >= buildingData.GetConsumeCount();
	}

	public List<Building> GetBuildingConfigListBySort()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Building> buildingAll = BuildingConfig.Instance.GetBuildingAll();
		List<Building> list = new List<Building>();
		if (buildingAll != null)
		{
			for (int i = 0; i < buildingAll.Count; i++)
			{
				list.Add(buildingAll[i]);
			}
		}
		list.Sort((Building aConfig, Building bConfig) => (aConfig.Sort >= bConfig.Sort) ? 1 : (-1));
		return list;
	}

	public bool CheckPlotInfoValid(PlotResultInfo plotResult)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Building> buildingAll = BuildingConfig.Instance.GetBuildingAll();
		if (buildingAll != null)
		{
			for (int i = 0; i < buildingAll.Count; i++)
			{
				Building val = buildingAll[i];
				if ((val.FlowListName ?? "") == (plotResult.FlowListName ?? "") && val.FlowId == (plotResult.FlowId ?? (-1)) && val.StateId == (plotResult.StateId ?? (-1)))
				{
					return true;
				}
			}
		}
		string text = ConfigCommonParamById.GetStringConfig("MoonChasingBuildLastFlowName") ?? "";
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("MoonChasingBuildLastFlowIdF").GetValueOrDefault();
		int valueOrDefault2 = ConfigCommonParamById.GetIntConfig("MoonChasingBuildLastFlowIdC").GetValueOrDefault();
		if (text == (plotResult.FlowListName ?? "") && valueOrDefault == (plotResult.FlowId ?? (-1)) && valueOrDefault2 == (plotResult.StateId ?? (-1)))
		{
			return true;
		}
		return false;
	}

	public int GetBuildingIdByRoleId(int roleId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<Building> buildingAll = BuildingConfig.Instance.GetBuildingAll();
		if (buildingAll != null)
		{
			for (int i = 0; i < buildingAll.Count; i++)
			{
				Building val = buildingAll[i];
				if (val.AssociateRole == roleId)
				{
					return val.Id;
				}
			}
		}
		return -1;
	}

	public static MoonChasingBuildingModel GetOrCreateInstance()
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
		_Instance = new MoonChasingBuildingModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoonChasingBuildingModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
