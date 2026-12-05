using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Round;

public class BowTrapRoundStepExecutor(Func<int> getExecutionToken, Action<IExecutableUnit?, string?> setCurrentProcess) : IRoundStepExecutor
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BowTrapRoundStepExecutor _003C_003E4__this;

		public int executionToken;

		public IReadOnlyList<IExecutableUnit> units;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BowTrapRoundStepExecutor bowTrapRoundStepExecutor = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013d;
				}
				if (bowTrapRoundStepExecutor.getExecutionToken() == executionToken)
				{
					List<BowTrapController> list = new List<BowTrapController>();
					IEnumerator<IExecutableUnit> enumerator = units.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current is BowTrapController item)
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
						bowTrapRoundStepExecutor.setCurrentProcess(null, $"BowTrapBatch:{list.Count}");
						UniTask val2 = UniTask.WhenAll(EnumerableAsyncExtensions.Select<BowTrapController>((IEnumerable<BowTrapController>)list, (Func<BowTrapController, UniTask>)((BowTrapController controller) =>
						{
							//IL_0001: Unknown result type (might be due to invalid IL or missing references)
							return controller.ExecuteAction();
						})));
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecute_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_013d;
					}
					bowTrapRoundStepExecutor.setCurrentProcess(null, null);
				}
				goto end_IL_000e;
				IL_013d:
				val.GetResult();
				bowTrapRoundStepExecutor.setCurrentProcess(null, null);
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

	[AsyncStateMachine(typeof(_003CExecute_003Ed__3))]
	public UniTask Execute(ERoundStep step, IReadOnlyList<IExecutableUnit> units, int executionToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecute_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.units = units;
		obj.executionToken = executionToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecute_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
