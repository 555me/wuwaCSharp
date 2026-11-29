using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class MotorcycleTechTreeNodeListItem : GridProxyAbstract<IMotorTechNodeListData>
{
	private class EMotorTreeNodeListItemComponent
	{
		public const int NodeItem = 0;

		public const int TopLineItem = 1;

		public const int BottomLineItem = 2;

		public const int TopRoot = 3;

		public const int BottomRoot = 4;

		public const int LeftLineItem = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeNodeListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeNodeListItem motorcycleTechTreeNodeListItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleTechTreeNodeListItem.GetItem(0).SetUIActive(false);
					motorcycleTechTreeNodeListItem.MiddleNodeItem = new MotorcycleTechTreeNodeItem();
					UniTask val = motorcycleTechTreeNodeListItem.MiddleNodeItem.CreateThenShowByResourceIdAsync("UiItem_MotorcycleTechTreeNode", motorcycleTechTreeNodeListItem.GetRootItem());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
	private struct _003CRefreshTopOrBottomAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorcycleTechTreeNodeListItem _003C_003E4__this;

		public IMotorTechNodeListData data;

		private int[] _003CtopIds_003E5__2;

		private int[] _003CbottomIds_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorcycleTechTreeNodeListItem motorcycleTechTreeNodeListItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorcycleTechTreeNodeListItem.GetItem(1).SetUIActive(data.TopIds.Length != 0);
					motorcycleTechTreeNodeListItem.GetItem(2).SetUIActive(data.BottomIds.Length != 0);
					MotorTechTreeNode techNodeById = MotorcycleDevelopModel.Instance.GetTechNodeById(data.MiddleId);
					if (motorcycleTechTreeNodeListItem.MiddleNodeItem != null)
					{
						motorcycleTechTreeNodeListItem.MiddleNodeItem.RefreshNodeData(techNodeById);
						motorcycleTechTreeNodeListItem.MiddleNodeItem.PlayNodeSequence();
						motorcycleTechTreeNodeListItem.OnAfterRefreshOneNode?.Invoke(motorcycleTechTreeNodeListItem.MiddleNodeItem);
					}
					List<UniTask> list = new List<UniTask>();
					_003CtopIds_003E5__2 = data.TopIds;
					int count = motorcycleTechTreeNodeListItem.TopNodeItemList.Count;
					List<MotorcycleTechTreeNodeItem>.Enumerator enumerator = motorcycleTechTreeNodeListItem.TopNodeItemList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.SetUiActive(visibility: false);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (_003CtopIds_003E5__2.Length > count)
					{
						for (int i = count; i < _003CtopIds_003E5__2.Length; i++)
						{
							MotorcycleTechTreeNodeItem motorcycleTechTreeNodeItem = new MotorcycleTechTreeNodeItem();
							motorcycleTechTreeNodeListItem.TopNodeItemList.Add(motorcycleTechTreeNodeItem);
							list.Add(motorcycleTechTreeNodeItem.CreateThenShowByResourceIdAsync("UiItem_MotorcycleTechTreeNode", motorcycleTechTreeNodeListItem.GetItem(3)));
						}
					}
					_003CbottomIds_003E5__3 = data.BottomIds;
					int count2 = motorcycleTechTreeNodeListItem.BottomNodeItemList.Count;
					enumerator = motorcycleTechTreeNodeListItem.BottomNodeItemList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							enumerator.Current.SetUiActive(visibility: false);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (_003CbottomIds_003E5__3.Length > count2)
					{
						for (int j = count2; j < _003CbottomIds_003E5__3.Length; j++)
						{
							MotorcycleTechTreeNodeItem motorcycleTechTreeNodeItem2 = new MotorcycleTechTreeNodeItem();
							motorcycleTechTreeNodeListItem.BottomNodeItemList.Add(motorcycleTechTreeNodeItem2);
							list.Add(motorcycleTechTreeNodeItem2.CreateThenShowByResourceIdAsync("UiItem_MotorcycleTechTreeNode", motorcycleTechTreeNodeListItem.GetItem(4)));
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTopOrBottomAsync_003Ed__8>(ref val2, ref this);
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
				for (int k = 0; k < _003CtopIds_003E5__2.Length; k++)
				{
					MotorcycleTechTreeNodeItem motorcycleTechTreeNodeItem3 = motorcycleTechTreeNodeListItem.TopNodeItemList[k];
					int nodeId = _003CtopIds_003E5__2[k];
					MotorTechTreeNode techNodeById2 = MotorcycleDevelopModel.Instance.GetTechNodeById(nodeId);
					if (techNodeById2 != null)
					{
						motorcycleTechTreeNodeItem3.RefreshNodeData(techNodeById2);
						motorcycleTechTreeNodeItem3.SetUiActive(visibility: true);
						motorcycleTechTreeNodeItem3.PlayNodeSequence();
						motorcycleTechTreeNodeListItem.OnAfterRefreshOneNode?.Invoke(motorcycleTechTreeNodeItem3);
					}
				}
				for (int l = 0; l < _003CbottomIds_003E5__3.Length; l++)
				{
					MotorcycleTechTreeNodeItem motorcycleTechTreeNodeItem4 = motorcycleTechTreeNodeListItem.BottomNodeItemList[l];
					int nodeId2 = _003CbottomIds_003E5__3[l];
					MotorTechTreeNode techNodeById3 = MotorcycleDevelopModel.Instance.GetTechNodeById(nodeId2);
					if (techNodeById3 != null)
					{
						motorcycleTechTreeNodeItem4.RefreshNodeData(techNodeById3);
						motorcycleTechTreeNodeItem4.SetUiActive(visibility: true);
						motorcycleTechTreeNodeItem4.PlayNodeSequence();
						motorcycleTechTreeNodeListItem.OnAfterRefreshOneNode?.Invoke(motorcycleTechTreeNodeItem4);
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtopIds_003E5__2 = null;
				_003CbottomIds_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtopIds_003E5__2 = null;
			_003CbottomIds_003E5__3 = null;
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

	private readonly List<MotorcycleTechTreeNodeItem> TopNodeItemList = new List<MotorcycleTechTreeNodeItem>();

	private MotorcycleTechTreeNodeItem? MiddleNodeItem;

	private readonly List<MotorcycleTechTreeNodeItem> BottomNodeItemList = new List<MotorcycleTechTreeNodeItem>();

	public Action<MotorcycleTechTreeNodeItem>? OnAfterRefreshOneNode;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(IMotorTechNodeListData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		RefreshTopOrBottomAsync(data);
	}

	[AsyncStateMachine(typeof(_003CRefreshTopOrBottomAsync_003Ed__8))]
	private UniTask RefreshTopOrBottomAsync(IMotorTechNodeListData data)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTopOrBottomAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTopOrBottomAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
