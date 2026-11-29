using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ChatRoomItem : GridProxyAbstract<ChatRoom>
{
	private class EChildType
	{
		public const int FriendExtendsToggle = 0;

		public const int FriendNameText = 1;

		public const int RedDotItem = 2;

		public const int ShieldItem = 3;

		public const int PlayerHeadItem = 4;

		public const int TeamHeadSprite = 5;

		public const int OfflineState = 6;

		public const int OnlineState = 7;

		public const int ThirdPartyTexture = 8;

		public const int PcItem = 9;
	}

	private EChatRoomType? ChatRoomType;

	private int OwnerId;

	private FriendData? FriendData;

	private PlayerHeadItem? PlayerHeadItem;

	private Action<EChatRoomType, int>? OnClickedCallback;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickFriendExtendsToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(4);
		PlayerHeadItem = new PlayerHeadItem(((UActorComponent)item).GetOwner());
	}

	protected override void OnBeforeDestroy()
	{
		FriendData = null;
		ChatRoomType = null;
		OwnerId = 0;
	}

	public override void Clear()
	{
	}

	private void OnClickFriendExtendsToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickedCallback?.Invoke(ChatRoomType.Value, OwnerId);
		}
	}

	public override void Refresh(ChatRoom chatRoom, bool isSelected, int gridIndex)
	{
		GetItem(6).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		((UUIBatchGeometryRenderable)GetSprite(5)).SetIsGray(false);
		if (chatRoom is PrivateChatRoom privateChatRoom)
		{
			int targetPlayerId = privateChatRoom.GetTargetPlayerId();
			FriendData = FriendModel.Instance.GetFriendById(targetPlayerId);
			if (FriendData == null)
			{
				return;
			}
			ChatRoomType = EChatRoomType.Private;
			OwnerId = FriendData.PlayerId;
			RefreshIsOnline(privateChatRoom);
		}
		else if (chatRoom is TeamChatRoom)
		{
			FriendData = null;
			ChatRoomType = EChatRoomType.Team;
			OwnerId = PlayerInfoModel.Instance.GetId().Value;
		}
		else if (chatRoom is WorldChatRoom)
		{
			FriendData = null;
			ChatRoomType = EChatRoomType.World;
			OwnerId = PlayerInfoModel.Instance.GetId().Value;
		}
		bool isShowRedDot = chatRoom.GetIsShowRedDot();
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(isShowRedDot);
		}
		RefreshPlayerTexture();
		RefreshPlayerName();
		RefreshMuteItem();
		RefreshThirdPartyItem();
		RefreshPcItem();
		if (isSelected)
		{
			SetToggleState((EToggleState)1);
		}
		else
		{
			SetToggleState((EToggleState)0);
		}
	}

	private void RefreshThirdPartyItem()
	{
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			bool uIActive = FriendData != null && !string.IsNullOrEmpty(FriendData?.GetSdkUserId());
			UUITexture? texture = GetTexture(8);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(uIActive);
			}
			string thirdPartyLogoTexturePath = UiResourceConfig.Instance.GetThirdPartyLogoTexturePath(ELogoSize.Medium);
			SetTextureByPath(thirdPartyLogoTexturePath, GetTexture(8));
		}
		else
		{
			UUITexture? texture2 = GetTexture(8);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
		}
	}

	private void RefreshPcItem()
	{
		if (!ChatRoomType.HasValue || ChatRoomType != EChatRoomType.Private)
		{
			UUIItem? item = GetItem(9);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		else if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			bool flag = FriendData != null && !string.IsNullOrEmpty(FriendData?.GetSdkUserId());
			UUIItem? item2 = GetItem(9);
			if (item2 != null)
			{
				item2.SetUIActive(!flag);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(9);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState((EToggleState)1);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState((EToggleState)0);
	}

	public void RefreshIsOnline(PrivateChatRoom? privateChatRoom)
	{
		UUIItem? item = GetItem(6);
		bool flag = privateChatRoom.IsOnline();
		item.SetUIActive(!flag);
		((UUIBatchGeometryRenderable)GetSprite(5)).SetIsGray(!flag);
		GetItem(7).SetUIActive(flag);
		PlayerHeadItem.SetIsGray(!flag);
	}

	public void RefreshPlayerTexture()
	{
		UUISprite sprite = GetSprite(5);
		if (ChatRoomType == EChatRoomType.Team)
		{
			((UUIItem)sprite).SetUIActive(true);
			PlayerHeadItem.SetActive(visibility: false);
			return;
		}
		if (ChatRoomType == EChatRoomType.World)
		{
			((UUIItem)sprite).SetUIActive(true);
			PlayerHeadItem.SetActive(visibility: false);
			return;
		}
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(false);
		}
		FriendData? friendData = FriendData;
		int? num = ((friendData != null) ? new int?(friendData.PlayerId) : PlayerInfoModel.Instance.GetId());
		if (!num.HasValue)
		{
			PlayerHeadItem.SetActive(visibility: false);
			return;
		}
		int? num2 = ChatModel.Instance.GetChatPlayerData(num.Value)?.GetPlayerIcon();
		if (num2.HasValue)
		{
			PlayerHeadItem.RefreshByRoleIdUseCard(num2.Value);
		}
		else
		{
			PlayerHeadItem.RefreshByPlayerId(num.Value, useCard: true);
		}
	}

	private void RefreshPlayerName()
	{
		UUIText text = GetText(1);
		if (ChatRoomType == EChatRoomType.Team)
		{
			LguiUtil.Instance.SetLocalText(text, "CurrentTeam");
			return;
		}
		if (ChatRoomType == EChatRoomType.World)
		{
			LguiUtil.Instance.SetLocalText(text, "CurrentTeam");
			return;
		}
		string friendRemark = FriendData.FriendRemark;
		if (StringUtils.IsEmpty(friendRemark))
		{
			string playerName = FriendData.PlayerName;
			text.SetText(playerName, true);
		}
		else
		{
			text.SetText(friendRemark, true);
		}
	}

	public void RefreshMuteItem()
	{
		UUIItem item = GetItem(3);
		if (FriendData == null)
		{
			item.SetUIActive(false);
			return;
		}
		bool uIActive = ChatModel.Instance.IsInMute(FriendData.PlayerId);
		item.SetUIActive(uIActive);
	}

	public void BindOnClicked(Action<EChatRoomType, int> onClicked)
	{
		OnClickedCallback = onClicked;
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null && extendToggle.GetToggleState() != state)
		{
			extendToggle.SetToggleState(state, false, false, false);
		}
	}
}
