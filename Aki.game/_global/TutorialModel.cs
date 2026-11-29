using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

[Model(0)]
public class TutorialModel : ModelBase
{
	public ItemRewardNotify? RewardInfo;

	public List<(int, int)> RewardList = new List<(int, int)>();

	public EExclusiveTutorialType CurrentExclusiveType;

	private readonly Dictionary<ETutorialType, Dictionary<int, TutorialSaveData>> TutorialTotalData = new Dictionary<ETutorialType, Dictionary<int, TutorialSaveData>>();

	private readonly Dictionary<int, TutorialSaveData> TutorialSaveDataMap = new Dictionary<int, TutorialSaveData>();

	private static TutorialModel? _Instance;

	public static TutorialModel Instance => _Instance;

	protected override bool OnInit()
	{
		foreach (int value in Enum.GetValues(typeof(ETutorialType)))
		{
			TutorialTotalData.Add((ETutorialType)value, new Dictionary<int, TutorialSaveData>());
		}
		return true;
	}

	public void InitTutorialTotalData()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		foreach (TutorialSaveData item in new List<TutorialSaveData>(TutorialSaveDataMap.Values))
		{
			TutorialSaveData tutorialSaveData = new TutorialSaveData();
			tutorialSaveData.TimeStamp = item.TimeStamp;
			tutorialSaveData.TutorialId = item.TutorialId;
			tutorialSaveData.HasRedDot = item.HasRedDot;
			GuideTutorial value = tutorialSaveData.TutorialData.Value;
			int tutorialType = value.TutorialType;
			value = tutorialSaveData.TutorialData.Value;
			int id = value.Id;
			TutorialTotalData[(ETutorialType)tutorialType][id] = tutorialSaveData;
			TutorialTotalData[ETutorialType.All][id] = tutorialSaveData;
			TutorialSaveDataMap[id] = tutorialSaveData;
		}
	}

	protected override bool OnClear()
	{
		foreach (Dictionary<int, TutorialSaveData> value in TutorialTotalData.Values)
		{
			value.Clear();
		}
		TutorialTotalData.Clear();
		return true;
	}

	public void InitUnlockTutorials(IReadOnlyList<TutorialInfo> tutorialInfos)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		foreach (TutorialInfo tutorialInfo in tutorialInfos)
		{
			TutorialSaveData tutorialSaveData = new TutorialSaveData();
			tutorialSaveData.TimeStamp = (int)tutorialInfo.CreateTime;
			tutorialSaveData.TutorialId = tutorialInfo.Id;
			tutorialSaveData.HasRedDot = !tutorialInfo.GetAward;
			GuideTutorial value = tutorialSaveData.TutorialData.Value;
			int tutorialType = value.TutorialType;
			if (Enum.IsDefined(typeof(ETutorialType), tutorialType))
			{
				if (!TutorialTotalData[(ETutorialType)tutorialType].ContainsKey(tutorialSaveData.TutorialId))
				{
					TutorialTotalData[(ETutorialType)tutorialType].Add(tutorialSaveData.TutorialId, tutorialSaveData);
					TutorialSaveDataMap.Add(tutorialSaveData.TutorialId, tutorialSaveData);
				}
				InvokeTutorialRedDot(tutorialSaveData);
			}
		}
	}

	public void InitDefaultUnlockTutorials()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (GuideTutorial item in GuideConfig.Instance.GetAllTutorial())
		{
			GuideTutorial current = item;
			if (current.DefaultUnlock)
			{
				TutorialSaveData tutorialSaveData = new TutorialSaveData();
				tutorialSaveData.TimeStamp = 0;
				tutorialSaveData.TutorialId = current.Id;
				tutorialSaveData.HasRedDot = false;
				int tutorialType = current.TutorialType;
				if (Enum.IsDefined(typeof(ETutorialType), tutorialType))
				{
					TutorialTotalData[(ETutorialType)tutorialType].Add(tutorialSaveData.TutorialId, tutorialSaveData);
					TutorialSaveDataMap.Add(tutorialSaveData.TutorialId, tutorialSaveData);
				}
			}
		}
	}

	public void UpdateUnlockTutorials(TutorialInfo tutorialInfo)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		TutorialSaveData tutorialSaveData = new TutorialSaveData();
		tutorialSaveData.TimeStamp = (int)tutorialInfo.CreateTime;
		tutorialSaveData.TutorialId = tutorialInfo.Id;
		tutorialSaveData.HasRedDot = !tutorialInfo.GetAward;
		GuideTutorial value = tutorialSaveData.TutorialData.Value;
		int tutorialType = value.TutorialType;
		if (Enum.IsDefined(typeof(ETutorialType), tutorialType) && !TutorialTotalData[(ETutorialType)tutorialType].ContainsKey(tutorialSaveData.TutorialId))
		{
			TutorialTotalData[(ETutorialType)tutorialType].Add(tutorialSaveData.TutorialId, tutorialSaveData);
			TutorialTotalData[ETutorialType.All].Add(tutorialSaveData.TutorialId, tutorialSaveData);
			TutorialSaveDataMap.Add(tutorialSaveData.TutorialId, tutorialSaveData);
			InvokeUpdateTutorials();
			InvokeTutorialRedDot(tutorialSaveData);
		}
	}

	public List<TutorialItemData> GetUnlockedTutorialDataByType(ETutorialType tType, EExclusiveTutorialType exclusiveType = EExclusiveTutorialType.None)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, TutorialSaveData> dictionary = TutorialTotalData[tType];
		List<TutorialItemData> list = new List<TutorialItemData>();
		foreach (TutorialSaveData value3 in dictionary.Values)
		{
			if (value3.IsExcludedFromWiki)
			{
				continue;
			}
			Nullable tutorialData = value3.TutorialData;
			int? num;
			GuideTutorial val;
			if (!tutorialData.HasValue)
			{
				num = null;
			}
			else
			{
				val = tutorialData.GetValueOrDefault();
				num = val.ExclusiveType;
			}
			if (num == (int?)exclusiveType)
			{
				TutorialItemData tutorialItemData = new TutorialItemData
				{
					IsTypeTitle = false
				};
				val = value3.TutorialData.Value;
				tutorialItemData.TextId = val.GroupName;
				tutorialItemData.SavedData = value3;
				tutorialItemData.OwnerType = tType;
				TutorialItemData item = tutorialItemData;
				if (value3.HasRedDot)
				{
					InvokeTutorialRedDot(value3);
				}
				list.Add(item);
			}
		}
		list.Sort((TutorialItemData d1, TutorialItemData d2) =>
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			if (d1.SavedData.HasRedDot && !d2.SavedData.HasRedDot)
			{
				return -1;
			}
			if (!d1.SavedData.HasRedDot && d2.SavedData.HasRedDot)
			{
				return 1;
			}
			if (d1.SavedData.HasRedDot && d2.SavedData.HasRedDot)
			{
				return d2.SavedData.TimeStamp - d1.SavedData.TimeStamp;
			}
			if (tType == ETutorialType.All)
			{
				return d2.SavedData.TimeStamp - d1.SavedData.TimeStamp;
			}
			GuideTutorial value = d1.SavedData.TutorialData.Value;
			GuideTutorial value2 = d2.SavedData.TutorialData.Value;
			if (d1.SavedData.TimeStamp != d2.SavedData.TimeStamp)
			{
				return d1.SavedData.TimeStamp - d2.SavedData.TimeStamp;
			}
			return (value.TutorialOrder != value2.TutorialOrder) ? (value.TutorialOrder - value2.TutorialOrder) : (value.Id - value2.Id);
		});
		bool flag = tType != ETutorialType.All;
		bool flag2 = exclusiveType != EExclusiveTutorialType.None;
		if (flag | flag2)
		{
			return list;
		}
		int val2 = list.Count;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (!list[num2].SavedData.HasRedDot)
			{
				val2 = num2 + TutorialUtils.MaxLatestTutorial.Value;
				break;
			}
		}
		return list.GetRange(0, Math.Min(val2, list.Count));
	}

	public void RemoveRedDotTutorialId(int tutorialId)
	{
		if (TutorialSaveDataMap.ContainsKey(tutorialId))
		{
			TutorialSaveData tutorialSaveData = TutorialSaveDataMap[tutorialId];
			tutorialSaveData.HasRedDot = false;
			InvokeTutorialRedDot(tutorialSaveData);
		}
	}

	public bool RedDotCheckIsNewTutorial(int tutorialId)
	{
		if (TutorialSaveDataMap.TryGetValue(tutorialId, out TutorialSaveData value))
		{
			return value.HasRedDot;
		}
		return false;
	}

	public void InvokeUpdateTutorials()
	{
		EventSystem.Instance.Emit(EEventName.OnTutorialUpdate);
	}

	public void InvokeTutorialRedDot(TutorialSaveData? saveData = null)
	{
		int p = saveData?.TutorialId ?? 0;
		EventSystem.Instance.Emit(EEventName.RedDotNewTutorial, p);
		if (saveData != null)
		{
			EventSystem.Instance.Emit(EEventName.RedDotNewTutorialType, ETutorialType.All);
		}
	}

	public bool RedDotCheckIsNewTutorialType(ETutorialType tType)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!TutorialTotalData.ContainsKey(tType))
		{
			return false;
		}
		foreach (TutorialSaveData value in TutorialTotalData[tType].Values)
		{
			Nullable tutorialData = value.TutorialData;
			int? num;
			if (!tutorialData.HasValue)
			{
				num = null;
			}
			else
			{
				GuideTutorial valueOrDefault = tutorialData.GetValueOrDefault();
				num = valueOrDefault.ExclusiveType;
			}
			if (num == (int?)CurrentExclusiveType && value.HasRedDot && !value.IsExcludedFromWiki)
			{
				return true;
			}
		}
		return false;
	}

	public (List<TutorialItemData> ItemData, bool HasTutorial) MakeSearchList(string searchText, ETutorialType? currentType, EExclusiveTutorialType exclusiveType = EExclusiveTutorialType.None)
	{
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		Regex regex = null;
		List<TutorialItemData> list = new List<TutorialItemData>();
		try
		{
			regex = new Regex(searchText, RegexOptions.IgnoreCase);
		}
		catch
		{
			return (ItemData: list, HasTutorial: false);
		}
		bool item = false;
		List<ETutorialType> list2 = new List<ETutorialType>();
		if (currentType.HasValue && TutorialTotalData.ContainsKey(currentType.Value))
		{
			list2.Add(currentType.Value);
		}
		foreach (ETutorialType key in TutorialTotalData.Keys)
		{
			if (!currentType.HasValue || key != currentType.Value)
			{
				list2.Add(key);
			}
		}
		foreach (ETutorialType item3 in list2)
		{
			if (item3 == ETutorialType.All)
			{
				continue;
			}
			List<TutorialItemData> list3 = new List<TutorialItemData>();
			foreach (TutorialSaveData value in TutorialTotalData[item3].Values)
			{
				if (value.IsExcludedFromWiki)
				{
					continue;
				}
				Nullable tutorialData = value.TutorialData;
				int? num;
				GuideTutorial val;
				if (!tutorialData.HasValue)
				{
					num = null;
				}
				else
				{
					val = tutorialData.GetValueOrDefault();
					num = val.ExclusiveType;
				}
				if (num == (int?)exclusiveType)
				{
					string tutorialTitle = value.GetTutorialTitle();
					if (regex.Match(tutorialTitle).Success)
					{
						TutorialItemData tutorialItemData = new TutorialItemData
						{
							IsTypeTitle = false
						};
						val = value.TutorialData.Value;
						tutorialItemData.TextId = val.GroupName;
						tutorialItemData.SavedData = value;
						tutorialItemData.Text = tutorialTitle.Replace(searchText, TutorialUtils.AddSearchHighlight(searchText));
						TutorialItemData item2 = tutorialItemData;
						item = true;
						list3.Add(item2);
					}
				}
			}
			if (currentType == ETutorialType.All)
			{
				list.AddRange(list3);
			}
			else if (list3.Count > 0)
			{
				list.Add(new TutorialItemData
				{
					IsTypeTitle = true,
					TextId = TutorialUtils.GetTutorialTypeTxt(item3)
				});
				list.AddRange(list3);
			}
		}
		return (ItemData: list, HasTutorial: item);
	}

	public TutorialSaveData? GetSavedDataById(int tId)
	{
		if (TutorialSaveDataMap.TryGetValue(tId, out TutorialSaveData value))
		{
			return value;
		}
		return null;
	}

	public static TutorialModel GetOrCreateInstance()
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
		_Instance = new TutorialModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TutorialModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
