using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Friend;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FriendItem : GridProxyAbstract<FriendItemSt>
{
	private class EItemComponents
	{
		public const int HeadPhotoItem = 0;

		public const int ShieldNode = 1;

		public const int NameText = 2;

		public const int LevelText = 3;

		public const int OnlineStateSprite = 4;

		public const int OnlineStateText = 5;

		public const int FirstButtonItem = 6;

		public const int SecondButtonItem = 7;

		public const int PlayerTextureBg = 8;

		public const int PlayerSignText = 9;

		public const int TeamItem = 10;

		public const int ConfirmBtnItem = 11;

		public const int FriendItemButton = 12;

		public const int SignItem = 13;

		public const int ThirdButtonItem = 14;

		public const int ForthButtonItem = 15;

		public const int FifthButtonItem = 16;

		public const int ThirdPartyTexture = 17;

		public const int ThirdPartyText = 18;

		public const int PcItem = 19;

		public const int PlayerTitleItem = 20;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FriendItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FriendItem friendItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					friendItem.TitleItem = new PlayerTitleItem();
					UniTask val = friendItem.TitleItem.CreateThenShowByActorAsync(((UActorComponent)friendItem.GetItem(20)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__15>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private ButtonAndTextItem? ConfirmBtn;

	private TeamItem? TeamItem;

	private readonly Action<int>? OnInvite;

	private readonly string? InviteBtnTextId;

	protected int FriendInstanceId;

	protected EUiViewName? BelongView;

	private List<int>? RequestSendIdList;

	private PlayerHeadItem? HeadPhotoItem;

	private PlayerTitleItem? TitleItem;

	private readonly List<ButtonAndSpriteItem> ButtonList = new List<ButtonAndSpriteItem>();

	private readonly List<FunctionButtonInfo> ButtonInfoList = new List<FunctionButtonInfo>();

	private bool IsInBlackList;

	public FriendItem(EUiViewName belongView, UUIItem? uiItem = null, Action<int>? onInvite = null, string? inviteBtnTextId = null)
	{
		BelongView = belongView;
		OnInvite = onInvite;
		InviteBtnTextId = inviteBtnTextId;
		FriendModel.Instance.ShowingView = BelongView;
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 21;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (12, new Action(OnClickFriendItemBtn));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__15))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ConfirmBtn = new ButtonAndTextItem(GetItem(11));
		TeamItem = new TeamItem(GetItem(10));
		ConfirmBtn.BindCallback(OnClickConfirmButton);
		HeadPhotoItem = new PlayerHeadItem(((UActorComponent)GetItem(0)).GetOwner());
		List<UUIItem> list = new List<UUIItem>();
		list.Add(GetItem(6));
		list.Add(GetItem(7));
		list.Add(GetItem(14));
		list.Add(GetItem(15));
		list.Add(GetItem(16));
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			ButtonList.Add(new ButtonAndSpriteItem(list[i]));
		}
		ButtonInfoList.Add(new FunctionButtonInfo("SP_RefuseFriend", GetRefuseButtonState, OnClickRefuseBtn));
		ButtonInfoList.Add(new FunctionButtonInfo("SP_RemoveFriend", GetRemoveButtonState, OnClickRemoveBtn));
		ButtonInfoList.Add(new FunctionButtonInfo("SP_AddFriend", GetAddButtonState, OnClickAddBtn));
		ButtonInfoList.Add(new FunctionButtonInfo("SP_AgreeFriend", GetAgreeButtonState, OnClickAgreeBtn));
		ButtonInfoList.Add(new FunctionButtonInfo("SP_ChatFriend", GetChatButtonState, OnClickChatButton));
	}

	private void OnClickConfirmButton()
	{
		if (GetPlayerData().PlayerIsOnline)
		{
			if (OnInvite != null)
			{
				OnInvite(GetPlayerData().PlayerId);
			}
			else if (IfCanEnterOtherWorld())
			{
				OnlineController.Instance.ApplyJoinWorldRequest(GetPlayerData().PlayerId, (WorldEnterWay)0);
			}
		}
	}

	public override void Refresh(FriendItemSt playerData, bool isSelected, int gridIndex)
	{
		UpdateItem(playerData.Id);
		if (playerData.OperationType == EFriendItemOperation.SendApply)
		{
			RefreshOnSent();
		}
		else if (playerData.OperationType == EFriendItemOperation.Approve || playerData.OperationType == EFriendItemOperation.Refuse)
		{
			RefreshButtonList();
		}
	}

	public void RefreshMute()
	{
		bool uIActive = ChatModel.Instance.IsInMute(GetPlayerData().PlayerId);
		GetItem(1).SetUIActive(uIActive);
	}

	private void UpdateItem(int playerDataId)
	{
		FriendInstanceId = playerDataId;
		FriendData playerData = GetPlayerData();
		ShowNecessaryItem();
		if (playerData != null)
		{
			HeadPhotoItem.RefreshByHeadPhotoId(playerData.PlayerHeadPhoto);
			GetText(3).SetText("Lv." + playerData.PlayerLevel, true);
			if (IsInBlackList)
			{
				PlayerTitleItem? titleItem = TitleItem;
				if (titleItem != null)
				{
					titleItem.GetRootItem().SetUIActive(false);
				}
			}
			else
			{
				TitleItem?.Refresh(playerData.PlayerTitleId, playerData.PlayerTitleStarLevel, playerData.PlayerSex);
			}
		}
		RefreshOnlineStateShow();
	}

	private void ShowNecessaryItem()
	{
		RefreshMute();
		RefreshRedPoint();
		RefreshName();
		RefreshConfirmButtonText();
		RefreshConfirmButtonShowState();
		RefreshButtonList();
		RefreshTeamItem();
		RefreshPlayerSign();
		RefreshCurdCard();
		RefreshThirdPartyItem();
		RefreshPcItem();
	}

	private void RefreshPlayerSign()
	{
		GetText(9).SetText(GetPlayerData().Signature, true);
		GetItem(13).SetUIActive(GetPlayerData().Signature.Length > 0);
	}

	private void RefreshCurdCard()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		int curCard = GetPlayerData().CurCard;
		if (curCard > 0)
		{
			Nullable config = ConfigBackgroundCardById.GetConfig(curCard, true);
			BackgroundCard value = config.Value;
			SetTextureByPath(value.LongCardPath, GetTexture(8));
		}
	}

	private void RefreshTeamItem()
	{
		if (FriendModel.Instance.FilterState != EFriendFilter.RecentMultiple)
		{
			TeamItem.SetActive(visibility: false);
			return;
		}
		TeamItem.SetActive(visibility: true);
		TeamItem.RefreshView(GetPlayerData());
	}

	private bool UpdateButton(ButtonAndSpriteItem button, FunctionButtonInfo buttonInfo)
	{
		if (buttonInfo.StateFunc())
		{
			button.RefreshSprite(buttonInfo.SpritePath);
			button.BindCallback(buttonInfo.CallBack);
			return true;
		}
		return false;
	}

	private void RefreshButtonList()
	{
		for (int i = 0; i < ButtonList.Count; i++)
		{
			ButtonAndSpriteItem buttonAndSpriteItem = ButtonList[i];
			FunctionButtonInfo functionButtonInfo = ButtonInfoList[i];
			UpdateButton(buttonAndSpriteItem, functionButtonInfo);
			bool uIActive = functionButtonInfo.StateFunc();
			buttonAndSpriteItem.GetRootItem().SetUIActive(uIActive);
		}
	}

	private bool GetChatButtonState()
	{
		return FriendModel.Instance.IsMyFriend(GetPlayerData().PlayerId);
	}

	private bool GetRemoveButtonState()
	{
		return BelongView == EUiViewName.FriendBlackListView;
	}

	private bool GetRefuseButtonState()
	{
		if (FriendModel.Instance.FilterState == EFriendFilter.FriendRequest && BelongView == EUiViewName.FriendView)
		{
			return true;
		}
		EUiViewName? belongView = BelongView;
		EUiViewName friendSearchView = EUiViewName.FriendSearchView;
		if (belongView.HasValue && belongView.GetValueOrDefault() == friendSearchView && FriendModel.Instance.HasFriendApplication(GetPlayerData().PlayerId))
		{
			return true;
		}
		return false;
	}

	private bool GetAddButtonState()
	{
		if (FriendModel.Instance.IsMyFriend(GetPlayerData().PlayerId))
		{
			return false;
		}
		if (FriendModel.Instance.HasFriendApplication(GetPlayerData().PlayerId))
		{
			return false;
		}
		if (BelongView == EUiViewName.FriendSearchView)
		{
			return true;
		}
		if (FriendModel.Instance.FilterState == EFriendFilter.RecentMultiple && BelongView == EUiViewName.FriendView)
		{
			return true;
		}
		return false;
	}

	private bool GetAgreeButtonState()
	{
		if (FriendModel.Instance.FilterState == EFriendFilter.FriendRequest && BelongView == EUiViewName.FriendView)
		{
			return true;
		}
		EUiViewName? belongView = BelongView;
		EUiViewName friendSearchView = EUiViewName.FriendSearchView;
		if (belongView.HasValue && belongView.GetValueOrDefault() == friendSearchView && FriendModel.Instance.HasFriendApplication(GetPlayerData().PlayerId))
		{
			return true;
		}
		return false;
	}

	private void RefreshConfirmButtonShowState()
	{
		bool flag = false;
		EUiViewName? belongView = BelongView;
		EUiViewName friendView = EUiViewName.FriendView;
		if (belongView.HasValue && belongView.GetValueOrDefault() == friendView && (FriendModel.Instance.FilterState == EFriendFilter.FriendList || FriendModel.Instance.FilterState == EFriendFilter.RecentMultiple))
		{
			flag = true;
		}
		ConfirmBtn.SetActive(flag);
		if (flag)
		{
			RefreshConfirmButtonEnable();
		}
	}

	private void RefreshConfirmButtonEnable()
	{
		ConfirmBtn.RefreshEnable(GetPlayerData().PlayerIsOnline && IfCanEnterOtherWorld() && FunctionModel.Instance.IsOpen(10021));
	}

	private void RefreshConfirmButtonText()
	{
		if (!FunctionModel.Instance.IsOpen(10021))
		{
			ConfirmBtn.RefreshText("FriendOnlineDisable");
		}
		else if (!GetPlayerData().PlayerIsOnline)
		{
			ConfirmBtn.RefreshText("OfflineText");
		}
		else if (!IfCanEnterOtherWorld())
		{
			ConfirmBtn.RefreshText("ApplyBtnDisable", GetPlayerData().WorldLevel - OnlineModel.Instance.EnterDiff);
		}
		else
		{
			ConfirmBtn.RefreshText(InviteBtnTextId ?? "FriendApplyJoin");
		}
	}

	private bool IfCanEnterOtherWorld()
	{
		return OnlineModel.Instance.CanJoinOtherWorld(WorldLevelModel.Instance.OriginWorldLevel, GetPlayerData().WorldLevel);
	}

	private void RefreshName()
	{
		UUIText text = GetText(2);
		if (FriendController.Instance.CheckRemarkIsValid(GetPlayerData()?.FriendRemark ?? ""))
		{
			text.SetText("(" + GetPlayerData().FriendRemark + ")", true);
		}
		else
		{
			text.SetText(GetPlayerData()?.PlayerName ?? "", true);
		}
	}

	private void RefreshRedPoint()
	{
	}

	private void RefreshOnlineStateShow()
	{
		bool playerIsOnline = GetPlayerData().PlayerIsOnline;
		UUIText text = GetText(5);
		if (BelongView == EUiViewName.FriendBlackListView)
		{
			text.SetText("", true);
		}
		else if (playerIsOnline)
		{
			LguiUtil.Instance.SetLocalText(text, "FriendOnline");
		}
		else
		{
			FriendData playerData = GetPlayerData();
			if (playerData.PlayerLastOfflineTime == 0L)
			{
				text.SetText("", true);
			}
			else
			{
				(string, int) offlineStrAndGap = FriendModel.GetOfflineStrAndGap(playerData.PlayerLastOfflineTime);
				LguiUtil.Instance.SetLocalText(text, offlineStrAndGap.Item1, new _003C_003Ez__ReadOnlySingleElementList<object>(offlineStrAndGap.Item2));
			}
		}
		((UUIItem)GetText(2)).useChangeColor = !playerIsOnline;
		((UUIItem)GetText(3)).useChangeColor = !playerIsOnline;
		((UUIItem)text).useChangeColor = !playerIsOnline;
		RefreshOnLinePoint();
	}

	private void RefreshOnLinePoint()
	{
		UUISprite sprite = GetSprite(4);
		bool uIActive = true;
		string text = null;
		if (!(BelongView == EUiViewName.FriendBlackListView))
		{
			text = ((!GetPlayerData().PlayerIsOnline) ? "SP_FriendOffline" : "SP_FriendOnline");
		}
		else
		{
			uIActive = false;
		}
		((UUIItem)sprite).SetUIActive(uIActive);
		if (!string.IsNullOrEmpty(text))
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(text);
			SetSpriteByPath(resourcePath, sprite, setSize: false);
		}
	}

	private FriendData? GetPlayerData()
	{
		return FriendModel.Instance.GetSelectedPlayerOrItemInstance(FriendInstanceId, BelongView);
	}

	private void OnClickRefuseBtn()
	{
		FriendData? selectedPlayerOrItemInstance = FriendModel.Instance.GetSelectedPlayerOrItemInstance(FriendInstanceId);
		if (selectedPlayerOrItemInstance == null || !selectedPlayerOrItemInstance.Debug)
		{
			FriendData playerData = GetPlayerData();
			if (playerData != null)
			{
				RequestSendIdList = new List<int>();
				RequestSendIdList.Add(playerData.PlayerId);
				FriendController.Instance.RequestFriendApplyHandle(RequestSendIdList, (FriendApplyOperator)1);
			}
			else
			{
				FriendController.Instance.LocalRemoveApplicationFriend(FriendInstanceId);
				GenericPromptController.Instance.ShowPromptByCode("FriendRequestOutOfDate");
			}
		}
	}

	private void OnClickAgreeBtn()
	{
		FriendData playerData = GetPlayerData();
		if (FriendModel.Instance.HasFriend(FriendInstanceId))
		{
			FriendController.Instance.LocalRemoveApplicationFriend(FriendInstanceId);
			if (playerData != null)
			{
				EventSystem.Instance.Emit(EEventName.ApplicationHandled, EFriendItemOperation.Approve, (IReadOnlyList<int>)new _003C_003Ez__ReadOnlySingleElementList<int>(playerData.PlayerId));
			}
		}
		FriendData? selectedPlayerOrItemInstance = FriendModel.Instance.GetSelectedPlayerOrItemInstance(FriendInstanceId);
		if (selectedPlayerOrItemInstance != null && selectedPlayerOrItemInstance.Debug)
		{
			return;
		}
		if (playerData != null)
		{
			int friendListCount = FriendModel.Instance.GetFriendListCount();
			int friendLimitByViewType = FriendConfig.Instance.GetFriendLimitByViewType(EFriendFilter.FriendList);
			if (friendListCount + 1 > friendLimitByViewType)
			{
				GenericPromptController.Instance.ShowPromptByCode("FriendListFull");
				return;
			}
			RequestSendIdList = new List<int>();
			RequestSendIdList.Add(playerData.PlayerId);
			FriendController.Instance.RequestFriendApplyHandle(RequestSendIdList, (FriendApplyOperator)0);
		}
		else
		{
			FriendController.Instance.LocalRemoveApplicationFriend(FriendInstanceId);
			GenericPromptController.Instance.ShowPromptByCode("FriendRequestOutOfDate");
		}
	}

	private void OnClickAddBtn()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		FriendData? selectedPlayerOrItemInstance = FriendModel.Instance.GetSelectedPlayerOrItemInstance(FriendInstanceId);
		if (selectedPlayerOrItemInstance != null && selectedPlayerOrItemInstance.Debug)
		{
			return;
		}
		FriendApplyWay fromWhere = (FriendApplyWay)0;
		EUiViewName? belongView = BelongView;
		EUiViewName friendView = EUiViewName.FriendView;
		if (belongView.HasValue && belongView.GetValueOrDefault() == friendView && FriendModel.Instance.FilterState == EFriendFilter.RecentMultiple)
		{
			fromWhere = (FriendApplyWay)1;
		}
		FriendData playerData = GetPlayerData();
		if (playerData != null)
		{
			int friendListCount = FriendModel.Instance.GetFriendListCount();
			int friendLimitByViewType = FriendConfig.Instance.GetFriendLimitByViewType(EFriendFilter.FriendList);
			if (friendListCount + 1 > friendLimitByViewType)
			{
				GenericPromptController.Instance.ShowPromptByCode("FriendListFull");
			}
			else
			{
				FriendController.Instance.RequestFriendApplyAddSend(playerData.PlayerId, fromWhere);
			}
		}
	}

	private void OnClickRemoveBtn()
	{
		FriendData? selectedPlayerOrItemInstance = FriendModel.Instance.GetSelectedPlayerOrItemInstance(FriendInstanceId);
		if (selectedPlayerOrItemInstance == null || !selectedPlayerOrItemInstance.Debug)
		{
			FriendData playerData = GetPlayerData();
			if (playerData != null)
			{
				FriendController.Instance.RequestUnBlockPlayer(playerData.PlayerId);
			}
			else
			{
				GenericPromptController.Instance.ShowPromptByCode("IsNotBlockedPlayer");
			}
		}
	}

	private void OnClickChatButton()
	{
		FriendData playerData = GetPlayerData();
		if (playerData != null)
		{
			ChatController.Instance.OpenFriendChat(playerData.PlayerId);
		}
	}

	private void RefreshPcItem()
	{
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			if (GetPlayerData()?.GetSdkUserId() != "")
			{
				UUIItem? item = GetItem(19);
				if (item != null)
				{
					item.SetUIActive(false);
				}
			}
			else
			{
				UUIItem? item2 = GetItem(19);
				if (item2 != null)
				{
					item2.SetUIActive(true);
				}
			}
		}
		else
		{
			UUIItem? item3 = GetItem(19);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
		}
	}

	private void RefreshThirdPartyItem()
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			bool flag = GetPlayerData()?.GetSdkUserId() != "";
			UUITexture? texture = GetTexture(17);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(flag);
			}
			UUIText? text = GetText(18);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(flag);
			}
			if (flag)
			{
				string text2 = GetPlayerData()?.GetSdkOnlineId() ?? "";
				UUIText? text3 = GetText(18);
				if (text3 != null)
				{
					text3.SetText(text2, true);
				}
			}
			string thirdPartyLogoTexturePath = UiResourceConfig.Instance.GetThirdPartyLogoTexturePath(ELogoSize.Medium);
			SetTextureByPath(thirdPartyLogoTexturePath, GetTexture(17));
			string thirdPartyTextColor = UiResourceConfig.Instance.GetThirdPartyTextColor(EConsoleColorSet.Set2);
			UUIText? text4 = GetText(18);
			if (text4 != null)
			{
				((UUIItem)text4).SetColor(FColor.FromHex(thirdPartyTextColor));
			}
		}
		else
		{
			UUITexture? texture2 = GetTexture(17);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			UUIText? text5 = GetText(18);
			if (text5 != null)
			{
				((UUIItem)text5).SetUIActive(false);
			}
		}
	}

	private void OnClickFriendItemBtn()
	{
		FriendData? selectedPlayerOrItemInstance = FriendModel.Instance.GetSelectedPlayerOrItemInstance(FriendInstanceId);
		if (selectedPlayerOrItemInstance != null && selectedPlayerOrItemInstance.Debug)
		{
			return;
		}
		FriendData playerData = GetPlayerData();
		if (playerData == null)
		{
			ShowFindNullFriendTipsByViewType();
			EventSystem.Instance.Emit(EEventName.UpdateFriendViewShow);
			return;
		}
		int playerId = playerData.PlayerId;
		FriendController.Instance.RequestPlayerCurrentDeactivationState(playerId, (bool deactivation) =>
		{
			if (deactivation)
			{
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew("PlayerDeleteSelf", (string)null);
				GenericPromptController.Instance.ShowPromptByItsType<object>(EPromptSubViewType.FloatLinePrompt, null, null, new string[1] { localTextNew });
			}
			else
			{
				FriendModel.Instance.SelectedPlayerId = FriendInstanceId;
				FriendModel.Instance.SetCurrentOperationPlayerId(FriendInstanceId);
				FriendModel.Instance.ShowingView = BelongView;
				UiManager.Instance.OpenView(EUiViewName.FriendProcessView);
			}
		});
	}

	private void ShowFindNullFriendTipsByViewType()
	{
		EFriendFilter? filterState = FriendModel.Instance.FilterState;
		if (filterState == EFriendFilter.FriendList)
		{
			GenericPromptController.Instance.ShowPromptByCode("FriendDeleteEach");
		}
		else if (filterState == EFriendFilter.FriendRequest)
		{
			GenericPromptController.Instance.ShowPromptByCode("FriendRequestOutOfDate");
		}
	}

	private void RefreshOnSent()
	{
		if (FriendModel.Instance.CurrentApplyFriendListHasPlayer(FriendInstanceId))
		{
			RefreshButtonList();
		}
	}

	public void SetIsInBlackList(bool isInBlackList)
	{
		IsInBlackList = isInBlackList;
	}
}
