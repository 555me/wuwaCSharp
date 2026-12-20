using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Prepare;

public class DartsPrepareView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplementImplement_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPrepareView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPrepareView dartsPrepareView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = DartsController.Instance.WaitForPrepareOpen();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplementImplement_003Ed__17>(ref val2, ref this);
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
				DartsPrepareSnapshot prepareSnapshot = DartsController.Instance.GetPrepareSnapshot();
				if (prepareSnapshot != null)
				{
					dartsPrepareView.RefreshSnapshot(prepareSnapshot);
				}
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
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPrepareView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsPrepareView dartsPrepareView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dartsPrepareView.Caption = new PopupCaptionItem();
					dartsPrepareView.OpponentList = new DartsOpponentListPanel
					{
						SelectCallback = dartsPrepareView.OnSelectOpponent
					};
					dartsPrepareView.FirstChallengeModes = new DartsModeGroupPanel
					{
						SelectCallback = dartsPrepareView.OnSelectMode
					};
					dartsPrepareView.OpponentDetail = new DartsOpponentDetailPanel
					{
						SelectCallback = dartsPrepareView.OnSelectMode
					};
					dartsPrepareView.LockedPanel = new FunctionalPanelConditionLock();
					dartsPrepareView.StartButton = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						dartsPrepareView.Caption.CreateThenShowByActorAsync(((UActorComponent)dartsPrepareView.GetItem(0)).GetOwner()),
						dartsPrepareView.OpponentList.CreateThenShowByActorAsync(((UActorComponent)dartsPrepareView.GetItem(3)).GetOwner()),
						dartsPrepareView.FirstChallengeModes.CreateThenShowByActorAsync(((UActorComponent)dartsPrepareView.GetItem(4)).GetOwner()),
						dartsPrepareView.OpponentDetail.CreateThenShowByActorAsync(((UActorComponent)dartsPrepareView.GetItem(5)).GetOwner()),
						dartsPrepareView.LockedPanel.CreateThenShowByActorAsync(((UActorComponent)dartsPrepareView.GetItem(11)).GetOwner()),
						dartsPrepareView.StartButton.CreateThenShowByActorAsync(((UActorComponent)dartsPrepareView.GetItem(12)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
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

	private const string SWITCH_SEQUENCE = "Switch";

	private PopupCaptionItem? Caption;

	private DartsOpponentListPanel? OpponentList;

	private DartsModeGroupPanel? FirstChallengeModes;

	private DartsOpponentDetailPanel? OpponentDetail;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	private CommonItemSmallItemGrid? SelectedDart;

	private FunctionalPanelConditionLock? LockedPanel;

	private ButtonItem? StartButton;

	private DartsPrepareSnapshot? Snapshot;

	public DartsPrepareView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action(OnOpenDartSelect));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		Caption?.SetCloseCallBack(OnExit);
		Caption?.SetHelpBtnActive(state: true);
		Caption?.SetHelpCallBack(OnOpenRule);
		LockedPanel?.SetButtonVisible(bVisible: false);
		StartButton?.SetFunction(OnStartMatch);
		StartButton?.SetRedDotVisible(bVisible: false);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(6);
		Func<CommonItemSmallItemGrid> gridProxyCreateFunction = CreateRewardItem;
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: false, (UUILayoutBase?)(object)GetHorizontalLayout(7));
		SelectedDart = new CommonItemSmallItemGrid();
		SelectedDart.Initialize(((UActorComponent)GetItem(9)).GetOwner());
		SelectedDart.SetAllowClickBack(isAllow: false);
		SelectedDart.BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
		{
			OnOpenDartSelect();
		});
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<DartsPrepareSnapshot>(EEventName.DartsPrepareSnapshotChanged, OnSnapshotChanged);
		EventSystem.Instance.Add<string, bool>(EEventName.DartsPrepareStartFailed, OnStartFailed);
		EventSystem.Instance.Add<int, bool, bool>(EEventName.DartsDartNewStateChanged, OnDartNewStateChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<DartsPrepareSnapshot>(EEventName.DartsPrepareSnapshotChanged, OnSnapshotChanged);
		EventSystem.Instance.Remove<string, bool>(EEventName.DartsPrepareStartFailed, OnStartFailed);
		EventSystem.Instance.Remove<int, bool, bool>(EEventName.DartsDartNewStateChanged, OnDartNewStateChanged);
	}

	protected override void OnBeforeShow()
	{
		DartsPrepareSnapshot prepareSnapshot = DartsController.Instance.GetPrepareSnapshot();
		if (prepareSnapshot != null)
		{
			RefreshSnapshot(prepareSnapshot);
		}
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplementImplement_003Ed__17))]
	protected override UniTask OnBeforeShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplementImplement_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplementImplement_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshSnapshot(DartsPrepareSnapshot snapshot)
	{
		Snapshot = snapshot;
		if (!string.IsNullOrEmpty(snapshot.TitleTextId))
		{
			Caption?.SetTitleByTextIdAndArgNew(snapshot.TitleTextId);
		}
		DartsOpponentDisplayData opponent = snapshot.Opponents.Find((DartsOpponentDisplayData item) => item.OpponentId == snapshot.SelectedOpponentId);
		DartsDartDisplayData dart = snapshot.Darts.Find((DartsDartDisplayData item) => item.DartItemId == snapshot.SelectedDartId);
		RefreshChallengeState(snapshot, opponent);
		RefreshRewards(snapshot);
		RefreshSelectedDart(dart, snapshot.Darts.Exists((DartsDartDisplayData item) => item.IsNew));
		RefreshStartState(snapshot, opponent);
	}

	private void RefreshChallengeState(DartsPrepareSnapshot snapshot, DartsOpponentDisplayData? opponent)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		OpponentList?.Refresh(snapshot.Opponents, snapshot.SelectedOpponentId);
		FirstChallengeModes?.Refresh(snapshot.Modes, snapshot.SelectedMode);
		OpponentDetail?.Refresh(opponent, snapshot.Modes, snapshot.SelectedMode);
		bool uIActive = snapshot.LayoutMode != EDartsPrepareLayoutMode.PlayableRole;
		bool flag = snapshot.LayoutMode == EDartsPrepareLayoutMode.PlayableRole;
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive);
		}
		UUIItem? item4 = GetItem(4);
		if (item4 != null)
		{
			item4.SetUIActive(flag);
		}
		UUIItem? item5 = GetItem(5);
		if (item5 != null)
		{
			item5.SetUIActive(true);
		}
		OpponentDetail?.SetModeListActive(!flag);
	}

	private void RefreshStartState(DartsPrepareSnapshot snapshot, DartsOpponentDisplayData? opponent)
	{
		DartsModeDisplayData dartsModeDisplayData = snapshot.Modes.Find((DartsModeDisplayData mode) => mode.Mode == snapshot.SelectedMode);
		bool flag = opponent != null && opponent.CanChallenge && (dartsModeDisplayData?.IsUnlocked ?? false);
		bool flag2 = snapshot.StartState == EDartsPrepareStartState.LocalChecking || snapshot.StartState == EDartsPrepareStartState.Requesting;
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		string text = ((dartsModeDisplayData != null && !dartsModeDisplayData.IsUnlocked) ? (dartsModeDisplayData.LockedDescTextId ?? opponent?.LockedDescTextId) : opponent?.LockedDescTextId);
		if (!flag && !string.IsNullOrEmpty(text))
		{
			LockedPanel?.SetTextByTextId(text);
		}
		else if (!flag)
		{
			LockedPanel?.SetTextByText("");
		}
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		StartButton?.SetLocalTextNew("Text_StartBattle_Text");
		StartButton?.SetEnableClick((!flag2 & flag) && snapshot.SelectedLevelId.HasValue);
	}

	private void RefreshRewards(DartsPrepareSnapshot snapshot)
	{
		List<TItem> list = new List<TItem>();
		foreach (DartsRewardItem item in snapshot.RewardPreview)
		{
			list.Add(new TItem(new InventoryDefine.GetItemData(item.ItemId, 0), item.Count));
		}
		bool flag = list.Count > 0;
		RewardScroll?.SetActive(flag);
		if (!flag)
		{
			return;
		}
		RewardScroll?.RefreshByData(list, () =>
		{
			foreach (CommonItemSmallItemGrid item2 in RewardScroll?.GetScrollItemList() ?? new List<CommonItemSmallItemGrid>())
			{
				item2.SetReceivedVisible(snapshot.IsRewardClaimed);
			}
		});
	}

	private void RefreshSelectedDart(DartsDartDisplayData? dart, bool hasNewDart)
	{
		bool flag = dart != null;
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIText? text = GetText(13);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(flag);
		}
		if (flag)
		{
			SelectedDart?.RefreshByConfigId(dart.RelatedItemId);
			SelectedDart?.SetRedDotVisible(hasNewDart);
			LguiUtil.Instance.SetLocalTextNew(GetText(13), dart.NameTextId);
		}
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnSnapshotChanged(DartsPrepareSnapshot snapshot)
	{
		RefreshSnapshot(snapshot);
	}

	private void OnStartFailed(string text, bool recoverable)
	{
		ScrollingTipsController.Instance.ShowTipsByText(text);
		if (!recoverable)
		{
			StartButton?.SetEnableClick(state: false);
		}
	}

	private void OnDartNewStateChanged(int dartItemId, bool isNew, bool hasEntryRedDot)
	{
		SelectedDart?.SetRedDotVisible(hasEntryRedDot);
	}

	private void OnSelectOpponent(string opponentId)
	{
		bool flag = Snapshot?.SelectedOpponentId != opponentId;
		if (DartsController.Instance.SelectPreparedOpponent(opponentId).Success & flag)
		{
			PlayOrReplaySequence("Switch");
		}
	}

	private void OnSelectMode(EDartsMode mode)
	{
		DartsController.Instance.SelectPreparedMode(mode);
	}

	private void OnOpenDartSelect()
	{
		UiManager.Instance.OpenView(EUiViewName.DartsDartSelectView);
	}

	private void OnStartMatch(int data)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		DartsPrepareSnapshot? snapshot = Snapshot;
		if (snapshot == null || !snapshot.SelectedDartId.HasValue)
		{
			ScrollingTipsController.Instance.ShowTipsByText("NeedSelectDart");
		}
		else
		{
			UniTaskExtensions.Forget(DartsController.Instance.RequestStartPreparedMatch());
		}
	}

	private void OnOpenRule()
	{
		DartsPrepareSnapshot snapshot = Snapshot;
		if (snapshot != null)
		{
			HelpController.Instance.OpenHelpById(snapshot.HelpId);
		}
	}

	private void OnExit()
	{
		DartsController.Instance.ClosePrepare();
	}
}
