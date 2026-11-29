using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Round;

public class GearTrapRoundStepExecutor(Func<ERoundStep, IReadOnlyList<IExecutableUnit>?> getRegisteredUnits, Func<int> getExecutionToken, Action<IExecutableUnit?, string?> setCurrentProcess) : IRoundStepExecutor
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GearTrapRoundStepExecutor _003C_003E4__this;

		public int executionToken;

		public ERoundStep step;

		public IReadOnlyList<IExecutableUnit> units;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GearTrapRoundStepExecutor gearTrapRoundStepExecutor = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0188;
				}
				if (gearTrapRoundStepExecutor.getExecutionToken() == executionToken)
				{
					IReadOnlyList<IExecutableUnit> readOnlyList = gearTrapRoundStepExecutor.getRegisteredUnits(step);
					if (readOnlyList != null)
					{
						List<GearTrapController> list = new List<GearTrapController>();
						IEnumerator<IExecutableUnit> enumerator = units.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								IExecutableUnit current = enumerator.Current;
								if (!(current is GearTrapController item))
								{
									continue;
								}
								for (int i = 0; i < readOnlyList.Count; i++)
								{
									if (object.Equals(readOnlyList[i], current))
									{
										list.Add(item);
										break;
									}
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
							gearTrapRoundStepExecutor.setCurrentProcess(null, $"GearTrapBatch:{list.Count}");
							UniTask val2 = UniTask.WhenAll(EnumerableAsyncExtensions.Select<GearTrapController>((IEnumerable<GearTrapController>)list, (Func<GearTrapController, UniTask>)([AsyncStateMachine(typeof(_003C_003Ec._003C_003CExecute_003Eb__4_0_003Ed))] (GearTrapController controller) =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								//IL_0031: Unknown result type (might be due to invalid IL or missing references)
								_003C_003Ec._003C_003CExecute_003Eb__4_0_003Ed obj = default;
								obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
								obj.controller = controller;
								obj._003C_003E1__state = -1;
								obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CExecute_003Eb__4_0_003Ed>(ref obj);
								return obj._003C_003Et__builder.Task;
							})));
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecute_003Ed__4>(ref val, ref this);
								return;
							}
							goto IL_0188;
						}
						gearTrapRoundStepExecutor.setCurrentProcess(null, null);
					}
				}
				goto end_IL_000e;
				IL_0188:
				val.GetResult();
				gearTrapRoundStepExecutor.setCurrentProcess(null, null);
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

	[AsyncStateMachine(typeof(_003CExecute_003Ed__4))]
	public UniTask Execute(ERoundStep step, IReadOnlyList<IExecutableUnit> units, int executionToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CExecute_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.step = step;
		obj.units = units;
		obj.executionToken = executionToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecute_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
