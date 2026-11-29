using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DangoAbyssTimeLimitRewardView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponent
	{
		public const int BtnClose = 0;

		public const int RemainTimeText = 1;

		public const int RewardTexture = 2;

		public const int RewardDesc = 3;

		public const int LoopScroller = 4;

		public const int ScrollerItem = 5;

		public const int RewardBtn = 6;
	}

	private int CurrentTabId = 1;

	private DangoAbyssTimeLimitViewData? CurrentData;

	protected LoopScrollView<DangoAbyssRewardItem, IActivityRewardData>? LoopScrollView;

	private TimerHandle? TimerHandle;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnCloseBtnClick));
		num++;
		span2[num] = (6, new Action(OnClickRewardBtn));
		BtnBindInfo = list2;
	}

	public override bool GetBgmSwitch()
	{
		return !DangoAbyssModel.Instance.CheckIfInSmallWorldInstance();
	}

	private void OnClickRewardBtn()
	{
		int? abyssLimitRewardRewardId = DangoAbyssConfig.Instance.GetAbyssLimitRewardRewardId();
		ItemController.Instance.OpenItemTipsByItemId(abyssLimitRewardRewardId.Value);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnAbyssRewardStateUpdate, (Action)RefreshRewardLayout);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAbyssRewardStateUpdate, (Action)RefreshRewardLayout);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	protected override void OnStart()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		CurrentData = OpenParam as DangoAbyssTimeLimitViewData;
		int[] rewardTypeTabList = CurrentData.Data.GetRewardTypeTabList(1);
		if (rewardTypeTabList.Length != 0)
		{
			CurrentTabId = rewardTypeTabList[0];
		}
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(4);
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		LoopScrollView = new LoopScrollView<DangoAbyssRewardItem, IActivityRewardData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateLoopItem);
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			RefreshTimeText();
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	private void RefreshTimeText()
	{
		if (CurrentData.Data.CheckInLimitTime())
		{
			string remainTimeText = CurrentData.Data.GetRemainTimeText();
			GetText(1).SetText(remainTimeText, true);
			((UUIItem)GetText(1)).SetUIActive(true);
		}
		else
		{
			((UUIItem)GetText(1)).SetUIActive(false);
		}
	}

	private void RefreshRewardLayout()
	{
		IActivityRewardData[] taskActivityRewardDataList = CurrentData.Data.GetTaskActivityRewardDataList(1, CurrentTabId);
		LoopScrollView.RefreshByData(taskActivityRewardDataList, keepContentPosition: false, null, playGridAnim: true);
	}

	private void RefreshRewardTexture()
	{
		string abyssLimitRewardTexture = DangoAbyssConfig.Instance.GetAbyssLimitRewardTexture();
		SetTextureByPath(abyssLimitRewardTexture, GetTexture(2));
	}

	private DangoAbyssRewardItem CreateLoopItem()
	{
		return new DangoAbyssRewardItem();
	}

	protected override void OnBeforeShow()
	{
		RefreshTimeText();
		RefreshRewardLayout();
		RefreshRewardTexture();
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
	}
}
