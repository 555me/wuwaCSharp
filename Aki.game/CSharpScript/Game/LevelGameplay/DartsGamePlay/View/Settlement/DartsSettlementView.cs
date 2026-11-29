using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Statistics;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Settlement;

public class DartsSettlementView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponent
	{
		Offset,
		Mode,
		Round,
		RoundAverage,
		LowTon,
		HatTrick,
		RewardScroll,
		RewardLayout,
		RewardTemplate,
		Exit,
		Retry,
		ThrowAverage,
		ThrowAverageIcon
	}

	private sealed class DartsSettlementTitleItem : UiPanelBase
	{
		private enum EComponent
		{
			Title = 2
		}

		private const string TITLE_TEXT_ID = "PrefabTextItem_398037981_Text";

		protected override void OnRegisterComponent()
		{
			int num = 1;
			List<(int, Type)> list = new List<(int, Type)>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = (2, typeof(UUIText));
			ComponentRegisterInfos = list;
		}

		public void SetTitle()
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "PrefabTextItem_398037981_Text");
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsSettlementView _003C_003E4__this;

		private DartsSettlementTitleItem _003CsettlementTitleItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsSettlementView dartsSettlementView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CsettlementTitleItem_003E5__2 = new DartsSettlementTitleItem();
					dartsSettlementView.SettlementTitleItem = _003CsettlementTitleItem_003E5__2;
					UniTask val = _003CsettlementTitleItem_003E5__2.CreateByResourceIdAsync("UiItem_ComSettlementTitle", dartsSettlementView.GetItem(0));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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
				_003CsettlementTitleItem_003E5__2.SetTitle();
				dartsSettlementView.AddChild(_003CsettlementTitleItem_003E5__2);
				UUIItem rootItem = _003CsettlementTitleItem_003E5__2.GetRootItem();
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					dartsSettlementView.SettlementTitleSequencePlayer = new LevelSequencePlayer(rootItem);
					_003CsettlementTitleItem_003E5__2.SetUiActive(visibility: true);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsettlementTitleItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsettlementTitleItem_003E5__2 = null;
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

	private const string MODE_301_TEXT = "301";

	private const string MODE_501_TEXT = "501";

	private const string MODE_701_TEXT = "701";

	private const string SCORE_FORMAT = "F2";

	private const string SETTLEMENT_TITLE_RESOURCE_ID = "UiItem_ComSettlementTitle";

	private List<TItem> RewardItems = new List<TItem>();

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	private DartsSettlementTitleItem? SettlementTitleItem;

	private LevelSequencePlayer? SettlementTitleSequencePlayer;

	private ButtonItem? ExitButtonItem;

	private ButtonItem? RetryButtonItem;

	private string? MatchId;

	private int MatchGeneration;

	private bool HasSettlementResult;

	private bool IsWin;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(9);
		ExitButtonItem = new ButtonItem((button != null) ? ((ULGUIBehaviour)button).RootUIComp.Get() : null);
		UUIButtonComponent? button2 = GetButton(10);
		RetryButtonItem = new ButtonItem((button2 != null) ? ((ULGUIBehaviour)button2).RootUIComp.Get() : null);
		ExitButtonItem.SetFunction((int _) =>
		{
			OnExit();
		});
		RetryButtonItem.SetFunction((int _) =>
		{
			OnRetry();
		});
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(6);
		Func<CommonItemSmallItemGrid> gridProxyCreateFunction = CreateRewardItem;
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: false, (UUILayoutBase?)(object)GetHorizontalLayout(7));
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<DartsFinishPayload, DartsStatsSnapshot>(EEventName.DartsSettlementRequested, OnSettlementRequested);
		EventSystem.Instance.Add<string, int, DartsSettlementRewardResult>(EEventName.DartsSettlementRewardUpdated, OnRewardUpdated);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<DartsFinishPayload, DartsStatsSnapshot>(EEventName.DartsSettlementRequested, OnSettlementRequested);
		EventSystem.Instance.Remove<string, int, DartsSettlementRewardResult>(EEventName.DartsSettlementRewardUpdated, OnRewardUpdated);
	}

	protected override void OnBeforeShow()
	{
		MatchId = null;
		MatchGeneration = 0;
		HasSettlementResult = false;
		IsWin = false;
		RewardItems = new List<TItem>();
		RewardScroll?.RefreshByData(RewardItems);
		RewardScroll?.SetActive(bActive: false);
		RecoverLocalSettlement();
		RecoverSettlementReward();
	}

	protected override UniTask OnPlayingStartSequenceAsync()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PlaySettlementTitleSequence();
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeDestroy()
	{
		SettlementTitleSequencePlayer?.Clear();
		SettlementTitleSequencePlayer = null;
		SettlementTitleItem = null;
		ExitButtonItem = null;
		RetryButtonItem = null;
	}

	private void RecoverLocalSettlement()
	{
		DartsModel instance = DartsModel.Instance;
		DartsFinishPayload dartsFinishPayload = instance?.MatchState.FinishPayload;
		DartsRuntimeConfig dartsRuntimeConfig = instance?.RuntimeConfig;
		if (dartsFinishPayload != null && dartsRuntimeConfig != null)
		{
			RefreshLocalResult(dartsFinishPayload, DartsStatsBuilder.Build(dartsFinishPayload, dartsRuntimeConfig.Rule));
		}
	}

	private void RecoverSettlementReward()
	{
		DartsSettlementRewardResult settlementRewardResult = DartsController.Instance.GetSettlementRewardResult();
		if (settlementRewardResult != null)
		{
			RefreshReward(settlementRewardResult);
		}
	}

	private void RefreshLocalResult(DartsFinishPayload result, DartsStatsSnapshot stats)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		MatchId = result.MatchId;
		MatchGeneration = result.MatchGeneration;
		HasSettlementResult = true;
		IsWin = result.Winner == EDartsSide.Player;
		if (IsShow)
		{
			PlaySettlementTitleSequence();
		}
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!IsWin);
			}
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(GetModeText(stats.Mode), true);
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			text2.SetText(stats.RoundsPlayed.ToString(), true);
		}
		UUIText? text3 = GetText(3);
		if (text3 != null)
		{
			text3.SetText(stats.RoundAverage.ToString("F2", CultureInfo.InvariantCulture) + " (", true);
		}
		UUIText? text4 = GetText(11);
		if (text4 != null)
		{
			text4.SetText(stats.ThrowAverage.ToString("F2", CultureInfo.InvariantCulture) + ")", true);
		}
		UUIText? text5 = GetText(5);
		if (text5 != null)
		{
			text5.SetText("x" + stats.HatTrickCount, true);
		}
		UUIText? text6 = GetText(4);
		if (text6 != null)
		{
			text6.SetText("x" + stats.LowTonCount, true);
		}
	}

	private void PlaySettlementTitleSequence()
	{
		if (HasSettlementResult)
		{
			SettlementTitleSequencePlayer?.PlayLevelSequenceByName(IsWin ? "Success" : "Fail");
		}
	}

	private void RefreshReward(DartsSettlementRewardResult result)
	{
		if (result.MatchGeneration != MatchGeneration || result.MatchId != MatchId)
		{
			return;
		}
		List<TItem> list = new List<TItem>(result.Rewards.Count);
		if (IsWin && result.State == EDartsRewardState.Confirmed)
		{
			foreach (DartsRewardItem reward in result.Rewards)
			{
				if (reward.ItemId > 0 && reward.Count > 0)
				{
					list.Add(new TItem(new InventoryDefine.GetItemData(reward.ItemId, 0), reward.Count));
				}
			}
		}
		RewardItems = list;
		bool flag = RewardItems.Count > 0;
		if (flag)
		{
			RewardScroll?.SetActive(bActive: true);
		}
		RewardScroll?.RefreshByData(RewardItems);
		if (!flag)
		{
			RewardScroll?.SetActive(bActive: false);
		}
	}

	private static CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private static string GetModeText(EDartsMode mode)
	{
		return mode switch
		{
			EDartsMode.M301 => "301", 
			EDartsMode.M501 => "501", 
			EDartsMode.M701 => "701", 
			_ => string.Empty, 
		};
	}

	private void OnSettlementRequested(DartsFinishPayload result, DartsStatsSnapshot stats)
	{
		RefreshLocalResult(result, stats);
	}

	private void OnRewardUpdated(string? matchId, int generation, DartsSettlementRewardResult reward)
	{
		if (generation == reward.MatchGeneration && matchId == reward.MatchId)
		{
			RefreshReward(reward);
		}
	}

	private void OnRetry()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(10);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(false);
		}
		UniTaskExtensions.ContinueWith<DartsResult>(DartsController.Instance.ReopenPrepareForRetry(), (Action<DartsResult>)((DartsResult result) =>
		{
			if (!result.Success)
			{
				UUIButtonComponent? button2 = GetButton(10);
				if (button2 != null)
				{
					((UUISelectableComponent)button2).SetSelfInteractive(true);
				}
			}
		}));
	}

	private void OnExit()
	{
		DartsController.Instance.StopMatch(EDartsStopReason.Exit);
	}
}
