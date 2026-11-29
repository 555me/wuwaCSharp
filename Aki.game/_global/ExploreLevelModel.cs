using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.ExploreLevel;

[Model(0)]
public class ExploreLevelModel : ModelBase
{
	private Dictionary<int, CountryExploreLevelData> CountryExploreLevelDataMap = new Dictionary<int, CountryExploreLevelData>();

	public string ExploreScoreItemTexturePath = "";

	private static ExploreLevelModel? _Instance;

	public static ExploreLevelModel Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		foreach (Country country in InfluenceConfig.Instance.GetCountryList())
		{
			Country current = country;
			AddCountryExploreLevelData(current.Id);
		}
		IReadOnlyList<ExploreScore>? exploreScoreConfigList = ExploreLevelConfig.Instance.GetExploreScoreConfigList();
		AreaConfig instance = AreaConfig.Instance;
		foreach (ExploreScore item in exploreScoreConfigList)
		{
			ExploreScore current2 = item;
			int area = current2.Area;
			Area value = instance.GetAreaInfo(area).Value;
			int countryId = value.CountryId;
			CountryExploreLevelData countryExploreLevelData = GetCountryExploreLevelData(countryId);
			int lastProgress = 0;
			for (int i = 0; i < current2.ScoreLength; i++)
			{
				DicIntInt value2 = current2.Score(i).Value;
				int key = value2.Key;
				int value3 = value2.Value;
				countryExploreLevelData.AddExploreScoreData(area, key, lastProgress, value3);
				lastProgress = key;
			}
		}
		ExploreScoreItemTexturePath = UiResourceConfig.Instance.GetResourcePath("T_IconA_currency_5_UI");
		return true;
	}

	protected override bool OnClear()
	{
		CountryExploreLevelDataMap.Clear();
		return true;
	}

	public CountryExploreLevelData AddCountryExploreLevelData(int countryId)
	{
		IReadOnlyList<ExploreReward> exploreRewardListByCountry = ExploreLevelConfig.Instance.GetExploreRewardListByCountry(countryId);
		CountryExploreLevelData countryExploreLevelData = new CountryExploreLevelData();
		countryExploreLevelData.Initialize(countryId, exploreRewardListByCountry);
		CountryExploreLevelDataMap[countryId] = countryExploreLevelData;
		return countryExploreLevelData;
	}

	public CountryExploreLevelData? GetCountryExploreLevelData(int countryId)
	{
		CountryExploreLevelDataMap.TryGetValue(countryId, out CountryExploreLevelData value);
		return value;
	}

	public CountryExploreLevelData? GetCurrentCountryExploreLevelData()
	{
		return GetCountryExploreLevelData(AreaModel.Instance.GetAreaCountryId().Value);
	}

	public void SetCountryExploreLevel(int countryId, int countryExploreLevel)
	{
		GetCountryExploreLevelData(countryId)?.SetExploreLevel(countryExploreLevel);
	}

	public void SetCountryExploreScore(int countryId, int exploreScore)
	{
		GetCountryExploreLevelData(countryId)?.SetExploreScore(exploreScore);
	}

	public void SetCountryExploreScoreReceived(int areaId, int progress, bool bReceived)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
		if (areaInfo.HasValue)
		{
			Area value = areaInfo.Value;
			int countryId = value.CountryId;
			GetCountryExploreLevelData(countryId)?.SetExploreScoreDataReceived(areaId, progress, bReceived);
		}
	}

	public static ExploreLevelModel GetOrCreateInstance()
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
		_Instance = new ExploreLevelModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExploreLevelModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
