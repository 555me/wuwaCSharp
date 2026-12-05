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

public class OnlineProcessView : UiViewBase
{
	private enum EOnlineProcessViewComponents
	{
		HeadPhotoItem,
		HeadFrameSprite,
		NameText,
		BracketNameParent,
		BracketNameText,
		LevelNumberText,
		ChatBtn,
		LevelText,
		BlockShowItem,
		GirdLayout,
		Title,
		SignText,
		PlayStationItem,
		PlayStationText,
		PlayerTitleItem,
		PlayStationTexture,
		PcItem,
		TexCard,
		XboxButton,
		XboxText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OnlineProcessView _003C_003E4__this;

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
			OnlineProcessView onlineProcessView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					onlineProcessView.TitleItem = new PlayerTitleItem();
					UniTask val = onlineProcessView.TitleItem.CreateThenShowByActorAsync(((UActorComponent)onlineProcessView.GetItem(14)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	public OnlineProcessView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 20;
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
		span[num2] = (10, typeof(UUIText));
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
		string text = OnlineModel.Instance.CachePlayerData?.ThirdPartyUserId;
		if (!string.IsNullOrEmpty(text))
		{
			KuroSdkController.Instance.OpenProfileCard(text);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		HeadPhotoItem = new PlayerHeadItem(((UActorComponent)GetItem(0)).GetOwner());
		GetText(4).SetText("", true);
		LguiUtil.Instance.SetLocalTextNew(GetText(10), "OnlineProcessTitle");
		RefreshPersonalOptionItemLayout();
		UpdatePlayerDataShow();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpdateFriendViewShow, (Action)CallBackUpdateFriendViewShow);
		EventSystem.Instance.Add<int>(EEventName.OnAddMutePlayer, RefreshShieldState);
		EventSystem.Instance.Add<int>(EEventName.OnRemoveMutePlayer, RefreshShieldState);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateFriendViewShow, (Action)CallBackUpdateFriendViewShow);
		EventSystem.Instance.Remove(EEventName.OnAddMutePlayer, (Delegate)new Action<int>(RefreshShieldState));
		EventSystem.Instance.Remove(EEventName.OnRemoveMutePlayer, (Delegate)new Action<int>(RefreshShieldState));
	}

