using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FriendBlackListView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EFriendBlackListViewComponents
	{
		public const int BlackListVolume = 0;

		public const int BlackListItemModel = 1;

		public const int BlackListScrollView = 2;

		public const int BlackListEmptyItem = 3;
	}

	private GenericScrollViewNew<FriendItem, FriendItemSt>? BlackListLayout;

	private List<FriendItemSt> BlackList = new List<FriendItemSt>();

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpdateBlackListShow, (Action)CallBackRefreshBlackListShow);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateBlackListShow, (Action)CallBackRefreshBlackListShow);
	}

	protected override void OnStart()
	{
		ShowBlackListCount();
		BlackListLayout = new GenericScrollViewNew<FriendItem, FriendItemSt>(GetScrollViewWithScrollbar(2), InitItem);
		FriendController.Instance.RequestBlackList();
	}

	private FriendItem InitItem()
	{
		FriendItem friendItem = new FriendItem(ViewInfo.Name);
		friendItem.SetIsInBlackList(isInBlackList: true);
		return friendItem;
	}

	private void RefreshShow()
	{
		BlackList = FriendController.Instance.CreateFriendItemSt(FriendModel.Instance.GetBlackListIds(), EFriendItemOperation.Default);
		BlackListLayout.RefreshByData(BlackList);
		ShowBlackListCount();
	}

	private void ShowBlackListCount()
	{
		UUIText text = GetText(0);
		int? intConfig = ConfigCommonParamById.GetIntConfig("blocklist_limit");
		int count = BlackList.Count;
		LguiUtil.Instance.SetLocalText(text, "FriendBlackListCount", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { count, intConfig }));
		GetItem(3).SetUIActive(BlackList.Count <= 0);
	}

	private void CallBackRefreshBlackListShow()
	{
		RefreshShow();
	}

	protected override void OnBeforeDestroy()
	{
		BlackList.Clear();
		FriendModel.Instance.ResetShowingView();
	}
}
