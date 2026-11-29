using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeNodeItemLoader : IQuestTreeNodeItemLoader
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadNodeContainer_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IQuestTreeNodeItem> _003C_003Et__builder;

		public QuestTreeNodeItemLoader _003C_003E4__this;

		public UUIItem parent;

		public List<QuestTreeNodeData> nodeDataList;

		private IQuestTreeNodeItem _003CnodeItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeItemLoader questTreeNodeItemLoader = _003C_003E4__this;
			IQuestTreeNodeItem result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a8;
				}
				if (questTreeNodeItemLoader._nodeConstructors.TryGetValue(EQuestTreeNodeType.Container, out Type value))
				{
					_003CnodeItem_003E5__2 = (IQuestTreeNodeItem)Activator.CreateInstance(value);
					_003CnodeItem_003E5__2.Init(questTreeNodeItemLoader);
					UniTask val2 = _003CnodeItem_003E5__2.CreateSelf(parent);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadNodeContainer_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_00a8;
				}
				result = null;
				goto end_IL_000e;
				IL_00a8:
				val.GetResult();
				_003CnodeItem_003E5__2.UpdateDataList(nodeDataList);
				result = _003CnodeItem_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnodeItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnodeItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CLoadNodeItem_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IQuestTreeNodeItem> _003C_003Et__builder;

		public QuestTreeNodeData nodeData;

		public QuestTreeNodeItemLoader _003C_003E4__this;

		public UUIItem parent;

		private IQuestTreeNodeItem _003CnodeItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeItemLoader questTreeNodeItemLoader = _003C_003E4__this;
			IQuestTreeNodeItem result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d2;
				}
				if (nodeData.State == EQuestTreeNodeState.None)
				{
					result = null;
				}
				else
				{
					Dictionary<EQuestTreeNodeType, Type> nodeConstructors = questTreeNodeItemLoader._nodeConstructors;
					QuestTreeNode config = nodeData.Config;
					if (nodeConstructors.TryGetValue((EQuestTreeNodeType)config.NodeType, out Type value))
					{
						_003CnodeItem_003E5__2 = (IQuestTreeNodeItem)Activator.CreateInstance(value);
						_003CnodeItem_003E5__2.Init(questTreeNodeItemLoader);
						UniTask val2 = _003CnodeItem_003E5__2.CreateSelf(parent);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadNodeItem_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_00d2;
					}
					result = null;
				}
				goto end_IL_000e;
				IL_00d2:
				val.GetResult();
				_003CnodeItem_003E5__2.UpdateData(nodeData);
				result = _003CnodeItem_003E5__2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnodeItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnodeItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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

	private readonly Dictionary<EQuestTreeNodeType, Type> _nodeConstructors = new Dictionary<EQuestTreeNodeType, Type>();

	public void RegisterNodeType(EQuestTreeNodeType type, Type ctorType)
	{
		_nodeConstructors[type] = ctorType;
	}

	[AsyncStateMachine(typeof(_003CLoadNodeItem_003Ed__2))]
	public UniTask<IQuestTreeNodeItem?> LoadNodeItem(QuestTreeNodeData nodeData, UUIItem parent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadNodeItem_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IQuestTreeNodeItem>.Create();
		obj._003C_003E4__this = this;
		obj.nodeData = nodeData;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadNodeItem_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadNodeContainer_003Ed__3))]
	public UniTask<IQuestTreeNodeItem?> LoadNodeContainer(List<QuestTreeNodeData> nodeDataList, UUIItem parent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadNodeContainer_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IQuestTreeNodeItem>.Create();
		obj._003C_003E4__this = this;
		obj.nodeDataList = nodeDataList;
		obj.parent = parent;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadNodeContainer_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public QuestTreeNodeItemBase<TData>? CreateLogicalNodeItem<TData>(EQuestTreeNodeType type)
	{
		if (!_nodeConstructors.TryGetValue(type, out Type value))
		{
			return null;
		}
		QuestTreeNodeItemBase<TData> questTreeNodeItemBase = (QuestTreeNodeItemBase<TData>)Activator.CreateInstance(value);
		questTreeNodeItemBase.Init(this);
		return questTreeNodeItemBase;
	}
}
