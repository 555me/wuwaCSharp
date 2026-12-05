using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolActivityData : ActivityBaseData
{
	private enum ESolarSchoolStorageKey
	{
		StartBtnClicked = 1
	}

	private readonly Dictionary<SolarSchoolTaskType, Dictionary<int, ConditionTask>> AllTaskMap = new Dictionary<SolarSchoolTaskType, Dictionary<int, ConditionTask>>();

	private readonly Dictionary<SolarSchoolGalleryType, Dictionary<int, SolarSchoolGalleryData>> GalleryDataMap = new Dictionary<SolarSchoolGalleryType, Dictionary<int, SolarSchoolGalleryData>>();

	private readonly Dictionary<int, SolarSchoolSavePreviewPb> SavePreviewMap = new Dictionary<int, SolarSchoolSavePreviewPb>();

	private SolarSchoolRedDotLocalData RedDotData = new SolarSchoolRedDotLocalData();

	public bool IsUnlockGallery;

	public bool IsGetLimitTaskProgressReward;

	protected override void PhraseEx(ActivityData data)
	{
		if (data.SolarSchoolActivityPb != null)
		{
			RedDotData = SolarSchoolUtils.LoadRedDotData(Id);
			PhraseTaskInfo(data);
			PhraseGalleryInfo(data);
			PhraseSavePreview(data);
			IsUnlockGallery = data.SolarSchoolActivityPb.GalleryEntryUnlocked;
			IsGetLimitTaskProgressReward = data.SolarSchoolActivityPb.LimitTaskProgressRewarded;
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
			EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Id);
		}
	}

	private void PhraseSavePreview(ActivityData data)
	{
		SavePreviewMap.Clear();
		if (data.SolarSchoolActivityPb.SavePreview == null)
		{
			return;
		}
		foreach (SolarSchoolSavePreviewPb item in data.SolarSchoolActivityPb.SavePreview)
		{
			SavePreviewMap[item.SlotId] = item;
		}
	}

	public SolarSchoolSavePreviewPb? GetSavePreview(int slotId)
	{
		if (!SavePreviewMap.TryGetValue(slotId, out SolarSchoolSavePreviewPb value))
		{
			return null;
		}
		return value;
	}

	public void UpdateSavePreview(SolarSchoolSavePreviewPb preview)
	{
		SavePreviewMap[preview.SlotId] = preview;
	}

	private void PhraseGalleryInfo(ActivityData data)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (data.SolarSchoolActivityPb.Gallery == null)
		{
			return;
		}
		GalleryDataMap.Clear();
		foreach (SolarSchoolGallery config in ConfigSolarSchoolGalleryAll.GetConfigList(true))
		{
			SolarSchoolGallery current = config;
			SolarSchoolGalleryType type = (SolarSchoolGalleryType)current.Type;
			if (!GalleryDataMap.ContainsKey(type))
			{
				GalleryDataMap.Add(type, new Dictionary<int, SolarSchoolGalleryData>());
			}
			SolarSchoolGalleryData solarSchoolGalleryData = new SolarSchoolGalleryData();
			solarSchoolGalleryData.Config = current;
			GalleryDataMap[type].Add(current.Id, solarSchoolGalleryData);
		}
		foreach (SolarSchoolGalleryPb item in data.SolarSchoolActivityPb.Gallery)
		{
			SolarSchoolGalleryData solarSchoolGalleryData2 = FindGalleryData(item.Id);
			if (solarSchoolGalleryData2 != null)
			{
				solarSchoolGalleryData2.IsUnlock = true;
				solarSchoolGalleryData2.IsGetReward = item.IsReward;
			}
		}
	}

	private SolarSchoolGalleryData? FindGalleryData(int galleryId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSolarSchoolGalleryById.GetConfig(galleryId, true);
		if (config.HasValue)
		{
			Dictionary<SolarSchoolGalleryType, Dictionary<int, SolarSchoolGalleryData>> galleryDataMap = GalleryDataMap;
			SolarSchoolGallery value = config.Value;
			if (galleryDataMap.TryGetValue((SolarSchoolGalleryType)value.Type, out Dictionary<int, SolarSchoolGalleryData> value2) && value2.TryGetValue(galleryId, out var value3))
			{
				return value3;
			}
		}
		Log.Instance.Warn((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 图鉴 id 本地无配置，已跳过", new ReadOnlySpan<(string, object)>(("galleryId", (object)galleryId)));
		return null;
	}

	private bool IsTaskConfigExist(int taskId)
	{
		if (ConfigSolarSchoolTaskById.GetConfig(taskId, true).HasValue)
		{
			return true;
		}
		Log.Instance.Warn((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 任务 id 本地无配置，已跳过", new ReadOnlySpan<(string, object)>(("taskId", (object)taskId)));
		return false;
	}

	private Dictionary<int, ConditionTask> GetOrCreateTaskMap(SolarSchoolTaskType taskType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (!AllTaskMap.TryGetValue(taskType, out Dictionary<int, ConditionTask> value))
		{
			value = new Dictionary<int, ConditionTask>();
			AllTaskMap.Add(taskType, value);
		}
		return value;
	}

	public void UpdateTaskInfo(IEnumerable<SolarSchoolTaskTypePb> taskList)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		foreach (SolarSchoolTaskTypePb task in taskList)
		{
			Dictionary<int, ConditionTask> orCreateTaskMap = GetOrCreateTaskMap(task.TaskType);
			foreach (ConditionTask item in task.Task)
			{
				if (IsTaskConfigExist(item.Id))
				{
					orCreateTaskMap[item.Id] = item;
				}
			}
		}
	}

	public void UpdateGalleryInfo(IEnumerable<SolarSchoolGalleryPb> galleryList)
	{
		foreach (SolarSchoolGalleryPb gallery in galleryList)
		{
			SolarSchoolGalleryData solarSchoolGalleryData = FindGalleryData(gallery.Id);
			if (solarSchoolGalleryData != null)
			{
				solarSchoolGalleryData.IsGetReward = gallery.IsReward;
				solarSchoolGalleryData.IsUnlock = true;
			}
		}
	}

	private void PhraseTaskInfo(ActivityData data)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (data.SolarSchoolActivityPb.TaskType == null)
		{
			return;
		}
		AllTaskMap.Clear();
		foreach (SolarSchoolTaskTypePb item in data.SolarSchoolActivityPb.TaskType)
		{
			Dictionary<int, ConditionTask> orCreateTaskMap = GetOrCreateTaskMap(item.TaskType);
			foreach (ConditionTask item2 in item.Task)
			{
				if (IsTaskConfigExist(item2.Id))
				{
					orCreateTaskMap.Add(item2.Id, item2);
				}
			}
		}
	}

	private int GetStatusPriority(ConditionTaskState status)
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

	public List<ConditionTask> GetTaskList(SolarSchoolTaskType taskType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!AllTaskMap.TryGetValue(taskType, out Dictionary<int, ConditionTask> value))
		{
			return new List<ConditionTask>();
		}
		List<ConditionTask> list = new List<ConditionTask>(value.Values);
		list.Sort((ConditionTask a, ConditionTask b) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			int statusPriority = GetStatusPriority(a.Status);
			int statusPriority2 = GetStatusPriority(b.Status);
			return (statusPriority != statusPriority2) ? (statusPriority - statusPriority2) : (a.Id - b.Id);
		});
		return list;
	}

	public List<ConditionTask> GetTaskListBySortId(SolarSchoolTaskType taskType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (!AllTaskMap.TryGetValue(taskType, out Dictionary<int, ConditionTask> value))
		{
			return new List<ConditionTask>();
		}
		List<ConditionTask> list = new List<ConditionTask>(value.Values);
		list.Sort((ConditionTask a, ConditionTask b) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int statusPriority = GetStatusPriority(a.Status);
			int statusPriority2 = GetStatusPriority(b.Status);
			if (statusPriority != statusPriority2)
			{
				return statusPriority - statusPriority2;
			}
			SolarSchoolTask value2 = ConfigSolarSchoolTaskById.GetConfig(a.Id, true).Value;
			int sortId = value2.SortId;
			value2 = ConfigSolarSchoolTaskById.GetConfig(b.Id, true).Value;
			int sortId2 = value2.SortId;
			return (sortId != sortId2) ? (sortId - sortId2) : (a.Id - b.Id);
		});
		return list;
	}

	public int GetTaskFinishNum(SolarSchoolTaskType taskType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		if (!AllTaskMap.TryGetValue(taskType, out Dictionary<int, ConditionTask> value))
		{
			return 0;
		}
		int num = 0;
		foreach (ConditionTask value2 in value.Values)
		{
			if ((int)value2.Status >= 1)
			{
				num++;
			}
		}
		return num;
	}

	public List<SolarSchoolGalleryData> GetGalleryDataList(SolarSchoolGalleryType galleryType)
	{
		if (!GalleryDataMap.TryGetValue(galleryType, out Dictionary<int, SolarSchoolGalleryData> value))
		{
			return new List<SolarSchoolGalleryData>();
		}
		List<SolarSchoolGalleryData> list = new List<SolarSchoolGalleryData>(value.Values);
		list.Sort((SolarSchoolGalleryData a, SolarSchoolGalleryData b) => a.Config.SortId - b.Config.SortId);
		return list;
	}

	public List<SolarSchoolGalleryData> GetUnLockGalleryDataList(SolarSchoolGalleryType galleryType)
	{
		if (!GalleryDataMap.TryGetValue(galleryType, out Dictionary<int, SolarSchoolGalleryData> value))
		{
			return new List<SolarSchoolGalleryData>();
		}
		List<SolarSchoolGalleryData> list = new List<SolarSchoolGalleryData>();
		foreach (SolarSchoolGalleryData value2 in value.Values)
		{
			if (value2.IsUnlock)
			{
				list.Add(value2);
			}
		}
		list.Sort((SolarSchoolGalleryData a, SolarSchoolGalleryData b) => a.Config.SortId - b.Config.SortId);
		return list;
	}

	public string GetAllGalleryNumText()
	{
		int num = 0;
		int num2 = 0;
		foreach (Dictionary<int, SolarSchoolGalleryData> value in GalleryDataMap.Values)
		{
			num += value.Values.Count;
			foreach (SolarSchoolGalleryData value2 in value.Values)
			{
				if (value2.IsUnlock)
				{
					num2++;
				}
			}
		}
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("SolarSchoolRewardCounting", (string)null), new string[2]
		{
			num2.ToString(),
			num.ToString()
		});
	}

	public string GetAllGalleryNumTextByType(SolarSchoolGalleryType galleryType)
	{
		GalleryDataMap.TryGetValue(galleryType, out Dictionary<int, SolarSchoolGalleryData> value);
		int num = value?.Values.Count ?? 0;
		int num2 = 0;
		if (value != null)
		{
			foreach (SolarSchoolGalleryData value2 in value.Values)
			{
				if (value2.IsUnlock)
				{
					num2++;
				}
			}
		}
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("SolarSchoolRewardCounting", (string)null), new string[2]
		{
			num2.ToString(),
			num.ToString()
		});
	}

	public bool IsEndingUnlocked(int endingId)
	{
		if (!GalleryDataMap.TryGetValue(SolarSchoolGalleryType.Ending, out Dictionary<int, SolarSchoolGalleryData> value))
		{
			return false;
		}
		foreach (SolarSchoolGalleryData value2 in value.Values)
		{
			if (value2.Config.Param == endingId)
			{
				return value2.IsUnlock;
			}
		}
		return false;
	}

	public int GetGalleryTotalNumByType(SolarSchoolGalleryType galleryType)
	{
		GalleryDataMap.TryGetValue(galleryType, out Dictionary<int, SolarSchoolGalleryData> value);
		return value?.Count ?? 0;
	}

	public int GetGalleryUnlockNumByType(SolarSchoolGalleryType galleryType)
	{
		GalleryDataMap.TryGetValue(galleryType, out Dictionary<int, SolarSchoolGalleryData> value);
		if (value == null)
		{
			return 0;
		}
		int num = 0;
		foreach (SolarSchoolGalleryData value2 in value.Values)
		{
			if (value2.IsUnlock)
			{
				num++;
			}
		}
		return num;
	}

	public bool GetStartBtnRedDotState()
	{
		if (IsUnLock())
		{
			return !IsStartBtnClicked();
		}
		return false;
	}

	public void ClearStartBtnRedDot()
	{
		if (!IsStartBtnClicked())
		{
			ActivityModel.Instance.SaveActivityDataByKey(Id, 1, 1);
		}
	}

	private bool IsStartBtnClicked()
	{
		return ActivityModel.Instance.GetActivityCacheDataByKey(Id, 0, 1) != 0;
	}

	public bool GetFirstOpenRedDotState()
	{
		return GetIfFirstOpen();
	}

	public void ClearFirstOpenRedDot()
	{
		if (GetIfFirstOpen())
		{
			ActivityController.Instance.RequestReadActivity(this);
		}
	}

	public bool GetGoEntranceRedDotState()
	{
		if (IsUnLock())
		{
			return !RedDotData.GoEntranceRedDotConsumed;
		}
		return false;
	}

	public void ClearGoEntranceRedDot()
	{
		if (GetGoEntranceRedDotState())
		{
			RedDotData.GoEntranceRedDotConsumed = true;
			SolarSchoolUtils.SaveRedDotData(Id, RedDotData);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return true;
	}

	public bool IsGalleryViewed(int galleryId)
	{
		return RedDotData.ViewedGalleryIds.Contains(galleryId);
	}

	public void SetGalleryViewed(int galleryId)
	{
		if (RedDotData.ViewedGalleryIds.Add(galleryId))
		{
			SolarSchoolUtils.SaveRedDotData(Id, RedDotData);
			EventSystem.Instance.Emit(EEventName.SolarSchoolGalleryViewedUpdate);
		}
	}

	public bool IsGalleryTabAcked(int galleryId)
	{
		return RedDotData.TabAckedGalleryIds.Contains(galleryId);
	}

	public bool AckGalleryTab(SolarSchoolGalleryType galleryType)
	{
		if (!GalleryDataMap.TryGetValue(galleryType, out Dictionary<int, SolarSchoolGalleryData> value))
		{
			return false;
		}
		bool flag = false;
		foreach (SolarSchoolGalleryData value2 in value.Values)
		{
			if (value2.IsUnlock && RedDotData.TabAckedGalleryIds.Add(value2.Config.Id))
			{
				flag = true;
			}
		}
		if (flag)
		{
			SolarSchoolUtils.SaveRedDotData(Id, RedDotData);
			EmitGalleryRedDotChanged();
		}
		return flag;
	}

	public bool HasUnackedGalleryItem(SolarSchoolGalleryType galleryType)
	{
		if (!GalleryDataMap.TryGetValue(galleryType, out Dictionary<int, SolarSchoolGalleryData> value))
		{
			return false;
		}
		foreach (SolarSchoolGalleryData value2 in value.Values)
		{
			if (value2.IsUnlock && !IsGalleryTabAcked(value2.Config.Id))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyGalleryRedDot()
	{
		if (!IsUnlockGallery)
		{
			return false;
		}
		if (!GetGalleryHasReward(SolarSchoolGalleryType.Ending) && !HasUnackedGalleryItem(SolarSchoolGalleryType.Cg))
		{
			return HasUnackedGalleryItem(SolarSchoolGalleryType.Op);
		}
		return true;
	}

	private void EmitGalleryRedDotChanged()
	{
		EventSystem.Instance.Emit(EEventName.SolarSchoolGalleryUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool GetTaskHasReward(SolarSchoolTaskType taskType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		if (!AllTaskMap.TryGetValue(taskType, out Dictionary<int, ConditionTask> value))
		{
			return false;
		}
		foreach (ConditionTask value2 in value.Values)
		{
			if ((int)value2.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool HasLimitProgressReward()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (IsGetLimitTaskProgressReward)
		{
			return false;
		}
		Nullable config = ConfigSolarSchoolActivityById.GetConfig(Id, true);
		if (!config.HasValue)
		{
			return false;
		}
		int taskFinishNum = GetTaskFinishNum((SolarSchoolTaskType)1);
		SolarSchoolActivity value = config.Value;
		return taskFinishNum >= value.LimitAccNeedNum;
	}

	public bool HasLimitTimeReward()
	{
		if (!GetTaskHasReward((SolarSchoolTaskType)1))
		{
			return HasLimitProgressReward();
		}
		return true;
	}

	public bool GetGalleryHasReward(SolarSchoolGalleryType galleryType)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (!GalleryDataMap.TryGetValue(galleryType, out Dictionary<int, SolarSchoolGalleryData> value))
		{
			return false;
		}
		foreach (SolarSchoolGalleryData value2 in value.Values)
		{
			if (value2 != null && value2.IsUnlock && !value2.IsGetReward)
			{
				SolarSchoolGallery config = value2.Config;
				if (config.DropId > 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (GetGoEntranceRedDotState() || HasLimitProgressReward())
		{
			return true;
		}
		SolarSchoolTaskType[] values = Enum.GetValues<SolarSchoolTaskType>();
		foreach (SolarSchoolTaskType taskType in values)
		{
			if (GetTaskHasReward(taskType))
			{
				return true;
			}
		}
		return GetGalleryHasReward(SolarSchoolGalleryType.Ending);
	}

	public bool GetTaskRewardIsAllFinish(SolarSchoolTaskType taskType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		if (!AllTaskMap.TryGetValue(taskType, out Dictionary<int, ConditionTask> value))
		{
			return false;
		}
		int num = 0;
		foreach (ConditionTask value2 in value.Values)
		{
			if ((int)value2.Status == 2)
			{
				num++;
			}
		}
		return num == value.Count;
	}

	public bool GetGalleryRewardIsAllFinish(SolarSchoolGalleryType galleryType)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (!GalleryDataMap.TryGetValue(galleryType, out Dictionary<int, SolarSchoolGalleryData> value))
		{
			return false;
		}
		int num = 0;
		foreach (SolarSchoolGalleryData value2 in value.Values)
		{
			if (value2 != null && value2.IsUnlock)
			{
				SolarSchoolGallery config;
				int dropId;
				if (value2.IsGetReward)
				{
					config = value2.Config;
					dropId = config.DropId;
					if (dropId > 0)
					{
						goto IL_006a;
					}
				}
				else
				{
					config = value2.Config;
					dropId = config.DropId;
				}
				if (dropId == 0)
				{
					goto IL_006a;
				}
			}
			bool flag = false;
			goto IL_0072;
			IL_006a:
			flag = true;
			goto IL_0072;
			IL_0072:
			if (flag)
			{
				num++;
			}
		}
		return num == value.Values.Count;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		bool flag2 = CheckIfInRewardTime();
		SolarSchoolTaskType[] values = Enum.GetValues<SolarSchoolTaskType>();
		foreach (SolarSchoolTaskType val in values)
		{
			if (((int)val != 1 || flag2) && !GetTaskRewardIsAllFinish(val))
			{
				flag = false;
				break;
			}
		}
		bool flag3 = true;
		SolarSchoolGalleryType[] values2 = Enum.GetValues<SolarSchoolGalleryType>();
		foreach (SolarSchoolGalleryType galleryType in values2)
		{
			if (!GetGalleryRewardIsAllFinish(galleryType))
			{
				flag3 = false;
				break;
			}
		}
		return flag & flag3;
	}

	public string GetAllFinishTaskNumTextByType(SolarSchoolTaskType taskType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		AllTaskMap.TryGetValue(taskType, out Dictionary<int, ConditionTask> value);
		int taskFinishNum = GetTaskFinishNum(taskType);
		int num = value?.Count ?? 0;
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("SolarSchoolRewardCounting", (string)null), new string[2]
		{
			taskFinishNum.ToString(),
			num.ToString()
		});
	}
}