	private void RefreshPersonalOptionItemLayout()
	{
		if (PersonalOptionItemLayout != null)
		{
			PersonalOptionItemLayout.ClearChildren();
		}
		PersonalOptionItemLayout = new GenericLayoutNew<PersonalOptionItem>((UUILayoutBase)(object)GetGridLayout(9), InitPersonalOptionItem);
		PersonalOptionItemLayout.RebuildLayoutByDataNew(GetOptionDataList());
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

	private ILayoutItem<PersonalOptionItem> InitPersonalOptionItem(object optionId, UUIItem uiItem, int index)
	{
		PersonalOptionItem personalOptionItem = new PersonalOptionItem(uiItem);
		personalOptionItem.Refresh((int)optionId, isSelected: false, index);
		if ((EPersonalOptionDefine)optionId == EPersonalOptionDefine.UnShield)
		{
			UnShieldBtn = personalOptionItem;
		}
		else if ((EPersonalOptionDefine)optionId == EPersonalOptionDefine.Shield)
		{
			ShieldBtn = personalOptionItem;
		}
		else if ((EPersonalOptionDefine)optionId == EPersonalOptionDefine.Block)
		{
			BlockBtn = personalOptionItem;
		}
		else if ((EPersonalOptionDefine)optionId == EPersonalOptionDefine.DeleteFriend)
		{
			DeleteFriendBtn = personalOptionItem;
		}
		else if ((EPersonalOptionDefine)optionId == EPersonalOptionDefine.Report)
		{
			ReportBtn = personalOptionItem;
		}
		else if ((EPersonalOptionDefine)optionId == EPersonalOptionDefine.LookCard)
		{
			LookCardBtn = personalOptionItem;
		}
		else if ((EPersonalOptionDefine)optionId == EPersonalOptionDefine.ChangeRemark)
		{
			ChangeRemarkBtn = personalOptionItem;
		}
		return new LayoutItem<PersonalOptionItem>
		{
			Key = index,
			Value = personalOptionItem
		};
	}

	private void UpdatePlayerDataShow()
	{
		IOnlinePlayerData cachePlayerData = OnlineModel.Instance.CachePlayerData;
		FriendModel.Instance.SelectedPlayerId = cachePlayerData.PlayerId;
		FriendModel.Instance.SetCurrentOperationPlayerId(cachePlayerData.PlayerId);
		ShowNecessaryItem();
		HeadPhotoItem.RefreshByHeadPhotoId(cachePlayerData.HeadId);
		GetText(5).SetText(cachePlayerData.Level.ToString(), true);
		RefreshShieldState(cachePlayerData.PlayerId);
	}

	public void RefreshMute()
	{
		IOnlinePlayerData cachePlayerData = OnlineModel.Instance.CachePlayerData;
		bool uIActive = ChatModel.Instance.IsInMute(cachePlayerData.PlayerId);
		GetItem(8).SetUIActive(uIActive);
	}

	private void RefreshName()
	{
		IOnlinePlayerData cachePlayerData = OnlineModel.Instance.CachePlayerData;
		bool flag = FriendModel.Instance.IsMyFriend(cachePlayerData.PlayerId);
		UUIText text = GetText(2);
		if (flag)
		{
			string text2 = FriendModel.Instance.GetFriendById(cachePlayerData.PlayerId)?.FriendRemark;
			if (text2 != null && text2 != "")
			{
				text.SetText("(" + text2 + ")", true);
				((UUIItem)text).useChangeColor = true;
			}
			else
			{
				text.SetText(cachePlayerData?.Name, true);
				((UUIItem)text).useChangeColor = false;
			}
		}
		else
		{
			text.SetText(cachePlayerData?.Name, true);
			((UUIItem)text).useChangeColor = false;
		}
	}

	private void RefreshSign()
	{
		string text = OnlineModel.Instance.CachePlayerData?.Signature;
		UUIText text2 = GetText(11);
		if (text != null && text != "")
		{
			text2.SetText(text, true);
		}
		else
		{
			text2.SetText("", true);
		}
	}

	private void RefreshPlayStationItem()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.NeedShowThirdPartyId())
		{
			bool flag = OnlineModel.Instance.CachePlayerData?.ThirdPartyUserId != "";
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
			string thirdPartyUserId = OnlineModel.Instance.CachePlayerData.ThirdPartyUserId;
			if (flag && Info.Instance.IsPs5Platform())
			{
				UUIText? text = GetText(13);
				if (text != null)
				{
					text.SetText(thirdPartyUserId, true);
				}
			}
			else if (flag && Info.Instance.IsXboxPlatform())
			{
				UUIText? text2 = GetText(19);
				if (text2 != null)
				{
					text2.SetText(thirdPartyUserId, true);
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

	private void RefreshPlayerTitle()
	{
		IOnlinePlayerData cachePlayerData = OnlineModel.Instance.CachePlayerData;
		TitleItem?.Refresh(cachePlayerData?.PlayerTitleId, cachePlayerData?.PlayerTitleStarLevel, cachePlayerData?.Sex);
	}

	private void RefreshPlayerCard()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		IOnlinePlayerData cachePlayerData = OnlineModel.Instance.CachePlayerData;
		if (cachePlayerData != null)
		{
			Nullable config = ConfigBackgroundCardById.GetConfig(cachePlayerData.CurUsingCardId, true);
			if (config.HasValue)
			{
				BackgroundCard value = config.Value;
				SetTextureByPath(value.FunctionViewCardPath, GetTexture(17));
			}
		}
	}

	private void ShowNecessaryItem()
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		IOnlinePlayerData cachePlayerData = OnlineModel.Instance.CachePlayerData;
		RefreshName();
		RefreshSign();
		RefreshPlayStationItem();
		RefreshPlayerTitle();
		RefreshPlayerCard();
		bool uIActive = FriendModel.Instance.IsMyFriend(cachePlayerData.PlayerId);
		ChangeRemarkBtn.GetRootItem().SetUIActive(uIActive);
		ShieldBtn.GetRootItem().SetUIActive(false);
		ReportBtn.GetRootItem().SetUIActive(true);
		BlockBtn.GetRootItem().SetUIActive(false);
		DeleteFriendBtn.GetRootItem().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(uIActive);
		LookCardBtn?.SetActive(visibility: true);
	}

	private void RefreshShieldState(int playerId)
	{
		UnShieldBtn.GetRootItem().SetUIActive(false);
		ShieldBtn.GetRootItem().SetUIActive(false);
		IOnlinePlayerData cachePlayerData = OnlineModel.Instance.CachePlayerData;
		if (playerId == cachePlayerData?.PlayerId)
		{
			ChatModel.Instance.IsInMute(cachePlayerData.PlayerId);
		}
		RefreshMute();
	}

	private void OnClickChatBtn()
	{
		UiManager.Instance.CloseView(EUiViewName.OnlineProcessView);
		ChatController.Instance.OpenFriendChat(OnlineModel.Instance.CachePlayerData.PlayerId);
	}

	private void CallBackUpdateFriendViewShow()
	{
		if (OnlineModel.Instance.CachePlayerData == null)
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
