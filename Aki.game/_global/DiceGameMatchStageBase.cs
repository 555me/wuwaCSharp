using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using CSharpScript.Game.Module.ActivityGamePlay.CommonFSMManager;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

internal abstract class DiceGameMatchStageBase : ActivityGameplayTurnStateBase<DiceGameMatchStageType>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteProtocolAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchStageBase _003C_003E4__this;

		public IReadOnlyList<DiceGameMatchActionMsg> actions;

		public IMessage protocol;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchStageBase diceGameMatchStageBase = _003C_003E4__this;
			try
			{
				DiceGameMatchModel instance = default;
				CancellationToken token = default;
				if (num != 0)
				{
					if (diceGameMatchStageBase.CurrentProtocol != null || diceGameMatchStageBase.OperationRunning)
					{
						throw new InvalidOperationException("Stage is already executing.");
					}
					instance = DiceGameMatchModel.Instance;
					token = diceGameMatchStageBase.Cancellation.Token;
					diceGameMatchStageBase.CurrentProtocol = actions;
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						diceGameMatchStageBase.CacheProtocol(protocol);
						diceGameMatchStageBase.ApplyProtocolState(instance);
						UniTask val = diceGameMatchStageBase.Executor.ExecuteAsync(actions, token);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteProtocolAsync_003Ed__12>(ref val2, ref this);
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
				finally
				{
					if (num < 0)
					{
						diceGameMatchStageBase.CurrentProtocol = null;
						diceGameMatchStageBase.CacheProtocol(null);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteStageOperationAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameMatchStageBase _003C_003E4__this;

		public Func<UniTask> operation;

		private CancellationToken _003Ctoken_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameMatchStageBase diceGameMatchStageBase = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					if (diceGameMatchStageBase.CurrentProtocol != null || diceGameMatchStageBase.OperationRunning)
					{
						throw new InvalidOperationException("Stage is already executing.");
					}
					diceGameMatchStageBase.OperationRunning = true;
					_003Ctoken_003E5__2 = diceGameMatchStageBase.Cancellation.Token;
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						_003Ctoken_003E5__2.ThrowIfCancellationRequested();
						UniTask val = operation();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteStageOperationAsync_003Ed__15>(ref val2, ref this);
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
					_003Ctoken_003E5__2.ThrowIfCancellationRequested();
				}
				finally
				{
					if (num < 0)
					{
						diceGameMatchStageBase.OperationRunning = false;
						diceGameMatchStageBase.IdleCallback?.Invoke();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctoken_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctoken_003E5__2 = default;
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

	private IReadOnlyList<DiceGameMatchActionMsg>? CurrentProtocol;

	private CancellationTokenSource Cancellation = new CancellationTokenSource();

	private bool OperationRunning;

	internal DiceGameActionExecutor Executor { get; } = new DiceGameActionExecutor();

	internal Action? IdleCallback { get; set; }

	protected DiceGameMatchStageBase()
	{
		Executor.IdleCallback = () =>
		{
			IdleCallback?.Invoke();
		};
	}

	internal bool IsBusy()
	{
		if (!OperationRunning)
		{
			return Executor.IsBusy();
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CExecuteProtocolAsync_003Ed__12))]
	internal UniTask ExecuteProtocolAsync(IReadOnlyList<DiceGameMatchActionMsg> actions, IMessage? protocol = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteProtocolAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actions = actions;
		obj.protocol = protocol;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteProtocolAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual void CacheProtocol(IMessage? protocol)
	{
	}

	protected virtual void ApplyProtocolState(DiceGameMatchModel model)
	{
	}

	[AsyncStateMachine(typeof(_003CExecuteStageOperationAsync_003Ed__15))]
	internal UniTask ExecuteStageOperationAsync(Func<UniTask> operation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteStageOperationAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.operation = operation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteStageOperationAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal CancellationToken GetCancellationToken()
	{
		return Cancellation.Token;
	}

	internal virtual void Cancel()
	{
		CancellationTokenSource cancellation = Cancellation;
		Cancellation = new CancellationTokenSource();
		cancellation.Cancel();
		cancellation.Dispose();
		Executor.Cancel();
	}
}
