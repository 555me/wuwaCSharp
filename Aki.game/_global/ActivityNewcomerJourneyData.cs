using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using Google.Protobuf.Collections;

public class ActivityNewcomerJourneyData : ActivityBaseData
{
	private readonly Dictionary<int, NewcomerJourneyChapterData> ChapterDataMap = new Dictionary<int, NewcomerJourneyChapterData>();

	private List<int>? PreviewCharacterList;

	public int ChooseRoleChapterId = -1;

	protected override void PhraseEx(ActivityData data)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		if (data.NewbieAdventureV2Pb == null)
		{
			return;
		}
		ChapterDataMap.Clear();
		foreach (NewbieAdventureV2ChapterPb item in data.NewbieAdventureV2Pb.Chapter)
		{
			NewcomerJourneyChapterData newcomerJourneyChapterData = new NewcomerJourneyChapterData(item.Id);
			List<NewcomerJourneyTaskData> list = (newcomerJourneyChapterData.TaskDataList = new List<NewcomerJourneyTaskData>());
			newcomerJourneyChapterData.ChapterId = item.Id;
			newcomerJourneyChapterData.Data = item;
			ChapterDataMap[item.Id] = newcomerJourneyChapterData;
			Dictionary<int, NewcomerJourneyTaskData> dictionary = new Dictionary<int, NewcomerJourneyTaskData>();
			foreach (ConditionTask item2 in item.Task)
			{
				NewcomerJourneyTaskData newcomerJourneyTaskData = new NewcomerJourneyTaskData(item2.Id);
				newcomerJourneyTaskData.Config = ActivityNewcomerJourneyConfig.Instance.GetTaskById(item2.Id);
				newcomerJourneyTaskData.TaskData = item2;
				newcomerJourneyTaskData.ChapterId = item.Id;
				list.Add(newcomerJourneyTaskData);
				dictionary[item2.Id] = newcomerJourneyTaskData;
			}
			newcomerJourneyChapterData.TaskDataMap = dictionary;
			Nullable chapterById = ActivityNewcomerJourneyConfig.Instance.GetChapterById(item.Id);
			if (chapterById.HasValue)
			{
				AdventureTaskChapterV2 value = chapterById.Value;
				if (value.RolesLength > 0)
				{
					value = chapterById.Value;
					ChooseRoleChapterId = value.Id;
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Id);
	}

	public override bool GetExDataRedPointShowState()
	{
		foreach (int key in ChapterDataMap.Keys)
		{
			if (GetChapterHasReward(key))
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateChapterData(IEnumerable<NewbieAdventureV2ChapterPb> dataList)
	{
		foreach (NewbieAdventureV2ChapterPb data in dataList)
		{
			if (!ChapterDataMap.TryGetValue(data.Id, out NewcomerJourneyChapterData value) || value.TaskDataMap == null)
			{
				continue;
			}
			Dictionary<int, NewcomerJourneyTaskData> taskDataMap = value.TaskDataMap;
			RepeatedField<ConditionTask> task = data.Task;
			if (task == null)
			{
				continue;
			}
			foreach (ConditionTask item in task)
			{
				if (taskDataMap.TryGetValue(item.Id, out var value2))
				{
					value2.TaskData = item;
				}
			}
		}
	}

	public List<int> GetPreviewCharacterList()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCharacterList == null || PreviewCharacterList.Count <= 0)
		{
			PreviewCharacterList = new List<int>();
			Nullable chapterById = ActivityNewcomerJourneyConfig.Instance.GetChapterById(ChooseRoleChapterId);
			if (chapterById.HasValue)
			{
				AdventureTaskChapterV2 value = chapterById.Value;
				if (value.RolesLength > 0)
				{
					value = chapterById.Value;
					int[] rolesArray = value.GetRolesArray();
					foreach (int id in rolesArray)
					{
						Nullable roleById = ActivityNewcomerJourneyConfig.Instance.GetRoleById(id);
						List<int>? previewCharacterList = PreviewCharacterList;
						AdventureRole value2 = roleById.Value;
						previewCharacterList.Add(value2.TrialRoleId);
					}
				}
			}
		}
		return PreviewCharacterList;
	}

	public bool GetCanGetCharacter()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (!ChapterDataMap.TryGetValue(ChooseRoleChapterId, out NewcomerJourneyChapterData value))
		{
			return false;
		}
		int chapterCompleteNum = GetChapterCompleteNum(ChooseRoleChapterId);
		Nullable chapterById = ActivityNewcomerJourneyConfig.Instance.GetChapterById(ChooseRoleChapterId);
		if (chapterById.HasValue)
		{
			AdventureTaskChapterV2 value2 = chapterById.Value;
			if (value2.RewardUnlockCount <= chapterCompleteNum)
			{
				return !value.Data.RewardRoleId;
			}
		}
		return false;
	}

	public bool GetCharacterHasGet()
	{
		if (!ChapterDataMap.TryGetValue(ChooseRoleChapterId, out NewcomerJourneyChapterData value))
		{
			return false;
		}
		return value.Data.RewardRoleId;
	}

	public bool GetChapterCanGetReward(int chapterId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (!ChapterDataMap.TryGetValue(chapterId, out NewcomerJourneyChapterData value))
		{
			return false;
		}
		int chapterCompleteNum = GetChapterCompleteNum(chapterId);
		Nullable chapterById = ActivityNewcomerJourneyConfig.Instance.GetChapterById(chapterId);
		if (chapterById.HasValue)
		{
			AdventureTaskChapterV2 value2 = chapterById.Value;
			if (value2.RewardUnlockCount <= chapterCompleteNum && !value.Data.RewardDrop)
			{
				return !GetChapterIsLock(chapterId);
			}
		}
		return false;
	}

