using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.ExploreLevel;

public class CountryExploreLevelData
{
	private int CountryId;

	private int ExploreLevel;

	private int ExploreScore;

	private Dictionary<int, CountryExploreLevelRewardData> ExploreLevelRewardDataMap = new Dictionary<int, CountryExploreLevelRewardData>();

	private List<CountryExploreLevelRewardData> ExploreLevelRewardDataList = new List<CountryExploreLevelRewardData>();

	private List<CountryExploreLevelRewardData> UnlockFunctionExploreLevelRewardDataList = new List<CountryExploreLevelRewardData>();

	private Dictionary<int, Dictionary<int, CountryExploreScoreData>> CountryExploreScoreDataAreaMap = new Dictionary<int, Dictionary<int, CountryExploreScoreData>>();

	private List<CountryExploreScoreData> CountryExploreScoreDataList = new List<CountryExploreScoreData>();

	private int MaxExploreLevel;

	public void Initialize(int countryId, IReadOnlyList<ExploreReward> rewardConfigList)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		CountryId = countryId;
		MaxExploreLevel = 0;
		foreach (ExploreReward rewardConfig in rewardConfigList)
		{
			ExploreReward current = rewardConfig;
			CountryExploreLevelRewardData countryExploreLevelRewardData = new CountryExploreLevelRewardData();
			countryExploreLevelRewardData.Initialize(current);
			int exploreLevel = current.ExploreLevel;
			ExploreLevelRewardDataMap[exploreLevel] = countryExploreLevelRewardData;
			ExploreLevelRewardDataList.Add(countryExploreLevelRewardData);
			if (current.Show)
			{
				UnlockFunctionExploreLevelRewardDataList.Add(countryExploreLevelRewardData);
			}
			if (MaxExploreLevel < exploreLevel)
			{
				MaxExploreLevel = exploreLevel;
			}
		}
	}

	public void AddExploreScoreData(int areaId, int progress, int lastProgress, int score)
	{
		CountryExploreScoreData countryExploreScoreData = new CountryExploreScoreData();
		countryExploreScoreData.Initialize(CountryId, areaId, progress, lastProgress, score);
		if (!CountryExploreScoreDataAreaMap.TryGetValue(areaId, out Dictionary<int, CountryExploreScoreData> value))
		{
			value = new Dictionary<int, CountryExploreScoreData>();
			CountryExploreScoreDataAreaMap[areaId] = value;
		}
		value[progress] = countryExploreScoreData;
		CountryExploreScoreDataList.Add(countryExploreScoreData);
	}

	public CountryExploreScoreData? GetExploreScoreData(int areaId, int progress)
	{
		if (CountryExploreScoreDataAreaMap.TryGetValue(areaId, out Dictionary<int, CountryExploreScoreData> value))
		{
			value.TryGetValue(progress, out var value2);
			return value2;
		}
		return null;
	}

	public List<CountryExploreScoreData> GetAllExploreScoreData()
	{
		return CountryExploreScoreDataList;
	}

	public List<CountryExploreScoreData> GetVisibleExploreScoreDataList()
	{
		List<CountryExploreScoreData> list = new List<CountryExploreScoreData>();
		foreach (Dictionary<int, CountryExploreScoreData> value2 in CountryExploreScoreDataAreaMap.Values)
		{
			foreach (var (num2, countryExploreScoreData2) in value2)
			{
				int lastProgress = countryExploreScoreData2.LastProgress;
				value2.TryGetValue(lastProgress, out var value);
				if (value == null || value.GetIsReceived())
				{
					if (countryExploreScoreData2.CanReceive())
					{
						list.Add(countryExploreScoreData2);
					}
					else if (countryExploreScoreData2.GetIsReceived())
					{
						list.Add(countryExploreScoreData2);
					}
					else if (num2 > countryExploreScoreData2.GetAreaProgress())
					{
						list.Add(countryExploreScoreData2);
					}
				}
			}
		}
		return list;
	}

	public void SetExploreScoreDataReceived(int areaId, int progress, bool bReceived)
	{
		GetExploreScoreData(areaId, progress)?.SetReceived(bReceived);
	}

	public int GetCountryId()
	{
		return CountryId;
	}

	public void SetExploreLevel(int exploreLevel)
	{
		ExploreLevel = exploreLevel;
	}

	public int GetExploreLevel()
	{
		return ExploreLevel;
	}

	public void SetExploreScore(int exploreScore)
	{
		ExploreScore = exploreScore;
	}

	public int GetExploreScore()
	{
		return ExploreScore;
	}

	public CountryExploreLevelRewardData? GetExploreLevelRewardData(int exploreLevel)
	{
		ExploreLevelRewardDataMap.TryGetValue(exploreLevel, out CountryExploreLevelRewardData value);
		return value;
	}

	public Dictionary<int, CountryExploreLevelRewardData> GetExploreLevelRewardDataMap()
	{
		return ExploreLevelRewardDataMap;
	}

	public CountryExploreLevelRewardData? GetCurrentExploreLevelRewardData()
	{
		return GetExploreLevelRewardData(ExploreLevel);
	}

	public List<CountryExploreLevelRewardData> GetAllExploreLevelRewardData()
	{
		return ExploreLevelRewardDataList;
	}

	public List<CountryExploreLevelRewardData> GetUnlockFunctionExploreLevelRewardDataList()
	{
		return UnlockFunctionExploreLevelRewardDataList;
	}

	public int GetMaxExploreLevel()
	{
		return MaxExploreLevel;
	}

	public bool CanLevelUp()
	{
		int num = 0;
		foreach (CountryExploreScoreData countryExploreScoreData in CountryExploreScoreDataList)
		{
			if (countryExploreScoreData.CanReceive())
			{
				num += countryExploreScoreData.Score;
			}
		}
		CountryExploreLevelRewardData currentExploreLevelRewardData = GetCurrentExploreLevelRewardData();
		if (num == 0 || ExploreScore >= currentExploreLevelRewardData.GetMaxExploreScore())
		{
			return false;
		}
		return ExploreScore + num >= currentExploreLevelRewardData.GetMaxExploreScore();
	}
}
