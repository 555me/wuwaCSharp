using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

[Config(0)]
public class DiceGamePointConfig : ConfigBase
{
	private static DiceGamePointConfig? _Instance;

	public static DiceGamePointConfig Instance => _Instance;

	public IReadOnlyList<DiceGamePointGroupName>? GetPointGroups()
	{
		return ConfigDiceGamePointGroupNameAll.GetConfigList(true);
	}

	public IReadOnlyList<DiceGamePointScore>? GetPointScores(int pointsType)
	{
		return ConfigDiceGamePointScoreByPointsType.GetConfigList(pointsType, true);
	}

	internal IReadOnlyList<DiceGamePointGroupData> GetCollectGroups(int activityId)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGamePointGroupData> list = new List<DiceGamePointGroupData>();
		if (activityId <= 0)
		{
			return list;
		}
		IReadOnlyList<DiceGamePointGroupName> pointGroups = GetPointGroups();
		if (pointGroups == null)
		{
			return list;
		}
		IReadOnlyList<DiceGameScoreList> configList = ConfigDiceGameScoreListAll.GetConfigList(true);
		if (configList == null)
		{
			return list;
		}
		foreach (DiceGamePointGroupName item in NoLinq.OrderBy<DiceGamePointGroupName, int>((IEnumerable<DiceGamePointGroupName>)pointGroups, (Func<DiceGamePointGroupName, int>)((DiceGamePointGroupName config) => config.Id)))
		{
			DiceGamePointGroupName current = item;
			IReadOnlyList<DiceGamePointScore> pointScores = GetPointScores(current.Id);
			if (pointScores == null)
			{
				continue;
			}
			List<DiceGamePointRowData> list2 = new List<DiceGamePointRowData>();
			foreach (DiceGamePointScore item2 in NoLinq.OrderBy<DiceGamePointScore, int>((IEnumerable<DiceGamePointScore>)pointScores, (Func<DiceGamePointScore, int>)((DiceGamePointScore config) => config.Id)))
			{
				DiceGamePointScore current2 = item2;
				int[] pointsArray = current2.GetPointsArray();
				if (pointsArray != null && pointsArray.Length != 0 && pointsArray.Length <= 6 && !NoLinq.Any<int>((IEnumerable<int>)pointsArray, (Func<int, bool>)((int point) => point < 1 || point > 6)))
				{
					int? score = null;
					if (current2.ShowType == 1)
					{
						score = FindScore(configList, activityId, pointsArray);
					}
					else if (current2.ShowType != 2)
					{
						continue;
					}
					list2.Add(new DiceGamePointRowData(current2.Id, pointsArray, (EDiceGamePointScoreShowType)current2.ShowType, score, current2.PointName ?? string.Empty));
				}
			}
			if (list2.Count > 0)
			{
				list.Add(new DiceGamePointGroupData(current.Id, current.Name ?? string.Empty, current.Desc ?? string.Empty, list2));
			}
		}
		return list;
	}

	internal IReadOnlyList<DiceGameRuleGroup> GetRuleGroups(IReadOnlyList<DiceGameLegalGrab> rules, int coreBadgeId, IReadOnlyDictionary<int, int> tablePoints)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGameRuleGroup> list = new List<DiceGameRuleGroup>();
		if (rules.Count == 0)
		{
			return list;
		}
		IReadOnlyList<DiceGamePointGroupType> configList = ConfigDiceGamePointGroupTypeAll.GetConfigList(true);
		if (configList == null)
		{
			return list;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (DiceGameLegalGrab rule in rules)
		{
			string ruleKey = GetRuleKey((IReadOnlyList<int>)rule.PointList);
			if (!dictionary.TryAdd(ruleKey, rule.Score) && dictionary[ruleKey] != rule.Score)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame][Rules] conflicting server scores Points=" + ruleKey, default(ReadOnlySpan<(string, object)>));
			}
		}
		List<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)> list2 = new List<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)>();
		foreach (DiceGamePointGroupType item2 in NoLinq.OrderBy<DiceGamePointGroupType, int>((IEnumerable<DiceGamePointGroupType>)configList, (Func<DiceGamePointGroupType, int>)((DiceGamePointGroupType row) => row.Id)))
		{
			DiceGamePointGroupType current2 = item2;
			int[] specificCoreBadgeEquippedArray = current2.GetSpecificCoreBadgeEquippedArray();
			if (specificCoreBadgeEquippedArray.Length != 0 && !NoLinq.Contains<int>(specificCoreBadgeEquippedArray, coreBadgeId))
			{
				continue;
			}
			int[] pointsArray = current2.GetPointsArray();
			string ruleKey2 = GetRuleKey(pointsArray);
			if (dictionary.TryGetValue(ruleKey2, out var value))
			{
				if (!Enum.IsDefined((EDiceGameRuleShowType)current2.ShowType))
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][Rules] unsupported display type ConfigId={current2.Id} ShowType={current2.ShowType}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					bool item = IsRuleAvailable(pointsArray, tablePoints);
					list2.Add((current2, pointsArray, value, item));
				}
			}
		}
		foreach (Group<int, (DiceGamePointGroupType, IReadOnlyList<int>, int, bool)> item3 in NoLinq.GroupBy<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool), int>((IEnumerable<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)>)list2, (Func<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool), int>)(((DiceGamePointGroupType Config, IReadOnlyList<int> Points, int Score, bool Available) row) => row.Config.PointsType)))
		{
			List<DiceGameRuleDisplay> list3 = new List<DiceGameRuleDisplay>();
			foreach (Group<int, (DiceGamePointGroupType, IReadOnlyList<int>, int, bool)> item4 in NoLinq.GroupBy<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool), int>((IEnumerable<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)>)item3, (Func<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool), int>)(((DiceGamePointGroupType Config, IReadOnlyList<int> Points, int Score, bool Available) row) => row.Config.CombineID)))
			{
				(DiceGamePointGroupType, IReadOnlyList<int>, int, bool) tuple = item4[0];
				bool available = NoLinq.Any<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)>((IEnumerable<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)>)item4, (Func<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool), bool>)(((DiceGamePointGroupType Config, IReadOnlyList<int> Points, int Score, bool Available) row) => row.Available));
				list3.Add(new DiceGameRuleDisplay(tuple.Item2, tuple.Item3, available, (EDiceGameRuleShowType)tuple.Item1.ShowType, tuple.Item1.DicePointName ?? string.Empty, tuple.Item1.PointName ?? string.Empty));
			}
			int key = item3.Key;
			(DiceGamePointGroupType, IReadOnlyList<int>, int, bool) tuple2 = item3[0];
			list.Add(new DiceGameRuleGroup(key, tuple2.Item1.PointsName ?? string.Empty, list3));
		}
		return list;
	}

	private string GetRuleKey(IReadOnlyList<int> points)
	{
		return string.Join(",", NoLinq.OrderBy<int, int>((IEnumerable<int>)points, (Func<int, int>)((int point) => point)));
	}

	private bool IsRuleAvailable(IReadOnlyList<int> points, IReadOnlyDictionary<int, int> tablePoints)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int point in points)
		{
			dictionary.TryGetValue(point, out var value);
			dictionary[point] = value + 1;
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (!tablePoints.TryGetValue(item.Key, out var value2) || value2 < item.Value)
			{
				return false;
			}
		}
		return true;
	}

	private int? FindScore(IReadOnlyList<DiceGameScoreList> configs, int activityId, IReadOnlyList<int> points)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		int[] array = new int[6];
		foreach (int point in points)
		{
			array[point - 1]++;
		}
		int? result = null;
		foreach (DiceGameScoreList config in configs)
		{
			DiceGameScoreList current2 = config;
			if (!NoLinq.Contains<int>(current2.GetActivityIdListArray(), activityId) || current2.PointListLength != points.Count)
			{
				continue;
			}
			int[] array2 = (int[])array.Clone();
			bool flag = true;
			for (int i = 0; i < current2.PointListLength; i++)
			{
				int num = current2.PointList(i);
				if (num < 1 || num > 6)
				{
					flag = false;
					break;
				}
				array2[num - 1]--;
				if (array2[num - 1] < 0)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				if (result.HasValue && result.Value != current2.Score)
				{
					return null;
				}
				result = current2.Score;
			}
		}
		return result;
	}

	public static DiceGamePointConfig GetOrCreateInstance()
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
		_Instance = new DiceGamePointConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DiceGamePointConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
