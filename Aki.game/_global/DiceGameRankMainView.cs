using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public sealed class DiceGameRankMainView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponents
	{
		public const int Caption = 0;

		public const int RankDragArea = 1;

		public const int RankItemTemplateButton = 2;

		public const int BossListButton = 3;

		public const int BossProgressText = 4;

		public const int EffectScroll = 5;

		public const int EffectItemTemplateLayout = 6;

		public const int RewardScroll = 7;

		public const int RewardTemplate = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameRankMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameRankMainView CS_0024_003C_003E8__locals21 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals21.Caption = new PopupCaptionItem();
					UniTask val = CS_0024_003C_003E8__locals21.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(0)).GetOwner());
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
				CS_0024_003C_003E8__locals21.Caption.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals21.CloseMe();
				});
				CS_0024_003C_003E8__locals21.Nodes = new NoCircleAttachView<DiceGameRankNodeData, DiceGameRankNode>(((UActorComponent)CS_0024_003C_003E8__locals21.GetDraggable(1)).GetOwner(), isNeedScrollCallback: true);
				UUIItem val3 = ((ULGUIBehaviour)CS_0024_003C_003E8__locals21.GetButton(2)).RootUIComp.Get();
				val3.SetUIActive(false);
				CS_0024_003C_003E8__locals21.Nodes.CreateItems(((UActorComponent)val3).GetOwner(), 0f, CS_0024_003C_003E8__locals21.CreateNode);
				CS_0024_003C_003E8__locals21.Nodes.SetShowItemNum(DiceGameRankData.GetBufferedShowItemCount(CS_0024_003C_003E8__locals21.Nodes.GetViewSize(), CS_0024_003C_003E8__locals21.Nodes.GetItemSize()));
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = CS_0024_003C_003E8__locals21.GetScrollViewWithScrollbar(5);
				Func<DiceGameRankEffectItem> gridProxyCreateFunction = () => new DiceGameRankEffectItem();
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals21.GetHorizontalLayout(6)).GetOwner();
				CS_0024_003C_003E8__locals21.Effects = new GenericScrollViewNew<DiceGameRankEffectItem, DiceGameRankEffectData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
				UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar2 = CS_0024_003C_003E8__locals21.GetScrollViewWithScrollbar(7);
				Func<DiceGameTipsRewardGrid> gridProxyCreateFunction2 = () => new DiceGameTipsRewardGrid
				{
					ShowReceivableCallBack = (TItem _) => false,
					ShowReceivedCallBack = (TItem _) => CS_0024_003C_003E8__locals21.RewardReached,
					Clicked = (int index) =>
					{
						DiceGameUiDialog.OpenDropTips(CS_0024_003C_003E8__locals21.RewardItems, index);
					}
				};
				AActor owner2 = ((UActorComponent)CS_0024_003C_003E8__locals21.GetItem(8)).GetOwner();
				CS_0024_003C_003E8__locals21.Rewards = new GenericScrollViewNew<DiceGameTipsRewardGrid, TItem>(scrollViewWithScrollbar2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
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
	private struct _003CReloadAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameRankMainView _003C_003E4__this;

		public int generation;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameRankMainView diceGameRankMainView = _003C_003E4__this;
			try
			{
				Awaiter<DiceGameViewData> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f2;
					}
					val = DiceGameEntryController.RefreshActivityAsync(diceGameRankMainView.ActivityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CReloadAsync_003Ed__22>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				if (diceGameRankMainView.IsShowOrShowing && generation == diceGameRankMainView.RequestGeneration)
				{
					val = DiceGameEntryController.RefreshNpcListAsync(diceGameRankMainView.ActivityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CReloadAsync_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_00f2;
				}
				goto end_IL_000e;
				IL_00f2:
				DiceGameViewData result = val.GetResult();
				if (diceGameRankMainView.IsShowOrShowing && generation == diceGameRankMainView.RequestGeneration)
				{
					diceGameRankMainView.Refresh(!diceGameRankMainView.HasUserSelected, result);
				}
				end_IL_000e:;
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

	private const string SwitchSequenceName = "Switch";

	private PopupCaptionItem? Caption;

	private NoCircleAttachView<DiceGameRankNodeData, DiceGameRankNode>? Nodes;

	private GenericScrollViewNew<DiceGameRankEffectItem, DiceGameRankEffectData>? Effects;

	private GenericScrollViewNew<DiceGameTipsRewardGrid, TItem>? Rewards;

	private IReadOnlyList<TItem> RewardItems = Array.Empty<TItem>();

	private readonly List<DiceGameRank> Ranks = new List<DiceGameRank>();

	private int ActivityId;

	private int SelectedIndex = -1;

	private int RequestGeneration;

	private bool HasUserSelected;

	private bool RewardReached;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIDraggableComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OpenBossList));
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

	protected override void OnBeforeShow()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		ActivityId = ((OpenParam is int num) ? num : 0);
		DiceGameEntryController.CheckActivityId(ActivityId, "DiceGameRankMainView");
		SelectedIndex = -1;
		HasUserSelected = false;
		RewardReached = false;
		Ranks.Clear();
		foreach (DiceGameRank rank in DiceGameConfig.Instance.GetRanks(ActivityId))
		{
			DiceGameRank current = rank;
			if (current.Obtainable)
			{
				Ranks.Add(current);
			}
		}
		Ranks.Sort((DiceGameRank a, DiceGameRank b) => a.RankLevel.CompareTo(b.RankLevel));
		Refresh(resetSelection: true);
		ForEachNode((DiceGameRankNode node) =>
		{
			node.PlayEntranceSequence();
		});
		UniTaskExtensions.Forget(ReloadAsync(++RequestGeneration));
	}

	protected override void OnAfterShow()
	{
		Refresh(resetSelection: false);
	}

	protected override void OnBeforeHide()
	{
		RequestGeneration++;
		ForEachNode((DiceGameRankNode node) =>
		{
			node.StopCardSequences();
		});
	}

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (IsShowOrShowing && activityId == ActivityId)
		{
			Refresh(resetSelection: false);
		}
	}

	[AsyncStateMachine(typeof(_003CReloadAsync_003Ed__22))]
	private UniTask ReloadAsync(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CReloadAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReloadAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Refresh(bool resetSelection, DiceGameViewData? supplied = null)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		DiceGameViewData diceGameViewData = supplied ?? DiceGameModel.Instance.GetViewData(ActivityId);
		int valueOrDefault = (diceGameViewData?.RankInfo?.RankLevel).GetValueOrDefault();
		if (resetSelection || SelectedIndex < 0 || SelectedIndex >= Ranks.Count)
		{
			SelectedIndex = 0;
			for (int i = 0; i < Ranks.Count; i++)
			{
				DiceGameRank val = Ranks[i];
				if (val.RankLevel <= valueOrDefault)
				{
					SelectedIndex = i;
				}
			}
		}
		RefreshNodes(resetSelection, valueOrDefault);
		RefreshBossProgress(diceGameViewData);
		RefreshDetails(diceGameViewData);
	}

	private void RefreshNodes(bool resetSelection, int currentRank)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (Nodes == null)
		{
			return;
		}
		if (Ranks.Count == 0)
		{
			ForEachNode((DiceGameRankNode node) =>
			{
				node.SetUiActive(visibility: false);
			});
			return;
		}
		DiceGameRankNodeData[] nodes = new DiceGameRankNodeData[Ranks.Count];
		for (int num = 0; num < Ranks.Count; num++)
		{
			nodes[num] = new DiceGameRankNodeData(ActivityId, Ranks[num], currentRank);
		}
		if ((Nodes.GetDataLength() != nodes.Length) | resetSelection)
		{
			Nodes.ReloadView(nodes.Length, nodes, SelectedIndex);
			return;
		}
		ForEachNode((DiceGameRankNode node) =>
		{
			node.SetData(nodes);
		});
		Nodes.RefreshItems();
	}

	private void ForEachNode(Action<DiceGameRankNode> action)
	{
		if (Nodes == null)
		{
			return;
		}
		foreach (DiceGameRankNode item in Nodes.GetItems())
		{
			action(item);
		}
	}

	private void RefreshDetails(DiceGameViewData? snapshot)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGameRankEffectData> list = new List<DiceGameRankEffectData>();
		List<TItem> list2 = new List<TItem>();
		RewardReached = false;
		if (SelectedIndex >= 0 && SelectedIndex < Ranks.Count)
		{
			DiceGameRank val = Ranks[SelectedIndex];
			DiceGameRankSnapshot diceGameRankSnapshot = snapshot?.RankInfo;
			bool reached = (RewardReached = diceGameRankSnapshot != null && diceGameRankSnapshot.RankLevel >= val.RankLevel);
			DiceGameRankData.AddEffect(list, val.HpMaxDesc, val.HpMaxDescParam, reached);
			DiceGameRankData.AddEffect(list, val.BadgeUnLockDesc, val.BadgeUnLockCount, reached);
			DiceGameRankData.AddEffect(list, val.CoreBadgeMaxLevelDesc, val.CoreBadgeMaxLevel, reached);
			if (val.RewardDropId > 0)
			{
				list2.AddRange(RewardConfig.Instance.GetDropPackagePreviewItemList(val.RewardDropId));
			}
		}
		RewardItems = list2;
		Effects?.RefreshByData(list);
		Rewards?.RefreshByData(RewardItems);
	}

	private void RefreshBossProgress(DiceGameViewData? snapshot)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		int num = 0;
		int num2 = 0;
		foreach (DiceGameNpc npc in DiceGameConfig.Instance.GetNpcs(ActivityId))
		{
			DiceGameNpc current = npc;
			if (!DiceGameBossData.IsListedBoss(current))
			{
				continue;
			}
			num++;
			if (snapshot == null)
			{
				continue;
			}
			foreach (DiceGameNpcSnapshot npc2 in snapshot.NpcList)
			{
				if (npc2.NpcId == current.Id)
				{
					DiceGameNpcDungeonSnapshot? diceGameNpcDungeonSnapshot = DiceGameBossData.FindEasy(npc2);
					if (diceGameNpcDungeonSnapshot != null && (int)diceGameNpcDungeonSnapshot.ChallengeStatus == 1)
					{
						num2++;
					}
					break;
				}
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "PrefabTextItem_2275249453_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num2, num }));
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(ActivityId > 0);
		}
	}

	private DiceGameRankNode CreateNode(AActor actor, int index, int showNum)
	{
		DiceGameRankNode diceGameRankNode = new DiceGameRankNode();
		diceGameRankNode.OnClick = ClickNode;
		diceGameRankNode.OnSelected = SelectNode;
		diceGameRankNode.CreateThenShowByActor(actor);
		return diceGameRankNode;
	}

	private void ClickNode(DiceGameRankNode node)
	{
		if (IsShowOrShowing && !IsDestroyOrDestroying && !node.GetSelectedState())
		{
			Nodes?.AttachToIndex(node.GetCurrentShowItemIndex());
		}
	}

	private void SelectNode(int rankLevel)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!IsShowOrShowing || IsDestroyOrDestroying)
		{
			return;
		}
		for (int i = 0; i < Ranks.Count; i++)
		{
			DiceGameRank val = Ranks[i];
			if (val.RankLevel == rankLevel)
			{
				if (SelectedIndex != i)
				{
					HasUserSelected = true;
					SelectedIndex = i;
					RefreshDetails(DiceGameModel.Instance.GetViewData(ActivityId));
					PlayOrReplaySequence("Switch");
				}
				break;
			}
		}
	}

	private void OpenBossList()
	{
		if (ActivityId > 0)
		{
			UiManager.Instance.OpenView(EUiViewName.DiceGameBossListView, ActivityId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RequestGeneration++;
		Nodes?.DisableDragEvent();
		Nodes?.Clear();
		Nodes = null;
		Effects?.GetGenericLayout()?.ClearChildren();
		Rewards?.GetGenericLayout()?.ClearChildren();
		Effects = null;
		Rewards = null;
		Caption?.Destroy();
		Caption = null;
	}
}
