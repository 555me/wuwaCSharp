using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;

public class FloroRanchSubDungeonData
{
	private FloroRanchSubIns Config;

	private bool IsUnLockInternal;

	private bool IsFinishedInternal;

	private bool IsInstanceUnLockInternal;

	private int InstanceIdInternal;

	private int ConditionIdInternal;

	private bool HasHistoryInternal;

	private int MaxDaysInternal;

	private long MaxCoinInternal;

	private bool HasRedDotInternal = true;

	public bool IsUnLock => IsUnLockInternal;

	public bool IsFinished
	{
		get
		{
			return IsFinishedInternal;
		}
		set
		{
			IsFinishedInternal = value;
		}
	}

	public int InstanceId => InstanceIdInternal;

	public bool IsInstanceUnlock
	{
		get
		{
			return IsInstanceUnLockInternal;
		}
		set
		{
			IsInstanceUnLockInternal = value;
		}
	}

	public int ConditionId
	{
		get
		{
			return ConditionIdInternal;
		}
		set
		{
			ConditionIdInternal = value;
		}
	}

	public int Difficulty => Config.Difficulty;

	public int FirstReward => Config.FirstTechReward;

	public int AgainReward
	{
		get
		{
			int num = 0;
			int[] array = Config.TechReward();
			foreach (int num2 in array)
			{
				num += num2;
			}
			return num;
		}
	}

	public int TagId => Config.Tag;

	public int[] RaceList => Config.Race();

	public int Id => Config.Id;

	public bool IsEndlessMode => Config.EndlessMode;

	public bool HasRedDot
	{
		get
		{
			if (IsUnLock && IsInstanceUnLockInternal)
			{
				return HasRedDotInternal;
			}
			return false;
		}
		set
		{
			HasRedDotInternal = value;
		}
	}

	public List<int> SelectedRaceIds
	{
		get
		{
			List<int> list = new List<int>(RaceList);
			Dictionary<int, List<int>> player = LocalStorage.GetPlayer<Dictionary<int, List<int>>>(ELocalStoragePlayerKey.FloroRanchSelectedRaceIds);
			if (player != null)
			{
				player.TryGetValue(Id, out var recordRaceIds);
				if (recordRaceIds == null || list.Count != recordRaceIds.Count)
				{
					return list;
				}
				if (list.FindAll((int id) => id != 0).TrueForAll((int id) => recordRaceIds.Contains(id)))
				{
					return recordRaceIds;
				}
				return list;
			}
			return list;
		}
	}

	public bool HasHistory => HasHistoryInternal;

	public int MaxDays => MaxDaysInternal;

	public long MaxCoin => MaxCoinInternal;

	public string[] EnvironmentTextList => Config.EnvironmentText();

	public int[] RecommendCardsList => Config.RecommendCards();

	public int[] RecommendToysList => Config.RecommendToys();

	public FloroRanchSubDungeonData(FloroRanchSubIns config)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void UpdateUnLockState(bool isUnLock)
	{
		IsUnLockInternal = isUnLock;
	}

	public void UpdateHistoryData(FloroRanchSubInsRecord historyData)
	{
		HasHistoryInternal = true;
		MaxDaysInternal = historyData.MaxDay;
		MaxCoinInternal = historyData.MaxCoin;
	}

	public void SetInstanceId(int instanceId)
	{
		InstanceIdInternal = instanceId;
	}

	public int GetMaxStage()
	{
		return Config.Stage;
	}

	public int GetStageDay()
	{
		return Config.StageDays()[0];
	}
}
