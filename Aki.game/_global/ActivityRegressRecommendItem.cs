using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class ActivityRegressRecommendItem : GridProxyAbstract<int>
{
	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardLayout;

	private int RegressRecommendId;

	private int JumpParam;

	private int MainQuestId;

	private ERegressRecommendType RecommendType = ERegressRecommendType.Area;

	private string RemainTimeText = "";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIText)),
			(9, typeof(UUIHorizontalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIButtonComponent)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(11, new Action(OnClickJumpBtn)),
			(12, new Action(OnClickPreOpenBtnBtn))
		};
	}

	protected override void OnStart()
	{
		RemainTimeText = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		RewardLayout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(9), InitRewardItem);
	}

	private CommonItemSmallItemGrid InitRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Nullable regressRecommend = ActivityRegressConfig.Instance.GetRegressRecommend(data);
		if (regressRecommend.HasValue)
		{
			RegressRecommendId = data;
			RegressRecommend value = regressRecommend.Value;
			RecommendType = (ERegressRecommendType)value.Type;
			value = regressRecommend.Value;
			JumpParam = value.JumpParam;
			switch (RecommendType)
			{
			case ERegressRecommendType.MainQuest:
				RefreshItemByQuest();
				break;
			case ERegressRecommendType.Area:
				RefreshItemByArea();
				break;
			case ERegressRecommendType.TimeLimitActivity:
				RefreshItemByTimeLimitActivity();
				break;
			case ERegressRecommendType.NormalActivity:
				RefreshItemByNormalActivity();
				break;
			}
		}
	}

	private void RefreshItemByQuest()
	{
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		Nullable regressRecommend = ActivityRegressConfig.Instance.GetRegressRecommend(RegressRecommendId);
		if (!regressRecommend.HasValue)
		{
			return;
		}
		((UUIItem)GetTexture(2)).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_Regress_MainQuest");
		SetSpriteByPath(resourcePath, GetSprite(1), setSize: false, null, (bool _) =>
		{
			((UUIItem)GetSprite(1)).SetUIActive(true);
		});
		int num = (MainQuestId = ActivityRegressModel.Instance.GetCurrentMainLineQuest());
		if (num == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "Recall_Main_Task_Finish");
			((UUIItem)GetText(4)).SetUIActive(false);
			GenericLayout<CommonItemSmallItemGrid, TItem>? rewardLayout = RewardLayout;
			if (rewardLayout != null)
			{
				UUIItem? rootUiItem = rewardLayout.GetRootUiItem();
				if (rootUiItem != null)
				{
					rootUiItem.SetUIActive(false);
				}
			}
			UUIItem val = ((ULGUIBehaviour)GetButton(11)).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
			UUIItem val2 = ((ULGUIBehaviour)GetButton(12)).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
			GetItem(13).SetUIActive(false);
			GetItem(14).SetUIActive(false);
			return;
		}
		GetItem(14).SetUIActive(true);
		Quest quest = QuestNewModel.Instance.GetQuest(num);
		List<TItem> dropPreviewRewardItemListForPreview = ActivityRegressModel.Instance.GetDropPreviewRewardItemListForPreview(quest.RewardId.Value);
		RewardLayout?.RefreshByData(dropPreviewRewardItemListForPreview);
		Nullable chapterConfig = QuestNewConfig.Instance.GetChapterConfig(quest.ChapterId.Value);
		QuestChapter value = chapterConfig.Value;
		string text = ConfigMultiTextLang.GetLocalTextNew(value.ChapterName, (string)null) ?? "";
		GetText(3).SetText(text, true);
		value = chapterConfig.Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.ChapterNum, (string)null);
		value = chapterConfig.Value;
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(value.SectionNum, (string)null);
		((UUIItem)GetText(4)).SetUIActive(true);
		LguiUtil.Instance.SetLocalText(GetText(4), "QuestChapterText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { localTextNew, localTextNew2 }));
		int num2;
		if (RecommendType == ERegressRecommendType.MainQuest)
		{
			RegressRecommend value2 = regressRecommend.Value;
			if (value2.JumpParam != 0)
			{
				ActivityModel instance = ActivityModel.Instance;
				value2 = regressRecommend.Value;
				num2 = (instance.IsActivityOpen(value2.JumpParam) ? 1 : 0);
				goto IL_0260;
			}
		}
		num2 = 0;
		goto IL_0260;
		IL_0260:
		bool flag = (byte)num2 != 0;
		if (((int)ActivityRegressModel.Instance.GetCurrentMainLineBranch() < ActivityRegressModel.Instance.LatestBranch) & flag)
		{
			UUIItem val3 = ((ULGUIBehaviour)GetButton(11)).RootUIComp.Get();
			if (val3 != null)
			{
				val3.SetUIActive(false);
			}
			UUIItem val4 = ((ULGUIBehaviour)GetButton(12)).RootUIComp.Get();
			if (val4 != null)
			{
				val4.SetUIActive(true);
			}
		}
		else
		{
			UUIItem val5 = ((ULGUIBehaviour)GetButton(11)).RootUIComp.Get();
			if (val5 != null)
			{
				val5.SetUIActive(true);
			}
			UUIItem val6 = ((ULGUIBehaviour)GetButton(12)).RootUIComp.Get();
			if (val6 != null)
			{
				val6.SetUIActive(false);
			}
		}
	}

	private void RefreshItemByTimeLimitActivity()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		Nullable regressRecommend = ActivityRegressConfig.Instance.GetRegressRecommend(RegressRecommendId);
		if (regressRecommend.HasValue)
		{
			ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(JumpParam);
			((UUIItem)GetSprite(1)).SetUIActive(false);
			RefreshActivityIcon(activityById);
			GetItem(5).SetUIActive(true);
			string remainTimeText = ActivityModel.Instance.GetRemainTimeText(activityById.EndShowTime, RemainTimeText);
			((UUIItem)GetText(8)).SetColor(ActivityRegressColors.RegressYellowColor.Value);
			GetText(8).SetText(remainTimeText, true);
			SetTagIconByActivityConfig(activityById);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_OverViewBgA");
			SetSpriteByPath(resourcePath, GetSprite(6), setSize: false);
			GetItem(13).SetUIActive(false);
			UUIItem val = ((ULGUIBehaviour)GetButton(12)).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
			UUIItem val2 = ((ULGUIBehaviour)GetButton(11)).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(true);
			}
			SetTitleByActivityConfig(activityById);
			((UUIItem)GetText(4)).SetUIActive(false);
			ActivityRegressModel instance = ActivityRegressModel.Instance;
			RegressRecommend value = regressRecommend.Value;
			List<TItem> dropPreviewRewardItemListForPreview = instance.GetDropPreviewRewardItemListForPreview(value.ShowReward);
			RewardLayout?.RefreshByData(dropPreviewRewardItemListForPreview);
		}
	}

	private void RefreshActivityIcon(ActivityBaseData activityData)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Activity value = activityData.LocalConfig.Value;
		string[] array = value.TabTexture();
		UUITexture texture = GetTexture(2);
		((UUIItem)texture).SetUIActive(false);
		if (array != null && array.Length != 0)
		{
			int num = 0;
			if (array.Length >= 2)
			{
				num = ((PlayerInfoModel.Instance.GetPlayerGender() != EPlayerGender.Female) ? 1 : 0);
			}
			SetTextureByPath(array[num], texture, null, (bool _) =>
			{
				((UUIItem)texture).SetUIActive(true);
			});
		}
	}

	private void SetTagIconByActivityConfig(ActivityBaseData activityData)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = activityData.LocalConfig;
		if (!localConfig.HasValue)
		{
			return;
		}
		UUISprite sprite = GetSprite(7);
		Activity value = localConfig.Value;
		if (value.GetShowActTypeIdsArray().Length < 1)
		{
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		((UUIItem)sprite).SetUIActive(true);
		ActivityConfig instance = ActivityConfig.Instance;
		value = localConfig.Value;
		Nullable activityTitleTags = instance.GetActivityTitleTags(value.GetShowActTypeIdsArray()[0]);
		if (activityTitleTags.HasValue)
		{
			ActivityTitleTags value2 = activityTitleTags.Value;
			string togIcon = value2.TogIcon;
			SetSpriteByPath(togIcon, sprite, setSize: false);
			((UUIItem)sprite).SetColor(ActivityRegressColors.RegressYellowColor.Value);
		}
	}

	private void SetTitleByActivityConfig(ActivityBaseData activityData)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable localConfig = activityData.LocalConfig;
		if (localConfig.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			Activity value = localConfig.Value;
			instance.SetLocalTextNew(text, value.Title);
		}
	}

	private void RefreshItemByNormalActivity()
	{
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		Nullable regressRecommend = ActivityRegressConfig.Instance.GetRegressRecommend(RegressRecommendId);
		if (regressRecommend.HasValue)
		{
			ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(JumpParam);
			((UUIItem)GetSprite(1)).SetUIActive(false);
			RefreshActivityIcon(activityById);
			GetItem(5).SetUIActive(true);
			SetTagIconByActivityConfig(activityById);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_OverViewBgA");
			SetSpriteByPath(resourcePath, GetSprite(6), setSize: false);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "Regress_Recommend_Tag_NormalActivity");
			UUIItem val = ((ULGUIBehaviour)GetButton(12)).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
			bool flag = ActivityModel.Instance.GetActivityById(JumpParam)?.FinishShowState ?? false;
			GetItem(13).SetUIActive(flag);
			UUIItem val2 = ((ULGUIBehaviour)GetButton(11)).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(!flag);
			}
			SetTitleByActivityConfig(activityById);
			((UUIItem)GetText(4)).SetUIActive(false);
			ActivityRegressModel instance = ActivityRegressModel.Instance;
			RegressRecommend value = regressRecommend.Value;
			List<TItem> dropPreviewRewardItemListForPreview = instance.GetDropPreviewRewardItemListForPreview(value.ShowReward);
			RewardLayout?.RefreshByData(dropPreviewRewardItemListForPreview);
		}
	}

	private void RefreshItemByArea()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		Nullable regressRecommend = ActivityRegressConfig.Instance.GetRegressRecommend(RegressRecommendId);
		if (!regressRecommend.HasValue)
		{
			return;
		}
		ExploreAreaData firstUnlockArea = ActivityRegressController.Instance.GetFirstUnlockArea();
		if (firstUnlockArea == null)
		{
			return;
		}
		((UUIItem)GetTexture(2)).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_Regress_Area");
		SetSpriteByPath(resourcePath, GetSprite(1), setSize: false, null, (bool _) =>
		{
			((UUIItem)GetSprite(1)).SetUIActive(true);
		});
		GetItem(5).SetUIActive(true);
		string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_Regress_Tag_Area");
		UUISprite sprite = GetSprite(7);
		SetSpriteByPath(resourcePath2, sprite, setSize: false);
		((UUIItem)sprite).SetColor(ActivityRegressColors.RegressBlueColor.Value);
		string resourcePath3 = UiResourceConfig.Instance.GetResourcePath("SP_OverViewBgB");
		SetSpriteByPath(resourcePath3, GetSprite(6), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(8), "Regress_Recommend_Tag_Area", new _003C_003Ez__ReadOnlySingleElementList<object>(firstUnlockArea.GetProgress() + "%"));
		((UUIItem)GetText(8)).SetColor(ActivityRegressColors.RegressBlueColor.Value);
		UUIItem val = ((ULGUIBehaviour)GetButton(12)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(false);
		}
		bool isReachMaxProgress = firstUnlockArea.IsReachMaxProgress;
		GetItem(13).SetUIActive(isReachMaxProgress);
		UUIItem val2 = ((ULGUIBehaviour)GetButton(11)).RootUIComp.Get();
		if (val2 != null)
		{
			val2.SetUIActive(!isReachMaxProgress);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), firstUnlockArea.GetNameId());
		((UUIItem)GetText(4)).SetUIActive(false);
		ActivityRegressModel instance = ActivityRegressModel.Instance;
		RegressRecommend value = regressRecommend.Value;
		List<TItem> dropPreviewRewardItemListForPreview = instance.GetDropPreviewRewardItemListForPreview(value.ShowReward);
		RewardLayout?.RefreshByData(dropPreviewRewardItemListForPreview, () =>
		{
			List<CommonItemSmallItemGrid> layoutItemList = RewardLayout.GetLayoutItemList();
			if (layoutItemList != null)
			{
				for (int i = 0; i < layoutItemList.Count; i++)
				{
					layoutItemList[i].SetBottomTextVisible(bVisible: false);
				}
			}
		});
	}

	private void OnClickJumpBtn()
	{
		switch (RecommendType)
		{
		case ERegressRecommendType.MainQuest:
			ActivityRegressHelper.ReportRecallLog1024New(EReportLogEventNewType.Recommend, MainQuestId);
			UiManager.Instance.OpenView(EUiViewName.QuestView, MainQuestId);
			break;
		case ERegressRecommendType.Area:
			ActivityRegressHelper.ReportRecallLog1024New(EReportLogEventNewType.Recommend, ActivityRegressController.Instance.GetFirstUnlockArea()?.AreaId ?? 0);
			ActivityRegressController.Instance.ExploreJump();
			break;
		case ERegressRecommendType.TimeLimitActivity:
		case ERegressRecommendType.NormalActivity:
			ActivityRegressHelper.ReportRecallLog1024New(EReportLogEventNewType.Recommend, JumpParam);
			OpenActivity();
			break;
		}
	}

	private void OnClickPreOpenBtnBtn()
	{
		OpenActivity();
	}

	private void OpenActivity()
	{
		ActivityRegressController.RegressStartJumpToActivity(() =>
		{
			ActivityController.Instance.OpenActivityById(JumpParam);
		});
	}
}
