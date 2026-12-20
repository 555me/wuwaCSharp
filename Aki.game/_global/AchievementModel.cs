using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class AchievementModel : ModelBase
{
	private const int RECENT_FINISHED_LIST_LENGTH = 5;

	private readonly int[] showFunctionList = new int[1] { 1 };

	public AchievementCategoryData? CurrentSelectCategory;

	public AchievementGroupData? CurrentSelectGroup;

	public int CurrentSelectAchievementId;

	public bool AchievementSearchState;

	public string CurrentSearchText = "";

	public List<int> CurrentFinishAchievementArray = new List<int>();

	public List<AchievementSearchData>? CurrentCacheSearchData;

	private Dictionary<AchievementCategoryData, Dictionary<AchievementGroupData, AchievementData[]>> SearchResult = new Dictionary<AchievementCategoryData, Dictionary<AchievementGroupData, AchievementData[]>>();

	private readonly Dictionary<int, List<AchievementData>> AchievementGroupMap = new Dictionary<int, List<AchievementData>>();

	private List<AchievementCategoryData> AchievementCategoryArray = new List<AchievementCategoryData>();

	private readonly Dictionary<int, List<AchievementGroupData>> AchievementCategoryGroupMap = new Dictionary<int, List<AchievementGroupData>>();

	private readonly Dictionary<int, AchievementData> AchievementMap = new Dictionary<int, AchievementData>();

	private readonly Dictionary<int, AchievementGroupData> AllAchievementGroupMap = new Dictionary<int, AchievementGroupData>();

	private List<AchievementData> CanGetRewardAchievements = new List<AchievementData>();

	private List<AchievementData> HasGetRewardAchievements = new List<AchievementData>();

	private int AchieveStarCount;

	private int AchieveFinishCount;

	private readonly Comparison<AchievementData> SortFunc = (AchievementData a, AchievementData b) => (int)(b.GetFinishTime() - a.GetFinishTime()).Value;

	public readonly Comparison<AchievementData> SortByTabIndex = (AchievementData a, AchievementData b) => b.GetFinishSort() - a.GetFinishSort();

	private static AchievementModel? _Instance;

	public static AchievementModel Instance => _Instance;

	private void InitAchievementGroupMapData(int group)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<AchievementData> list = new List<AchievementData>();
		foreach (Achievement achievementGroupAchievement in AchievementConfig.Instance.GetAchievementGroupAchievementList(group))
		{
			Achievement current = achievementGroupAchievement;
			AchievementData achievementData = GetAchievementData(current.Id);
			list.Add(achievementData);
		}
		AchievementGroupMap[group] = list;
	}

	private void InitAchievementCategoryGroupData(int categoryId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AchievementGroup>? achievementCategoryGroups = AchievementConfig.Instance.GetAchievementCategoryGroups(categoryId);
		List<AchievementGroupData> list = new List<AchievementGroupData>();
		foreach (AchievementGroup item in achievementCategoryGroups)
		{
			AchievementGroup current = item;
			AchievementGroupData achievementGroupData = GetAchievementGroupData(current.Id);
			list.Add(achievementGroupData);
		}
		AchievementCategoryGroupMap[categoryId] = list;
	}

	private void InitAchievementCategoryData()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		AchievementCategoryArray = new List<AchievementCategoryData>();
		foreach (AchievementCategory item2 in AchievementConfig.Instance.GetAllAchievementCategory())
		{
			AchievementCategory current = item2;
			AchievementCategoryData item = new AchievementCategoryData(current.Id);
			if (Array.IndexOf(showFunctionList, current.FunctionType) >= 0)
			{
				AchievementCategoryArray.Add(item);
			}
		}
	}

	private void AddDataToCanGetArray(AchievementData data)
	{
		if (!CanGetRewardAchievements.Contains(data))
		{
			CanGetRewardAchievements.Add(data);
		}
	}

	private void AddDataToHasGetArray(AchievementData data)
	{
		if (!HasGetRewardAchievements.Contains(data))
		{
			HasGetRewardAchievements.Add(data);
		}
	}

	private void ClearCacheIds(AchievementData data)
	{
		int num = CanGetRewardAchievements.IndexOf(data);
		if (num >= 0)
		{
			CanGetRewardAchievements.RemoveAt(num);
		}
		int num2 = HasGetRewardAchievements.IndexOf(data);
		if (num2 >= 0)
		{
			HasGetRewardAchievements.RemoveAt(num2);
		}
	}

	private void SortCanGetRewardAchievements()
	{
		CanGetRewardAchievements.Sort(SortFunc);
	}

	private void SortHasGetRewardAchievements()
	{
		HasGetRewardAchievements.Sort(SortFunc);
	}

	private void InitAchievementData(int id)
	{
		AchievementData achievementData = new AchievementData(id);
		if (!achievementData.IfSingleAchievement())
		{
			int nextLink = achievementData.GetNextLink();
			if (nextLink > 0)
			{
				GetAchievementData(nextLink).SetLastLink(id);
			}
		}
		AchievementMap[id] = achievementData;
	}

	private void InitAchievementGroupData(int groupId)
	{
		AchievementGroupData value = new AchievementGroupData(groupId);
		AllAchievementGroupMap[groupId] = value;
	}

	public void PhraseBaseData(AchievementInfoResponse response)
	{
		Log.Instance.Info((ELogModule)191, (ELogAuthor)28, "Achievement PhraseBaseData response", default(ReadOnlySpan<(string, object)>));
		CanGetRewardAchievements = new List<AchievementData>();
		HasGetRewardAchievements = new List<AchievementData>();
		AchievementMap.Clear();
		AchievementGroupMap.Clear();
		foreach (AchievementGroupInfo achievementGroupInfo in response.AchievementGroupInfoList)
		{
			GetAchievementGroupData(achievementGroupInfo.AchievementGroupEntry.Id).Phrase(achievementGroupInfo.AchievementGroupEntry);
			foreach (AchievementEntry achievementEntry in achievementGroupInfo.AchievementEntryList)
			{
				AchievementData achievementData = GetAchievementData(achievementEntry.Id);
				achievementData.Phrase(achievementEntry);
				if (achievementData.GetFinishState() == EAchievementStateEnum.CanGetReward)
				{
					AddDataToCanGetArray(achievementData);
				}
				else if (achievementData.GetFinishState() == EAchievementStateEnum.HaveGetReward)
				{
					AddDataToHasGetArray(achievementData);
				}
			}
		}
		AchieveStarCount = response.StarCount;
		AchieveFinishCount = response.FinishCount;
		EventSystem.Instance.Emit(EEventName.OnAchievementDataNotify);
		EventSystem.Instance.Emit(EEventName.RefreshAchievementRedPoint);
	}

	public void OnTsDataReady(IReadOnlyList<int> categoryIds, IReadOnlyList<int> groupIds, IReadOnlyList<int> achievementIds, int startCount, int finishCount)
	{
		CanGetRewardAchievements = new List<AchievementData>();
		HasGetRewardAchievements = new List<AchievementData>();
		AchievementMap.Clear();
		AchievementGroupMap.Clear();
		InitAchievementCategoryData();
		foreach (int groupId in groupIds)
		{
			InitAchievementGroupData(groupId);
		}
		foreach (int achievementId in achievementIds)
		{
			InitAchievementData(achievementId);
		}
		foreach (int achievementId2 in achievementIds)
		{
			AchievementData achievementData = GetAchievementData(achievementId2);
			if (achievementData != null)
			{
				if (achievementData.GetFinishState() == EAchievementStateEnum.CanGetReward)
				{
					AddDataToCanGetArray(achievementData);
				}
				else if (achievementData.GetFinishState() == EAchievementStateEnum.HaveGetReward)
				{
					AddDataToHasGetArray(achievementData);
				}
			}
		}
		AchieveStarCount = startCount;
		AchieveFinishCount = finishCount;
		EventSystem.Instance.Emit(EEventName.OnAchievementDataNotify);
		EventSystem.Instance.Emit(EEventName.RefreshAchievementRedPoint);
	}

	public void PhraseUpdateData(AchievementUpdateResponse response)
	{
		foreach (AchievementEntry achievementEntry in response.AchievementEntryList)
		{
			GetAchievementData(achievementEntry.Id).Phrase(achievementEntry);
		}
	}

	public void OnAchievementProgressNotify(AchievementEntry message)
	{
		AchievementData achievementData = GetAchievementData(message.Id);
		EAchievementStateEnum finishState = achievementData.GetFinishState();
		achievementData.Phrase(message);
		EAchievementStateEnum finishState2 = achievementData.GetFinishState();
		if (finishState2 != finishState)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", achievementData.GetId());
			buffer[1] = ("currentState", finishState2);
			instance.Info((ELogModule)191, (ELogAuthor)28, "OnAchievementGroupProgressNotify", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.Emit(EEventName.RefreshAchievementRedPoint);
		}
		ClearCacheIds(achievementData);
		if (achievementData.GetFinishState() == EAchievementStateEnum.CanGetReward)
		{
			AddDataToCanGetArray(achievementData);
		}
		else if (achievementData.GetFinishState() == EAchievementStateEnum.HaveGetReward)
		{
			AddDataToHasGetArray(achievementData);
		}
		EventSystem.Instance.Emit(EEventName.OnAchievementDataNotify);
		EventSystem.Instance.Emit(EEventName.OnAchievementDataWithIdNotify, achievementData.GetId());
		EventSystem.Instance.Emit(EEventName.OnAchievementGroupDataNotify, achievementData.GetGroupId());
	}

	public void OnAchievementGroupProgressNotify(AchievementGroupProgressNotify message)
	{
		AchievementGroupData achievementGroupData = GetAchievementGroupData(message.AchievementGroupEntry.Id);
		EAchievementStateEnum finishState = achievementGroupData.GetFinishState();
		achievementGroupData.Phrase(message.AchievementGroupEntry);
		EAchievementStateEnum finishState2 = achievementGroupData.GetFinishState();
		if (finishState2 != finishState)
		{
			EventSystem.Instance.Emit(EEventName.RefreshAchievementRedPoint);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("id", achievementGroupData.GetId());
			buffer[1] = ("currentState", finishState2);
			instance.Info((ELogModule)191, (ELogAuthor)28, "OnAchievementGroupProgressNotify", (ReadOnlySpan<(string, object)>)buffer);
		}
		EventSystem.Instance.Emit(EEventName.OnAchievementGroupDataNotify, achievementGroupData.GetId());
	}

	public void OnAchievementCountChangeNotify(AchievementCountChangeNotify message)
	{
		AchieveFinishCount = message.FinishCount;
		AchieveStarCount = message.StarCount;
	}

	public List<AchievementData> GetGroupAchievements(int group, bool filterShowState = true)
	{
		if (!AchievementGroupMap.TryGetValue(group, out List<AchievementData> value))
		{
			InitAchievementGroupMapData(group);
			value = AchievementGroupMap[group];
		}
		if (!filterShowState)
		{
			return value;
		}
		List<AchievementData> list = new List<AchievementData>();
		for (int i = 0; i < value.Count; i++)
		{
			if (value[i].GetShowState())
			{
				list.Add(value[i]);
			}
		}
		return list;
	}

	public bool GetGroupAchievementsIsRedDot(int group)
	{
		return GetGroupAchievements(group, filterShowState: false).Exists((AchievementData data) => data.RedPoint());
	}

	public int GetAchievementCategoryIndex(AchievementCategoryData categoryData)
	{
		return GetAchievementCategoryArray().FindIndex((AchievementCategoryData data) => data.GetId() == categoryData.GetId());
	}

	public List<AchievementGroupData> GetAchievementCategoryGroups(int categoryId, bool filterShowState = true)
	{
		if (!AchievementCategoryGroupMap.TryGetValue(categoryId, out List<AchievementGroupData> value))
		{
			InitAchievementCategoryGroupData(categoryId);
			value = AchievementCategoryGroupMap[categoryId];
		}
		if (!filterShowState)
		{
			return value ?? new List<AchievementGroupData>();
		}
		List<AchievementGroupData> list = new List<AchievementGroupData>();
		foreach (AchievementGroupData item in value)
		{
			if (item.GetShowState())
			{
				list.Add(item);
			}
		}
		list.Sort((AchievementGroupData a, AchievementGroupData b) => a.GetSort() - b.GetSort());
		return list;
	}

	public AchievementData? GetAchievementData(int id)
	{
		if (!AchievementMap.TryGetValue(id, out AchievementData _))
		{
			try
			{
				InitAchievementData(id);
			}
			catch (Exception ex)
			{
				Log.Instance.ErrorWithStack((ELogModule)191, (ELogAuthor)59, "成就初始化异常", ex, new ReadOnlySpan<(string, object)>(("id", (object)id)));
			}
		}
		return AchievementMap[id];
	}

	public Dictionary<int, AchievementData> GetAllAchievementData()
	{
		return AchievementMap;
	}

	public List<AchievementCategoryData> GetAchievementCategoryArray()
	{
		if (AchievementCategoryArray.Count == 0)
		{
			InitAchievementCategoryData();
		}
		return AchievementCategoryArray;
	}

	public AchievementCategoryData? GetCategory(int categoryId)
	{
		List<AchievementCategoryData> achievementCategoryArray = GetAchievementCategoryArray();
		AchievementCategoryData result = null;
		for (int i = 0; i < achievementCategoryArray.Count; i++)
		{
			if (achievementCategoryArray[i].GetId() == categoryId)
			{
				result = achievementCategoryArray[i];
			}
		}
		return result;
	}

	public AchievementGroupData? GetAchievementGroupData(int? groupId)
	{
		if (!groupId.HasValue)
		{
			return null;
		}
		if (!AllAchievementGroupMap.ContainsKey(groupId.Value))
		{
			InitAchievementGroupData(groupId.Value);
		}
		return AllAchievementGroupMap[groupId.Value];
	}

	public Dictionary<int, AchievementGroupData> GetAllAchievementGroupData()
	{
		return AllAchievementGroupMap;
	}

	public List<int> GetRecentFinishedAchievementList()
	{
		List<int> list = new List<int>();
		SortCanGetRewardAchievements();
		for (int i = 0; i < CanGetRewardAchievements.Count; i++)
		{
			if (list.Count >= 5)
			{
				break;
			}
			if (!list.Contains(CanGetRewardAchievements[i].GetId()) && CanGetRewardAchievements[i].GetShowState())
			{
				AchievementGroupData achievementGroupData = GetAchievementGroupData(CanGetRewardAchievements[i].GetGroupId());
				int categoryFunctionType = AchievementConfig.Instance.GetCategoryFunctionType(achievementGroupData.GetCategory());
				if (Array.IndexOf(showFunctionList, categoryFunctionType) >= 0)
				{
					list.Add(CanGetRewardAchievements[i].GetId());
				}
			}
		}
		if (list.Count < 5)
		{
			SortHasGetRewardAchievements();
			for (int j = 0; j < HasGetRewardAchievements.Count; j++)
			{
				if (list.Count >= 5)
				{
					break;
				}
				if (!list.Contains(HasGetRewardAchievements[j].GetId()) && HasGetRewardAchievements[j].GetShowState())
				{
					AchievementGroupData achievementGroupData2 = GetAchievementGroupData(HasGetRewardAchievements[j].GetGroupId());
					int categoryFunctionType2 = AchievementConfig.Instance.GetCategoryFunctionType(achievementGroupData2.GetCategory());
					if (Array.IndexOf(showFunctionList, categoryFunctionType2) >= 0)
					{
						list.Add(HasGetRewardAchievements[j].GetId());
					}
				}
			}
		}
		return list;
	}

	public bool GetAchievementRedPointState()
	{
		return GetAchievementCategoryArray().Exists((AchievementCategoryData category) => GetCategoryRedPointState(category.GetId()));
	}

	public bool GetCategoryRedPointState(int categoryId)
	{
		return GetAchievementCategoryGroups(categoryId, filterShowState: false).Exists((AchievementGroupData group) => group.SmallItemRedPoint());
	}

	public int GetCategoryStarNum(int category)
	{
		List<AchievementGroupData> achievementCategoryGroups = GetAchievementCategoryGroups(category);
		int num = 0;
		foreach (AchievementGroupData item in achievementCategoryGroups)
		{
			foreach (AchievementData groupAchievement in GetGroupAchievements(item.GetId()))
			{
				num += groupAchievement.GetMaxStar();
			}
		}
		return num;
	}

	public int GetFinishedAchievementNum()
	{
		return AchieveFinishCount;
	}

	public int GetAchievementFinishedStar()
	{
		return AchieveStarCount;
	}

	public void RefreshSearchResult()
	{
		List<AchievementCategoryData> achievementCategoryArray = GetAchievementCategoryArray();
		SearchResult = new Dictionary<AchievementCategoryData, Dictionary<AchievementGroupData, AchievementData[]>>();
		foreach (AchievementCategoryData item in achievementCategoryArray)
		{
			Dictionary<AchievementGroupData, AchievementData[]> categorySearchResult = GetCategorySearchResult(item.GetId(), CurrentSearchText);
			if (categorySearchResult.Keys.Count > 0)
			{
				SearchResult[item] = categorySearchResult;
			}
		}
	}

	public Dictionary<AchievementCategoryData, Dictionary<AchievementGroupData, AchievementData[]>> GetSearchResult()
	{
		return SearchResult;
	}

	public bool GetSearchResultIfNull()
	{
		Dictionary<AchievementCategoryData, Dictionary<AchievementGroupData, AchievementData[]>> searchResult = SearchResult;
		bool flag = true;
		foreach (Dictionary<AchievementGroupData, AchievementData[]> value in searchResult.Values)
		{
			foreach (AchievementData[] value2 in value.Values)
			{
				if (value2.Length != 0)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		return flag;
	}

	private Dictionary<AchievementGroupData, AchievementData[]> GetCategorySearchResult(int category, string searchText)
	{
		Dictionary<AchievementGroupData, AchievementData[]> dictionary = new Dictionary<AchievementGroupData, AchievementData[]>();
		List<AchievementGroupData> achievementCategoryGroups = GetAchievementCategoryGroups(category);
		for (int i = 0; i < achievementCategoryGroups.Count; i++)
		{
			List<AchievementData> groupAchievements = GetGroupAchievements(achievementCategoryGroups[i].GetId());
			List<AchievementData> list = new List<AchievementData>();
			foreach (AchievementData item in groupAchievements)
			{
				if (!string.IsNullOrEmpty(item.GetTitle()))
				{
					string.IsNullOrEmpty(item.GetDesc());
				}
				string title = item.GetTitle();
				if (title == null || !title.Contains(searchText))
				{
					string desc = item.GetDesc();
					if (desc == null || !desc.Contains(searchText))
					{
						continue;
					}
				}
				list.Add(item);
			}
			if (list.Count > 0)
			{
				dictionary[achievementCategoryGroups[i]] = list.ToArray();
			}
		}
		return dictionary;
	}

	public List<AchievementSearchData> GetSearchResultData(Dictionary<AchievementCategoryData, Dictionary<AchievementGroupData, AchievementData[]>> input)
	{
		List<AchievementSearchData> list = new List<AchievementSearchData>();
		foreach (AchievementCategoryData key in input.Keys)
		{
			foreach (KeyValuePair<AchievementGroupData, AchievementData[]> item in input[key])
			{
				AchievementSearchData achievementSearchData = new AchievementSearchData();
				achievementSearchData.AchievementSearchGroupData = new AchievementSearchGroupData();
				achievementSearchData.AchievementSearchGroupData.AchievementGroupData = item.Key;
				achievementSearchData.AchievementSearchGroupData.AchievementDataLength = item.Value.Length;
				list.Add(achievementSearchData);
				AchievementData[] value = item.Value;
				foreach (AchievementData achievementData in value)
				{
					AchievementSearchData achievementSearchData2 = new AchievementSearchData();
					achievementSearchData2.AchievementData = achievementData;
					list.Add(achievementSearchData2);
				}
			}
		}
		return list;
	}

	public bool IsHideAchievementGroup(int groupId)
	{
		int? num = GetAchievementGroupData(groupId)?.GetCategory();
		int categoryFunctionType = AchievementConfig.Instance.GetCategoryFunctionType(num.Value);
		return Array.IndexOf(showFunctionList, categoryFunctionType) < 0;
	}

	public void GmClearData()
	{
		CurrentFinishAchievementArray.Clear();
	}

	public static AchievementModel GetOrCreateInstance()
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
		_Instance = new AchievementModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AchievementModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
