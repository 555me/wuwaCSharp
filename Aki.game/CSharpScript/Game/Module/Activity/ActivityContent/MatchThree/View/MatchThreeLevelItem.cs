using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreeLevelItem : SyncGridProxyAbstract<MatchThreeChapterSelectData>
{
	public const int TemplateNormal = 0;

	public const int TemplateEndless = 1;

	private const string ColorLocked = "909090";

	private const string ColorNormal = "FFFFFF";

	private const string ColorDone = "C0D8C5";

	private MatchThreeChapterSelectData? ChapterData;

	private EMatchThreeChapterState ChapterState;

	private int TickId = -1;

	private LevelSequencePlayer? SequencePlayer;

	private UUIItem? NavigationItem;

	public Action<MatchThreeChapterSelectData>? OnSelected;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedSelectButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		InitTickSystem();
		if (TickId != -1)
		{
			TickSystem.Instance.Resume(TickId);
		}
		SequencePlayer = new LevelSequencePlayer(GetItem(9));
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren((AActor)(object)RootActor, TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass()), true);
		if (componentsInChildren != null && componentsInChildren.Num() > 0)
		{
			TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = componentsInChildren.Get(componentsInChildren.Num() - 1) as TsUiNavigationBehaviorListener;
			NavigationItem = ((tsUiNavigationBehaviorListener != null) ? ((ULGUIBehaviour)tsUiNavigationBehaviorListener).RootUIComp.Get() : null);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIButtonComponent? button = GetButton(0);
		((FScriptDelegate)((UUISelectableComponent)button).FocusListenerDelegate).Unbind();
		((FScriptDelegate)((UUISelectableComponent)button).UnFocusListenerDelegate).Unbind();
		SequencePlayer?.Clear();
		SequencePlayer = null;
		NavigationItem = null;
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
	}

	public override void Refresh(MatchThreeChapterSelectData data)
	{
		ChapterData = data;
		RefreshPanel();
	}

	public UUIItem? GetNavigationItem()
	{
		return NavigationItem;
	}

	public bool IsStartAnimationPlaying()
	{
		return SequencePlayer?.CheckSeqActorIsSeqPlaying("Start") ?? false;
	}

	private void InitTickSystem()
	{
		TickId = TickSystem.Instance.Add((Action<float>)RefreshTimeTick, "MatchThreeLevelItem", (ETickingGroup)0, true, 0, true).Id;
		if (TickId != -1)
		{
			TickSystem.Instance.Pause(TickId);
		}
	}

	private void RefreshPanel()
	{
		if (ChapterData == null)
		{
			return;
		}
		ActivityMatchThreeData matchThreeData = ActivityMatchThreeController.Instance.GetMatchThreeData();
		if (matchThreeData != null)
		{
			ChapterState = matchThreeData.GetChapterState(ChapterData);
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(!ChapterData.IsEndless && ChapterData.Chapter % 2 == 0);
			}
			UUIArtText? artText = GetArtText(2);
			if (artText != null)
			{
				artText.SetText(ChapterData.Chapter.ToString());
			}
			RefreshStageName();
			RefreshState(matchThreeData);
			RefreshNewDot(matchThreeData);
		}
	}

	private void RefreshNewDot(ActivityMatchThreeData activityData)
	{
		if (ChapterData != null)
		{
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(activityData.CheckChapterRedPointShow(ChapterData));
			}
		}
	}

	private void RefreshStageName()
	{
		SetStageNameText(GetText(3));
		SetStageNameText(GetText(4));
		SetStageNameText(GetText(5));
	}

	private void SetStageNameText(UUIText? text)
	{
		if (text != null && ChapterData != null)
		{
			LguiUtil.Instance.TrySetLocalTextNew(text, ActivityMatchThreeConfig.Instance.GetLevelTitleTextId(ChapterData.NormalLevelId));
		}
	}

	private void RefreshState(ActivityMatchThreeData activityData)
	{
		if (ChapterData == null)
		{
			return;
		}
		EMatchThreeChapterState chapterState = ChapterState;
		bool flag = (uint)(chapterState - 1) <= 1u;
		bool flag2 = flag;
		bool flag3 = ChapterState == EMatchThreeChapterState.Completed;
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(flag3);
		}
		RefreshStateColor(flag2, flag3);
		UUIText text = GetText(7);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
		if (text != null)
		{
			if (flag2)
			{
				RefreshLockStatusText(activityData, text);
			}
			else if (ChapterData.IsEndless)
			{
				RefreshEndlessStatusText(activityData, text);
			}
			else if (flag3)
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, "MatchThree_Completed");
			}
			else
			{
				RefreshInProgressStatusText(activityData, text);
			}
		}
	}

	private void RefreshStateColor(bool isLocked, bool isDone)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		string text;
		if (isLocked)
		{
			text = "909090";
		}
		else
		{
			text = (isDone ? "C0D8C5" : "FFFFFF");
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetColor(FColor.FromHex(text));
		}
	}

	private void RefreshLockStatusText(ActivityMatchThreeData activityData, UUIText statusText)
	{
		if (ChapterData == null)
		{
			return;
		}
		if (ChapterState == EMatchThreeChapterState.TimeLocked)
		{
			string unlockDesc = activityData.GetUnlockDesc(ChapterData.PrimaryLevelId);
			if (!string.IsNullOrEmpty(unlockDesc))
			{
				statusText.SetText(unlockDesc, true);
			}
			else
			{
				LguiUtil.Instance.TrySetLocalTextNew(statusText, "MatchThree_TimeCountdown");
			}
		}
		else
		{
			LguiUtil.Instance.TrySetLocalTextNew(statusText, "MatchThree_FinishPrestage");
		}
	}

	private void RefreshInProgressStatusText(ActivityMatchThreeData activityData, UUIText statusText)
	{
		if (ChapterData != null)
		{
			var (num, num2) = activityData.GetChapterProgress(ChapterData);
			LguiUtil.Instance.TrySetLocalTextNew(statusText, "MatchThree_Ongoing", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				num.ToString(),
				num2.ToString()
			}));
		}
	}

	private void RefreshEndlessStatusText(ActivityMatchThreeData activityData, UUIText statusText)
	{
		if (ChapterData != null)
		{
			int endlessBestScore = activityData.GetEndlessBestScore(ChapterData);
			if (endlessBestScore > 0)
			{
				LguiUtil.Instance.TrySetLocalTextNew(statusText, "MatchThree_BestRecord", new _003C_003Ez__ReadOnlySingleElementList<object>(endlessBestScore.ToString()));
			}
			else
			{
				LguiUtil.Instance.TrySetLocalTextNew(statusText, "MatchThree_NoRecord");
			}
		}
	}

	private void RefreshTimeTick(float _)
	{
		if (ChapterData == null)
		{
			return;
		}
		ActivityMatchThreeData matchThreeData = ActivityMatchThreeController.Instance.GetMatchThreeData();
		if (matchThreeData == null)
		{
			return;
		}
		EMatchThreeChapterState chapterState = matchThreeData.GetChapterState(ChapterData);
		if (chapterState != ChapterState)
		{
			ChapterState = chapterState;
			RefreshState(matchThreeData);
			RefreshNewDot(matchThreeData);
		}
		else if (ChapterState == EMatchThreeChapterState.TimeLocked)
		{
			UUIText text = GetText(7);
			if (text != null)
			{
				RefreshLockStatusText(matchThreeData, text);
			}
		}
	}

	private void OnClickedSelectButton()
	{
		if (ChapterData == null)
		{
			return;
		}
		ActivityMatchThreeData matchThreeData = ActivityMatchThreeController.Instance.GetMatchThreeData();
		if (matchThreeData == null)
		{
			return;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_ConnectBan");
			return;
		}
		switch (matchThreeData.GetChapterLockReason(ChapterData))
		{
		case EMatchThreeChapterLockReason.Time:
		{
			string unlockDesc = matchThreeData.GetUnlockDesc(ChapterData.PrimaryLevelId);
			if (!string.IsNullOrEmpty(unlockDesc))
			{
				ScrollingTipsController.Instance.ShowTipsByText(unlockDesc);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MatchThree_TimeCountdown");
			}
			return;
		}
		case EMatchThreeChapterLockReason.PreChapter:
			ScrollingTipsController.Instance.ShowTipsByTextId("MatchThree_FinishPrestage");
			return;
		}
		matchThreeData.MarkChapterClicked(ChapterData.Chapter);
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		OnSelected?.Invoke(ChapterData);
		ActivityMatchThreeController.Instance.OpenLevelDetail(ChapterData);
	}
}
