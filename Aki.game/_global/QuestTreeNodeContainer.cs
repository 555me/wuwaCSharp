using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeNodeContainer : QuestTreeNodeItemBase<List<QuestTreeNodeData>>
{
	private class EComponentDefine
	{
		public const int LayoutSelf = 0;

		public const int ItemLayoutUp = 1;

		public const int ItemContainer = 2;

		public const int ItemLineTypeA = 3;

		public const int ItemLineTypeB = 4;

		public const int ItemLayoutDown = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateSelf_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeNodeContainer _003C_003E4__this;

		public UUIItem parent;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeContainer questTreeNodeContainer = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = questTreeNodeContainer.CreateThenShowByResourceIdAsync("PnlBranchBtmLayoutIItem", parent);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateSelf_003Ed__16>(ref val2, ref this);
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
	private struct _003CRefreshAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeNodeContainer _003C_003E4__this;

		public List<QuestTreeNodeData> data;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeContainer questTreeNodeContainer = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					questTreeNodeContainer.PendingDataUpdates++;
					questTreeNodeContainer.HasRefreshedData = false;
					questTreeNodeContainer.Data = data;
					val = questTreeNodeContainer.ItemPool.RefreshByData(data).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRefreshAsync_003Ed__13>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					questTreeNodeContainer.PendingDataUpdates--;
				}
				else
				{
					QuestTreeNodeData questTreeNodeData = data[0];
					bool flag = data.Count > 1 && questTreeNodeData.NextQuestNode != null && questTreeNodeData.NextQuestNode.State != EQuestTreeNodeState.None;
					List<QuestTreeNodeData>.Enumerator enumerator = data.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.State != EQuestTreeNodeState.Finished)
							{
								flag = false;
								break;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UUIItem? item = questTreeNodeContainer.GetItem(3);
					QuestTreeNode config;
					int uIActive;
					if (flag)
					{
						config = questTreeNodeData.Config;
						uIActive = ((config.NodeType == 1) ? 1 : 0);
					}
					else
					{
						uIActive = 0;
					}
					item.SetUIActive((byte)uIActive != 0);
					UUIItem? item2 = questTreeNodeContainer.GetItem(4);
					int uIActive2;
					if (flag)
					{
						config = questTreeNodeData.Config;
						uIActive2 = ((config.NodeType != 1) ? 1 : 0);
					}
					else
					{
						uIActive2 = 0;
					}
					item2.SetUIActive((byte)uIActive2 != 0);
					float additionalHeight = questTreeNodeContainer.GetAdditionalHeight();
					questTreeNodeContainer.LayoutMargin.Bottom = additionalHeight;
					questTreeNodeContainer.GetVerticalLayout(0).SetPadding(questTreeNodeContainer.LayoutMargin);
					questTreeNodeContainer.HasRefreshedData = true;
					questTreeNodeContainer.PendingDataUpdates--;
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

	private QuestTreeNodeItemPool ItemPool;

	private List<QuestTreeNodeData> Data = new List<QuestTreeNodeData>();

	private int TickId = -1;

	private FMargin LayoutMargin = new FMargin(0f, 0f, 0f, 0f);

	public override EQuestTreeNodeType Type => EQuestTreeNodeType.Container;

	public override bool IsNodeTreeReady
	{
		get
		{
			if (base.IsNodeTreeReady)
			{
				return ItemPool.AreNodesReady(Data);
			}
			return false;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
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
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ItemPool = new QuestTreeNodeItemPool(Loader, GetItem(2));
		TickId = TickSystem.Instance.Add((Action<float>)OnTick, "QuestTreePictureNodeItem", (ETickingGroup)0, true, 0, true)?.Id ?? (-1);
	}

	protected override void OnBeforeDestroy()
	{
		ItemPool.ClearPool();
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
	}

	public override void Refresh(List<QuestTreeNodeData> data, bool isSelected, int gridIndex)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		RefreshAsync(data, isSelected, gridIndex);
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__13))]
	public override UniTask RefreshAsync(List<QuestTreeNodeData> data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void UpdateData(QuestTreeNodeData data)
	{
	}

	public override void UpdateDataList(List<QuestTreeNodeData> data)
	{
	}

	[AsyncStateMachine(typeof(_003CCreateSelf_003Ed__16))]
	public override UniTask CreateSelf(UUIItem parent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateSelf_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateSelf_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override float GetAdditionalHeight()
	{
		IQuestTreeNodeItem itemByData = ItemPool.GetItemByData(Data[0]);
		if (itemByData != null)
		{
			return Math.Max(itemByData.GetAdditionalHeight() - GetItem(2).GetHeight(), 0f);
		}
		return 0f;
	}

	private void OnTick(float delta)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		float additionalHeight = GetAdditionalHeight();
		LayoutMargin.Bottom = additionalHeight;
		GetVerticalLayout(0).SetPadding(LayoutMargin);
	}

	public QuestTreeNodeContainer()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
	}
}
