using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class ChessItem
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMoveAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChessItem _003C_003E4__this;

		public Vector location;

		public Rotator rotator;

		public bool performIsForward;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected Obj, but got Unknown
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChessItem chessItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				}
				if (chessItem.CurrentState == EChessStateType.Idle && chessItem.Agent != null)
				{
					chessItem.CurrentState = EChessStateType.Moving;
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					chessItem.Agent.Move(location, rotator, performIsForward, () =>
					{
						promise.TrySetResult();
					});
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMoveAsync_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00c4;
				}
				goto end_IL_000e;
				IL_00c4:
				val.GetResult();
				chessItem.CurrentState = EChessStateType.Idle;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPerformAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChessItem _003C_003E4__this;

		public int type;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Expected Obj, but got Unknown
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChessItem chessItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ca;
				}
				if (chessItem.CurrentState == EChessStateType.Idle && chessItem.Agent != null)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					chessItem.CurrentState = EChessStateType.Performing;
					chessItem.Agent.Perform(type, chessItem.CurrentPoint?.GetPointLocation(), () =>
					{
						promise.TrySetResult();
					});
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPerformAsync_003Ed__16>(ref val, ref this);
						return;
					}
					goto IL_00ca;
				}
				goto end_IL_000e;
				IL_00ca:
				val.GetResult();
				chessItem.CurrentState = EChessStateType.Idle;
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

	private int Id;

	protected EChessStateType CurrentState;

	protected ChessboardPoint? CurrentPoint;

	protected IChessAgent? Agent;

	private int ReachTerminalTimes;

	private bool RotationIsForwardInternal = true;

	public void Init(int id, IChessAgent agent, bool rotationIsForward)
	{
		Id = id;
		Agent = agent;
		RotationIsForwardInternal = rotationIsForward;
	}

	public virtual void OnClear()
	{
	}

	public int GetId()
	{
		return Id;
	}

	public void SetCurrentPoint(ChessboardPoint point)
	{
		ChessboardPoint currentPoint = CurrentPoint;
		CurrentPoint = point;
		if (currentPoint == null)
		{
			return;
		}
		ChessboardPoint terminalPoint = ChessModel.Instance.GetTerminalPoint();
		if (terminalPoint == null)
		{
			return;
		}
		if (terminalPoint.GetId() == point.GetId())
		{
			ReachTerminalTimes++;
			return;
		}
		int sortIndex = terminalPoint.GetSortIndex();
		int sortIndex2 = point.GetSortIndex();
		if (currentPoint.GetSortIndex() < sortIndex && sortIndex2 > sortIndex)
		{
			ReachTerminalTimes++;
		}
	}

	public ChessboardPoint? GetCurrentPoint()
	{
		return CurrentPoint;
	}

	public int GetReachTerminalTimes()
	{
		return ReachTerminalTimes;
	}

	public Vector? GetLocation()
	{
		return Agent?.GetLocation();
	}

	public bool RotationIsForward()
	{
		return RotationIsForwardInternal;
	}

	[AsyncStateMachine(typeof(_003CMoveAsync_003Ed__14))]
	public virtual UniTask MoveAsync(Vector location, Rotator rotator, bool performIsForward)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CMoveAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.location = location;
		obj.rotator = rotator;
		obj.performIsForward = performIsForward;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMoveAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void Teleport(Vector location, Rotator rotator)
	{
		if (CurrentState == EChessStateType.Idle && Agent != null)
		{
			Agent.Teleport(location, rotator);
		}
	}

	[AsyncStateMachine(typeof(_003CPerformAsync_003Ed__16))]
	public virtual UniTask PerformAsync(int type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPerformAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPerformAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
