using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Round;

public class MovableFloorRoundStepExecutor(IWuWaGoGridMutationService gridMutationService, Func<int> getExecutionToken, Action<IExecutableUnit?, string?> setCurrentProcess, Func<IWuWaGoMovableFloorBatchResult, int, UniTask>? onBatchFinished = null) : IRoundStepExecutor
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MovableFloorRoundStepExecutor _003C_003E4__this;

		public int executionToken;

		public IReadOnlyList<IExecutableUnit> units;

		private Awaiter<IWuWaGoMovableFloorBatchResult> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MovableFloorRoundStepExecutor movableFloorRoundStepExecutor = _003C_003E4__this;
			try
			{
				Awaiter<IWuWaGoMovableFloorBatchResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ba;
				}
				if (movableFloorRoundStepExecutor.getExecutionToken() == executionToken)
				{
					List<MovableFloorController> list = new List<MovableFloorController>();
					IEnumerator<IExecutableUnit> enumerator = units.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current is MovableFloorController item)
							{
								list.Add(item);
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
					if (list.Count != 0)
					{
						movableFloorRoundStepExecutor.setCurrentProcess(null, $"MovableFloorBatch:{list.Count}");
						val = movableFloorRoundStepExecutor.gridMutationService.ExecuteMovableFloorBatch(list, "RoundStep").GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IWuWaGoMovableFloorBatchResult>, _003CExecute_003Ed__5>(ref val, ref this);
							return;
						}
						goto IL_0133;
					}
					movableFloorRoundStepExecutor.setCurrentProcess(null, null);
				}
				goto end_IL_000e;
				IL_0133:
				IWuWaGoMovableFloorBatchResult result = val.GetResult();
				if (movableFloorRoundStepExecutor.getExecutionToken() == executionToken && movableFloorRoundStepExecutor.onBatchFinished != null)
				{
					UniTask val3 = movableFloorRoundStepExecutor.onBatchFinished(result, executionToken);
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecute_003Ed__5>(ref val2, ref this);
						return;
					}
					goto IL_01ba;
				}
				goto IL_01c1;
				IL_01c1:
				movableFloorRoundStepExecutor.setCurrentProcess(null, null);
				goto end_IL_000e;
				IL_01ba:
				val2.GetResult();
				goto IL_01c1;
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

	[AsyncStateMachine(typeof(_003CExecute_003Ed__5))]
	public UniTask Execute(ERoundStep step, IReadOnlyList<IExecutableUnit> units, int executionToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecute_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.units = units;
		obj.executionToken = executionToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecute_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
