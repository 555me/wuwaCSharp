using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public static class SolarSchoolQuestTreeBuilder
{
	public static List<SolarSchoolQuestColumnData> Build(int activityId)
	{
		Dictionary<int, List<int>> dictionary = CollectDisplayQuests(activityId);
		if (dictionary.Count == 0)
		{
			return new List<SolarSchoolQuestColumnData>();
		}
		Dictionary<int, int> columnIndexMap = CalcColumnIndex(dictionary);
		List<SolarSchoolQuestColumnData> list = GroupByColumn(columnIndexMap);
		FillLines(list, dictionary, columnIndexMap);
		return list;
	}

	private static Dictionary<int, List<int>> CollectDisplayQuests(int activityId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolQuestData questData = SolarSchoolGamePlayModel.Instance.QuestData;
		Dictionary<int, List<int>> parentMap = new Dictionary<int, List<int>>();
		foreach (SolarSchoolQuest item in SolarSchoolConfig.Instance.GetQuestListByActivityId(activityId))
		{
			SolarSchoolQuest current = item;
			SolarSchoolSingleQuestData? questData2 = questData.GetQuestData(current.Id);
			if (questData2 == null || questData2.IsTree)
			{
				SolarSchoolSingleQuestData? questData3 = questData.GetQuestData(current.Id);
				if (questData3 != null && questData3.IsShowing)
				{
					parentMap[current.Id] = NoLinq.ToList<int>((IEnumerable<int>)current.GetShowParentIdListArray());
				}
			}
		}
		foreach (KeyValuePair<int, List<int>> item2 in parentMap)
		{
			item2.Value.RemoveAll((int parentId) => !parentMap.ContainsKey(parentId));
		}
		return parentMap;
	}

	private static Dictionary<int, int> CalcColumnIndex(Dictionary<int, List<int>> parentMap)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		HashSet<int> resolving = new HashSet<int>();
		foreach (int key in parentMap.Keys)
		{
			ResolveColumnIndex(key, parentMap, dictionary, resolving);
		}
		return dictionary;
	}

	private static int ResolveColumnIndex(int questId, Dictionary<int, List<int>> parentMap, Dictionary<int, int> columnIndexMap, HashSet<int> resolving)
	{
		if (columnIndexMap.TryGetValue(questId, out var value))
		{
			return value;
		}
		if (!resolving.Add(questId))
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 任务树 ParentIdList 成环，该节点按根处理", new ReadOnlySpan<(string, object)>(("questId", (object)questId)));
			columnIndexMap[questId] = 0;
			return 0;
		}
		int num = 0;
		foreach (int item in parentMap[questId])
		{
			int num2 = ResolveColumnIndex(item, parentMap, columnIndexMap, resolving);
			if (num2 + 1 > num)
			{
				num = num2 + 1;
			}
		}
		resolving.Remove(questId);
		columnIndexMap[questId] = num;
		return num;
	}

	private static List<SolarSchoolQuestColumnData> GroupByColumn(Dictionary<int, int> columnIndexMap)
	{
		int num = 0;
		foreach (int value in columnIndexMap.Values)
		{
			if (value > num)
			{
				num = value;
			}
		}
		List<SolarSchoolQuestColumnData> list = new List<SolarSchoolQuestColumnData>(num + 1);
		for (int i = 0; i <= num; i++)
		{
			list.Add(new SolarSchoolQuestColumnData());
		}
		foreach (KeyValuePair<int, int> item in columnIndexMap)
		{
			list[item.Value].ArrowList.Add(new SolarSchoolQuestArrowItemData
			{
				QuestId = item.Key
			});
		}
		foreach (SolarSchoolQuestColumnData item2 in list)
		{
			item2.ArrowList.Sort((SolarSchoolQuestArrowItemData a, SolarSchoolQuestArrowItemData b) =>
			{
				int num2 = GetSort(b.QuestId).CompareTo(GetSort(a.QuestId));
				return (num2 == 0) ? a.QuestId.CompareTo(b.QuestId) : num2;
			});
		}
		return list;
	}

	private static void FillLines(List<SolarSchoolQuestColumnData> columns, Dictionary<int, List<int>> parentMap, Dictionary<int, int> columnIndexMap)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (SolarSchoolQuestColumnData column in columns)
		{
			for (int i = 0; i < column.ArrowList.Count; i++)
			{
				dictionary[column.ArrowList[i].QuestId] = i;
			}
		}
		Dictionary<int, SolarSchoolQuestArrowItemData> dictionary2 = new Dictionary<int, SolarSchoolQuestArrowItemData>();
		foreach (SolarSchoolQuestColumnData column2 in columns)
		{
			foreach (SolarSchoolQuestArrowItemData arrow in column2.ArrowList)
			{
				dictionary2[arrow.QuestId] = arrow;
			}
		}
		foreach (KeyValuePair<int, List<int>> item in parentMap)
		{
			int index = columnIndexMap[item.Key];
			float num = CalcRowOffset(dictionary[item.Key], columns[index].ArrowList.Count);
			foreach (int item2 in item.Value)
			{
				int index2 = columnIndexMap[item2];
				float num2 = CalcRowOffset(dictionary[item2], columns[index2].ArrowList.Count);
				float num3 = num - num2;
				SolarSchoolQuestArrowItemData solarSchoolQuestArrowItemData = dictionary2[item2];
				if (num3 < 0f)
				{
					solarSchoolQuestArrowItemData.HasTopLine = true;
					solarSchoolQuestArrowItemData.Edges.Add(new SolarSchoolQuestEdgeData(item.Key, ESolarSchoolQuestLineMask.Top));
				}
				else if (num3 > 0f)
				{
					solarSchoolQuestArrowItemData.HasBottomLine = true;
					solarSchoolQuestArrowItemData.Edges.Add(new SolarSchoolQuestEdgeData(item.Key, ESolarSchoolQuestLineMask.Bottom));
				}
				else
				{
					solarSchoolQuestArrowItemData.HasMiddleLine = true;
					solarSchoolQuestArrowItemData.Edges.Add(new SolarSchoolQuestEdgeData(item.Key, ESolarSchoolQuestLineMask.Middle));
				}
			}
		}
	}

	private static int GetSort(int questId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable quest = SolarSchoolConfig.Instance.GetQuest(questId);
		if (!quest.HasValue)
		{
			return 0;
		}
		SolarSchoolQuest valueOrDefault = quest.GetValueOrDefault();
		return valueOrDefault.Sort;
	}

	private static float CalcRowOffset(int rowIndex, int rowCount)
	{
		return (float)rowIndex - (float)(rowCount - 1) / 2f;
	}
}
