using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;

public class MotorDecalLinkIpViewModel
{
	public int IpId;

	public int ActivityId;

	public int IpIndex;

	public List<int> StickerList = new List<int>();

	public List<int> TaskIdList = new List<int>();

	private string DefaultNameLogoPath = "";

	private string ChineseNameLogoPath = "";

	public string MainPicturePath = "";

	public List<MotorDecalLinkQuestViewModel> QuestViewModelList = new List<MotorDecalLinkQuestViewModel>();

	public List<string> DecalTexturePaths = new List<string>();

	public List<string> DecalPreviewPaths = new List<string>();

	private readonly Dictionary<int, ActivityTaskData> TaskStateMap = new Dictionary<int, ActivityTaskData>();

	public string GetNameLogoPath()
	{
		bool flag = LanguageSystem.Instance.PackageLanguage == "zh-Hans";
		bool flag2 = ChineseNameLogoPath.Length > 0;
		if (!(flag & flag2))
		{
			return DefaultNameLogoPath;
		}
		return ChineseNameLogoPath;
	}

	public void InitFromConfig(MotorDecalIp config, int index)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		IpId = config.Id;
		IpIndex = index;
		StickerList = new List<int>();
		for (int i = 0; i < config.IpStickerListLength; i++)
		{
			StickerList.Add(config.IpStickerList(i));
		}
		DefaultNameLogoPath = config.IpNamePath ?? "";
		ChineseNameLogoPath = config.IpNamePathCN ?? "";
		MainPicturePath = config.BackgroundPath;
		TaskIdList = new List<int>();
		foreach (MotorDecalQuest item in MotorDecalLinkConfig.Instance.GetTaskConfigListByIpId(config.Id))
		{
			MotorDecalQuest current = item;
			TaskIdList.Add(current.TaskId);
		}
		RefreshDecalDisplayFromStickerList();
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ipId", IpId);
		buffer[1] = ("defaultNameLogoPath", DefaultNameLogoPath);
		buffer[2] = ("nameLogoPathCn", ChineseNameLogoPath);
		buffer[3] = ("resolvedNameLogoPath", GetNameLogoPath());
		MotorDecalLinkUtil.Debug("MotorDecalLinkIpViewModel初始化", buffer);
	}

	private void RefreshDecalDisplayFromStickerList()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		DecalTexturePaths.Clear();
		DecalPreviewPaths.Clear();
		MotorDiyConfig instance = MotorDiyConfig.Instance;
		MotorDecalLinkConfig instance2 = MotorDecalLinkConfig.Instance;
		if (instance == null || StickerList.Count == 0)
		{
			return;
		}
		foreach (int sticker in StickerList)
		{
			Nullable motorStickerConfig = instance.GetMotorStickerConfig(sticker);
			string item;
			if (!motorStickerConfig.HasValue)
			{
				item = "";
			}
			else
			{
				MotorSticker value = motorStickerConfig.Value;
				string text = value.StickerIconPath;
				if (text == null)
				{
					value = motorStickerConfig.Value;
					text = value.Icon ?? "";
				}
				item = text;
			}
			DecalTexturePaths.Add(item);
			Nullable val = instance2?.GetStickerPreviewConfig(sticker);
			string text2;
			if (!val.HasValue)
			{
				text2 = "";
			}
			else
			{
				MotorDecalPreview value2 = val.Value;
				text2 = value2.PreviewPath ?? "";
			}
			string item2 = text2;
			DecalPreviewPaths.Add(item2);
		}
	}

	public void RefreshTaskStates(Dictionary<int, ActivityTaskData> activityQuestData)
	{
		TaskStateMap.Clear();
		foreach (int taskId in TaskIdList)
		{
			if (activityQuestData.TryGetValue(taskId, out ActivityTaskData value))
			{
				TaskStateMap[taskId] = value;
			}
		}
		RefreshQuestViewModelList();
	}

	public void RefreshQuestViewModelList()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MotorDecalQuest> taskConfigListByIpId = MotorDecalLinkConfig.Instance.GetTaskConfigListByIpId(IpId);
		List<List<MotorDecalQuest>> list = new List<List<MotorDecalQuest>>
		{
			new List<MotorDecalQuest>(),
			new List<MotorDecalQuest>(),
			new List<MotorDecalQuest>()
		};
		foreach (MotorDecalQuest item in taskConfigListByIpId)
		{
			MotorDecalQuest current = item;
			ActivityTaskData value;
			switch ((!TaskStateMap.TryGetValue(current.TaskId, out value)) ? EActivityTaskState.Active : value.Status)
			{
			case EActivityTaskState.FinishedAndUnclaimed:
				list[0].Add(current);
				break;
			case EActivityTaskState.FinishedAndClaimed:
				list[2].Add(current);
				break;
			default:
				list[1].Add(current);
				break;
			}
		}
		List<int> list2 = new List<int>();
		foreach (List<MotorDecalQuest> item2 in list)
		{
			item2.Sort((MotorDecalQuest a, MotorDecalQuest b) => a.Sort - b.Sort);
			foreach (MotorDecalQuest item3 in item2)
			{
				MotorDecalQuest current3 = item3;
				list2.Add(current3.TaskId);
			}
		}
		QuestViewModelList.Clear();
		foreach (int item4 in list2)
		{
			TaskStateMap.TryGetValue(item4, out ActivityTaskData value2);
			MotorDecalLinkQuestViewModel motorDecalLinkQuestViewModel = new MotorDecalLinkQuestViewModel();
			motorDecalLinkQuestViewModel.TaskId = item4;
			motorDecalLinkQuestViewModel.IpId = IpId;
			motorDecalLinkQuestViewModel.ActivityId = ActivityId;
			motorDecalLinkQuestViewModel.Current = value2?.Current ?? 0;
			motorDecalLinkQuestViewModel.Target = value2?.Target ?? 1;
			motorDecalLinkQuestViewModel.Status = value2?.Status ?? EActivityTaskState.Active;
			Nullable taskConfig = MotorDecalLinkConfig.Instance.GetTaskConfig(item4);
			if (taskConfig.HasValue)
			{
				MotorDecalQuest value3 = taskConfig.Value;
				motorDecalLinkQuestViewModel.TaskName = value3.TaskName;
				value3 = taskConfig.Value;
				motorDecalLinkQuestViewModel.AccessId = value3.AccessId;
				int num = 0;
				while (true)
				{
					int num2 = num;
					value3 = taskConfig.Value;
					if (num2 >= value3.RewardInfoLength)
					{
						break;
					}
					value3 = taskConfig.Value;
					Nullable val = value3.RewardInfo(num);
					if (val.HasValue)
					{
						Dictionary<int, int> rewardInfo = motorDecalLinkQuestViewModel.RewardInfo;
						DicIntInt value4 = val.Value;
						int key = value4.Key;
						value4 = val.Value;
						rewardInfo[key] = value4.Value;
					}
					num++;
				}
			}
			QuestViewModelList.Add(motorDecalLinkQuestViewModel);
		}
	}
}
