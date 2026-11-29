using System.Collections.Generic;
using System.Diagnostics;
using Aki.Config;
using CSharpScript.Game.Module.Morale;
using CSharpScript.Game.Module.Morale.Data;

public class MoraleAreaData
{
	public int Id;

	private readonly List<MoraleAreaFlagData> FlagList = new List<MoraleAreaFlagData>();

	private readonly List<MoraleAreaFlagData> UiFlagList = new List<MoraleAreaFlagData>();

	private readonly Dictionary<int, MoraleAreaFlagData> FlagMap = new Dictionary<int, MoraleAreaFlagData>();

	private readonly Dictionary<int, MoraleAreaPlotData> PlotDataMap = new Dictionary<int, MoraleAreaPlotData>();

	public MoraleArea Config;

	public int ExploreBoxReceivedCount;

	public int ExploreBoxTotalCount;

	public bool IsNewActiveAreaBuff;

	public static MoraleAreaData Create(MoraleArea config)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		MoraleAreaData moraleAreaData = new MoraleAreaData(config);
		moraleAreaData.Init();
		return moraleAreaData;
	}

	private MoraleAreaData(MoraleArea config)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		Id = config.Id;
		ExploreBoxTotalCount = config.ExploreBoxLength;
	}

	private void Init()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FlagArea> flagConfigListByAreaId = MoraleConfig.Instance.GetFlagConfigListByAreaId(Id);
		for (int i = 0; i < flagConfigListByAreaId.Count; i++)
		{
			MoraleAreaFlagData moraleAreaFlagData = MoraleAreaFlagData.Create(flagConfigListByAreaId[i]);
			FlagList.Add(moraleAreaFlagData);
			FlagMap[moraleAreaFlagData.Id] = moraleAreaFlagData;
			if (!moraleAreaFlagData.TypeConfig.HasValue)
			{
				continue;
			}
			MoraleFlagType value = moraleAreaFlagData.TypeConfig.Value;
			if (value.ShowUiMap != 0)
			{
				UiFlagList.Add(moraleAreaFlagData);
				for (int j = 0; j < moraleAreaFlagData.AreaPlotDataList.Count; j++)
				{
					MoraleAreaPlotData moraleAreaPlotData = moraleAreaFlagData.AreaPlotDataList[j];
					PlotDataMap[moraleAreaPlotData.Id] = moraleAreaPlotData;
				}
			}
		}
		UiFlagList.Sort((MoraleAreaFlagData a, MoraleAreaFlagData b) => a.Id - b.Id);
	}

	public MoraleAreaFlagData? GetFlag(int flagId)
	{
		if (!FlagMap.TryGetValue(flagId, out MoraleAreaFlagData value))
		{
			return null;
		}
		return value;
	}

	public IReadOnlyList<MoraleAreaFlagData> GetFlagList()
	{
		return FlagList;
	}

	public IReadOnlyList<int> GetAllPlotIdList()
	{
		return Config.GetPlotIdListArray();
	}

	public MoraleAreaPlotData? GetPlotData(int itemId)
	{
		return PlotDataMap.GetValueOrDefault(itemId);
	}

	public int GetActiveFlagNum()
	{
		int num = 0;
		for (int i = 0; i < FlagList.Count; i++)
		{
			if (FlagList[i].IsActive)
			{
				num++;
			}
		}
		return num;
	}

	public int GetTotalFlagNum()
	{
		return FlagList.Count;
	}

	public bool IsAllFlagActive()
	{
		return GetActiveFlagNum() == GetTotalFlagNum();
	}

	public IReadOnlyList<MoraleAreaFlagData> GetUiFlagList()
	{
		return UiFlagList;
	}

	public int GetUiActiveFlagNum()
	{
		int num = 0;
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			if (UiFlagList[i].IsActive)
			{
				num++;
			}
		}
		return num;
	}

	public int GetUiTotalFlagNum()
	{
		return UiFlagList.Count;
	}

	public bool IsAllUiFlagActive()
	{
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			if (!UiFlagList[i].IsActive)
			{
				return false;
			}
		}
		return true;
	}

	public int GetAreaFlagActiveNum(EMoraleFlagType flagType)
	{
		int num = 0;
		for (int i = 0; i < FlagList.Count; i++)
		{
			if (FlagList[i].IsFlagType(flagType) && FlagList[i].IsActive)
			{
				num++;
			}
		}
		return num;
	}

	public int GetAreaFlagTotalNum(EMoraleFlagType flagType)
	{
		int num = 0;
		for (int i = 0; i < FlagList.Count; i++)
		{
			if (FlagList[i].IsFlagType(flagType))
			{
				num++;
			}
		}
		return num;
	}

	public bool IsExistFlagRewardCanGet()
	{
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			if (UiFlagList[i].HasBoxCanGet())
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAllFlagRewardReceived()
	{
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			MoraleAreaFlagData moraleAreaFlagData = UiFlagList[i];
			if (moraleAreaFlagData.HasBox && !moraleAreaFlagData.IsGetBox)
			{
				return false;
			}
		}
		return true;
	}

	public List<MoraleAreaPlotData> GetUnlockPlotList()
	{
		List<MoraleAreaPlotData> list = new List<MoraleAreaPlotData>();
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			MoraleAreaFlagData moraleAreaFlagData = UiFlagList[i];
			if (moraleAreaFlagData.IsActive && !moraleAreaFlagData.IsNewUnlock)
			{
				for (int j = 0; j < moraleAreaFlagData.AreaPlotDataList.Count; j++)
				{
					list.Add(moraleAreaFlagData.AreaPlotDataList[j]);
				}
			}
		}
		return list;
	}

	public List<MoraleAreaPlotData> GetNewUnlockPlotList()
	{
		List<MoraleAreaPlotData> list = new List<MoraleAreaPlotData>();
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			MoraleAreaFlagData moraleAreaFlagData = UiFlagList[i];
			if (moraleAreaFlagData.IsNewUnlock)
			{
				for (int j = 0; j < moraleAreaFlagData.AreaPlotDataList.Count; j++)
				{
					list.Add(moraleAreaFlagData.AreaPlotDataList[j]);
				}
			}
		}
		return list;
	}

	public void UpdateExploreBoxReceived(int receivedCount)
	{
		ExploreBoxReceivedCount = receivedCount;
	}

	public bool IsExistBox()
	{
		if (ExploreBoxTotalCount > 0)
		{
			return true;
		}
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			if (UiFlagList[i].HasBox)
			{
				return true;
			}
		}
		return false;
	}

	public int GetAllFlagBoxReceivedCount()
	{
		int num = 0;
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			num += UiFlagList[i].BoxReceivedCount;
		}
		return num;
	}

	public int GetAllFlagBoxTotalCount()
	{
		int num = 0;
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			num += UiFlagList[i].BoxTotalCount;
		}
		return num;
	}

	public int GetAllBoxReceivedCount()
	{
		return GetAllFlagBoxReceivedCount() + ExploreBoxReceivedCount;
	}

	public int GetAllBoxTotalCount()
	{
		return GetAllFlagBoxTotalCount() + ExploreBoxTotalCount;
	}

	public bool IsPlayerInArea()
	{
		int num = MoraleModel.Instance?.PlayerMoraleAreaId ?? 0;
		return Id == num;
	}

	public int GetDefaultSelectFlagId()
	{
		if (MoraleConfig.Instance.GetMoraleSelectHighLevelFlag())
		{
			for (int i = 0; i < UiFlagList.Count; i++)
			{
				if (UiFlagList[i].IsHighDifficultyChallenge())
				{
					return UiFlagList[i].Id;
				}
			}
		}
		for (int j = 0; j < UiFlagList.Count; j++)
		{
			if (!UiFlagList[j].IsActive)
			{
				return UiFlagList[j].Id;
			}
		}
		return UiFlagList[UiFlagList.Count - 1].Id;
	}

	public bool IsAreaBuffActive()
	{
		SceneTeamModel instance = SceneTeamModel.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			EntityHandle? getCurrentEntity = instance.GetCurrentEntity;
			if (getCurrentEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseBuffComponent>() : null);
			}
		}
		if (obj != null && ((BaseBuffComponent)obj).HasBuff((long)Config.BuffId, false))
		{
			return true;
		}
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(CreatureModel.Instance.GetPlayerId());
		return ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerBuffComponent>() : null)?.HasBuff(Config.BuffId) ?? false;
	}

	public void SetNewActiveAreaBuff(bool isNewActive)
	{
		IsNewActiveAreaBuff = isNewActive;
	}

	public bool HighDifficultyFlagSomeActive()
	{
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			if (UiFlagList[i].IsActive && UiFlagList[i].IsHighDifficultyChallenge())
			{
				return true;
			}
		}
		return false;
	}

	public bool HighDifficultyFlagSomeUnActive()
	{
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			if (!UiFlagList[i].IsActive && UiFlagList[i].IsHighDifficultyChallenge())
			{
				return true;
			}
		}
		return false;
	}

	public bool HighDifficultyFlagSomeNewActive()
	{
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			if (UiFlagList[i].IsNewUnlock && UiFlagList[i].IsHighDifficultyChallenge())
			{
				return true;
			}
		}
		return false;
	}

	public bool ExploreBoxIsAllGet()
	{
		return ExploreBoxReceivedCount >= ExploreBoxTotalCount;
	}

	public int GetHighMonsterProgress()
	{
		int num = 0;
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			if (UiFlagList[i].IsActive && UiFlagList[i].IsHighDifficultyChallenge())
			{
				num++;
			}
		}
		return num;
	}

	public int GetHighMonsterProgressExcludeNew()
	{
		int num = 0;
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			MoraleAreaFlagData moraleAreaFlagData = UiFlagList[i];
			if (moraleAreaFlagData.IsActive && !moraleAreaFlagData.IsNewUnlock && moraleAreaFlagData.IsHighDifficultyChallenge())
			{
				num++;
			}
		}
		return num;
	}

	public int GetHighMonsterTotal()
	{
		int num = 0;
		for (int i = 0; i < UiFlagList.Count; i++)
		{
			if (UiFlagList[i].IsHighDifficultyChallenge())
			{
				num++;
			}
		}
		return num;
	}

	[Conditional("DEBUG")]
	public void LogInfo()
	{
	}
}
