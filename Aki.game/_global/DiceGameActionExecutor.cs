using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;

internal sealed class DiceGameActionExecutor
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameActionExecutor _003C_003E4__this;

		public CancellationToken token;

		public IReadOnlyList<DiceGameMatchActionMsg> actions;

		private DiceGameMatchModel _003Cmodel_003E5__2;

		private int _003Cgeneration_003E5__3;

		private int _003CrunVersion_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameActionExecutor diceGameActionExecutor = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					if (diceGameActionExecutor.IsBusy())
					{
						throw new InvalidOperationException("Executor is already executing.");
					}
					_003Cmodel_003E5__2 = DiceGameMatchModel.Instance;
					_003Cgeneration_003E5__3 = _003Cmodel_003E5__2.MatchVersion;
					diceGameActionExecutor.Running = true;
					_003CrunVersion_003E5__4 = diceGameActionExecutor.RunVersion;
					diceGameActionExecutor.Cursor = 0;
				}
				try
				{
					if (num != 0)
					{
						goto IL_0204;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cd;
					IL_01cd:
					val.GetResult();
					diceGameActionExecutor.CheckCurrent(_003Cmodel_003E5__2, _003Cgeneration_003E5__3, _003CrunVersion_003E5__4, token);
					diceGameActionExecutor.Cursor++;
					goto IL_0204;
					IL_0204:
					if (diceGameActionExecutor.Cursor < actions.Count)
					{
						diceGameActionExecutor.CheckCurrent(_003Cmodel_003E5__2, _003Cgeneration_003E5__3, _003CrunVersion_003E5__4, token);
						DiceGameMatchActionMsg val2 = actions[diceGameActionExecutor.Cursor];
						if (!DiceGameActionDispatcher.Validate(val2, out var error))
						{
							throw new DiceGameActionExecutionException(Classify(error), $"Invalid action at {diceGameActionExecutor.Cursor}: {error}");
						}
						DiceGameActionBase diceGameActionBase = diceGameActionExecutor.Factory.Create(val2);
						if (diceGameActionBase == null)
						{
							throw new DiceGameActionExecutionException(DiceGameActionAbortReason.UnknownActionType, $"Unsupported action at {diceGameActionExecutor.Cursor}: {val2.ActionType}");
						}
						UniTask<Exception> playback = diceGameActionExecutor.ObservePlaybackAsync(diceGameActionBase, token);
						UniTask val3 = diceGameActionExecutor.WaitPlaybackAsync(playback, _003Cmodel_003E5__2, _003Cgeneration_003E5__3, _003CrunVersion_003E5__4, token);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAsync_003Ed__21>(ref val, ref this);
							return;
						}
						goto IL_01cd;
					}
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception value)
				{
					DiceGameMatchActionMsg val4 = null;
					if (diceGameActionExecutor.Cursor < actions.Count)
					{
						val4 = actions[diceGameActionExecutor.Cursor];
					}
					string value2 = _003Cmodel_003E5__2.Fsm.GetCurrentState()?.GetType().Name;
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] action execution failed Stage={value2} Cursor={diceGameActionExecutor.Cursor} Action={((val4 != null) ? new Nullable(val4.ActionType) : ((Nullable)null))} DataCase={((val4 != null) ? new Nullable(val4.DataCase) : ((Nullable)null))} ProducerIncId={((val4 != null) ? new int?(val4.ProducerIncId) : ((int?)null))} MatchId={_003Cmodel_003E5__2.MatchId} MatchVersion={_003Cgeneration_003E5__3} Error={value}", default(ReadOnlySpan<(string, object)>));
					throw;
				}
				finally
				{
					if (num < 0)
					{
						diceGameActionExecutor.Running = false;
						diceGameActionExecutor.NotifyIdle();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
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
	private struct _003CObserveOutstandingAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UniTask<Exception?> playback;

		public DiceGameActionExecutor _003C_003E4__this;

		private Awaiter<Exception?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameActionExecutor diceGameActionExecutor = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter<Exception> val;
					if (num != 0)
					{
						val = playback.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Exception>, _003CObserveOutstandingAsync_003Ed__25>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					Exception result = val.GetResult();
					if (result != null && !(result is OperationCanceledException))
					{
						Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] late playback failed Cursor={diceGameActionExecutor.Cursor} Error={result}", default(ReadOnlySpan<(string, object)>));
					}
				}
				finally
				{
					if (num < 0)
					{
						diceGameActionExecutor.OutstandingPlayback--;
						diceGameActionExecutor.NotifyIdle();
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
	private struct _003CObservePlaybackAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<Exception> _003C_003Et__builder;

		public DiceGameActionBase action;

		public CancellationToken token;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			Exception result;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = action.ExecuteAsync(token);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CObservePlaybackAsync_003Ed__24>(ref val2, ref this);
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
					result = null;
				}
				catch (Exception ex)
				{
					result = ex;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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
	private struct _003CWaitPlaybackAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public int runVersion;

		public DiceGameActionExecutor _003C_003E4__this;

		public int generation;

		public DiceGameMatchModel model;

		public UniTask<Exception?> playback;

		private int _003Cstart_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<Exception?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameActionExecutor diceGameActionExecutor = _003C_003E4__this;
			try
			{
				Awaiter<Exception> val;
				if (num != 0)
				{
					if (num != 1)
					{
						_003Cstart_003E5__2 = Environment.TickCount;
						goto IL_0162;
					}
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c6;
				}
				Awaiter val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_015b;
				IL_0162:
				if ((int)playback.Status == 0)
				{
					bool flag = token.IsCancellationRequested || runVersion != diceGameActionExecutor.RunVersion || generation != model.MatchVersion;
					bool flag2 = diceGameActionExecutor.PlayTimeoutMs >= 0 && Environment.TickCount - _003Cstart_003E5__2 >= diceGameActionExecutor.PlayTimeoutMs;
					if (flag | flag2)
					{
						diceGameActionExecutor.OutstandingPlayback++;
						UniTaskExtensions.Forget(diceGameActionExecutor.ObserveOutstandingAsync(playback));
						if (flag)
						{
							throw new OperationCanceledException();
						}
						throw new DiceGameActionExecutionException(DiceGameActionAbortReason.PlaybackTimeout, $"Action playback timed out at {diceGameActionExecutor.Cursor}.");
					}
					UniTask val3 = UniTaskEx.Delay(50, true, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitPlaybackAsync_003Ed__23>(ref val2, ref this);
						return;
					}
					goto IL_015b;
				}
				val = playback.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Exception>, _003CWaitPlaybackAsync_003Ed__23>(ref val, ref this);
					return;
				}
				goto IL_01c6;
				IL_01c6:
				Exception result = val.GetResult();
				if (result != null)
				{
					ExceptionDispatchInfo.Capture(result).Throw();
				}
				goto end_IL_000e;
				IL_015b:
				val2.GetResult();
				goto IL_0162;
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

	private bool Running;

	private int RunVersion;

	private int OutstandingPlayback;

	internal DiceGameActionFactory Factory { get; set; } = new DiceGameActionFactory();

	internal Action? IdleCallback { get; set; }

	internal int PlayTimeoutMs { get; set; } = -1;

	internal int Cursor { get; private set; }

	internal bool IsBusy()
	{
		if (!Running)
		{
			return OutstandingPlayback > 0;
		}
		return true;
	}

	internal void Cancel()
	{
		RunVersion++;
	}

	[AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__21))]
	internal UniTask ExecuteAsync(IReadOnlyList<DiceGameMatchActionMsg> actions, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actions = actions;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckCurrent(DiceGameMatchModel model, int generation, int runVersion, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		if (runVersion != RunVersion || generation != model.MatchVersion)
		{
			throw new OperationCanceledException();
		}
	}

	[AsyncStateMachine(typeof(_003CWaitPlaybackAsync_003Ed__23))]
	private UniTask WaitPlaybackAsync(UniTask<Exception?> playback, DiceGameMatchModel model, int generation, int runVersion, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitPlaybackAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playback = playback;
		obj.model = model;
		obj.generation = generation;
		obj.runVersion = runVersion;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitPlaybackAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CObservePlaybackAsync_003Ed__24))]
	private UniTask<Exception?> ObservePlaybackAsync(DiceGameActionBase action, CancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CObservePlaybackAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<Exception>.Create();
		obj.action = action;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CObservePlaybackAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CObserveOutstandingAsync_003Ed__25))]
	private UniTask ObserveOutstandingAsync(UniTask<Exception?> playback)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CObserveOutstandingAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playback = playback;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CObserveOutstandingAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void NotifyIdle()
	{
		if (!IsBusy())
		{
			IdleCallback?.Invoke();
		}
	}

	private static DiceGameActionAbortReason Classify(DiceGameActionDispatchError error)
	{
		return error switch
		{
			DiceGameActionDispatchError.UnknownActionType => DiceGameActionAbortReason.UnknownActionType, 
			DiceGameActionDispatchError.TypeMismatch => DiceGameActionAbortReason.TypeMismatch, 
			DiceGameActionDispatchError.UnknownDataCase => DiceGameActionAbortReason.UnknownDataCase, 
			_ => DiceGameActionAbortReason.MissingData, 
		};
	}
}
