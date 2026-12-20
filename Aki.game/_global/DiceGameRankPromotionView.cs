using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class DiceGameRankPromotionView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponents
	{
		HealthChangeRoot,
		BadgeCapacityChangeRoot,
		RewardsLayout,
		RewardTemplate,
		ConfirmButtonRoot,
		NextOpponentButtonRoot,
		PromotionRankRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLeaveAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameRankPromotionView _003C_003E4__this;

		private DiceGameMatchSettleNotify _003Csettlement_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameRankPromotionView diceGameRankPromotionView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a5;
				}
				if (!diceGameRankPromotionView.Leaving)
				{
					diceGameRankPromotionView.Leaving = true;
					diceGameRankPromotionView.ConfirmButton.SetEnableClick(state: false);
					diceGameRankPromotionView.NextButton.SetEnableClick(state: false);
					_003Csettlement_003E5__2 = diceGameRankPromotionView.Settlement;
					val = DiceGameMatchController.Instance.LeaveSettlementAsync(DiceGameSettlementDestination.World).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLeaveAsync_003Ed__35>(ref val, ref this);
						return;
					}
					goto IL_00a5;
				}
				goto end_IL_000e;
				IL_00a5:
				if (!val.GetResult() && !diceGameRankPromotionView.IsDestroyOrDestroying && diceGameRankPromotionView.Settlement == _003Csettlement_003E5__2)
				{
					diceGameRankPromotionView.Leaving = false;
					diceGameRankPromotionView.ConfirmButton.SetEnableClick(state: true);
					diceGameRankPromotionView.NextButton.SetEnableClick(state: true);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csettlement_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csettlement_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameRankPromotionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Expected Obj, but got Unknown
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameRankPromotionView CS_0024_003C_003E8__locals29 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals29.HpChange = new DiceGameRankChangePanel();
					CS_0024_003C_003E8__locals29.BadgeChange = new DiceGameRankChangePanel();
					CS_0024_003C_003E8__locals29.PromotionRank = new DiceGameEntryRankPanel();
					CS_0024_003C_003E8__locals29.ConfirmButton = new ButtonItem();
					CS_0024_003C_003E8__locals29.NextButton = new ButtonItem();
					UniTask val = UniTask.WhenAll(new UniTask[5]
					{
						CS_0024_003C_003E8__locals29.HpChange.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals29.BadgeChange.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals29.PromotionRank.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(6)).GetOwner()),
						CS_0024_003C_003E8__locals29.ConfirmButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(4)).GetOwner()),
						CS_0024_003C_003E8__locals29.NextButton.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(5)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__20>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals29.ConfirmButton.SetFunction((int _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget(CS_0024_003C_003E8__locals29.LeaveAsync());
				});
				CS_0024_003C_003E8__locals29.NextButton.SetFunction((int _) =>
				{
					CS_0024_003C_003E8__locals29.OpenNextOpponent();
				});
				CS_0024_003C_003E8__locals29.RewardLayout = new GenericLayout<DiceGameSettlementSmallRewardGrid, RewardItemData>((UUILayoutBase)(object)CS_0024_003C_003E8__locals29.GetHorizontalLayout(2), () => new DiceGameSettlementSmallRewardGrid(() => CS_0024_003C_003E8__locals29.PreviewRewards), (AUIBaseActor)((UActorComponent)CS_0024_003C_003E8__locals29.GetItem(3)).GetOwner());
				CS_0024_003C_003E8__locals29.RootActor.OnSequencePlayEvent.Bind((Action<string, string>)CS_0024_003C_003E8__locals29.OnSequencePlayEvent);
				CS_0024_003C_003E8__locals29.RankNumberActor = CS_0024_003C_003E8__locals29.PromotionRank.GetRankNumberActor();
				CS_0024_003C_003E8__locals29.RankNumberActor.OnSequencePlayEvent.Bind((Action<string, string>)CS_0024_003C_003E8__locals29.OnSequencePlayEvent);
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
	private struct _003CPlayLevelChangeAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameRankPromotionView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameRankPromotionView diceGameRankPromotionView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = diceGameRankPromotionView.UiViewSequence.PlaySequenceAsyncNoStopRunning("LevelChange", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayLevelChangeAsync_003Ed__32>(ref val2, ref this);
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
				if (!diceGameRankPromotionView.IsDestroyOrDestroying)
				{
					diceGameRankPromotionView.ApplyRankNumber();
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

	private const string LevelEvent = "Level";

	private const string NumChangeEvent = "NumChange";

	private const string LevelChangeSequence = "LevelChange";

	private const string BgChangeSequence = "BgChange";

	private DiceGameMatchSettleNotify? Settlement;

	private DiceGameRankChangePanel? HpChange;

	private DiceGameRankChangePanel? BadgeChange;

	private DiceGameEntryRankPanel? PromotionRank;

	private ButtonItem? ConfirmButton;

	private ButtonItem? NextButton;

	private IReadOnlyList<RewardItemData> PreviewRewards = Array.Empty<RewardItemData>();

	private GenericLayout<DiceGameSettlementSmallRewardGrid, RewardItemData>? RewardLayout;

	private bool Leaving;

	private bool RankChangeTriggered;

	private int ShownRankLevel;

	private int NumberTargetLevel;

	private AUIBaseActor? RankNumberActor;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__20))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterPlayStartSequence()
	{
		if (!RankChangeTriggered)
		{
			RankChangeTriggered = true;
			TryPlayRankChange();
		}
	}

	private void OnSequencePlayEvent(string sequenceName, string eventName)
	{
		if (!IsDestroyOrDestroying)
		{
			if (eventName == "Level" && !RankChangeTriggered)
			{
				RankChangeTriggered = true;
				TryPlayRankChange();
			}
			else if (eventName == "NumChange")
			{
				ApplyRankNumber();
			}
		}
	}

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnActivityChanged;
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnActivityChanged;
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		object? openParam = OpenParam;
		Settlement = (DiceGameMatchSettleNotify?)((openParam is DiceGameMatchSettleNotify) ? openParam : null);
		Leaving = false;
		ConfirmButton.SetEnableClick(state: true);
		Refresh();
	}

	protected override void OnBeforeHide()
	{
		Settlement = null;
		if (LastHide)
		{
			OpenParam = null;
			RankChangeTriggered = false;
		}
		PreviewRewards = Array.Empty<RewardItemData>();
	}

	protected override void OnBeforeDestroy()
	{
		AUIBaseActor? rootActor = RootActor;
		if (rootActor != null)
		{
			((FScriptDelegate)rootActor.OnSequencePlayEvent).Unbind();
		}
		AUIBaseActor? rankNumberActor = RankNumberActor;
		if (rankNumberActor != null)
		{
			((FScriptDelegate)rankNumberActor.OnSequencePlayEvent).Unbind();
		}
		RankNumberActor = null;
		Settlement = null;
		OpenParam = null;
		PreviewRewards = Array.Empty<RewardItemData>();
	}

	private void OnActivityChanged(int activityId)
	{
		DiceGameEntryContext? current = DiceGameEntryState.Current;
		if (current != null && current.ActivityId == activityId && !IsDestroyOrDestroying)
		{
			Refresh();
		}
	}

	private IReadOnlyList<RewardItemData> BuildPreviewRewards(DiceGameMatchSettleNotify? notify, Nullable newRank)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>(((notify != null) ? notify.ShowDropIdList.Count : 0) + 1);
		if (notify != null)
		{
			foreach (int showDropId in notify.ShowDropIdList)
			{
				if (showDropId > 0)
				{
					list.Add(showDropId);
				}
			}
		}
		if (newRank.HasValue)
		{
			DiceGameRank value = newRank.Value;
			if (value.RewardDropId > 0)
			{
				value = newRank.Value;
				list.Add(value.RewardDropId);
			}
		}
		return DiceGameUtil.GetDropPreviewRewards(list);
	}

	private void Refresh()
	{
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		DiceGameEntryContext current = DiceGameEntryState.Current;
		bool flag = current != null && DiceGameModel.Instance.GetDefaultMapNpc(current.ActivityId) != null;
		NextButton.SetActive(flag);
		NextButton.SetEnableClick(flag && !Leaving);
		if (current == null)
		{
			HpChange.RefreshLocalName("FateDice_Result_HPUp", "—", "—");
			BadgeChange.RefreshLocalName("FateDice_Result_BadgeLimit", "—", "—");
			PromotionRank.SetActive(visibility: false);
			PreviewRewards = BuildPreviewRewards(Settlement, null);
			RewardLayout.RefreshByData(PreviewRewards);
			return;
		}
		Nullable rankConfig = DiceGameEntryController.GetRankConfig(current.ActivityId, current.RankLevel);
		int num = DiceGameModel.Instance.GetViewData(current.ActivityId)?.RankInfo?.RankLevel ?? current.RankLevel;
		Nullable newRank = null;
		if (num > current.RankLevel)
		{
			newRank = DiceGameEntryController.GetRankConfig(current.ActivityId, num);
		}
		PromotionRank.SetActive(visibility: true);
		if (RankChangeTriggered)
		{
			TryPlayRankChange();
		}
		else
		{
			ShownRankLevel = current.RankLevel;
			NumberTargetLevel = current.RankLevel;
			PromotionRank.Refresh(current.ActivityId, current.RankLevel, useSmallIcon: false, showStars: true, showRankEffect: true);
		}
		DiceGameRankChangePanel? hpChange = HpChange;
		object obj;
		DiceGameRank valueOrDefault;
		if (!rankConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault = rankConfig.GetValueOrDefault();
			obj = valueOrDefault.HpMaxDescParam.ToString();
		}
		if (obj == null)
		{
			obj = "—";
		}
		object obj2;
		if (!newRank.HasValue)
		{
			obj2 = null;
		}
		else
		{
			valueOrDefault = newRank.GetValueOrDefault();
			obj2 = valueOrDefault.HpMaxDescParam.ToString();
		}
		if (obj2 == null)
		{
			obj2 = "—";
		}
		hpChange.RefreshLocalName("FateDice_Result_HPUp", (string)obj, (string)obj2);
		DiceGameRankChangePanel? badgeChange = BadgeChange;
		object obj3;
		if (!rankConfig.HasValue)
		{
			obj3 = null;
		}
		else
		{
			valueOrDefault = rankConfig.GetValueOrDefault();
			obj3 = valueOrDefault.UnlockBadgeSlot.ToString();
		}
		if (obj3 == null)
		{
			obj3 = "—";
		}
		object obj4;
		if (!newRank.HasValue)
		{
			obj4 = null;
		}
		else
		{
			valueOrDefault = newRank.GetValueOrDefault();
			obj4 = valueOrDefault.UnlockBadgeSlot.ToString();
		}
		if (obj4 == null)
		{
			obj4 = "—";
		}
		badgeChange.RefreshLocalName("FateDice_Result_BadgeLimit", (string)obj3, (string)obj4);
		PreviewRewards = BuildPreviewRewards(Settlement, newRank);
		RewardLayout.RefreshByData(PreviewRewards);
	}

	private void TryPlayRankChange()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		DiceGameEntryContext current = DiceGameEntryState.Current;
		if (current == null)
		{
			return;
		}
		int num = DiceGameModel.Instance.GetViewData(current.ActivityId)?.RankInfo?.RankLevel ?? current.RankLevel;
		if (num > ShownRankLevel)
		{
			Nullable rankConfig = DiceGameEntryController.GetRankConfig(current.ActivityId, ShownRankLevel);
			Nullable rankConfig2 = DiceGameEntryController.GetRankConfig(current.ActivityId, num);
			object obj;
			DiceGameRank valueOrDefault;
			if (!rankConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = rankConfig.GetValueOrDefault();
				obj = valueOrDefault.RankIcon;
			}
			object obj2;
			if (!rankConfig2.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = rankConfig2.GetValueOrDefault();
				obj2 = valueOrDefault.RankIcon;
			}
			bool flag = (string?)obj != (string?)obj2;
			bool flag2 = DiceGameEntryRankPanel.GetRankNumberText(current.ActivityId, ShownRankLevel) != DiceGameEntryRankPanel.GetRankNumberText(current.ActivityId, num);
			ShownRankLevel = num;
			NumberTargetLevel = num;
			PromotionRank.Refresh(current.ActivityId, num, useSmallIcon: false, showStars: true, showRankEffect: true, !flag2);
			if (flag)
			{
				UniTaskExtensions.Forget(UiViewSequence.PlaySequenceAsyncNoStopRunning("BgChange", new CustomPromise<bool>()));
			}
			if (flag2)
			{
				UniTaskExtensions.Forget(PlayLevelChangeAsync());
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayLevelChangeAsync_003Ed__32))]
	private UniTask PlayLevelChangeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayLevelChangeAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayLevelChangeAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyRankNumber()
	{
		DiceGameEntryContext current = DiceGameEntryState.Current;
		if (current != null && NumberTargetLevel > 0)
		{
			PromotionRank.SetRankNumber(current.ActivityId, NumberTargetLevel);
		}
	}

	private void OpenNextOpponent()
	{
		if (!Leaving)
		{
			DiceGameEntryController.OpenNextOpponent(DiceGameEntryState.Current);
		}
	}

	[AsyncStateMachine(typeof(_003CLeaveAsync_003Ed__35))]
	private UniTask LeaveAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLeaveAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLeaveAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
