using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffReportDetailItem : UiTabViewBase
{
	private enum EDefine
	{
		PanelLock,
		PanelUnlock,
		TexRole,
		TxtName,
		PanelDone,
		SvInfo,
		UiItemItemBaseB,
		SvInfoAlt,
		PanelInfo,
		PanelMission,
		TxtMission,
		PanelButton,
		TxtNum,
		BtnFunctionA,
		BtnConfirmB,
		PanelDoneAlt
	}

	private LoopScrollView<CommonItemSmallItemGrid, TItem>? RewardList;

	private GenericScrollViewNew<SheriffReportDetailItemProgress, ISheriffProgressPopInfo>? ProgressScroll;

	protected ButtonItem? ConfirmBtn;

	protected SheriffAnomalyInfo? AnomalyInfo;

	protected SheriffCriminalInfo? CriminalInfo;

	protected Action? CloseViewCallback;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (13, new Action(OnClickBtnFunctionA));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		UiViewSequence?.PlayOrReplaySequenceByName("Start");
	}

	protected override void OnStart()
	{
		ISheriffReportPopParam sheriffReportPopParam = ExtraParams as ISheriffReportPopParam;
		int criminalId = sheriffReportPopParam.CriminalId;
		CloseViewCallback = sheriffReportPopParam.CloseCallback;
		CriminalInfo = SheriffModel.Instance.GetCriminalInfo(criminalId);
		AnomalyInfo = SheriffModel.Instance.GetAnomalyInfo(CriminalInfo.AnomalyId);
		ConfirmBtn = new ButtonItem(GetItem(14));
		ConfirmBtn.SetFunction(OnClickBtnConfirmB);
		RefreshPanelRole();
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(5);
		AActor owner = ((UActorComponent)GetItem(6)).GetOwner();
		RewardList = new LoopScrollView<CommonItemSmallItemGrid, TItem>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateGrid);
		ProgressScroll = new GenericScrollViewNew<SheriffReportDetailItemProgress, ISheriffProgressPopInfo>(GetScrollViewWithScrollbar(7), CreateProgressGrid);
		RefreshRewardList();
		RefreshProgressScroll();
	}

	private void OnClickBtnFunctionA()
	{
		SheriffShowClueViewPopInfo param = new SheriffShowClueViewPopInfo
		{
			AnomalyId = AnomalyInfo.AnomalyId
		};
		UiManager.Instance.OpenView(EUiViewName.SheriffShowClueViewPop, param);
	}

	private void OnClickBtnConfirmB(int id)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (!SheriffModel.Instance.CheckGameplayActivated(AnomalyInfo.AnomalyId))
		{
			EventSystem.Instance.Emit(EEventName.OnGotoAnomaly, AnomalyInfo.AnomalyId);
			CloseViewCallback?.Invoke();
		}
		else if (!SheriffModel.Instance.CheckInBehaviorTreeRange(AnomalyInfo.AnomalyId))
		{
			EventSystem.Instance.Emit(EEventName.OnGotoAnomaly, AnomalyInfo.AnomalyId);
			CloseViewCallback?.Invoke();
		}
		else if (SheriffModel.Instance.CheckInReasoningNode(AnomalyInfo.AnomalyId))
		{
			SheriffAnomaly value = SheriffConfig.Instance.GetAnomalyConfigById(AnomalyInfo.AnomalyId).Value;
			SheriffController.Instance.OpenAnalysisClueView(value.QuestionId);
			CloseViewCallback?.Invoke();
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnGotoAnomaly, AnomalyInfo.AnomalyId);
			CloseViewCallback?.Invoke();
		}
	}

	private void RefreshPanelRole()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		ESheriffCriminalState state = CriminalInfo.State;
		bool flag = state == ESheriffCriminalState.Unconfirmed;
		SheriffIdentity value = SheriffConfig.Instance.GetIdentityConfigById(CriminalInfo.Identity).Value;
		bool flag2 = flag;
		bool uIActive = state == ESheriffCriminalState.Arrested;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(!flag2);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive);
		}
		if (!flag2)
		{
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.ShowTextNew(value.Name);
			}
			SetTextureByPath(value.IconReport, GetTexture(2));
		}
	}

	private void RefreshRewardList()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		SheriffAnomaly value = SheriffConfig.Instance.GetAnomalyConfigById(AnomalyInfo.AnomalyId).Value;
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(value.DropId);
		RewardList?.RefreshByData(dropPackagePreviewItemList);
	}

	private void RefreshProgressScroll()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		int anomalyId = AnomalyInfo.AnomalyId;
		List<int> progressList = GetProgressList();
		List<ISheriffProgressPopInfo> list = new List<ISheriffProgressPopInfo>();
		foreach (int item5 in progressList)
		{
			SheriffProgress value = SheriffConfig.Instance.GetProgressConfigById(item5).Value;
			SheriffProgressPopInfo item = new SheriffProgressPopInfo
			{
				Progress = value,
				NeedAnim = false
			};
			list.Add(item);
		}
		if (list.Count > 0)
		{
			list[list.Count - 1].NeedAnim = true;
		}
		ProgressScroll?.RefreshByData(list, OnAfterRefreshProgressScroll, playGridAnim: true);
		bool flag = AnomalyInfo.EndingTime != 0;
		UUIItem? item2 = GetItem(15);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIItem? item3 = GetItem(9);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
		UUIItem? item4 = GetItem(11);
		if (item4 != null)
		{
			item4.SetUIActive(!flag);
		}
		if (!flag)
		{
			SheriffAnomaly value2 = SheriffConfig.Instance.GetAnomalyConfigById(anomalyId).Value;
			int type = value2.Type;
			UUIText? text = GetText(12);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(type > 0);
			}
			List<int> clueListByAnomalyId = SheriffModel.Instance.GetClueListByAnomalyId(anomalyId);
			int count = AnomalyInfo.ClueIds.Count;
			bool uIActive = count > 0 && type > 0;
			UUIButtonComponent? button = GetButton(13);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(12), "Sheriff_EventProgress_9", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				Math.Min(count, clueListByAnomalyId.Count),
				clueListByAnomalyId.Count
			}));
			FColor changeColor = ((UUIItem)GetText(12)).changeColor;
			UUIText? text2 = GetText(12);
			if (text2 != null)
			{
				bool flag2 = count != clueListByAnomalyId.Count;
				Nullable val = changeColor;
				((UUIItem)text2).SetChangeColor(flag2, ref val);
			}
			RefreshTargetPanel();
		}
	}

	private List<int> GetProgressList()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int anomalyId = AnomalyInfo.AnomalyId;
		IReadOnlyList<SheriffProgress> progressConfigListByAnomalyId = SheriffConfig.Instance.GetProgressConfigListByAnomalyId(anomalyId);
		List<int> list = new List<int>();
		foreach (SheriffProgress item in progressConfigListByAnomalyId)
		{
			SheriffProgress current = item;
			if (current.ProgressType == 1)
			{
				list.Add(current.Id);
			}
		}
		list.AddRange(AnomalyInfo.ProgressIds);
		return list;
	}

	protected void RefreshTargetPanel()
	{
		if (!SheriffModel.Instance.CheckGameplayActivated(AnomalyInfo.AnomalyId))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "Sheriff_EventProgress_6");
			ConfirmBtn?.SetShowText("Sheriff_EventProgress_10");
			return;
		}
		if (!SheriffModel.Instance.CheckInBehaviorTreeRange(AnomalyInfo.AnomalyId))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "Sheriff_EventProgress_7");
			ConfirmBtn?.SetShowText("Sheriff_EventProgress_10");
			return;
		}
		if (SheriffModel.Instance.CheckInReasoningNode(AnomalyInfo.AnomalyId))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "Sheriff_EventProgress_8");
			ConfirmBtn?.SetShowText("Sheriff_EventProgress_11");
			return;
		}
		string currentBehaviorTreeNodeText = SheriffModel.Instance.GetCurrentBehaviorTreeNodeText(AnomalyInfo.AnomalyId);
		if (StringUtils.IsBlank(currentBehaviorTreeNodeText))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), "Sheriff_EventProgress_7");
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(10), currentBehaviorTreeNodeText);
		}
		ConfirmBtn?.SetShowText("Sheriff_EventProgress_10");
	}

	private CommonItemSmallItemGrid CreateGrid()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = CheckLevelFinished
		};
	}

	private bool CheckLevelFinished(TItem data)
	{
		return AnomalyInfo.EndingTime != 0;
	}

	private SheriffReportDetailItemProgress CreateProgressGrid()
	{
		return new SheriffReportDetailItemProgress();
	}

	private void OnAfterRefreshProgressScroll()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		TimerSystem.GameplayTimeInstance.Next((TTimerAction)((float _) =>
		{
			OnLateUpdate();
		}), (Stat)null, (string)null);
	}

	protected void OnLateUpdate()
	{
		((ULGUIBehaviour)GetScrollViewWithScrollbar(7)).OnLateUpdate.Bind((Action<float>)((float _) =>
		{
			GetScrollViewWithScrollbar(7).ScrollToEnd();
			((FScriptDelegate)((ULGUIBehaviour)GetScrollViewWithScrollbar(7)).OnLateUpdate).Unbind();
		}));
	}
}
