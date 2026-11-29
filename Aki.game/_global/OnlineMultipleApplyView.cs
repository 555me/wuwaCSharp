using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class OnlineMultipleApplyView : UiTickViewBase
{
	private enum EOnlineMultipleApplyView
	{
		LoopScrollView,
		ScrollTemp
	}

	private LoopScrollView<OnlineMultipleApplyItem, OnlineApplyData>? HallLoopScroll;

	public OnlineMultipleApplyView(UiViewInfo viewInfo)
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
		InitLoopScrollView();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshApply, (Action)OnRefreshLoopScrollView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshApply, (Action)OnRefreshLoopScrollView);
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
		if (OnlineModel.Instance.GetCurrentApplyList().Length != 0)
		{
			UiManager.Instance.OpenView(EUiViewName.OnlineApplyView);
		}
		HallLoopScroll = null;
	}

	public void RefreshLoopScrollView()
	{
		HallLoopScroll.ReloadData(OnlineModel.Instance.GetCurrentApplyList());
	}

	private void InitLoopScrollView()
	{
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		HallLoopScroll = new LoopScrollView<OnlineMultipleApplyItem, OnlineApplyData>(loopScrollViewComponent, gridActor, ProxyCreateFunction);
		RefreshLoopScrollView();
	}

	private OnlineMultipleApplyItem ProxyCreateFunction()
	{
		return new OnlineMultipleApplyItem();
	}

	private void OnRefreshLoopScrollView()
	{
		OnlineApplyData[] currentApplyList = OnlineModel.Instance.GetCurrentApplyList();
		if (currentApplyList.Length == 0)
		{
			UiManager.Instance.CloseView(EUiViewName.OnlineMultipleApplyView);
		}
		HallLoopScroll.ReloadData(currentApplyList);
	}
}
