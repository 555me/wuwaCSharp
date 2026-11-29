using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FriendProcessView : UiViewBase
{
	private class EFriendProcessViewComponents
	{
		public const int HeadPhotoItem = 0;

		public const int HeadFrameSprite = 1;

		public const int NameText = 2;

		public const int BracketNameParent = 3;

		public const int BracketNameText = 4;

		public const int LevelNumberText = 5;

		public const int ChatBtn = 6;

		public const int LevelText = 7;

		public const int BlockShowItem = 8;

		public const int GirdLayout = 9;

		public const int Title = 10;

		public const int SignText = 11;

		public const int PlayStationItem = 12;

		public const int PlayStationText = 13;

		public const int PlayerTitleItem = 14;

		public const int PlayStationTexture = 15;

		public const int PcItem = 16;

		public const int TexCard = 17;

		public const int XboxButton = 18;

		public const int XboxText = 19;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FriendProcessView _003C_003E4__this;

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
			FriendProcessView friendProcessView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					friendProcessView.TitleItem = new PlayerTitleItem();
					UniTask val = friendProcessView.TitleItem.CreateThenShowByActorAsync(((UActorComponent)friendProcessView.GetItem(14)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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

	private GenericLayoutNew<PersonalOptionItem>? PersonalOptionItemLayout;

	private PersonalOptionItem? UnShieldBtn;

	private PersonalOptionItem? ShieldBtn;

	private PersonalOptionItem? BlockBtn;

	private PersonalOptionItem? DeleteFriendBtn;

	private PersonalOptionItem? ReportBtn;

	private PersonalOptionItem? LookCardBtn;

	private PersonalOptionItem? ChangeRemarkBtn;

	private PlayerHeadItem? HeadPhotoItem;

	private PlayerTitleItem? TitleItem;

	public FriendProcessView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 19;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIGridLayout));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (19, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action(OnClickChatBtn));
		num++;
		span2[num] = (18, new Action(OnClickXboxButton));
		BtnBindInfo = list2;
	}

	private void OnClickXboxButton()
	{
		FriendData selectedPlayerOrItemInstance = FriendModel.Instance.GetSelectedPlayerOrItemInstance();
		if (selectedPlayerOrItemInstance != null)
		{
			KuroSdkController.Instance.OpenProfileCard(selectedPlayerOrItemInstance.GetSdkUserId());
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpdateFriendViewShow, (Action)CallBackUpdateFriendViewShow);
		EventSystem.Instance.Add<int>(EEventName.OnAddMutePlayer, RefreshShieldState);
		EventSystem.Instance.Add<int>(EEventName.OnRemoveMutePlayer, RefreshShieldState);
		EventSystem.Instance.Add(EEventName.UpdateBlackListShow, (Action)RefreshBlackBtn);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateFriendViewShow, (Action)CallBackUpdateFriendViewShow);
		EventSystem.Instance.Remove(EEventName.OnAddMutePlayer, (Delegate)new Action<int>(RefreshShieldState));
		EventSystem.Instance.Remove(EEventName.OnRemoveMutePlayer, (Delegate)new Action<int>(RefreshShieldState));
		EventSystem.Instance.Remove(EEventName.UpdateBlackListShow, (Action)RefreshBlackBtn);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		HeadPhotoItem = new PlayerHeadItem(((UActorComponent)GetItem(0)).GetOwner());
		GetText(4).SetText("", true);
		RefreshPersonalOptionItemLayout();
		FriendModel instance = FriendModel.Instance;
		FriendData selectedPlayerOrItemInstance = instance.GetSelectedPlayerOrItemInstance();
		instance.CachePlayerData = selectedPlayerOrItemInstance;
		EventSystem.Instance.Emit(EEventName.CsSyncCachePlayerData);
		UpdatePlayerDataShow();
	}

	private void RefreshPersonalOptionItemLayout()
	{
		if (PersonalOptionItemLayout != null)
		{
			PersonalOptionItemLayout.ClearChildren();
		}
		PersonalOptionItemLayout = new GenericLayoutNew<PersonalOptionItem>((UUILayoutBase)(object)GetGridLayout(9), InitPersonalOptionItem);
		PersonalOptionItemLayout.RebuildLayoutByDataNew(GetOptionDataList().ToArray());
	}

	private List<int> GetOptionDataList()
	{
		List<int> processViewFunctionList = FriendConfig.Instance.GetProcessViewFunctionList();
		List<int> list = new List<int>();
		foreach (int item in processViewFunctionList)
		{
			if (item != 12 || FunctionModel.Instance.IsOpen(10060))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private ILayoutItem<PersonalOptionItem> InitPersonalOptionItem(object optionIntId, UUIItem uiItem, int index)
	{
		int num = (int)optionIntId;
		PersonalOptionItem personalOptionItem = new PersonalOptionItem(uiItem);
		personalOptionItem.Refresh(num, isSelected: false, index);
		switch (num)
		{
		case 1:
			UnShieldBtn = personalOptionItem;
			break;
		case 2:
			ShieldBtn = personalOptionItem;
			break;
		case 3:
			BlockBtn = personalOptionItem;
			break;
		case 4:
			DeleteFriendBtn = personalOptionItem;
			break;
		case 5:
			ReportBtn = personalOptionItem;
			break;
		case 12:
			LookCardBtn = personalOptionItem;
			break;
		case 13:
			ChangeRemarkBtn = personalOptionItem;
			break;
		}
		return new LayoutItem<PersonalOptionItem>
		{
			Key = index,
			Value = personalOptionItem
		};
	}

	private void UpdatePlayerDataShow()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		FriendData cachePlayerData = FriendModel.Instance.CachePlayerData;
		ShowNecessaryItem();
		HeadPhotoItem.RefreshByHeadPhotoId(cachePlayerData.PlayerHeadPhoto);
		GetText(5).SetText(cachePlayerData.PlayerLevel.ToString(), true);
		RefreshShieldState(cachePlayerData.PlayerId);
		TitleItem.Refresh(cachePlayerData.PlayerTitleId, cachePlayerData.PlayerTitleStarLevel, cachePlayerData.PlayerSex);
		int curCard = cachePlayerData.CurCard;
		if (curCard > 0)
		{
			Nullable config = ConfigBackgroundCardById.GetConfig(curCard, true);
			BackgroundCard value = config.Value;
			SetTextureByPath(value.FunctionViewCardPath, GetTexture(17));
		}
	}

	public void RefreshMute()
	{
		FriendData selectedPlayerOrItemInstance = FriendModel.Instance.GetSelectedPlayerOrItemInstance();
		bool uIActive = ChatModel.Instance.IsInMute(selectedPlayerOrItemInstance.PlayerId);
		GetItem(8).SetUIActive(uIActive);
	}

	private void RefreshName()
	{
		FriendModel instance = FriendModel.Instance;
		UUIText text = GetText(2);
		if (FriendController.Instance.CheckRemarkIsValid(instance.GetSelectedPlayerOrItemInstance().FriendRemark))
		{
			text.SetText("(" + instance.GetSelectedPlayerOrItemInstance().FriendRemark + ")", true);
			((UUIItem)text).useChangeColor = true;
		}
		else
		{
			text.SetText(instance.GetSelectedPlayerOrItemInstance().PlayerName, true);
			((UUIItem)text).useChangeColor = false;
		}
	}

	private void RefreshPlayStationItem()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance?.NeedShowThirdPartyId() == true)
		{
			bool flag = FriendModel.Instance.GetSelectedPlayerOrItemInstance().GetSdkUserId() != "";
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetUIActive(flag && Info.Instance.IsPs5Platform());
			}
			UUIButtonComponent? button = GetButton(18);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag && Info.Instance.IsXboxPlatform());
			}
			string sdkOnlineId = FriendModel.Instance.GetSelectedPlayerOrItemInstance().GetSdkOnlineId();
			if (flag && Info.Instance.IsPs5Platform())
			{
				UUIText? text = GetText(13);
				if (text != null)
				{
					text.SetText(sdkOnlineId, true);
				}
			}
			else if (flag && Info.Instance.IsXboxPlatform())
			{
				UUIText? text2 = GetText(19);
				if (text2 != null)
				{
					text2.SetText(sdkOnlineId, true);
				}
			}
			UUIItem? item2 = GetItem(16);
			if (item2 != null)
			{
				item2.SetUIActive(!flag);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(12);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(16);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
		}
	}

	private void RefreshSign()
	{
		FriendModel instance = FriendModel.Instance;
		string text = instance.GetSelectedPlayerOrItemInstance()?.Signature;
		UUIText text2 = GetText(11);
		if (text != null && text != "")
		{
			text2.SetText(text, true);
		}
		else if (instance.GetSelectedPlayerOrItemInstance()?.PlayerId != FunctionModel.Instance.PlayerId)
		{
			if (text2 != null)
			{
				text2.SetText("", true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalText(text2, "EmptySign");
		}
	}

	private void ShowNecessaryItem()
	{
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		FriendModel instance = FriendModel.Instance;
		EFriendFilter? filterState = instance.FilterState;
		EUiViewName? showingView = instance.ShowingView;
		RefreshName();
		RefreshSign();
		RefreshPlayStationItem();
		ChangeRemarkBtn.GetRootItem().SetUIActive(instance.IsMyFriend(instance.GetSelectedPlayerOrItemInstance().PlayerId));
		ShieldBtn.GetRootItem().SetUIActive(((showingView == EUiViewName.FriendView || showingView == EUiViewName.FriendSearchView) && filterState == EFriendFilter.FriendList) || filterState == EFriendFilter.FriendRequest);
		ReportBtn.GetRootItem().SetUIActive(true);
		if (showingView == EUiViewName.FriendView || showingView == EUiViewName.FriendSearchView || showingView == EUiViewName.FriendBlackListView)
		{
			RefreshBlackBtn();
		}
		DeleteFriendBtn.GetRootItem().SetUIActive(instance.IsMyFriend(instance.GetSelectedPlayerOrItemInstance().PlayerId));
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(instance.IsMyFriend(instance.GetSelectedPlayerOrItemInstance().PlayerId));
		LookCardBtn?.SetActive(visibility: true);
	}

	private void RefreshBlackBtn()
	{
		FriendData cachePlayerData = FriendModel.Instance.CachePlayerData;
		if (!FriendModel.Instance.HasBlockedPlayer(cachePlayerData.PlayerId))
		{
			BlockBtn.GetRootItem().SetUIActive(true);
		}
		else
		{
			BlockBtn.GetRootItem().SetUIActive(false);
		}
	}

	private void RefreshShieldState(int playerId)
	{
		UnShieldBtn.GetRootItem().SetUIActive(false);
		ShieldBtn.GetRootItem().SetUIActive(false);
		EUiViewName? showingView = FriendModel.Instance.ShowingView;
		if (showingView == EUiViewName.FriendView || showingView == EUiViewName.FriendSearchView)
		{
			FriendData selectedPlayerOrItemInstance = FriendModel.Instance.GetSelectedPlayerOrItemInstance();
			if (playerId == selectedPlayerOrItemInstance?.PlayerId)
			{
				if (ChatModel.Instance.IsInMute(selectedPlayerOrItemInstance.PlayerId))
				{
					UnShieldBtn.GetRootItem().SetUIActive(true);
				}
				else
				{
					ShieldBtn.GetRootItem().SetUIActive(true);
				}
			}
		}
		RefreshMute();
	}

	private void OnClickChatBtn()
	{
		FriendData selectedPlayerOrItemInstance = FriendModel.Instance.GetSelectedPlayerOrItemInstance();
		if (selectedPlayerOrItemInstance != null)
		{
			UiManager.Instance.CloseView(EUiViewName.FriendProcessView);
			if (UiManager.Instance.IsViewShow(EUiViewName.FriendSearchView))
			{
				UiManager.Instance.CloseView(EUiViewName.FriendSearchView);
			}
			ChatController.Instance.OpenFriendChat(selectedPlayerOrItemInstance.PlayerId);
		}
	}

	private void CallBackUpdateFriendViewShow()
	{
		if (FriendModel.Instance.GetSelectedPlayerOrItemInstance() == null)
		{
			CloseMe();
		}
		else
		{
			UpdatePlayerDataShow();
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (PersonalOptionItemLayout != null)
		{
			PersonalOptionItemLayout.ClearChildren();
			PersonalOptionItemLayout = null;
		}
	}
}
