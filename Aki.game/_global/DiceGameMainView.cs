using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DiceGameMainView : UiViewBase
{
	private enum EComponents
	{
		Caption,
		RewardButton,
		RankPanel,
		CollectButton,
		CollectCountText,
		AssemblyButton,
		NewBadgeSlotHint,
		OpponentsButton,
		RankButton,
		CollectRedDot,
		ConstructRedDot,
		OpponentsRedDot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMainView CS_0024_003C_003E8__locals19 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals19.Caption = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals19.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_009a;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_015a;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_015a:
					val.GetResult();
					CS_0024_003C_003E8__locals19.RankPanel = new DiceGameEntryRankPanel();
					val2 = CS_0024_003C_003E8__locals19.RankPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					break;
					IL_009a:
					val.GetResult();
					CS_0024_003C_003E8__locals19.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals19.CloseMe();
					});
					CS_0024_003C_003E8__locals19.Caption.CreateHomeBtn(EUiViewName.DiceGameMainView);
					CS_0024_003C_003E8__locals19.Caption.SetHelpCallBack(CS_0024_003C_003E8__locals19.OpenHelp);
					CS_0024_003C_003E8__locals19.RewardButton = new DiceGameRewardEntryPanel();
					val2 = CS_0024_003C_003E8__locals19.RewardButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(1)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_015a;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals19.ActivityId = ((CS_0024_003C_003E8__locals19.OpenParam is int num2) ? num2 : 0);
				DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(CS_0024_003C_003E8__locals19.ActivityId);
				if (activityData != null)
				{
					CS_0024_003C_003E8__locals19.Caption.SetTitleLocalText(activityData.GetTitleTextId());
				}
				UUIItem? item = CS_0024_003C_003E8__locals19.GetItem(9);
				if (item != null)
				{
					item.SetUIActive(false);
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

	private PopupCaptionItem? Caption;

	private DiceGameRewardEntryPanel? RewardButton;

	private DiceGameEntryRankPanel? RankPanel;

	private int ActivityId;

	public static DiceGameMainView? Instance => DiceGameMatchController.Instance.MainView;

	public DiceGameMainView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OpenCollect));
		num++;
		span2[num] = (5, new Action(OpenAssembly));
		num++;
		span2[num] = (7, new Action(OpenOpponents));
		num++;
		span2[num] = (8, new Action(OpenRank));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		DiceGameMatchController.Instance.MainView = this;
		Refresh();
	}

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
		EventSystem.Instance.Add<int>(EEventName.RefreshDiceGameRedDot, OnRefreshRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
		EventSystem.Instance.Remove<int>(EEventName.RefreshDiceGameRedDot, OnRefreshRedDot);
	}

	private void OnRefreshRedDot(int activityId)
	{
		if (activityId == ActivityId)
		{
			RefreshRedDots();
		}
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (activityId == ActivityId)
		{
			Refresh();
		}
	}

	private void RefreshRedDots()
	{
		DiceGameModel instance = DiceGameModel.Instance;
		RewardButton?.SetRedDotVisible(instance.HasClaimableReward(ActivityId));
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(instance.HasConstructRedDot(ActivityId));
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(instance.HasUnusedNewBadgeSlot(ActivityId));
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(instance.HasNewNpc(ActivityId));
		}
	}

	private void Refresh()
	{
		DiceGameViewData viewData = DiceGameModel.Instance.GetViewData(ActivityId);
		RefreshCollectCount(viewData);
		RewardButton?.SetData(ActivityId, OpenReward);
		RefreshRedDots();
		int playerRankLevel = DiceGameConfig.Instance.GetPlayerRankLevel(ActivityId, (viewData?.RankInfo?.RankLevel).GetValueOrDefault());
		RankPanel?.Refresh(ActivityId, playerRankLevel, useSmallIcon: false, showStars: true, showRankEffect: true);
	}

	private void RefreshCollectCount(DiceGameViewData? snapshot)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (DiceGameDice item in DiceGameConfig.Instance.GetAllDice())
		{
			DiceGameDice current = item;
			if (current.CategoryId != 0)
			{
				num2++;
				if (snapshot != null && NoLinq.Contains<int>((IEnumerable<int>)snapshot.UnlockDiceConfig, current.Id))
				{
					num++;
				}
			}
		}
		foreach (DiceGameBadge allBadge in DiceGameConfig.Instance.GetAllBadges())
		{
			DiceGameBadge current2 = allBadge;
			if (current2.CategoryId != 0)
			{
				num2++;
				if (snapshot != null && NoLinq.Contains<int>((IEnumerable<int>)snapshot.UnlockBadgeConfig, current2.Id))
				{
					num++;
				}
			}
		}
		foreach (DiceGameCoreBadge coreBadge in DiceGameConfig.Instance.GetCoreBadges(ActivityId))
		{
			DiceGameCoreBadge current3 = coreBadge;
			if (current3.Obtainable && current3.CategoryId != 0)
			{
				num2++;
				if (snapshot != null && NoLinq.Contains<int>((IEnumerable<int>)snapshot.UnlockCoreBadgeConfig, current3.Id))
				{
					num++;
				}
			}
		}
		foreach (DiceGameWeather weather in DiceGameConfig.Instance.GetWeathers(ActivityId))
		{
			DiceGameWeather current4 = weather;
			if (current4.CategoryId != 0)
			{
				num2++;
				if (snapshot != null && NoLinq.Contains<int>((IEnumerable<int>)snapshot.UnlockWeather, current4.Id))
				{
					num++;
				}
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "PrefabTextItem_1090321532_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
	}

	private void OpenHelp()
	{
		DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(ActivityId);
		if (activityData != null)
		{
			HelpController.Instance.OpenHelpById(activityData.GetHelpId());
		}
	}

	private void OpenReward()
	{
		OpenView(EUiViewName.DiceGameRewardView);
	}

	private void OpenCollect()
	{
		OpenView(EUiViewName.DiceGameCollectView);
	}

	private void OpenAssembly()
	{
		OpenView(EUiViewName.DiceGameAssemblyView);
	}

	private void OpenOpponents()
	{
		DiceGameEntryController.OpenNpcMap(ActivityId, 0, EDiceGameMapOpenSource.Main);
	}

	private void OpenRank()
	{
		OpenView(EUiViewName.DiceGameRankMainView);
	}

	private void OpenView(EUiViewName viewName)
	{
		if (ActivityId > 0)
		{
			UiManager.Instance.OpenView(viewName, ActivityId);
		}
	}

	protected override void OnAfterHideImplementImplement()
	{
		if (DiceGameMatchController.Instance.MainView == this)
		{
			DiceGameMatchController.Instance.MainView = null;
		}
	}

	protected override void OnBeforeDestroy()
	{
		RewardButton = null;
		base.OnBeforeDestroy();
	}
}
