using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivitySubViewRun : ActivitySubViewBase
{
	private class EComponents
	{
		public const int TitleText = 0;

		public const int TxtContent = 1;

		public const int RemainTimeText = 2;

		public const int ConfirmButton = 3;

		public const int RewardPreviewScroller = 4;

		public const int TxtFunc = 5;

		public const int RedDot = 6;

		public const int PreMissionText = 7;

		public const int PnlCondition = 8;
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private bool RedPointBindState;

	private readonly Func<CommonItemSmallItemGrid> CreatePropItem = () => new CommonItemSmallItemGrid();

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickConfirmBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, CreatePropItem);
	}

	private void OnClickConfirmBtn()
	{
		ActivityController.Instance.JumpAndLog(ActivityBaseData, () =>
		{
			if (ActivityBaseData.GetPreGuideQuestFinishState())
			{
				ActivityController.Instance.RequestReadActivity(ActivityBaseData);
				ActivityController.Instance.OpenActivityContentView(ActivityBaseData);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.QuestView, ActivityBaseData.GetUnFinishPreGuideQuestId());
			}
		});
	}

	protected override void OnRefreshView()
	{
		RefreshTimerText();
		RefreshRewards();
		RefreshTitle();
		RefreshContent();
		BindRedPoint();
		RefreshConfirmButton();
		RefreshPreConditionText();
	}

	public void BindRedPoint()
	{
		if (!RedPointBindState)
		{
			RedPointBindState = true;
			RedDotController.Instance.BindRedDot(ERedDotName.CommonActivityPage, GetItem(6), null, ActivityBaseData.Id);
		}
	}

	protected override void OnTimer(float gap)
	{
		RefreshTimerText();
	}

	private void RefreshTitle()
	{
		GetText(0).SetText(ActivityBaseData.GetTitle(), true);
	}

	private void RefreshContent()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(1);
		Activity value = ActivityBaseData.LocalConfig.Value;
		text.ShowTextNew(value.Desc);
		if (ActivityBaseData.IsUnLock() && ActivityBaseData.GetPreGuideQuestFinishState())
		{
			GetText(5).ShowTextNew("ReadyToFightText");
		}
		else
		{
			GetText(5).ShowTextNew("JumpToQuestText");
		}
	}

	private void RefreshConfirmButton()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(ActivityBaseData.IsUnLock());
	}

	private void RefreshRewards()
	{
		List<TItem> previewReward = ActivityBaseData.GetPreviewReward();
		RewardScrollView.RefreshByData(previewReward);
	}

	private void RefreshTimerText()
	{
		var (flag, text, _) = GetTimeVisibleAndRemainTime();
		((UUIItem)GetText(2)).SetUIActive(flag);
		if (flag)
		{
			GetText(2).SetText(text, true);
		}
	}

	private void RefreshPreConditionText()
	{
		UUIText text = GetText(7);
		bool flag = !ActivityBaseData.IsUnLock() || !ActivityBaseData.GetPreGuideQuestFinishState();
		GetItem(8).SetUIActive(flag);
		if (flag)
		{
			text.SetText(GetCurrentLockConditionText(), true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.CommonActivityPage, GetItem(6), ActivityBaseData.Id);
	}

	protected override string GetCurrentLockConditionText()
	{
		string currentLockConditionText = base.GetCurrentLockConditionText();
		string text = ((currentLockConditionText == "") ? currentLockConditionText : ConfigMultiTextLang.GetLocalTextNew(currentLockConditionText, (string)null));
		if (StringUtils.IsEmpty(text))
		{
			string preShowGuideQuestName = ActivityBaseData.GetPreShowGuideQuestName();
			text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("Text_ActivityNeedPreGiideQuest_Text", (string)null), new string[1] { preShowGuideQuestName });
		}
		return text;
	}
}
