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

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTalentTreeNodeGroupItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int Node1 = 0;

		public const int Node2 = 1;

		public const int Node3 = 2;

		public const int Node4 = 3;

		public const int Node5 = 4;

		public const int Node6 = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnsureNodeItemsAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<RoverlikeTalentNodeData> nodes;

		public RoverlikeTalentTreeNodeGroupItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeTalentTreeNodeGroupItem roverlikeTalentTreeNodeGroupItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					RoverlikeTalentNodeData[] array = new RoverlikeTalentNodeData[6];
					IEnumerator<RoverlikeTalentNodeData> enumerator = nodes.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							RoverlikeTalentNodeData current = enumerator.Current;
							if (current.Index >= 0 && current.Index < 6)
							{
								array[current.Index] = current;
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 6; i++)
					{
						string nodeResourceId = GetNodeResourceId(array[i]);
						list.Add(roverlikeTalentTreeNodeGroupItem.EnsureSlotItemAsync(i, nodeResourceId));
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureNodeItemsAsync_003Ed__5>(ref val2, ref this);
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
	private struct _003CEnsureSlotItemAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeTalentTreeNodeGroupItem _003C_003E4__this;

		public int slotIndex;

		public string resourceId;

		private Dictionary<string, RoverlikeTalentTreeNodeItem> _003CvariantMap_003E5__2;

		private RoverlikeTalentTreeNodeItem _003Citem_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeTalentTreeNodeGroupItem roverlikeTalentTreeNodeGroupItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0113;
				}
				if (!roverlikeTalentTreeNodeGroupItem.NodeItemMap.TryGetValue(slotIndex, out _003CvariantMap_003E5__2))
				{
					_003CvariantMap_003E5__2 = new Dictionary<string, RoverlikeTalentTreeNodeItem>();
					roverlikeTalentTreeNodeGroupItem.NodeItemMap[slotIndex] = _003CvariantMap_003E5__2;
				}
				if (_003CvariantMap_003E5__2.TryGetValue(resourceId, out _003Citem_003E5__3))
				{
					goto IL_011a;
				}
				UUIItem item = roverlikeTalentTreeNodeGroupItem.GetItem(slotIndex);
				if (item != null)
				{
					_003Citem_003E5__3 = new RoverlikeTalentTreeNodeItem();
					_003CvariantMap_003E5__2[resourceId] = _003Citem_003E5__3;
					roverlikeTalentTreeNodeGroupItem.AddChild(_003Citem_003E5__3);
					UniTask val2 = _003Citem_003E5__3.CreateThenShowByResourceIdAsync(resourceId, item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEnsureSlotItemAsync_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_0113;
				}
				goto end_IL_000e;
				IL_0113:
				val.GetResult();
				goto IL_011a;
				IL_011a:
				Dictionary<string, RoverlikeTalentTreeNodeItem>.Enumerator enumerator = _003CvariantMap_003E5__2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, RoverlikeTalentTreeNodeItem> current = enumerator.Current;
						current.Value.SetItemVisible(current.Key == resourceId);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				roverlikeTalentTreeNodeGroupItem.ActiveItems[slotIndex] = _003Citem_003E5__3;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CvariantMap_003E5__2 = null;
				_003Citem_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CvariantMap_003E5__2 = null;
			_003Citem_003E5__3 = null;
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

	private readonly Dictionary<int, Dictionary<string, RoverlikeTalentTreeNodeItem>> NodeItemMap = new Dictionary<int, Dictionary<string, RoverlikeTalentTreeNodeItem>>();

	private readonly RoverlikeTalentTreeNodeItem?[] ActiveItems = new RoverlikeTalentTreeNodeItem[6];

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		ComponentRegisterInfos = list;
	}

	private static string GetNodeResourceId(RoverlikeTalentNodeData? node)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (node != null)
		{
			RoverRogueTalentTree headConfig = node.HeadConfig;
			if (headConfig.Type == 2)
			{
				return "UiItem_RoverRougeTalentTreeSPNode";
			}
		}
		return "UiItem_RoverRougeTalentTreeNorNode";
	}

	[AsyncStateMachine(typeof(_003CEnsureNodeItemsAsync_003Ed__5))]
	public UniTask EnsureNodeItemsAsync(IReadOnlyList<RoverlikeTalentNodeData> nodes)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureNodeItemsAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.nodes = nodes;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureNodeItemsAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CEnsureSlotItemAsync_003Ed__6))]
	private UniTask EnsureSlotItemAsync(int slotIndex, string resourceId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CEnsureSlotItemAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.slotIndex = slotIndex;
		obj.resourceId = resourceId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnsureSlotItemAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public RoverlikeTalentTreeNodeItem? GetNodeItem(int index)
	{
		if (index < 0 || index >= 6)
		{
			return null;
		}
		return ActiveItems[index];
	}

	public List<RoverlikeTalentTreeNodeItem> GetAllNodeItems()
	{
		List<RoverlikeTalentTreeNodeItem> list = new List<RoverlikeTalentTreeNodeItem>();
		RoverlikeTalentTreeNodeItem[] activeItems = ActiveItems;
		foreach (RoverlikeTalentTreeNodeItem roverlikeTalentTreeNodeItem in activeItems)
		{
			if (roverlikeTalentTreeNodeItem != null)
			{
				list.Add(roverlikeTalentTreeNodeItem);
			}
		}
		return list;
	}

	public List<UUIItem> GetAllLines()
	{
		List<UUIItem> list = new List<UUIItem>();
		foreach (RoverlikeTalentTreeNodeItem allNodeItem in GetAllNodeItems())
		{
			list.AddRange(allNodeItem.GetAllLines());
		}
		return list;
	}

	public UUIItem? GetSolidLineByIndexInLineId(int index)
	{
		if (index < 6)
		{
			return GetNodeItem(index)?.GetUpSolidLine();
		}
		if (index >= 12 && index < 18)
		{
			return GetNodeItem(index - 12)?.GetDownSolidLine();
		}
		if (index >= 6 && index < 12)
		{
			return GetNodeItem(index - 6)?.GetMidSolidLine();
		}
		return null;
	}

	public UUIItem? GetDashedLineByIndexInLineId(int index)
	{
		if (index < 6)
		{
			return GetNodeItem(index)?.GetUpDashedLine();
		}
		if (index >= 12 && index < 18)
		{
			return GetNodeItem(index - 12)?.GetDownDashedLine();
		}
		if (index >= 6 && index < 12)
		{
			return GetNodeItem(index - 6)?.GetMidDashedLine();
		}
		return null;
	}
}
