using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressNewVersionMainQuestView : ActivityRegressMainSubViewBase
{
	private class EComponents
	{
		public const int QuestTitleText = 0;

		public const int QuestSubTitleText = 1;

		public const int QuestDesText = 2;

		public const int RewardScrollView = 3;

		public const int CurrentQuestSubTitleText = 4;

		public const int JumpToQuestViewBtn = 5;

		public const int JumpToActivityBtn = 6;

		public const int JumpToQuestViewBtnText = 7;

		public const int DownItem = 8;

		public const int BgTexture = 9;
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private bool IsFinishRecommendQuest;

	private int TargetQuestId;

	private int TargetActivityId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(5, new Action(OnClickJumpToQuestBtn)),
			(6, new Action(OnClickJumpToActivityBtn))
		};
	}

	protected override void OnStart()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		Nullable latestRegressBase = ActivityRegressModel.Instance.GetLatestRegressBase();
		if (!latestRegressBase.HasValue)
		{
			return;
		}
		RegressBase value = latestRegressBase.Value;
		int currentMainLineQuest = ActivityRegressModel.Instance.GetCurrentMainLineQuest();
		IsFinishRecommendQuest = currentMainLineQuest == 0;
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(3), OnInitItem);
		List<TItem> dropPreviewRewardItemListForPreview = ActivityRegressModel.Instance.GetDropPreviewRewardItemListForPreview(value.RewardPreview);
		RewardScrollView.RefreshByData(dropPreviewRewardItemListForPreview);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), value.Title);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), value.SubTitle);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.Description);
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		SetTextureByPath((playerGender == EPlayerGender.Male) ? value.BgPath : value.BgPathF, GetTexture(9));
		if (IsFinishRecommendQuest)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "Recall_Main_Task_Finish");
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
			GetItem(8).SetUIActive(true);
			return;
		}
		TargetActivityId = value.TargetActivityId;
		bool flag = TargetActivityId != 0 && ActivityModel.Instance.IsActivityOpen(value.TargetActivityId);
		if (((int)ActivityRegressModel.Instance.GetCurrentMainLineBranch() < ActivityRegressModel.Instance.LatestBranch) & flag)
		{
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(7), value.JumpBtnDes);
		}
		else
		{
			((ULGUIBehaviour)GetButton(5)).RootUIComp.Get().SetUIActive(true);
			((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(false);
		}
		TargetQuestId = currentMainLineQuest;
		GetItem(8).SetUIActive(false);
		Quest quest = QuestNewModel.Instance.GetQuest(currentMainLineQuest);
		if (quest != null)
		{
			Nullable chapterConfig = QuestNewConfig.Instance.GetChapterConfig(quest.ChapterId.Value);
			if (chapterConfig.HasValue)
			{
				QuestChapter value2 = chapterConfig.Value;
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value2.ChapterNum, (string)null);
				string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(value2.SectionNum, (string)null);
				LguiUtil.Instance.SetLocalText(GetText(4), "QuestChapterText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { localTextNew, localTextNew2 }));
			}
		}
	}

	private CommonItemSmallItemGrid OnInitItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnClickJumpToQuestBtn()
	{
		if (TargetQuestId != 0)
		{
			UiManager.Instance.OpenView(EUiViewName.QuestView, TargetQuestId);
		}
	}

	private void OnClickJumpToActivityBtn()
	{
		if (TargetActivityId != 0)
		{
			ActivityRegressController.RegressStartJumpToActivity(() =>
			{
				ActivityController.Instance.OpenActivityById(TargetActivityId);
			});
		}
	}
}
