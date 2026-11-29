using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FriendView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EFriendViewComponents
	{
		public const int TabComponent = 0;

		public const int FriendCountText = 1;

		public const int FriendScrollView = 2;

		public const int FriendItemModel = 3;

		public const int FriendListEmptyBox = 4;

		public const int EmptyText = 5;

		public const int ConfirmBtnItem = 6;

		public const int CancelBtnItem = 7;

		public const int MyUIDText = 8;

		public const int CopyUIDBtn = 9;

		public const int SwitchPlayStationShowToggle = 10;

		public const int SwitchPlayStationShowToggleText = 11;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitFilter_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FriendView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FriendView friendView = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					friendView.FilterConfigList = FriendConfig.Instance.GetAllFilterConfigDuplicate();
					friendView.FilterConfigList.Sort((FriendFilter aConfig, FriendFilter bConfig) => aConfig.Id - bConfig.Id);
					CommonTabComponentData<CommonTabItem> data = new CommonTabComponentData<CommonTabItem>(friendView.ProxyCreate, friendView.ToggleCallBack, friendView.GetCommonData);
					friendView.TabComponent = new TabComponentWithCaptionItem<CommonTabItem>(friendView.GetItem(0), data, friendView.CloseClick);
					int count = friendView.FilterConfigList.Count;
					List<CommonTabItemData> list = friendView.TabComponent.CreateTabItemDataByLength(count);
					for (int num2 = 0; num2 < count; num2++)
					{
						FriendFilter val = friendView.FilterConfigList[num2];
						if (val.Id == 2)
						{
							list[num2].RedDotName = ERedDotName.FriendNewApplication;
						}
					}
					UniTask val2 = friendView.TabComponent.RefreshTabItemAsync(list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitFilter_003Ed__20>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				friendView.TabComponent.SelectToggleByIndex(0);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FriendView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FriendView friendView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (Info.Instance.IsHomeConsolePlatform())
					{
						UUIButtonComponent? button = friendView.GetButton(9);
						if (button != null)
						{
							((UUISelectableComponent)button).SetSelfInteractive(false);
						}
					}
					friendView.FriendScrollView = TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)friendView.GetLoopScrollViewComponent(2)).RootUIComp);
					friendView.ConfirmButtonItem = new ButtonItem(friendView.GetItem(6));
					friendView.CancelButtonItem = new ButtonItem(friendView.GetItem(7));
					UUIItem item = friendView.GetItem(3);
					UUILoopScrollViewComponent? loopScrollViewComponent = friendView.GetLoopScrollViewComponent(2);
					AActor owner = ((UActorComponent)item).GetOwner();
					friendView.FriendScrollListLayout = new LoopScrollView<FriendItem, FriendItemSt>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), friendView.CreateFriendItem, isAsync: true);
					friendView.RefreshPlayStationShowToggle();
					UniTask val = friendView.InitFilter();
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

	private List<FriendItemSt>? PlayerSortedIdList;

	private LoopScrollView<FriendItem, FriendItemSt>? FriendScrollListLayout;

	private List<FriendItemSt>? FriendApplicationItemList;

	private ButtonItem? ConfirmButtonItem;

	private ButtonItem? CancelButtonItem;

	private TimerHandle? AllAgreeButtonMaskTimerId;

	private TimerHandle? AllIgnoreButtonMaskTimerId;

	private List<int>? RequestSendIdList;

	private List<FriendFilter> FilterConfigList = new List<FriendFilter>();

	private TabComponentWithCaptionItem<CommonTabItem>? TabComponent;

	private UUIItem? FriendScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (11, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickCopyUid));
		num++;
		span2[num] = (10, new Action<EToggleState>(OnClickSwitchToggle));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.UpdateFriendViewShow, (Action)CallBackUpdateFriendViewShow);
		EventSystem.Instance.Add(EEventName.FriendApplicationListUpdate, (Action)CallBackFriendApplyListUpdate);
		EventSystem.Instance.Add<int>(EEventName.OnAddMutePlayer, RefreshItemMuteState);
		EventSystem.Instance.Add<int>(EEventName.OnRemoveMutePlayer, RefreshItemMuteState);
		EventSystem.Instance.Add(EEventName.UpdateRecentlyTeamDataEvent, (Action)RefreshRecentlyTeamView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.UpdateFriendViewShow, (Action)CallBackUpdateFriendViewShow);
		EventSystem.Instance.Remove(EEventName.FriendApplicationListUpdate, (Action)CallBackFriendApplyListUpdate);
		EventSystem.Instance.Remove(EEventName.OnAddMutePlayer, (Delegate)new Action<int>(RefreshItemMuteState));
		EventSystem.Instance.Remove(EEventName.OnRemoveMutePlayer, (Delegate)new Action<int>(RefreshItemMuteState));
		EventSystem.Instance.Remove(EEventName.UpdateRecentlyTeamDataEvent, (Action)RefreshRecentlyTeamView);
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

	protected override void OnBeforeShow()
	{
		RefreshShow();
	}

	protected override void OnBeforeDestroy()
	{
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		FilterConfigList.Clear();
		if (FriendScrollListLayout != null)
		{
			FriendScrollListLayout = null;
		}
		((ModelBase)FriendModel.Instance).Clear();
		EventSystem.Instance.Emit(EEventName.RefreshFriendApplicationRedDot);
		FriendModel.Instance.ClearTestFriendData();
	}

	private FriendItem CreateFriendItem()
	{
		FriendViewOpenParam friendViewOpenParam = OpenParam as FriendViewOpenParam;
		return new FriendItem(ViewInfo.Name, null, friendViewOpenParam?.OnInvite, friendViewOpenParam?.InviteBtnTextId);
	}

	[AsyncStateMachine(typeof(_003CInitFilter_003Ed__20))]
	private UniTask InitFilter()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitFilter_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitFilter_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void CloseClick()
	{
		CloseMe();
	}

	private CommonTabItem ProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	private void ToggleCallBack(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		FriendFilter val = FilterConfigList[index];
		FriendModel.Instance.FilterState = (EFriendFilter)val.Id;
		RefreshShow();
	}

	private CommonTabData GetCommonData(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		FriendFilter val = FilterConfigList[index];
		string textId = null;
		if (val.Id == 1)
		{
			textId = TextConfig.Instance.GetTextContentIdById("FriendFriend");
		}
		else if (val.Id == 2)
		{
			textId = TextConfig.Instance.GetTextContentIdById("FriendApplicationList");
		}
		else if (val.Id == 3)
		{
			textId = TextConfig.Instance.GetTextContentIdById("FriendRecentMultiplayerGame");
		}
		return new CommonTabData(val.IconPath, new CommonTabTitleData(textId));
	}

	private void RefreshShow()
	{
		FriendModel instance = FriendModel.Instance;
		ShowCurrentStateNecessaryItem();
		switch (instance.FilterState)
		{
		case EFriendFilter.FriendList:
			PlayerSortedIdList = FriendController.Instance.CreateFriendItemSt(instance.GetFriendSortedListIds(), EFriendItemOperation.Default);
			RefreshScroller(PlayerSortedIdList);
			ConfirmButtonItem.SetEnableClick(state: true);
			CancelButtonItem.SetEnableClick(state: true);
			ShowFriendsCount();
			break;
		case EFriendFilter.FriendRequest:
			PlayerSortedIdList = FriendController.Instance.CreateFriendItemSt(instance.GetFriendApplyListIds(), EFriendItemOperation.Default);
			FriendApplicationItemList = PlayerSortedIdList;
			RefreshScroller(PlayerSortedIdList);
			ConfirmButtonItem.SetEnableClick(PlayerSortedIdList.Count > 0);
			CancelButtonItem.SetEnableClick(PlayerSortedIdList.Count > 0);
			FriendModel.Instance.MarkDirtyNewApplications();
			ShowFriendsCount();
			break;
		case EFriendFilter.RecentMultiple:
		{
			UUIItem? friendScrollView = FriendScrollView;
			if (friendScrollView != null)
			{
				friendScrollView.SetUIActive(false);
			}
			FriendController.Instance.RequestFriendRecentlyTeam();
			break;
		}
		}
		LguiUtil.Instance.SetLocalText(GetText(8), "FriendMyUid", new _003C_003Ez__ReadOnlySingleElementList<object>(PlayerInfoModel.Instance.GetId().ToString()));
		EventSystem.Instance.Emit(EEventName.RefreshFriendApplicationRedDot);
	}

	private void RefreshBtnShowState()
	{
		bool active = false;
		switch (FriendModel.Instance.FilterState)
		{
		case EFriendFilter.FriendList:
			active = true;
			ConfirmButtonItem.SetLocalText("FriendAddFriend");
			ConfirmButtonItem.SetFunction(OnClickAddFriendBtn);
			CancelButtonItem.SetLocalText("FriendBlackList");
			CancelButtonItem.SetFunction(OnClickBlackListBtn);
			break;
		case EFriendFilter.FriendRequest:
			active = true;
			ConfirmButtonItem.SetLocalText("FriendAllAccept");
			ConfirmButtonItem.SetFunction(OnClickAllAcceptBtn);
			CancelButtonItem.SetLocalText("FriendAllIgnore");
			CancelButtonItem.SetFunction(OnClickAllIgnoreBtn);
			break;
		}
		ConfirmButtonItem.SetActive(active);
		CancelButtonItem.SetActive(active);
	}

	private void ShowCurrentStateNecessaryItem()
	{
		EFriendFilter? filterState = FriendModel.Instance.FilterState;
		string textTableId = "FriendNotAvailableFriend";
		switch (filterState)
		{
		case EFriendFilter.FriendRequest:
			textTableId = "FriendNotAvailableFriendApplication";
			break;
		case EFriendFilter.RecentMultiple:
			textTableId = "FriendNotAvailableRecentTeammate";
			break;
		}
		LguiUtil.Instance.SetLocalText(GetText(5), textTableId);
		RefreshBtnShowState();
	}

	private void ShowFriendsCount()
	{
		int friendLimitByViewType = FriendConfig.Instance.GetFriendLimitByViewType(FriendModel.Instance.FilterState.Value);
		UUIText text = GetText(1);
		int count = PlayerSortedIdList.Count;
		EFriendFilter? filterState = FriendModel.Instance.FilterState;
		string textTableId = "FriendCount";
		switch (filterState)
		{
		case EFriendFilter.FriendRequest:
			textTableId = "FriendApplicationCount";
			break;
		case EFriendFilter.RecentMultiple:
			textTableId = "FriendMultiplayerCount";
			break;
		}
		LguiUtil.Instance.SetLocalText(text, textTableId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { count, friendLimitByViewType }));
		GetItem(4).SetUIActive(count <= 0);
	}

	private void OnClickAddFriendBtn(int num)
	{
		EFriendFilter? filterState = FriendModel.Instance.FilterState;
		UiPopViewData param = new UiPopViewData();
		if (filterState.HasValue)
		{
			EFriendFilter valueOrDefault = filterState.GetValueOrDefault();
			if (valueOrDefault != EFriendFilter.FriendList)
			{
				_ = 3;
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.FriendSearchView, param);
			}
		}
	}

	private void OnClickAllAcceptBtn(int num)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		ConfirmButtonItem.GetRootItem().SetRaycastTarget(false);
		if (AllAgreeButtonMaskTimerId != null && TimerSystem.GameplayTimeInstance.Has(AllAgreeButtonMaskTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(AllAgreeButtonMaskTimerId);
		}
		AllAgreeButtonMaskTimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float deltaTime) =>
		{
			ConfirmButtonItem.GetRootItem().SetRaycastTarget(true);
		}), 20f, (Stat)null, (string)null, true, 1f);
		RequestSendIdList = new List<int>();
		foreach (FriendItemSt friendApplicationItem in FriendApplicationItemList)
		{
			FriendData friendDataInApplicationById = FriendModel.Instance.GetFriendDataInApplicationById(friendApplicationItem.Id);
			if (friendDataInApplicationById != null && (friendDataInApplicationById == null || !friendDataInApplicationById.Debug))
			{
				RequestSendIdList.Add(friendApplicationItem.Id);
			}
		}
		FriendController.Instance.RequestFriendApplyHandle(RequestSendIdList, (FriendApplyOperator)0);
	}

	private void OnClickAllIgnoreBtn(int num)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.IgnoreAllFriendApplication);
		CancelButtonItem.GetRootItem().SetRaycastTarget(false);
		if (AllIgnoreButtonMaskTimerId != null && TimerSystem.GameplayTimeInstance.Has(AllIgnoreButtonMaskTimerId))
		{
			TimerSystem.GameplayTimeInstance.Remove(AllIgnoreButtonMaskTimerId);
		}
		AllIgnoreButtonMaskTimerId = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float deltaTime) =>
		{
			CancelButtonItem.GetRootItem().SetRaycastTarget(true);
		}), 20f, (Stat)null, (string)null, true, 1f);
		RequestSendIdList = new List<int>();
		confirmBoxDataNew.FunctionMap.Add(2, () =>
		{
			foreach (FriendItemSt friendApplicationItem in FriendApplicationItemList)
			{
				FriendData? friendDataInApplicationById = FriendModel.Instance.GetFriendDataInApplicationById(friendApplicationItem.Id);
				if (friendDataInApplicationById == null || !friendDataInApplicationById.Debug)
				{
					RequestSendIdList.Add(friendApplicationItem.Id);
				}
			}
			FriendController.Instance.RequestFriendApplyHandle(RequestSendIdList, (FriendApplyOperator)1);
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickBlackListBtn(int num)
	{
		EFriendFilter? filterState = FriendModel.Instance.FilterState;
		UiPopViewData param = new UiPopViewData();
		if (filterState.HasValue)
		{
			EFriendFilter valueOrDefault = filterState.GetValueOrDefault();
			if (valueOrDefault != EFriendFilter.FriendList)
			{
				_ = 3;
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.FriendBlackListView, param);
			}
		}
	}

	private void OnClickCopyUid()
	{
		GenericPromptController.Instance.ShowPromptByCode("CopiedMyUid");
		ULGUIBPLibrary.ClipBoardCopy(PlayerInfoModel.Instance.GetId().ToString());
	}

	private void CallBackUpdateFriendViewShow()
	{
		RefreshShow();
	}

	private void CallBackFriendApplyListUpdate()
	{
		if (FriendModel.Instance.FilterState == EFriendFilter.FriendRequest)
		{
			RefreshShow();
		}
	}

	private void RefreshItemMuteState(int playerId)
	{
		for (int i = 0; i < PlayerSortedIdList.Count; i++)
		{
			if (PlayerSortedIdList[i].Id == playerId)
			{
				FriendScrollListLayout.UnsafeGetGridProxy(i)?.RefreshMute();
				break;
			}
		}
	}

	private void RefreshScroller(List<FriendItemSt> friendData)
	{
		if (FriendScrollListLayout != null && friendData.Count > 0)
		{
			UUIItem? friendScrollView = FriendScrollView;
			if (friendScrollView != null)
			{
				friendScrollView.SetUIActive(true);
			}
			FriendScrollListLayout.RefreshByData(friendData);
		}
		else
		{
			UUIItem? friendScrollView2 = FriendScrollView;
			if (friendScrollView2 != null)
			{
				friendScrollView2.SetUIActive(false);
			}
		}
	}

	private void RefreshRecentlyTeamView()
	{
		PlayerSortedIdList = FriendController.Instance.CreateFriendItemSt(FriendModel.Instance.GetRecentlyTeamIds(), EFriendItemOperation.Default);
		RefreshScroller(PlayerSortedIdList);
		ShowFriendsCount();
	}

	private void OnClickSwitchToggle(EToggleState toggleState)
	{
		bool state = !KuroSdkController.Instance.GetSdkFriendOnlyState();
		KuroSdkController.Instance.SaveSdkFriendOnlyState(state);
		RefreshShow();
	}

	private void RefreshPlayStationShowToggle()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (KuroSdkController.Instance.SupportSwitchFriendShowType())
		{
			((ULGUIBehaviour)GetExtendToggle(10)).RootUIComp.Get().SetUIActive(true);
			((UUIItem)GetText(11)).SetUIActive(true);
			if (Info.Instance.IsPs5Platform())
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(11), "PlatformFriendOnly_PlayStation");
			}
			else if (Info.Instance.IsXboxPlatform())
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(11), "PlatformFriendOnly_Xbox");
			}
			RefreshToggleBySelectState();
		}
		else
		{
			((ULGUIBehaviour)GetExtendToggle(10)).RootUIComp.Get().SetUIActive(false);
			((UUIItem)GetText(11)).SetUIActive(false);
		}
	}

	private void RefreshToggleBySelectState()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(KuroSdkController.Instance.GetSdkFriendOnlyState() ? 1 : 0);
		GetExtendToggle(10).SetToggleState(val, false, false, false);
	}
}
