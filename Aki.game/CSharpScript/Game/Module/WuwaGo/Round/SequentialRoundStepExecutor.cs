using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Round;

public class SequentialRoundStepExecutor(Func<ERoundStep, IReadOnlyList<IExecutableUnit>?> getRegisteredUnits, Func<int> getExecutionToken, Action<IExecutableUnit?, string?> setCurrentProcess, Func<int, bool> shouldAbortRound) : IRoundStepExecutor
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SequentialRoundStepExecutor _003C_003E4__this;

		public ERoundStep step;

		public IReadOnlyList<IExecutableUnit> units;

		public int executionToken;

		private IReadOnlyList<IExecutableUnit> _003CregisteredUnits_003E5__2;

		private IEnumerator<IExecutableUnit> _003C_003E7__wrap2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SequentialRoundStepExecutor sequentialRoundStepExecutor = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0047;
				}
				_003CregisteredUnits_003E5__2 = sequentialRoundStepExecutor.getRegisteredUnits(step);
				if (_003CregisteredUnits_003E5__2 != null)
				{
					_003C_003E7__wrap2 = units.GetEnumerator();
					goto IL_0047;
				}
				goto end_IL_000e;
				IL_0047:
				try
				{
					if (num != 0)
					{
						goto IL_014f;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0126;
					IL_0126:
					val.GetResult();
					if (!sequentialRoundStepExecutor.shouldAbortRound(executionToken))
					{
						goto IL_014f;
					}
					sequentialRoundStepExecutor.setCurrentProcess(null, null);
					goto end_IL_000e;
					IL_014f:
					while (_003C_003E7__wrap2.MoveNext())
					{
						IExecutableUnit current = _003C_003E7__wrap2.Current;
						if (sequentialRoundStepExecutor.getExecutionToken() == executionToken)
						{
							bool flag = false;
							for (int i = 0; i < _003CregisteredUnits_003E5__2.Count; i++)
							{
								if (object.Equals(_003CregisteredUnits_003E5__2[i], current))
								{
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								continue;
							}
							sequentialRoundStepExecutor.setCurrentProcess(current, null);
							UniTask val2 = current.ExecuteAction();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecute_003Ed__5>(ref val, ref this);
								return;
							}
							goto IL_0126;
						}
						sequentialRoundStepExecutor.setCurrentProcess(null, null);
						goto end_IL_000e;
					}
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap2 != null)
					{
						_003C_003E7__wrap2.Dispose();
					}
				}
				_003C_003E7__wrap2 = null;
				sequentialRoundStepExecutor.setCurrentProcess(null, null);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CregisteredUnits_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CregisteredUnits_003E5__2 = null;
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
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CExecute_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.step = step;
		obj.units = units;
		obj.executionToken = executionToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecute_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
