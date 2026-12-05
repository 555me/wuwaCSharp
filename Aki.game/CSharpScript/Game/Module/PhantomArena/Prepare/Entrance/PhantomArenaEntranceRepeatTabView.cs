using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;

public class PhantomArenaEntranceRepeatTabView : PhantomArenaChildViewBase
{
	private class EComponent
	{
		public const int TextPointsAllTitle = 0;

		public const int TextPointsAll = 1;

		public const int TextChallenge = 2;

		public const int TextDesc = 3;

		public const int ScrollReward = 4;

		public const int ItemReward = 5;

		public const int TextPointsNow = 6;

		public const int ItemDropDown = 7;

		public const int BtnConfirmLeft = 8;

		public const int BtnConfirmRight = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaEntranceRepeatTabView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaEntranceRepeatTabView phantomArenaEntranceRepeatTabView = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					phantomArenaEntranceRepeatTabView.BtnCard = new ButtonItem();
					phantomArenaEntranceRepeatTabView.BtnCard.SetFunction(phantomArenaEntranceRepeatTabView.OnClickCard);
					val2 = phantomArenaEntranceRepeatTabView.BtnCard.CreateThenShowByActorAsync(((UActorComponent)phantomArenaEntranceRepeatTabView.GetItem(8)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00ad;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ad;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0142;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0142:
					val.GetResult();
					phantomArenaEntranceRepeatTabView.DropDownDifficulty = new CommonDropDown<GymChallengeData, GymChallengeData>(phantomArenaEntranceRepeatTabView.GetItem(7), (UUIItem uiItem, GymChallengeData data) => new DropDownItem(uiItem), (UUIItem uiItem) => new DropDownTitle(uiItem));
					phantomArenaEntranceRepeatTabView.DropDownDifficulty.SetOnCanChangeCall(phantomArenaEntranceRepeatTabView.OnCheckCanChange);
					val2 = phantomArenaEntranceRepeatTabView.DropDownDifficulty.Init();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_00ad:
					val.GetResult();
					phantomArenaEntranceRepeatTabView.BtnConfirm = new ButtonItem();
					phantomArenaEntranceRepeatTabView.BtnConfirm.SetFunction(phantomArenaEntranceRepeatTabView.OnClickConfirm);
					val2 = phantomArenaEntranceRepeatTabView.BtnConfirm.CreateThenShowByActorAsync(((UActorComponent)phantomArenaEntranceRepeatTabView.GetItem(9)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0142;
				}
				val.GetResult();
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

	private GymChallengeData? ChallengeData;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? LayoutReward;

	private CommonDropDown<GymChallengeData, GymChallengeData>? DropDownDifficulty;

	private ButtonItem? BtnCard;

	private ButtonItem? BtnConfirm;

	public new PhantomArenaEntranceViewModel ViewModel
	{
		get
		{
			return base.ViewModel as PhantomArenaEntranceViewModel;
		}
		set
		{
			base.ViewModel = value;
		}
	}

	private int ChallengeId => ChallengeData?.Id ?? (-1);

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIScrollViewWithScrollbarComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(4);
		Func<CommonItemSmallItemGrid> gridProxyCreateFunction = CreateRewardItem;
		AActor owner = ((UActorComponent)GetItem(5)).GetOwner();
		LayoutReward = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		PhantomArenaModel.Instance.SetGymRedDotChecked(7, ActivityId);
		ServerStorageUtil.OverrideLocalNumberToServerNumber(ELocalStoragePlayerKey.PhantomArenaRepeatLastIndex, (EClientStorageSystemIdType)86);
		int valueOrDefault = (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)86) as ServerStorageNumber).Get().GetValueOrDefault();
		List<GymChallengeData> challengeStateListByGymLevel = PhantomArenaModel.Instance.GetChallengeStateListByGymLevel(7, ActivityId);
		ChallengeData = challengeStateListByGymLevel[valueOrDefault];
		DropDownDifficulty.InitScroll(challengeStateListByGymLevel, GetDropDownItemData, valueOrDefault);
		DropDownDifficulty.SetShowType(ECommonDropDownShowType.Up);
		DropDownDifficulty.SetOnSelectCall(OnSelectDifficulty);
	}

	protected override void OnBeforeShow()
	{
		RefreshInfo();
		RefreshPoints();
		RefreshBtns();
	}

	private void RefreshInfo()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleChallenge phantomBattleChallenge = PhantomArenaConfig.Instance.GetPhantomBattleChallenge(ChallengeId);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), phantomBattleChallenge.ChallengeName);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), phantomBattleChallenge.NpcDesc);
		List<TItem> rewardListByChallengeId = PhantomArenaModel.Instance.GetRewardListByChallengeId(ChallengeId);
		LayoutReward.RefreshByData(rewardListByChallengeId);
		int masterLevel = PhantomArenaModel.Instance.GetMasterLevel(ActivityId);
		int repeatGymExpWeekLimitByLevel = PhantomArenaConfig.Instance.GetRepeatGymExpWeekLimitByLevel(masterLevel);
		int masterExpWeek = PhantomArenaModel.Instance.GetMasterExpWeek(ActivityId);
		LguiUtil.Instance.TrySetLocalTextNew(GetText(6), "PhantomBattle_1117", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { masterExpWeek, repeatGymExpWeekLimitByLevel }));
	}

	private void RefreshPoints()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "PhantomBattle_1106");
		int pointsItemId = PhantomArenaModel.Instance.GetPointsItemId(ActivityId);
		int commonItemCount = InventoryModel.Instance.GetCommonItemCount(pointsItemId);
		GetText(1).SetText(commonItemCount.ToString(), true);
	}

	private void RefreshBtns()
	{
		bool uiActive = FunctionModel.Instance.IsOpen(EFunctionType.PhantomArenaCard);
		BtnCard.SetUiActive(uiActive);
	}

	private void OnClickCard(int _)
	{
		PhantomArenaMainViewOpenParam param = new PhantomArenaMainViewOpenParam
		{
			ChallengeId = 0,
			OpenView = EPhantomArenaChildViewName.PhantomArenaDeckOverviewTabView,
			ActivityId = ActivityId
		};
		UiManager.Instance.OpenView(EUiViewName.PhantomArenaMainView, param);
	}

	private void OnClickConfirm(int _)
	{
		if (!PhantomArenaModel.Instance.GetRepeatChallengeOpen(ChallengeId))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PhantomBattle_1112");
		}
		else
		{
			ViewModel.SetRepeatChallenge(ChallengeId);
		}
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private bool OnCheckCanChange(int oldIndex, int newIndex)
	{
		if (oldIndex == newIndex)
		{
			return false;
		}
		return PhantomArenaModel.Instance.GetChallengeStateListByGymLevel(7, ActivityId)[newIndex].State != EChallengeState.Lock;
	}

	private void OnSelectDifficulty(int index, object data)
	{
		GymChallengeData challengeData = data as GymChallengeData;
		ChallengeData = challengeData;
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)86) as ServerStorageNumber).Set(index);
		RefreshInfo();
	}

	private GymChallengeData GetDropDownItemData(object data)
	{
		return data as GymChallengeData;
	}
}