	public bool GetChapterRewardHasGet(int chapterId)
	{
		if (!ChapterDataMap.TryGetValue(chapterId, out NewcomerJourneyChapterData value))
		{
			return false;
		}
		return value.Data.RewardDrop;
	}

	public bool GetChapterHasReward(int chapterId)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		if (!ChapterDataMap.TryGetValue(chapterId, out NewcomerJourneyChapterData _))
		{
			return false;
		}
		if (GetChapterIsLock(chapterId))
		{
			return false;
		}
		if (GetChapterCanGetReward(chapterId))
		{
			return true;
		}
		bool result = false;
		foreach (NewcomerJourneyTaskData chapterTask in GetChapterTaskList(chapterId))
		{
			if ((int)chapterTask.TaskData.Status == 1)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public List<TItem> GetChapterRewardList(int chapterId)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!ChapterDataMap.TryGetValue(chapterId, out NewcomerJourneyChapterData value))
		{
			return new List<TItem>();
		}
		Nullable chapterById = ActivityNewcomerJourneyConfig.Instance.GetChapterById(value.Data.Id);
		AdventureGuideConfig instance = AdventureGuideConfig.Instance;
		AdventureTaskChapterV2 value2 = chapterById.Value;
		Dictionary<int, int> dropShowInfo = instance.GetDropShowInfo(value2.DropId);
		List<TItem> list = new List<TItem>();
		foreach (int key in dropShowInfo.Keys)
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), dropShowInfo[key]);
			list.Add(item);
		}
		return list;
	}

	public List<NewcomerJourneyTaskData> GetChapterTaskList(int chapterId)
	{
		if (!ChapterDataMap.TryGetValue(chapterId, out NewcomerJourneyChapterData value))
		{
			return new List<NewcomerJourneyTaskData>();
		}
		List<NewcomerJourneyTaskData>? taskDataList = value.TaskDataList;
		taskDataList.Sort((NewcomerJourneyTaskData a, NewcomerJourneyTaskData b) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			int num = GetPriority(a.TaskData.Status);
			int num2 = GetPriority(b.TaskData.Status);
			return (num != num2) ? (num - num2) : (a.TaskData.Id - b.TaskData.Id);
		});
		return taskDataList;
		static int GetPriority(ConditionTaskState status)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected I4, but got Unknown
			return (int)status switch
			{
				1 => 0, 
				0 => 1, 
				_ => 2, 
			};
		}
	}

	public List<AdventureTaskChapterV2> GetChapterList()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		List<AdventureTaskChapterV2> list = new List<AdventureTaskChapterV2>();
		foreach (NewcomerJourneyChapterData value in ChapterDataMap.Values)
		{
			list.Add(ActivityNewcomerJourneyConfig.Instance.GetChapterById(value.Data.Id).Value);
		}
		list.Sort((AdventureTaskChapterV2 a, AdventureTaskChapterV2 b) => a.Sort - b.Sort);
		return list;
	}

	public int GetChapterCompleteNum(int chapterId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		if (!ChapterDataMap.TryGetValue(chapterId, out NewcomerJourneyChapterData value) || value.Data.Task == null)
		{
			return 0;
		}
		int num = 0;
		foreach (ConditionTask item in value.Data.Task)
		{
			if ((int)item.Status >= 2)
			{
				num++;
			}
		}
		return num;
	}

	public bool GetChapterTaskAllComplete(int chapterId)
	{
		int chapterCompleteNum = GetChapterCompleteNum(chapterId);
		if (ChapterDataMap.TryGetValue(chapterId, out NewcomerJourneyChapterData value) && value.Data.Task.Count <= chapterCompleteNum)
		{
			return !GetChapterIsLock(chapterId);
		}
		return false;
	}

	public bool GetChapterIsLock(int chapterId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		Nullable chapterById = ActivityNewcomerJourneyConfig.Instance.GetChapterById(chapterId);
		if (!chapterById.HasValue)
		{
			return true;
		}
		AdventureTaskChapterV2 value = chapterById.Value;
		if (value.Sort == 1)
		{
			return false;
		}
		Nullable val = null;
		foreach (NewcomerJourneyChapterData value2 in ChapterDataMap.Values)
		{
			Nullable chapterById2 = ActivityNewcomerJourneyConfig.Instance.GetChapterById(value2.Data.Id);
			if (chapterById2.HasValue)
			{
				value = chapterById2.Value;
				int sort = value.Sort;
				value = chapterById.Value;
				if (sort == value.Sort - 1)
				{
					val = chapterById2;
					break;
				}
			}
		}
		if (!val.HasValue)
		{
			return true;
		}
		value = val.Value;
		int chapterCompleteNum = GetChapterCompleteNum(value.Id);
		value = chapterById.Value;
		return chapterCompleteNum < value.LevelUnlockCount;
	}

	public int GetLastUnLockChapterIndex()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<AdventureTaskChapterV2> chapterList = GetChapterList();
		if (chapterList == null)
		{
			return -1;
		}
		int num = 1;
		foreach (AdventureTaskChapterV2 item in chapterList)
		{
			AdventureTaskChapterV2 current = item;
			if (!GetChapterIsLock(current.Id) && num < current.Sort)
			{
				num = current.Sort;
			}
		}
		return num;
	}

	protected override bool GetExDataFinishShowState()
	{
		bool flag = true;
		foreach (int key in ChapterDataMap.Keys)
		{
			if (!GetChapterRewardHasGet(key) || !GetChapterTaskAllComplete(key))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return GetCharacterHasGet();
		}
		return false;
	}
}
