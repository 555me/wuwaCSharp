using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Round;

public class GearAndBowTrapRoundStepExecutor(Func<ERoundStep, IReadOnlyList<IExecutableUnit>?> getRegisteredUnits, Func<int> getExecutionToken, Action<IExecutableUnit?, string?> setCurrentProcess) : IRoundStepExecutor
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GearAndBowTrapRoundStepExecutor _003C_003E4__this;

		public int executionToken;

		public ERoundStep step;

		public IReadOnlyList<IExecutableUnit> units;

		private List<GearTrapController> _003CgearControllers_003E5__2;

		private List<BowTrapController> _003CbowControllers_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0310: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02db: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GearAndBowTrapRoundStepExecutor gearAndBowTrapRoundStepExecutor = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0206;
				}
				if (num == 1)
				{
					goto IL_023c;
				}
				UniTask val2;
				if (gearAndBowTrapRoundStepExecutor.getExecutionToken() == executionToken)
				{
					if (step == ERoundStep.BowTrap)
					{
						gearAndBowTrapRoundStepExecutor.setCurrentProcess(null, null);
					}
					else
					{
						IReadOnlyList<IExecutableUnit> readOnlyList = gearAndBowTrapRoundStepExecutor.getRegisteredUnits(ERoundStep.BowTrap) ?? new List<IExecutableUnit>();
						_003CgearControllers_003E5__2 = new List<GearTrapController>();
						IEnumerator<IExecutableUnit> enumerator = units.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								if (enumerator.Current is GearTrapController item)
								{
									_003CgearControllers_003E5__2.Add(item);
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
						_003CbowControllers_003E5__3 = new List<BowTrapController>();
						enumerator = readOnlyList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								if (enumerator.Current is BowTrapController item2)
								{
									_003CbowControllers_003E5__3.Add(item2);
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
						if (_003CgearControllers_003E5__2.Count != 0 || _003CbowControllers_003E5__3.Count != 0)
						{
							gearAndBowTrapRoundStepExecutor.setCurrentProcess(null, $"GearAndBowTrapBatch:G{_003CgearControllers_003E5__2.Count}:B{_003CbowControllers_003E5__3.Count}");
							val2 = UniTask.WhenAll(EnumerableAsyncExtensions.Select<GearTrapController>((IEnumerable<GearTrapController>)_003CgearControllers_003E5__2, (Func<GearTrapController, UniTask>)([AsyncStateMachine(typeof(_003C_003Ec._003C_003CExecute_003Eb__5_0_003Ed))] (GearTrapController controller) =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								//IL_0031: Unknown result type (might be due to invalid IL or missing references)
								_003C_003Ec._003C_003CExecute_003Eb__5_0_003Ed obj = default;
								obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
								obj.controller = controller;
								obj._003C_003E1__state = -1;
								obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CExecute_003Eb__5_0_003Ed>(ref obj);
								return obj._003C_003Et__builder.Task;
							})));
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecute_003Ed__5>(ref val, ref this);
								return;
							}
							goto IL_0206;
						}
						gearAndBowTrapRoundStepExecutor.setCurrentProcess(null, null);
					}
				}
				goto end_IL_000e;
				IL_0206:
				val.GetResult();
				if (gearAndBowTrapRoundStepExecutor.getExecutionToken() == executionToken)
				{
					EventSystem.Instance.Emit(EEventName.OnWuWaGoDamageBatchStateChanged, p1: true, "GearAndBowTrapRoundStep");
					goto IL_023c;
				}
				goto end_IL_000e;
				IL_023c:
				try
				{
					if (num != 1)
					{
						List<UniTask> list = new List<UniTask>();
						List<GearTrapController>.Enumerator enumerator2 = _003CgearControllers_003E5__2.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								GearTrapController current = enumerator2.Current;
								list.Add(current.ExecuteAction());
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						List<BowTrapController>.Enumerator enumerator3 = _003CbowControllers_003E5__3.GetEnumerator();
						try
						{
							while (enumerator3.MoveNext())
							{
								BowTrapController current2 = enumerator3.Current;
								list.Add(current2.ExecuteAction());
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecute_003Ed__5>(ref val, ref this);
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
				}
				finally
				{
					if (num < 0)
					{
						EventSystem.Instance.Emit(EEventName.OnWuWaGoDamageBatchStateChanged, p1: false, "GearAndBowTrapRoundStep");
					}
				}
				gearAndBowTrapRoundStepExecutor.setCurrentProcess(null, null);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgearControllers_003E5__2 = null;
				_003CbowControllers_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgearControllers_003E5__2 = null;
			_003CbowControllers_003E5__3 = null;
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

	private const string DAMAGE_BATCH_REASON = "GearAndBowTrapRoundStep";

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
