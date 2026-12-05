using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.WuwaGo.Controller.Role;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Round;

public class RoundManager : IStaticVariableResetter
{
	private record RoundSequenceNode(ERoundStep Step, string PhaseTag, Func<RoundManager, bool>? ShouldExecute = null);

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass26_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CInit_003Eb__5_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass26_0 _003C_003E4__this;

			public int movableFloorExecutionToken;

			public IWuWaGoMovableFloorBatchResult result;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0081: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass26_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0090;
					}
					if (!obj._003C_003E4__this.ShouldAbortRound(movableFloorExecutionToken) && obj.onMovableFloorBatchFinished != null)
					{
						UniTask val2 = obj.onMovableFloorBatchFinished(result);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CInit_003Eb__5_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0090;
					}
					goto end_IL_000e;
					IL_0090:
					val.GetResult();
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

		public RoundManager _003C_003E4__this;

		public Func<IWuWaGoMovableFloorBatchResult, UniTask> onMovableFloorBatchFinished;

		internal IReadOnlyList<IExecutableUnit>? _003CInit_003Eb__0(ERoundStep step)
		{
			return _003C_003E4__this.StepUnits.GetValueOrDefault(step);
		}

		internal int _003CInit_003Eb__1()
		{
			return _003C_003E4__this.ExecutionToken;
		}

		internal IReadOnlyList<IExecutableUnit>? _003CInit_003Eb__2(ERoundStep step)
		{
			return _003C_003E4__this.StepUnits.GetValueOrDefault(step);
		}

		internal int _003CInit_003Eb__3()
		{
			return _003C_003E4__this.ExecutionToken;
		}

		internal int _003CInit_003Eb__4()
		{
			return _003C_003E4__this.ExecutionToken;
		}

		[AsyncStateMachine(typeof(_003C_003CInit_003Eb__5_003Ed))]
		internal UniTask _003CInit_003Eb__5(IWuWaGoMovableFloorBatchResult result, int movableFloorExecutionToken)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CInit_003Eb__5_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.result = result;
			obj.movableFloorExecutionToken = movableFloorExecutionToken;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CInit_003Eb__5_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CProcessCurrentRound_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoundManager _003C_003E4__this;

		public int executionToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoundManager roundManager = _003C_003E4__this;
			try
			{
				_ = 1;
				try
				{
					Awaiter val;
					UniTask val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_00f1;
						}
						val2 = roundManager.ProcessPlayerPhase(executionToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessCurrentRound_003Ed__33>(ref val, ref this);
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
					if (!roundManager.ShouldAbortRound(executionToken))
					{
						val2 = roundManager.ProcessResolutionPhase(executionToken);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessCurrentRound_003Ed__33>(ref val, ref this);
							return;
						}
						goto IL_00f1;
					}
					goto end_IL_0013;
					IL_00f1:
					val.GetResult();
					end_IL_0013:;
				}
				finally
				{
					if (num < 0 && roundManager.ExecutionToken == executionToken)
					{
						roundManager.IsBusy = false;
						roundManager.CurrentStep = null;
						roundManager.CurProcess = null;
						roundManager.CurrentProcessDebugName = null;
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
	private struct _003CProcessPlayerPhase_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoundManager _003C_003E4__this;

		public int executionToken;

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
			RoundManager roundManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roundManager.ProcessStep(ERoundStep.PlayerAction, executionToken);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessPlayerPhase_003Ed__34>(ref val2, ref this);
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
	private struct _003CProcessResolutionPhase_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoundManager _003C_003E4__this;

		public int executionToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoundManager roundManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roundManager.ProcessSequence(_resolutionSequence, executionToken);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessResolutionPhase_003Ed__35>(ref val2, ref this);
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
	private struct _003CProcessSequence_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<RoundSequenceNode> sequence;

		public RoundManager _003C_003E4__this;

		public int executionToken;

		private IEnumerator<RoundSequenceNode> _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoundManager roundManager = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003C_003E7__wrap1 = sequence.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_00f2;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00db;
					IL_00db:
					val.GetResult();
					if (!roundManager.ShouldAbortRound(executionToken))
					{
						goto IL_00f2;
					}
					goto end_IL_000e;
					IL_00f2:
					while (_003C_003E7__wrap1.MoveNext())
					{
						RoundSequenceNode current = _003C_003E7__wrap1.Current;
						if (!roundManager.ShouldAbortRound(executionToken))
						{
							if (current.ShouldExecute != null && !current.ShouldExecute(roundManager))
							{
								continue;
							}
							_ = current.PhaseTag == "PostMoveMonster";
							UniTask val2 = roundManager.ProcessStep(current.Step, executionToken);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessSequence_003Ed__37>(ref val, ref this);
								return;
							}
							goto IL_00db;
						}
						goto end_IL_000e;
					}
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap1 != null)
					{
						_003C_003E7__wrap1.Dispose();
					}
				}
				_003C_003E7__wrap1 = null;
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
	private struct _003CProcessStep_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoundManager _003C_003E4__this;

		public int executionToken;

		public ERoundStep step;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoundManager roundManager = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0065;
				}
				List<IExecutableUnit> value = default;
				IRoundStepExecutor stepExecutor = default;
				if (roundManager.ExecutionToken == executionToken && roundManager.StepUnits.TryGetValue(step, out value) && value.Count != 0)
				{
					roundManager.CurrentStep = step;
					stepExecutor = roundManager.GetStepExecutor(step);
					goto IL_0065;
				}
				goto end_IL_000e;
				IL_0065:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = stepExecutor.Execute(step, new List<IExecutableUnit>(value), executionToken);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessStep_003Ed__38>(ref val2, ref this);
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
					if (num < 0 && roundManager.ExecutionToken == executionToken && roundManager.CurrentStep == step)
					{
						roundManager.CurrentStep = null;
					}
				}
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
	private struct _003CRunResolutionPhaseAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoundManager _003C_003E4__this;

		private int _003Ctoken_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoundManager roundManager = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003Ctoken_003E5__2 = ++roundManager.ExecutionToken;
					roundManager.HasMoveMonsterActed = false;
					roundManager.IsBusy = true;
					roundManager.GameData.Round++;
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = roundManager.ProcessResolutionPhase(_003Ctoken_003E5__2);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunResolutionPhaseAsync_003Ed__36>(ref val2, ref this);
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
					if (num < 0 && roundManager.ExecutionToken == _003Ctoken_003E5__2)
					{
						roundManager.IsBusy = false;
						roundManager.CurrentStep = null;
						roundManager.CurProcess = null;
						roundManager.CurrentProcessDebugName = null;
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

	private static IReadOnlyList<RoundSequenceNode>? _resolutionSequence;

	protected WuWaGoGameData GameData;

	private readonly Dictionary<ERoundStep, List<IExecutableUnit>> StepUnits = new Dictionary<ERoundStep, List<IExecutableUnit>>
	{
		[ERoundStep.PlayerAction] = new List<IExecutableUnit>(),
		[ERoundStep.SpikeTrap] = new List<IExecutableUnit>(),
		[ERoundStep.PressureTrigger] = new List<IExecutableUnit>(),
		[ERoundStep.BowTrap] = new List<IExecutableUnit>(),
		[ERoundStep.MovableFloor] = new List<IExecutableUnit>(),
		[ERoundStep.MonsterAction] = new List<IExecutableUnit>(),
		[ERoundStep.GearTrap] = new List<IExecutableUnit>()
	};

	private IExecutableUnit? CurProcess;

	private bool HasMoveMonsterActed;

	private int ExecutionToken;

	private readonly Dictionary<ERoundStep, IRoundStepExecutor> StepExecutors = new Dictionary<ERoundStep, IRoundStepExecutor>();

	private IRoundStepExecutor DefaultStepExecutor;

	public WuWaGoRoleController? CurProcessUnit
	{
		get
		{
			if (!(CurProcess is WuWaGoRoleController result))
			{
				return null;
			}
			return result;
		}
	}

	public bool IsBusy { get; private set; }

	public ERoundStep? CurrentStep { get; private set; }

	public string? CurrentProcessDebugName { get; private set; }

	static RoundManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_resolutionSequence = new List<RoundSequenceNode>
		{
			new RoundSequenceNode(ERoundStep.SpikeTrap, "Normal"),
			new RoundSequenceNode(ERoundStep.PressureTrigger, "Normal"),
			new RoundSequenceNode(ERoundStep.MovableFloor, "Normal"),
			new RoundSequenceNode(ERoundStep.MonsterAction, "Normal"),
			new RoundSequenceNode(ERoundStep.SpikeTrap, "PostMoveMonster", (RoundManager manager) => manager.HasMoveMonsterActed),
			new RoundSequenceNode(ERoundStep.PressureTrigger, "PostMoveMonster", (RoundManager manager) => manager.HasMoveMonsterActed),
			new RoundSequenceNode(ERoundStep.MovableFloor, "PostMoveMonster", (RoundManager manager) => manager.HasMoveMonsterActed),
			new RoundSequenceNode(ERoundStep.GearTrap, "Normal"),
			new RoundSequenceNode(ERoundStep.BowTrap, "Normal")
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_resolutionSequence = null;
	}

	public void Init(WuWaGoGameData gameData, IWuWaGoGridMutationService gridMutationService, Func<IWuWaGoMovableFloorBatchResult, UniTask>? onMovableFloorBatchFinished = null)
	{
		_003C_003Ec__DisplayClass26_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass26_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.onMovableFloorBatchFinished = onMovableFloorBatchFinished;
		GameData = gameData;
		ExecutionToken++;
		GearAndBowTrapRoundStepExecutor value = new GearAndBowTrapRoundStepExecutor((ERoundStep step) => CS_0024_003C_003E8__locals8._003C_003E4__this.StepUnits.GetValueOrDefault(step), () => CS_0024_003C_003E8__locals8._003C_003E4__this.ExecutionToken, SetCurrentProcess);
		DefaultStepExecutor = new SequentialRoundStepExecutor((ERoundStep step) => CS_0024_003C_003E8__locals8._003C_003E4__this.StepUnits.GetValueOrDefault(step), () => CS_0024_003C_003E8__locals8._003C_003E4__this.ExecutionToken, SetCurrentProcess, ShouldAbortRound);
		StepExecutors.Clear();
		StepExecutors[ERoundStep.MovableFloor] = new MovableFloorRoundStepExecutor(gridMutationService, () => CS_0024_003C_003E8__locals8._003C_003E4__this.ExecutionToken, SetCurrentProcess, [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass26_0._003C_003CInit_003Eb__5_003Ed))] (IWuWaGoMovableFloorBatchResult result, int movableFloorExecutionToken) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass26_0._003C_003CInit_003Eb__5_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
			obj.result = result;
			obj.movableFloorExecutionToken = movableFloorExecutionToken;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass26_0._003C_003CInit_003Eb__5_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		StepExecutors[ERoundStep.GearTrap] = value;
		StepExecutors[ERoundStep.BowTrap] = value;
	}

	public void RegisterUnit(ERoundStep step, IExecutableUnit unit)
	{
		if (StepUnits.TryGetValue(step, out List<IExecutableUnit> value))
		{
			value.Add(unit);
		}
	}

	public void Clear()
	{
		ExecutionToken++;
		foreach (KeyValuePair<ERoundStep, List<IExecutableUnit>> stepUnit in StepUnits)
		{
			stepUnit.Deconstruct(out var _, out var value);
			value.Clear();
		}
		IsBusy = false;
		CurProcess = null;
		CurrentStep = null;
		CurrentProcessDebugName = null;
		HasMoveMonsterActed = false;
	}

	public void ResetForRollback()
	{
		ExecutionToken++;
		IsBusy = false;
		CurProcess = null;
		CurrentStep = null;
		CurrentProcessDebugName = null;
		HasMoveMonsterActed = false;
	}

	public void RemoveController(WuWaGoRoleController controller)
	{
		ERoundStep eRoundStep = (controller.BaseRole.IsMonster ? ERoundStep.MonsterAction : ERoundStep.PlayerAction);
		if (!StepUnits.TryGetValue(eRoundStep, out List<IExecutableUnit> value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("controllerId", controller.Id);
			buffer[1] = ("step", eRoundStep);
			instance.Error((ELogModule)348, (ELogAuthor)19, "尝试移除未注册步骤的 Controller", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			int num = value.IndexOf(controller);
			if (num >= 0)
			{
				value.RemoveAt(num);
			}
		}
	}

	public void Tick(float delta)
	{
		if (!IsBusy)
		{
			EnterNextRound();
		}
	}

	public void EnterNextRound()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GameData.Round++;
		IsBusy = true;
		HasMoveMonsterActed = false;
		UniTaskExtensions.Forget(ProcessCurrentRound(++ExecutionToken));
	}

	[AsyncStateMachine(typeof(_003CProcessCurrentRound_003Ed__33))]
	private UniTask ProcessCurrentRound(int executionToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CProcessCurrentRound_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.executionToken = executionToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProcessCurrentRound_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CProcessPlayerPhase_003Ed__34))]
	private UniTask ProcessPlayerPhase(int executionToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CProcessPlayerPhase_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.executionToken = executionToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProcessPlayerPhase_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CProcessResolutionPhase_003Ed__35))]
	private UniTask ProcessResolutionPhase(int executionToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CProcessResolutionPhase_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.executionToken = executionToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProcessResolutionPhase_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunResolutionPhaseAsync_003Ed__36))]
	public UniTask RunResolutionPhaseAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunResolutionPhaseAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunResolutionPhaseAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CProcessSequence_003Ed__37))]
	private UniTask ProcessSequence(IReadOnlyList<RoundSequenceNode> sequence, int executionToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CProcessSequence_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequence = sequence;
		obj.executionToken = executionToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProcessSequence_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CProcessStep_003Ed__38))]
	private UniTask ProcessStep(ERoundStep step, int executionToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CProcessStep_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.step = step;
		obj.executionToken = executionToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProcessStep_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool ShouldAbortCurrentRound()
	{
		return ShouldAbortRound(ExecutionToken);
	}

	private bool ShouldAbortRound(int executionToken)
	{
		if (ExecutionToken != executionToken)
		{
			return true;
		}
		WuWaGoMainControlRole mainControlRole = GameData.MainControlRole;
		if (mainControlRole == null)
		{
			return false;
		}
		if (mainControlRole.IsDead)
		{
			return true;
		}
		return GameData.GetGridById(mainControlRole.StandGridId)?.IsEndPoint ?? false;
	}

	public void NotifyMoveMonsterActed()
	{
		HasMoveMonsterActed = true;
	}

	private IRoundStepExecutor GetStepExecutor(ERoundStep step)
	{
		return StepExecutors.GetValueOrDefault(step) ?? DefaultStepExecutor;
	}

	private void SetCurrentProcess(IExecutableUnit? unit = null, string? debugName = null)
	{
		CurProcess = unit;
		CurrentProcessDebugName = debugName ?? ((unit != null) ? $"{unit.Type}:{unit.Id}" : null);
	}
}
