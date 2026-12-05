using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

public class ActivityRecommendViewModel
{
	private readonly string RemainTimePrefix;

	private readonly string PeriodRemainTimePrefix;

	public ActivityRecommendViewModel()
	{
		RemainTimePrefix = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null) ?? "";
		PeriodRemainTimePrefix = ConfigMultiTextLang.GetLocalTextNew("ActivityPreOpenTime_002", (string)null) ?? "";
	}

	public List<int> GetRecommendIdList()
	{
		return ActivityRecommendModel.Instance?.GetRecommendDataList() ?? new List<int>();
	}

	public int GetMainQuestItemId()
	{
		return 1;
	}

	public bool IsMainQuestAvailable()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (!(ActivityRecommendConfig.Instance?.GetRecommend(1)).HasValue)
		{
			return false;
		}
		ActivityRecommendModel instance = ActivityRecommendModel.Instance;
		if (instance == null)
		{
			return false;
		}
		int currentMainLineQuest = instance.GetCurrentMainLineQuest();
		if (currentMainLineQuest == 0)
		{
			return false;
		}
		Quest quest = QuestNewModel.Instance?.GetQuest(currentMainLineQuest);
		if (quest == null)
		{
			return false;
		}
		if (!quest.ChapterId.HasValue)
		{
			return false;
		}
		QuestNewModel instance2 = QuestNewModel.Instance;
		if (((instance2 != null) ? ((int)instance2.GetQuestState(currentMainLineQuest)) : 0) <= 1)
		{
			return false;
		}
		return true;
	}

	public RecommendItemDisplay? GetItemDisplayData(int id)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityRecommendConfig.Instance?.GetRecommend(id);
		if (!val.HasValue)
		{
			return null;
		}
		ActivityRecommend value = val.Value;
		switch ((EActivityRecommendType)value.Type)
		{
		case EActivityRecommendType.MainQuest:
			value = val.Value;
			return BuildMainQuestDisplay(id, value.JumpParam);
		case EActivityRecommendType.Area:
			value = val.Value;
			return BuildAreaDisplay(id, value.ShowReward);
		case EActivityRecommendType.TimeLimitActivity:
		{
			value = val.Value;
			int jumpParam2 = value.JumpParam;
			value = val.Value;
			return BuildTimeLimitActivityDisplay(id, jumpParam2, value.ShowReward);
		}
		case EActivityRecommendType.NormalActivity:
		{
			value = val.Value;
			int jumpParam = value.JumpParam;
			value = val.Value;
			return BuildNormalActivityDisplay(id, jumpParam, value.ShowReward);
		}
		case EActivityRecommendType.DailyActivity:
			value = val.Value;
			return BuildDailyActivityDisplay(id, value.ShowReward);
		case EActivityRecommendType.WeeklyChallenge:
			value = val.Value;
			return BuildWeeklyChallengeDisplay(id, value.ShowReward);
		default:
			return null;
		}
	}

	public void OnClickJump(int id)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityRecommendConfig.Instance?.GetRecommend(id);
		if (!val.HasValue)
		{
			return;
		}
		ActivityRecommend value = val.Value;
		EActivityRecommendType type = (EActivityRecommendType)value.Type;
		value = val.Value;
		ReportGotoClick(type, id, value.JumpParam);
		switch (type)
		{
		case EActivityRecommendType.MainQuest:
		{
			int num = ActivityRecommendModel.Instance?.GetCurrentMainLineQuest() ?? 0;
			if (num != 0)
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, num);
			}
			break;
		}
		case EActivityRecommendType.Area:
			ActivityRegressController.Instance?.ExploreJump();
			break;
		case EActivityRecommendType.TimeLimitActivity:
		case EActivityRecommendType.NormalActivity:
			value = val.Value;
			OpenActivity(value.JumpParam);
			break;
		case EActivityRecommendType.DailyActivity:
			AdventureGuideController.Instance.OpenGuideView(EUiTabViewName.DailyActivityTabView);
			break;
		case EActivityRecommendType.WeeklyChallenge:
			AdventureGuideController.Instance.OpenGuideView(EUiTabViewName.DailyActivityTabView, 2);
			break;
		}
	}

	private void ReportGotoClick(EActivityRecommendType type, int recommendId, int jumpParam)
	{
		bool flag = type == EActivityRecommendType.TimeLimitActivity || type == EActivityRecommendType.NormalActivity;
		ActivityRecommendGotoLogEvent activityRecommendGotoLogEvent = new ActivityRecommendGotoLogEvent();
		activityRecommendGotoLogEvent.i_task_type = ((!flag) ? 1 : 2);
		activityRecommendGotoLogEvent.i_goto_id = (flag ? jumpParam : recommendId);
		LogReportController.Instance.LogReport(activityRecommendGotoLogEvent);
	}

	public void OnClickPreOpen(int id)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityRecommendConfig.Instance?.GetRecommend(id);
		if (val.HasValue)
		{
			ActivityRecommend value = val.Value;
			OpenActivity(value.JumpParam);
		}
	}

	private void OpenActivity(int activityId)
	{
		ActivityRegressController.RegressStartJumpToActivity(() =>
		{
			ActivityController.Instance.OpenActivityById(activityId);
		});
	}

	private RecommendItemDisplay BuildMainQuestDisplay(int id, int jumpActivityId)
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		ActivityRecommendModel instance = ActivityRecommendModel.Instance;
		int currentMainLineQuest = instance.GetCurrentMainLineQuest();
		bool flag = currentMainLineQuest == 0;
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_Regress_MainQuest");
		if (flag)
		{
			return new RecommendItemDisplay
			{
				Id = id,
				Type = EActivityRecommendType.MainQuest,
				Title = (ConfigMultiTextLang.GetLocalTextNew("Recall_Main_Task_Finish", (string)null) ?? ""),
				IconSource = ERecommendIconSource.Sprite,
				IconSpritePath = resourcePath,
				RewardList = new List<TItem>(),
				ShowJumpBtn = false,
				ShowPreOpenBtn = false,
				ShowLockedBtn = false,
				ShowDownMask = false,
				IsMainQuestFinished = true,
				IsBigIcon = false
			};
		}
		Quest quest = QuestNewModel.Instance.GetQuest(currentMainLineQuest);
		if (quest == null)
		{
			return new RecommendItemDisplay
			{
				Id = id,
				Type = EActivityRecommendType.MainQuest,
				Title = "",
				IconSource = ERecommendIconSource.Sprite,
				IconSpritePath = resourcePath,
				RewardList = new List<TItem>(),
				ShowJumpBtn = false,
				ShowPreOpenBtn = false,
				ShowLockedBtn = false,
				ShowDownMask = false,
				IsMainQuestFinished = false,
				IsBigIcon = false
			};
		}
		Nullable chapterConfig = QuestNewConfig.Instance.GetChapterConfig(quest.ChapterId.Value);
		object obj;
		QuestChapter valueOrDefault;
		if (!chapterConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = chapterConfig.GetValueOrDefault();
			obj = valueOrDefault.ChapterName;
		}
		if (obj == null)
		{
			obj = "";
		}
		string title = ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null) ?? "";
		object obj2;
		if (!chapterConfig.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = chapterConfig.GetValueOrDefault();
			obj2 = valueOrDefault.ChapterNum;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		string text = ConfigMultiTextLang.GetLocalTextNew((string)obj2, (string)null) ?? "";
		object obj3;
		if (!chapterConfig.HasValue)
		{
			obj3 = null;
		}
		else
		{
			valueOrDefault = chapterConfig.GetValueOrDefault();
			obj3 = valueOrDefault.SectionNum;
		}
		if (obj3 == null)
		{
			obj3 = "";
		}
		string text2 = ConfigMultiTextLang.GetLocalTextNew((string)obj3, (string)null) ?? "";
		RecommendTextLocalize value = new RecommendTextLocalize
		{
			Key = "QuestChapterText",
			Args = new object[2] { text, text2 }
		};
		int? rewardId = quest.RewardId;
		List<TItem> rewardList;
		if (!rewardId.HasValue)
		{
			Log.Instance.Warn((ELogModule)199, (ELogAuthor)96, "[活动推荐] 当前主线任务奖励ID不可用", new ReadOnlySpan<(string, object)>(("currentQuestId", (object)currentMainLineQuest)));
			rewardList = new List<TItem>();
		}
		else
		{
			rewardList = instance.GetDropPreviewRewardItemListForPreview(rewardId.Value);
		}
		bool flag2 = jumpActivityId != 0 && ActivityModel.Instance.IsActivityOpen(jumpActivityId);
		bool flag3 = ((int)instance.GetCurrentMainLineBranch() < instance.LatestBranch) & flag2;
		return new RecommendItemDisplay
		{
			Id = id,
			Type = EActivityRecommendType.MainQuest,
			Title = title,
			SubTitle = value,
			IconSource = ERecommendIconSource.Sprite,
			IconSpritePath = resourcePath,
			RewardList = rewardList,
			ShowJumpBtn = !flag3,
			ShowPreOpenBtn = flag3,
			ShowLockedBtn = false,
			ShowDownMask = false,
			IsMainQuestFinished = false,
			IsBigIcon = false
		};
	}

	private RecommendItemDisplay? BuildTimeLimitActivityDisplay(int id, int activityId, int showReward)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(activityId);
		if (activityById == null || !activityById.LocalConfig.HasValue)
		{
			return BuildPreviewActivityDisplay(id, activityId, showReward, EActivityRecommendType.TimeLimitActivity);
		}
		Activity value = activityById.LocalConfig.Value;
		string text = PickActivityTexture(value.TabTexture());
		string text2 = (ActivityRecommendModel.Instance.IsPeriodActivity(activityId) ? PeriodRemainTimePrefix : RemainTimePrefix);
		string text3 = ActivityModel.Instance.GetRemainTimeText(activityById.EndShowTime, text2) ?? "";
		value = activityById.LocalConfig.Value;
		string iconSpritePath = PickActivityTagIconPath(value.GetShowActTypeIdsArray());
		value = activityById.LocalConfig.Value;
		string title = ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null) ?? "";
		bool finishShowState = activityById.FinishShowState;
		List<TItem> dropPreviewRewardItemListForPreview = ActivityRecommendModel.Instance.GetDropPreviewRewardItemListForPreview(showReward);
		return new RecommendItemDisplay
		{
			Id = id,
			Type = EActivityRecommendType.TimeLimitActivity,
			Title = title,
			IconSource = ((!string.IsNullOrEmpty(text)) ? ERecommendIconSource.Texture : ERecommendIconSource.None),
			IconTexturePath = text,
			Tag = new RecommendTagDisplay
			{
				Style = ERecommendTagStyle.TimeLimit,
				Text = text3,
				BgSpritePath = UiResourceConfig.Instance.GetResourcePath("SP_OverViewBgA"),
				IconSpritePath = iconSpritePath,
				IconColor = ActivityRecommendColors.RecommendYellowColor
			},
			RewardList = dropPreviewRewardItemListForPreview,
			ShowJumpBtn = !finishShowState,
			ShowPreOpenBtn = false,
			ShowLockedBtn = false,
			ShowDownMask = finishShowState,
			IsMainQuestFinished = false,
			IsBigIcon = false
		};
	}

	private RecommendItemDisplay? BuildNormalActivityDisplay(int id, int activityId, int showReward)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(activityId);
		if (activityById == null || !activityById.LocalConfig.HasValue)
		{
			return BuildPreviewActivityDisplay(id, activityId, showReward, EActivityRecommendType.NormalActivity);
		}
		Activity value = activityById.LocalConfig.Value;
		string text = PickActivityTexture(value.TabTexture());
		value = activityById.LocalConfig.Value;
		string iconSpritePath = PickActivityTagIconPath(value.GetShowActTypeIdsArray());
		value = activityById.LocalConfig.Value;
		string title = ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null) ?? "";
		string text2 = ConfigMultiTextLang.GetLocalTextNew("Regress_Recommend_Tag_NormalActivity", (string)null) ?? "";
		bool finishShowState = activityById.FinishShowState;
		List<TItem> dropPreviewRewardItemListForPreview = ActivityRecommendModel.Instance.GetDropPreviewRewardItemListForPreview(showReward);
		return new RecommendItemDisplay
		{
			Id = id,
			Type = EActivityRecommendType.NormalActivity,
			Title = title,
			IconSource = ((!string.IsNullOrEmpty(text)) ? ERecommendIconSource.Texture : ERecommendIconSource.None),
			IconTexturePath = text,
			Tag = new RecommendTagDisplay
			{
				Style = ERecommendTagStyle.NormalActivity,
				Text = text2,
				BgSpritePath = UiResourceConfig.Instance.GetResourcePath("SP_OverViewBgA"),
				IconSpritePath = iconSpritePath,
				IconColor = ActivityRecommendColors.RecommendYellowColor
			},
			RewardList = dropPreviewRewardItemListForPreview,
			ShowJumpBtn = !finishShowState,
			ShowPreOpenBtn = false,
			ShowLockedBtn = false,
			ShowDownMask = finishShowState,
			IsMainQuestFinished = false,
			IsBigIcon = false
		};
	}

	private RecommendItemDisplay? BuildAreaDisplay(int id, int showReward)
	{
		ExploreAreaData exploreAreaData = ActivityRegressController.Instance?.GetFirstUnlockArea();
		if (exploreAreaData == null)
		{
			return null;
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_Regress_Area");
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_OverViewBgB");
		string resourcePath3 = UiResourceConfig.Instance.GetResourcePath("SP_Regress_Tag_Area");
		int progress = exploreAreaData.GetProgress();
		bool isReachMaxProgress = exploreAreaData.IsReachMaxProgress;
		List<TItem> dropPreviewRewardItemListForPreview = ActivityRecommendModel.Instance.GetDropPreviewRewardItemListForPreview(showReward);
		return new RecommendItemDisplay
		{
			Id = id,
			Type = EActivityRecommendType.Area,
			Title = (ConfigMultiTextLang.GetLocalTextNew(exploreAreaData.GetNameId(), (string)null) ?? ""),
			IconSource = ERecommendIconSource.Sprite,
			IconSpritePath = resourcePath,
			Tag = new RecommendTagDisplay
			{
				Style = ERecommendTagStyle.Area,
				TextLocalize = new RecommendTextLocalize
				{
					Key = "Regress_Recommend_Tag_Area",
					Args = new object[1] { progress + "%" }
				},
				BgSpritePath = resourcePath2,
				IconSpritePath = resourcePath3,
				IconColor = ActivityRecommendColors.RecommendBlueColor
			},
			RewardList = dropPreviewRewardItemListForPreview,
			ShowJumpBtn = !isReachMaxProgress,
			ShowPreOpenBtn = false,
			ShowLockedBtn = false,
			ShowDownMask = isReachMaxProgress,
			IsMainQuestFinished = false,
			IsBigIcon = false
		};
	}

	private RecommendItemDisplay? BuildPreviewActivityDisplay(int id, int activityId, int showReward, EActivityRecommendType type)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		long? num = ActivityRecommendModel.Instance?.GetActivityPreOpenTime(activityId);
		if (!num.HasValue)
		{
			return null;
		}
		Nullable activityConfig = ActivityConfig.Instance.GetActivityConfig(activityId);
		if (!activityConfig.HasValue)
		{
			return null;
		}
		Activity value = activityConfig.Value;
		string text = PickActivityTexture(value.TabTexture());
		value = activityConfig.Value;
		string iconSpritePath = PickActivityTagIconPath(value.GetShowActTypeIdsArray());
		value = activityConfig.Value;
		string title = ConfigMultiTextLang.GetLocalTextNew(value.Title, (string)null) ?? "";
		string text2 = ConfigMultiTextLang.GetLocalTextNew("ActivityPreOpenTime_001", (string)null) ?? "";
		string text3 = ActivityModel.Instance.GetRemainTimeText(num.Value, text2) ?? "";
		List<TItem> dropPreviewRewardItemListForPreview = ActivityRecommendModel.Instance.GetDropPreviewRewardItemListForPreview(showReward);
		return new RecommendItemDisplay
		{
			Id = id,
			Type = type,
			Title = title,
			IconSource = ((!string.IsNullOrEmpty(text)) ? ERecommendIconSource.Texture : ERecommendIconSource.None),
			IconTexturePath = text,
			Tag = new RecommendTagDisplay
			{
				Style = ERecommendTagStyle.TimeLimit,
				Text = text3,
				BgSpritePath = UiResourceConfig.Instance.GetResourcePath("SP_OverViewBgC"),
				IconSpritePath = iconSpritePath,
				IconColor = ActivityRecommendColors.RecommendGreenColor
			},
			RewardList = dropPreviewRewardItemListForPreview,
			ShowJumpBtn = false,
			ShowPreOpenBtn = false,
			ShowLockedBtn = true,
			ShowDownMask = false,
			IsMainQuestFinished = false,
			IsBigIcon = false
		};
	}

	private RecommendItemDisplay BuildDailyActivityDisplay(int id, int showReward)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityRecommendConfig.Instance?.GetRecommend(id);
		DailyActivityModel instance = DailyActivityModel.Instance;
		bool flag = instance.CheckIsFinish();
		string text = ActivityModel.Instance.GetRemainTimeText(instance.DayEndTime, PeriodRemainTimePrefix) ?? "";
		object obj;
		ActivityRecommend valueOrDefault;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.Icon;
		}
		if (obj == null)
		{
			obj = "";
		}
		string text2 = (string)obj;
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_OverViewBgA");
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_IconTab09");
		object obj2;
		if (!val.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			obj2 = valueOrDefault.Title;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		string title = ConfigMultiTextLang.GetLocalTextNew((string)obj2, (string)null) ?? "";
		List<TItem> dropPreviewRewardItemListForPreview = ActivityRecommendModel.Instance.GetDropPreviewRewardItemListForPreview(showReward);
		return new RecommendItemDisplay
		{
			Id = id,
			Type = EActivityRecommendType.DailyActivity,
			Title = title,
			IconSource = ((!string.IsNullOrEmpty(text2)) ? ERecommendIconSource.Sprite : ERecommendIconSource.None),
			IconSpritePath = text2,
			Tag = new RecommendTagDisplay
			{
				Style = ERecommendTagStyle.TimeLimit,
				Text = text,
				BgSpritePath = resourcePath,
				IconSpritePath = resourcePath2,
				IconColor = ActivityRecommendColors.RecommendYellowColor
			},
			RewardList = dropPreviewRewardItemListForPreview,
			ShowJumpBtn = !flag,
			ShowPreOpenBtn = false,
			ShowLockedBtn = false,
			ShowDownMask = flag,
			IsMainQuestFinished = false,
			IsBigIcon = true
		};
	}

	private RecommendItemDisplay BuildWeeklyChallengeDisplay(int id, int showReward)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ActivityRecommendConfig.Instance?.GetRecommend(id);
		WeeklyChallengeModel instance = WeeklyChallengeModel.Instance;
		bool flag = instance.CheckIsFinish();
		string text = ActivityModel.Instance.GetRemainTimeText(instance.WeeklyEndTime, PeriodRemainTimePrefix) ?? "";
		object obj;
		ActivityRecommend valueOrDefault;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.Icon;
		}
		if (obj == null)
		{
			obj = "";
		}
		string text2 = (string)obj;
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_OverViewBgA");
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_IconTab09");
		object obj2;
		if (!val.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = val.GetValueOrDefault();
			obj2 = valueOrDefault.Title;
		}
		if (obj2 == null)
		{
			obj2 = "";
		}
		string title = ConfigMultiTextLang.GetLocalTextNew((string)obj2, (string)null) ?? "";
		List<TItem> dropPreviewRewardItemListForPreview = ActivityRecommendModel.Instance.GetDropPreviewRewardItemListForPreview(showReward);
		return new RecommendItemDisplay
		{
			Id = id,
			Type = EActivityRecommendType.WeeklyChallenge,
			Title = title,
			IconSource = ((!string.IsNullOrEmpty(text2)) ? ERecommendIconSource.Sprite : ERecommendIconSource.None),
			IconSpritePath = text2,
			Tag = new RecommendTagDisplay
			{
				Style = ERecommendTagStyle.TimeLimit,
				Text = text,
				BgSpritePath = resourcePath,
				IconSpritePath = resourcePath2,
				IconColor = ActivityRecommendColors.RecommendYellowColor
			},
			RewardList = dropPreviewRewardItemListForPreview,
			ShowJumpBtn = !flag,
			ShowPreOpenBtn = false,
			ShowLockedBtn = false,
			ShowDownMask = flag,
			IsMainQuestFinished = false,
			IsBigIcon = true
		};
	}

	private string? PickActivityTexture(string[]? texturePathList)
	{
		if (texturePathList == null || texturePathList.Length == 0)
		{
			return null;
		}
		if (texturePathList.Length >= 2)
		{
			int num = ((PlayerInfoModel.Instance.GetPlayerGender() != EPlayerGender.Female) ? 1 : 0);
			return texturePathList[num];
		}
		return texturePathList[0];
	}

	private string? PickActivityTagIconPath(int[]? showActTypeIds)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (showActTypeIds == null || showActTypeIds.Length == 0)
		{
			return null;
		}
		Nullable activityTitleTags = ActivityConfig.Instance.GetActivityTitleTags(showActTypeIds[0]);
		if (!activityTitleTags.HasValue)
		{
			return null;
		}
		ActivityTitleTags valueOrDefault = activityTitleTags.GetValueOrDefault();
		return valueOrDefault.TogIcon;
	}
}
