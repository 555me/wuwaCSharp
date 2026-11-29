using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTalentTreeView : UiTickViewBase
{
	private class EComponentDefine
	{
		public const int ItemCaption = 0;

		public const int ItemDetailPanel = 1;

		public const int TextCost = 2;

		public const int ItemConfirmBtn = 3;

		public const int ItemLockPanel = 4;

		public const int ItemUnlockPanel = 5;

		public const int LayoutContent = 6;

		public const int ItemRow = 7;

		public const int ScrollTalents = 8;

		public const int TextUpgrade = 9;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseTalentTreeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_024b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseTalentTreeView CS_0024_003C_003E8__locals31 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					TrapDefenseModel.Instance.TalentTreeData.RefreshLineTypeMap();
					CS_0024_003C_003E8__locals31.Caption = new PopupCaptionItem();
					CS_0024_003C_003E8__locals31.Caption.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals31.CloseMe();
					});
					CS_0024_003C_003E8__locals31.Caption.SetHelpCallBack(() =>
					{
						int helpIdTalentTree = TrapDefenseConfig.Instance.GetHelpIdTalentTree();
						HelpController.Instance.OpenHelpById(helpIdTalentTree);
					});
					CS_0024_003C_003E8__locals31.ConfirmBtn = new ButtonItem();
					CS_0024_003C_003E8__locals31.ConfirmBtn.SetFunction(CS_0024_003C_003E8__locals31.OnConfirmUnlock);
					CS_0024_003C_003E8__locals31.NodeDetailPanel = new TrapDefenseTalentTreeDetailPanel();
					CS_0024_003C_003E8__locals31.LockPanel = new TrapDefenseTalentLockItem();
					CS_0024_003C_003E8__locals31.UnlockPanel = new TrapDefenseTalentUnlockItem();
					CS_0024_003C_003E8__locals31.SeqPlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals31.RootItem);
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						CS_0024_003C_003E8__locals31.Caption.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals31.ConfirmBtn.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals31.NodeDetailPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals31.LockPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(4)).GetOwner()),
						CS_0024_003C_003E8__locals31.UnlockPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(5)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_01c7;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c7;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02a1;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01c7:
					val.GetResult();
					LguiUtil.Instance.SetLocalTextNew(CS_0024_003C_003E8__locals31.GetText(9), ETrapDefenseTextKey.TalentNodeUnlock.ToString());
					CS_0024_003C_003E8__locals31.ScrollTalents = new GenericScrollViewNew<TrapDefenseTalentTreeRowItem, TrapDefenseTalentTreeRowData>(CS_0024_003C_003E8__locals31.GetScrollViewWithScrollbar(8), () => new TrapDefenseTalentTreeRowItem());
					CS_0024_003C_003E8__locals31.CostBtn = new CommonCurrencyItem();
					val2 = CS_0024_003C_003E8__locals31.CostBtn.CreateThenShowByResourceIdAsync("UIItem_CommonCurrencyItem", CS_0024_003C_003E8__locals31.Caption.GetCostContent());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_02a1;
					IL_02a1:
					val.GetResult();
					CS_0024_003C_003E8__locals31.CostBtn.RefreshAddButtonActive();
					CS_0024_003C_003E8__locals31.RefreshCurrency();
					val2 = CS_0024_003C_003E8__locals31.RefreshTree();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__13>(ref val, ref this);
						return;
					}
					break;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshTree_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseTalentTreeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseTalentTreeView trapDefenseTalentTreeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<TrapDefenseTalentTreeRowData> rowDataList = TrapDefenseModel.Instance.TalentTreeData.RowDataList;
					UniTask val = trapDefenseTalentTreeView.ScrollTalents.RefreshByDataAsync(rowDataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTree_003Ed__19>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CScrollToNode_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseTalentTreeView _003C_003E4__this;

		public TrapDefenseTalentTreeNodeData node;

		public bool tween;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseTalentTreeView trapDefenseTalentTreeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = TimerSystem.Instance.Wait(20f, (Stat)null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CScrollToNode_003Ed__23>(ref val2, ref this);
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
				FVector relativeLocation = ((USceneComponent)trapDefenseTalentTreeView.ScrollTalents.ContentItem.Value.Get()).RelativeLocation;
				FVector2D val3 = new FVector2D(ref relativeLocation);
				UUIItem itemByKey = trapDefenseTalentTreeView.ScrollTalents.GetItemByKey(Math.Max(node.Row - 1, 1));
				trapDefenseTalentTreeView.GetScrollViewWithScrollbar(8).ScrollToTop(ref val3, itemByKey, tween);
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

	private const int GRID_START_POS = -162;

	private PopupCaptionItem Caption;

	private ButtonItem ConfirmBtn;

	private TrapDefenseTalentTreeDetailPanel NodeDetailPanel;

	private CommonCurrencyItem CostBtn;

	private GenericScrollViewNew<TrapDefenseTalentTreeRowItem, TrapDefenseTalentTreeRowData> ScrollTalents;

	private TrapDefenseTalentLockItem LockPanel;

	private TrapDefenseTalentUnlockItem UnlockPanel;

	private LevelSequencePlayer SeqPlayer;

	private bool TryingScrollToNode;

	public TrapDefenseTalentTreeView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__13))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (TryingScrollToNode)
		{
			TrapDefenseTalentTreeNodeData selectedNode = TrapDefenseModel.Instance.ViewModelTalentTree.SelectedNode;
			if (selectedNode != null && CanScrollToNodeNow(selectedNode))
			{
				TryingScrollToNode = false;
				ScrollToNode(selectedNode);
			}
		}
	}

	protected override void OnStart()
	{
		TrapDefenseModel.Instance.ViewModelTalentTree.AddDelegateOnNodeSelect(OnNodeSelect);
		TrapDefenseTalentTreeNodeData defaultSelectNode = GetDefaultSelectNode();
		TrapDefenseModel.Instance.ViewModelTalentTree.SelectNode(defaultSelectNode, shouldScroll: true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.TrapDefenseTalentTreeUpdate, (Action)OnDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.TrapDefenseTalentTreeUpdate, (Action)OnDataUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		TrapDefenseModel.Instance.ViewModelTalentTree.RemoveDelegateOnNodeSelect(OnNodeSelect);
		TrapDefenseModel.Instance.ViewModelTalentTree.OnViewClose();
	}

	[AsyncStateMachine(typeof(_003CRefreshTree_003Ed__19))]
	private UniTask RefreshTree()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTree_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTree_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshBottomPanel()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseTalentTreeNodeData selectedNode = TrapDefenseModel.Instance.ViewModelTalentTree.SelectedNode;
		if (selectedNode == null)
		{
			ConfirmBtn.SetActive(visibility: false);
			GetItem(4).SetUIActive(false);
			GetItem(5).SetUIActive(false);
			return;
		}
		bool flag = TrapDefenseModel.Instance.TalentTreeData.CanNodeUnlock(selectedNode);
		bool flag2 = TrapDefenseModel.Instance.TalentTreeData.CanNodeAfford(selectedNode);
		GetItem(4).SetUIActive(!flag && !selectedNode.IsUnlock);
		GetItem(5).SetUIActive(selectedNode.IsUnlock);
		List<ICostData> costData = selectedNode.GetCostData();
		ConfirmBtn.SetEnableClick(flag2);
		ConfirmBtn.SetActive(!selectedNode.IsUnlock & flag);
		if (costData.Count > 0)
		{
			GetText(2).SetText(costData[0].Cost.ToString(), true);
		}
		UUIText text = GetText(2);
		bool flag3 = !flag2;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag3, ref val);
	}

	private void RefreshDetailPanel(bool playSeq = true)
	{
		SeqPlayer.StopSequenceByKey("Switch");
		if (playSeq)
		{
			SeqPlayer.PlayLevelSequenceByName("Switch");
		}
		NodeDetailPanel.Refresh();
	}

	private void RefreshCurrency()
	{
		int talentTreeCurrencyItemId = TrapDefenseConfig.Instance.GetTalentTreeCurrencyItemId();
		int remainPoints = TrapDefenseModel.Instance.TalentTreeData.RemainPoints;
		CostBtn.RefreshTemp(talentTreeCurrencyItemId, remainPoints.ToString());
	}

	[AsyncStateMachine(typeof(_003CScrollToNode_003Ed__23))]
	private UniTask ScrollToNode(TrapDefenseTalentTreeNodeData node, bool tween = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CScrollToNode_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.node = node;
		obj.tween = tween;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CScrollToNode_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TrapDefenseTalentTreeNodeData GetDefaultSelectNode()
	{
		ITrapDefenseTalentTreeViewParam trapDefenseTalentTreeViewParam = OpenParam as ITrapDefenseTalentTreeViewParam;
		TrapDefenseTalentTreeNodeData trapDefenseTalentTreeNodeData = null;
		if (trapDefenseTalentTreeViewParam != null && trapDefenseTalentTreeViewParam.TalentFuncType.HasValue)
		{
			trapDefenseTalentTreeNodeData = TrapDefenseModel.Instance.TalentTreeData.GetDefaultSelectNodeByFuncType(trapDefenseTalentTreeViewParam.TalentFuncType.Value);
		}
		if (trapDefenseTalentTreeViewParam == null || trapDefenseTalentTreeNodeData == null)
		{
			trapDefenseTalentTreeNodeData = TrapDefenseModel.Instance.TalentTreeData.GetDefaultSelectNode();
		}
		return trapDefenseTalentTreeNodeData;
	}

	private bool CanScrollToNodeNow(TrapDefenseTalentTreeNodeData node)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int num = Math.Max(node.Row - 1, 1);
		UUIItem itemByKey = ScrollTalents.GetItemByKey(num);
		if (itemByKey == null || !((UnrealObject)itemByKey).IsValid())
		{
			return false;
		}
		if (num > 1)
		{
			return ((USceneComponent)itemByKey).RelativeLocation.Y < -162f;
		}
		return true;
	}

	private void OnConfirmUnlock(int index)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseTalentTreeNodeData selectedNode = TrapDefenseModel.Instance.ViewModelTalentTree.SelectedNode;
		if (selectedNode != null)
		{
			TrapDefenseController.Instance.RequestTrapDefenseTechUnlock(selectedNode.Id);
		}
	}

	private void OnNodeSelect(TrapDefenseTalentTreeNodeData node, bool shouldScroll)
	{
		RefreshBottomPanel();
		RefreshDetailPanel();
		if (shouldScroll)
		{
			TryingScrollToNode = true;
		}
	}

	private void OnDataUpdate()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RefreshTree();
		RefreshBottomPanel();
		RefreshDetailPanel(playSeq: false);
		RefreshCurrency();
	}
}
