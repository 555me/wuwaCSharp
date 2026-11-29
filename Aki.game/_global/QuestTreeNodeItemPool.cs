using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeNodeItemPool
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadItems_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<(QuestTreeNodeData, int)> loadTasks;

		public QuestTreeNodeItemPool _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeItemPool questTreeNodeItemPool = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<(QuestTreeNodeData, int)>.Enumerator enumerator = loadTasks.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(QuestTreeNodeData, int) current = enumerator.Current;
							list.Add(questTreeNodeItemPool.ProcessTask(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadItems_003Ed__15>(ref val2, ref this);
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
	private struct _003CProcessTask_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public (QuestTreeNodeData, int) task;

		public QuestTreeNodeItemPool _003C_003E4__this;

		private QuestTreeNodeData _003Cdata_003E5__2;

		private int _003ChierarchyIndex_003E5__3;

		private Awaiter<IQuestTreeNodeItem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeItemPool questTreeNodeItemPool = _003C_003E4__this;
			try
			{
				Awaiter<IQuestTreeNodeItem> val;
				if (num != 0)
				{
					(QuestTreeNodeData, int) tuple = task;
					_003Cdata_003E5__2 = tuple.Item1;
					_003ChierarchyIndex_003E5__3 = tuple.Item2;
					val = questTreeNodeItemPool.Loader.LoadNodeItem(_003Cdata_003E5__2, questTreeNodeItemPool.Parent).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IQuestTreeNodeItem>, _003CProcessTask_003Ed__16>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IQuestTreeNodeItem result = val.GetResult();
				QuestTreeNode config = _003Cdata_003E5__2.Config;
				int nodeType = config.NodeType;
				int value2;
				if (result != null)
				{
					if (questTreeNodeItemPool.Pool.TryGetValue(nodeType, out List<IQuestTreeNodeItem> value))
					{
						UiPanelBase obj = result as UiPanelBase;
						if (obj != null)
						{
							UUIItem? rootItem = obj.GetRootItem();
							if (rootItem != null)
							{
								rootItem.SetHierarchyIndex(_003ChierarchyIndex_003E5__3);
							}
						}
						value.Add(result);
						questTreeNodeItemPool.DataItemMap[_003Cdata_003E5__2] = result;
					}
					else
					{
						(result as UiPanelBase)?.Destroy();
					}
				}
				else if (questTreeNodeItemPool.InUseCountMap.TryGetValue(nodeType, out value2) && value2 > 0)
				{
					questTreeNodeItemPool.InUseCountMap[nodeType] = value2 - 1;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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
	private struct _003CRefreshByData_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public QuestTreeNodeItemPool _003C_003E4__this;

		public List<QuestTreeNodeData> dataList;

		private int _003Cversion_003E5__2;

		private UniTaskCompletionSource _003Ctail_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected Obj, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeItemPool questTreeNodeItemPool = _003C_003E4__this;
			bool result;
			try
			{
				UniTask refreshTail = default;
				if ((uint)num > 1u)
				{
					_003Cversion_003E5__2 = ++questTreeNodeItemPool.RefreshVersion;
					refreshTail = questTreeNodeItemPool.RefreshTail;
					_003Ctail_003E5__3 = new UniTaskCompletionSource();
					questTreeNodeItemPool.RefreshTail = _003Ctail_003E5__3.Task;
				}
				try
				{
					Awaiter val;
					if (num != 0 && num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013b;
					}
					try
					{
						if (num != 0)
						{
							val = refreshTail.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByData_003Ed__10>(ref val, ref this);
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
					}
					catch
					{
					}
					if (!questTreeNodeItemPool.IsCleared && _003Cversion_003E5__2 == questTreeNodeItemPool.RefreshVersion)
					{
						UniTask val2 = questTreeNodeItemPool.RefreshByDataInternal(dataList);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByData_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_013b;
					}
					result = false;
					goto end_IL_0050;
					IL_013b:
					val.GetResult();
					result = !questTreeNodeItemPool.IsCleared && _003Cversion_003E5__2 == questTreeNodeItemPool.RefreshVersion;
					end_IL_0050:;
				}
				finally
				{
					if (num < 0)
					{
						_003Ctail_003E5__3.TrySetResult();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctail_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctail_003E5__3 = null;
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
	private struct _003CRefreshByDataInternal_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public QuestTreeNodeItemPool _003C_003E4__this;

		public List<QuestTreeNodeData> dataList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeNodeItemPool questTreeNodeItemPool = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					questTreeNodeItemPool.ResetPool();
					List<(QuestTreeNodeData, int)> list = new List<(QuestTreeNodeData, int)>();
					int num2 = 2;
					List<QuestTreeNodeData>.Enumerator enumerator = dataList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							QuestTreeNodeData current = enumerator.Current;
							QuestTreeNode config = current.Config;
							int nodeType = config.NodeType;
							List<IQuestTreeNodeItem> list2 = questTreeNodeItemPool.Pool[nodeType];
							int num3 = questTreeNodeItemPool.InUseCountMap[nodeType];
							questTreeNodeItemPool.InUseCountMap[nodeType] = num3 + 1;
							if (num3 >= list2.Count)
							{
								list.Add((current, num2));
							}
							else
							{
								IQuestTreeNodeItem questTreeNodeItem = list2[num3];
								questTreeNodeItem.UpdateData(current);
								UiPanelBase obj = questTreeNodeItem as UiPanelBase;
								if (obj != null)
								{
									UUIItem? rootItem = obj.GetRootItem();
									if (rootItem != null)
									{
										rootItem.SetHierarchyIndex(num2);
									}
								}
								questTreeNodeItemPool.DataItemMap[current] = questTreeNodeItem;
							}
							num2++;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = questTreeNodeItemPool.LoadItems(list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshByDataInternal_003Ed__11>(ref val2, ref this);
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
				Dictionary<int, List<IQuestTreeNodeItem>>.Enumerator enumerator2 = questTreeNodeItemPool.Pool.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						var (key, list4) = enumerator2.Current;
						int num5 = Math.Min(questTreeNodeItemPool.InUseCountMap[key], list4.Count);
						for (int i = 0; i < num5; i++)
						{
							(list4[i] as UiPanelBase)?.SetUiActive(visibility: true);
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
					}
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

	private const int HIERARCHY_START_INDEX = 2;

	private readonly Dictionary<int, List<IQuestTreeNodeItem>> Pool = new Dictionary<int, List<IQuestTreeNodeItem>>();

	private readonly Dictionary<int, int> InUseCountMap = new Dictionary<int, int>();

	private readonly Dictionary<QuestTreeNodeData, IQuestTreeNodeItem> DataItemMap = new Dictionary<QuestTreeNodeData, IQuestTreeNodeItem>();

	private int RefreshVersion;

	private UniTask RefreshTail = UniTask.CompletedTask;

	private bool IsCleared;

	private readonly IQuestTreeNodeItemLoader Loader;

	private readonly UUIItem Parent;

	public QuestTreeNodeItemPool(IQuestTreeNodeItemLoader loader, UUIItem parent)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Loader = loader;
		Parent = parent;
		for (int i = 0; i < 5; i++)
		{
			Pool[i] = new List<IQuestTreeNodeItem>();
			InUseCountMap[i] = 0;
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshByData_003Ed__10))]
	public UniTask<bool> RefreshByData(List<QuestTreeNodeData> dataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByData_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByData_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshByDataInternal_003Ed__11))]
	private UniTask RefreshByDataInternal(List<QuestTreeNodeData> dataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshByDataInternal_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshByDataInternal_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearPool()
	{
		IsCleared = true;
		Pool.Clear();
		InUseCountMap.Clear();
	}

	public IQuestTreeNodeItem GetItemByData(QuestTreeNodeData data)
	{
		DataItemMap.TryGetValue(data, out IQuestTreeNodeItem value);
		return value;
	}

	public bool AreNodesReady(List<QuestTreeNodeData> dataList)
	{
		if (!IsCleared)
		{
			return NoLinq.All<QuestTreeNodeData>((IEnumerable<QuestTreeNodeData>)dataList, (Func<QuestTreeNodeData, bool>)((QuestTreeNodeData data) => (!DataItemMap.TryGetValue(data, out IQuestTreeNodeItem value)) ? (data.State == EQuestTreeNodeState.None) : value.IsNodeTreeReady));
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CLoadItems_003Ed__15))]
	private UniTask LoadItems(List<(QuestTreeNodeData, int)> loadTasks)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadItems_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.loadTasks = loadTasks;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadItems_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CProcessTask_003Ed__16))]
	private UniTask ProcessTask((QuestTreeNodeData, int) task)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CProcessTask_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.task = task;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProcessTask_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ResetPool()
	{
		DataItemMap.Clear();
		foreach (var (key, list2) in Pool)
		{
			foreach (IQuestTreeNodeItem item in list2)
			{
				(item as UiPanelBase).SetUiActive(visibility: false);
			}
			InUseCountMap[key] = 0;
		}
	}
}
