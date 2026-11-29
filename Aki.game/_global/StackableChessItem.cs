using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.ChessGameplay.StackableChess;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class StackableChessItem : ChessItem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMoveAsync_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public StackableChessItem _003C_003E4__this;

		public Vector location;

		public Rotator rotator;

		public bool isForward;

		private IStackableChessAgent _003Cagent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Expected Obj, but got Unknown
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			StackableChessItem stackableChessItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e3;
				}
				_003Cagent_003E5__2 = stackableChessItem.Agent;
				if (stackableChessItem.CurrentState == EChessStateType.Idle && _003Cagent_003E5__2 != null)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					stackableChessItem.CurrentState = EChessStateType.Moving;
					_003Cagent_003E5__2.Move(location, rotator, isForward, () =>
					{
						promise.TrySetResult();
					});
					stackableChessItem.NotifyNextItemsMoveStateChange(_003Cagent_003E5__2, isMoving: true, isForward);
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveAsync_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_00e3;
				}
				goto end_IL_000e;
				IL_00e3:
				val.GetResult();
				stackableChessItem.CurrentState = EChessStateType.Idle;
				stackableChessItem.NotifyNextItemsMoveStateChange(_003Cagent_003E5__2, isMoving: false, isForward);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cagent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cagent_003E5__2 = null;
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
	private struct _003CPerformAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public StackableChessItem _003C_003E4__this;

		public int type;

		private IStackableChessAgent _003Cagent_003E5__2;

		private bool _003CisRecursion_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected Obj, but got Unknown
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			StackableChessItem stackableChessItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010b;
				}
				_003Cagent_003E5__2 = stackableChessItem.Agent;
				if (stackableChessItem.CurrentState == EChessStateType.Idle && _003Cagent_003E5__2 != null)
				{
					_003CisRecursion_003E5__3 = _003Cagent_003E5__2.IsPerformRecursion(type);
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					stackableChessItem.CurrentState = EChessStateType.Performing;
					_003Cagent_003E5__2.Perform(type, stackableChessItem.CurrentPoint?.GetPointLocation(), () =>
					{
						promise.TrySetResult();
					});
					if (_003CisRecursion_003E5__3)
					{
						stackableChessItem.NotifyNextItemsPerformStateChange(_003Cagent_003E5__2, type, isPerforming: true);
					}
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPerformAsync_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_010b;
				}
				goto end_IL_000e;
				IL_010b:
				val.GetResult();
				stackableChessItem.CurrentState = EChessStateType.Idle;
				if (_003CisRecursion_003E5__3)
				{
					stackableChessItem.NotifyNextItemsPerformStateChange(_003Cagent_003E5__2, type, isPerforming: false);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cagent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cagent_003E5__2 = null;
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

	private StackableChessItem? NextItem;

	protected new IStackableChessAgent? Agent => base.Agent as IStackableChessAgent;

	public override void OnClear()
	{
		SetNextItem(null);
	}

	public void SetNextItem(StackableChessItem? otherItem)
	{
		if (NextItem != otherItem && Agent != null)
		{
			NextItem?.Agent?.DetachFromTarget(Agent);
		}
		if (Agent != null)
		{
			otherItem?.Agent?.AttachToTarget(Agent);
		}
		NextItem = otherItem;
	}

	public StackableChessItem? GetNextItem()
	{
		return NextItem;
	}

	public Vector? GetStackableLocation()
	{
		return Agent?.GetStackableLocation();
	}

	public Rotator? GetStackableRotator(bool otherIsForward)
	{
		return Agent?.GetStackableRotator(RotationIsForward() == otherIsForward);
	}

	[AsyncStateMachine(typeof(_003CMoveAsync_003Ed__8))]
	public override UniTask MoveAsync(Vector location, Rotator rotator, bool isForward)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveAsync_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.location = location;
		obj.rotator = rotator;
		obj.isForward = isForward;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveAsync_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPerformAsync_003Ed__9))]
	public override UniTask PerformAsync(int type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPerformAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPerformAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void NotifyNextItemsMoveStateChange(IStackableChessAgent agent, bool isMoving, bool isForward)
	{
		HashSet<int> hashSet = new HashSet<int>();
		bool flag = RotationIsForward();
		StackableChessItem nextItem = NextItem;
		while (nextItem != null && !hashSet.Contains(nextItem.GetId()))
		{
			hashSet.Add(nextItem.GetId());
			nextItem.Agent?.OnPreviousMoveStateChange(agent, isMoving, isForward, flag == nextItem.RotationIsForward());
			nextItem = nextItem.GetNextItem();
		}
	}

	private void NotifyNextItemsPerformStateChange(IStackableChessAgent agent, int type, bool isPerforming)
	{
		HashSet<int> hashSet = new HashSet<int>();
		StackableChessItem nextItem = NextItem;
		while (nextItem != null && !hashSet.Contains(nextItem.GetId()))
		{
			hashSet.Add(nextItem.GetId());
			nextItem?.Agent?.OnPreviousPerformStateChange(agent, type, isPerforming);
			nextItem = nextItem.GetNextItem();
		}
	}

	public void DetachSelfFromChain()
	{
		StackableChessItem nextItem = NextItem;
		StackableChessboardPoint stackableChessboardPoint = GetCurrentPoint() as StackableChessboardPoint;
		SetNextItem(null);
		if (stackableChessboardPoint == null || nextItem == null)
		{
			return;
		}
		StackableChessItem stackableChessItem = stackableChessboardPoint.FindPreviousItem(this);
		if (stackableChessItem != null)
		{
			stackableChessItem.SetNextItem(nextItem);
			Vector stackableLocation = stackableChessItem.GetStackableLocation();
			if (stackableLocation != null)
			{
				nextItem.Teleport(stackableLocation, stackableChessboardPoint.GetPointRotator());
			}
		}
		else
		{
			Vector pointLocation = stackableChessboardPoint.GetPointLocation();
			nextItem.Teleport(pointLocation, stackableChessboardPoint.GetPointRotator());
		}
	}
}
