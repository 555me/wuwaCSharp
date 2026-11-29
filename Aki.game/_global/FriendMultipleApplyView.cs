using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FriendMultipleApplyView : UiTickViewBase
{
	private class EFriendMultipleApplyView
	{
		public const int LoopScrollView = 0;

		public const int ScrollTemp = 1;
	}

	private LoopScrollView<FriendMultipleApplyItem, FriendApplyData>? HallLoopScroll;

	private List<FriendApplyData>? ApplyDataList;

	public FriendMultipleApplyView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ApplyDataList = OpenParam as List<FriendApplyData>;
		InitLoopScrollView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RefreshFriendApplicationRedDot, (Action)OnRefreshLoopScrollView);
		EventSystem.Instance.Add<int>(EEventName.FriendOnMultiItemAction, HandleFriendOnMultiItemAction);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshFriendApplicationRedDot, (Action)OnRefreshLoopScrollView);
		EventSystem.Instance.Remove(EEventName.FriendOnMultiItemAction, (Delegate)new Action<int>(HandleFriendOnMultiItemAction));
	}

	protected override void OnTick(float delta)
	{
		if (HallLoopScroll.StartGridIndex >= 0)
		{
			int displayGridNum = HallLoopScroll.GetDisplayGridNum();
			for (int i = HallLoopScroll.StartGridIndex; i < displayGridNum; i++)
			{
				HallLoopScroll.UnsafeGetGridProxy(i)?.UpdateCountDownProgressBar();
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (HallLoopScroll != null)
		{
			HallLoopScroll.ClearGridProxies();
		}
		HallLoopScroll = null;
	}

	public void RefreshLoopScrollView()
	{
		HallLoopScroll.RefreshByData(ApplyDataList);
	}

	private void InitLoopScrollView()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		HallLoopScroll = new LoopScrollView<FriendMultipleApplyItem, FriendApplyData>(loopScrollViewComponent, gridActor, ProxyCreateFunction);
		RefreshLoopScrollView();
	}

	private FriendMultipleApplyItem ProxyCreateFunction()
	{
		return new FriendMultipleApplyItem();
	}

	private void OnRefreshLoopScrollView()
	{
		if (ApplyDataList.Count <= 0)
		{
			UiManager.Instance.CloseView(EUiViewName.FriendMultipleApplyView);
		}
		HallLoopScroll.RefreshByData(ApplyDataList);
	}

	private void HandleFriendOnMultiItemAction(int playerId)
	{
		CloseMe();
	}
}
