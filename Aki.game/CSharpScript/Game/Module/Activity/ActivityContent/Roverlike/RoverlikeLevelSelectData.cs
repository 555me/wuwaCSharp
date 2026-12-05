using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeLevelSelectData
{
	public int ActivityId;

	public int LastSelectedInstId;

	public bool LastEnterPassed = true;

	public int SelectedLootId;

	public int SelectedLootLv;

	private readonly Dictionary<int, RoverRogueInsEntry> EntryById = new Dictionary<int, RoverRogueInsEntry>();

	private readonly Dictionary<int, int> SelectedRoleTypeByInst = new Dictionary<int, int>();

	public int GetSelectedRoleTypeId(int instId)
	{
		if (!SelectedRoleTypeByInst.TryGetValue(instId, out var value))
		{
			return 0;
		}
		return value;
	}

	public void SetSelectedRoleTypeId(int instId, int roleTypeId)
	{
		if (instId > 0)
		{
			SelectedRoleTypeByInst[instId] = roleTypeId;
		}
	}

	public void Reset()
	{
		LastSelectedInstId = 0;
		EntryById.Clear();
		SelectedRoleTypeByInst.Clear();
	}

	public void PhraseEx(int activityId, RoverRogueActivityData roverData)
	{
		ActivityId = activityId;
		RoverRogueHistoryInsInfo historyInsInfo = roverData.HistoryInsInfo;
		LastSelectedInstId = ((historyInsInfo != null) ? historyInsInfo.CurInsId : 0);
		UpdateEntries((IReadOnlyList<RoverRogueInsEntry>)roverData.InsInfoList);
	}

	public void UpdateEntries(IReadOnlyList<RoverRogueInsEntry> entries)
	{
		if (entries.Count <= 0)
		{
			return;
		}
		foreach (RoverRogueInsEntry entry in entries)
		{
			EntryById[entry.InstId] = entry;
		}
		EventSystem.Instance.Emit(EEventName.RoverlikeLevelInfoUpdate);
	}

	public bool IsUnlocked(int instId)
	{
		if (EntryById.TryGetValue(instId, out RoverRogueInsEntry value))
		{
			return value.Unlocked;
		}
		return false;
	}

	public List<int> GetUnlockedInsIdList()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, RoverRogueInsEntry> item in EntryById)
		{
			if (item.Value.Unlocked)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public bool IsPassed(int instId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (EntryById.TryGetValue(instId, out RoverRogueInsEntry value))
		{
			return IsGradePassed(value.BestGrade);
		}
		return IsGradePassed(null);
	}

	public List<RoverlikeLevelSelectItemData> GetItemDataList()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		List<RoverlikeLevelSelectItemData> list = new List<RoverlikeLevelSelectItemData>();
		foreach (RoverRogueIns sortedConfig in GetSortedConfigs())
		{
			RoverRogueIns current = sortedConfig;
			list.Add(BuildItemData(current.InstId));
		}
		return list;
	}

	public RoverlikeLevelSelectItemData? GetItemData(int instId)
	{
		if (!RoverlikeConfig.Instance.GetInsConfig(instId).HasValue)
		{
			return null;
		}
		return BuildItemData(instId);
	}

	public int GetDefaultSelectInstId()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		List<RoverRogueIns> sortedConfigs = GetSortedConfigs();
		if (sortedConfigs.Count == 0)
		{
			return 0;
		}
		if (!LastEnterPassed && LastSelectedInstId > 0 && IsUnlocked(LastSelectedInstId))
		{
			return LastSelectedInstId;
		}
		int num = 0;
		foreach (RoverRogueIns item in sortedConfigs)
		{
			RoverRogueIns current = item;
			if (IsUnlocked(current.InstId))
			{
				num = current.InstId;
			}
		}
		if (num <= 0)
		{
			RoverRogueIns val = sortedConfigs[0];
			return val.InstId;
		}
		return num;
	}

	public int GetMaxLevelSortId()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<RoverRogueIns> sortedConfigs = GetSortedConfigs();
		if (sortedConfigs.Count == 0)
		{
			return 0;
		}
		RoverRogueIns val = sortedConfigs[sortedConfigs.Count - 1];
		return val.SortId;
	}

	private RoverlikeLevelSelectItemData BuildItemData(int instId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = EntryById.TryGetValue(instId, out RoverRogueInsEntry value);
		return new RoverlikeLevelSelectItemData
		{
			InstId = instId,
			Unlocked = (flag && value.Unlocked),
			Passed = IsGradePassed(flag ? new Nullable(value.BestGrade) : ((Nullable)null))
		};
	}

	private List<RoverRogueIns> GetSortedConfigs()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		List<RoverRogueIns> list = new List<RoverRogueIns>();
		foreach (RoverRogueIns item in RoverlikeConfig.Instance.GetInsConfigList() ?? new List<RoverRogueIns>())
		{
			RoverRogueIns current = item;
			if (ActivityId <= 0 || current.ActivityId == ActivityId)
			{
				list.Add(current);
			}
		}
		list.Sort((RoverRogueIns a, RoverRogueIns b) => a.SortId - b.SortId);
		return list;
	}

	private bool IsGradePassed(Nullable grade)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (!grade.HasValue)
		{
			return false;
		}
		return (int)grade.Value > 0;
	}
}
