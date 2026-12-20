using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SelectedFriendChatView : UiViewBase
{
	private class EChildType
	{
		public const int FriendLoopScrollView = 0;

		public const int SourceFriendItem = 1;

		public const int NoFriendItem = 2;
	}

	private LoopScrollView<SelectedFriendItem, int>? FriendLoopScrollView;

	public SelectedFriendChatView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		FriendLoopScrollView = new LoopScrollView<SelectedFriendItem, int>(GetLoopScrollViewComponent(0), gridActor, OnGridProxyCreate, isAsync: true);
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		FriendLoopScrollView = null;
	}

	private void Refresh()
	{
		FriendModel instance = FriendModel.Instance;
		ChatModel instance2 = ChatModel.Instance;
		List<int> friendSortedListIds = instance.GetFriendSortedListIds();
		List<int> list = new List<int>();
		foreach (int item in friendSortedListIds)
		{
			if (!instance2.IsInPrivateChatRoom(item) && !instance.HasBlockedPlayer(item))
			{
				list.Add(item);
			}
		}
		FriendLoopScrollView.ReloadData(list);
		GetItem(2).SetUIActive(list.Count <= 0);
	}

	private SelectedFriendItem OnGridProxyCreate()
	{
		SelectedFriendItem selectedFriendItem = new SelectedFriendItem();
		selectedFriendItem.BindOnClicked(OnClickedFriendItem);
		return selectedFriendItem;
	}

	private void OnClickedFriendItem(int playerId)
	{
		Log.Instance.Info((ELogModule)154, (ELogAuthor)5, "选择玩家", new ReadOnlySpan<(string, object)>(("playerId", (object)playerId)));
		if (!FriendModel.Instance.IsMyFriend(playerId))
		{
			ScrollingTipsController.Instance.ShowTipsById("SelectChatNoFriendText");
			Refresh();
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.OnSelectChatFriend, playerId);
			UiManager.Instance.CloseView(EUiViewName.SelectedFriendChatView);
		}
	}
}
