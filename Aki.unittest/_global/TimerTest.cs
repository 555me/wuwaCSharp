using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[UnitTest]
public sealed class TimerTest : UnitTestBase
{
	[CompilerGenerated]
	private sealed class _003CRun_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public object[] args;

		public TimerTest _003C_003E4__this;

		private Ticker _003Cticker_003E5__1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Expected Obj, but got Unknown
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Expected Obj, but got Unknown
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Expected Obj, but got Unknown
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					TickSystem.Instance.Initialize((UGameInstance)args[0]);
					_003C_003E4__this._Tcs = new UniTaskCompletionSource<bool>();
					_003Cticker_003E5__1 = TickSystem.Instance.Add((Action<float>)_003C_003E4__this.Tick, "TimerTest", (ETickingGroup)0, true, 1, false);
					_003C_003E4__this._TimerSystem.Next((TTimerAction)((float detal) =>
					{
						_003C_003E4__this.Info("下一帧执行", default(ReadOnlySpan<(string, object)>));
					}), (Stat)null, (string)null);
					_003C_003E4__this._TimerSystem.Delay((TTimerAction)((float detal) =>
					{
						_003C_003E4__this.Info("Delay 5000", ("detal", (object)detal));
					}), 5000f, (Stat)null, (string)null, true, 1f);
					_003C_003E4__this._TimerSystem.Forever((TTimerAction)((float deltal) =>
					{
						_003C_003E4__this.Info("Forever", ("deltal", (object)deltal));
						_003C_003E4__this._CurrentTime += deltal;
						if (_003C_003E4__this._CurrentTime >= 10000f)
						{
							_003C_003E4__this._Tcs.TrySetResult(true);
						}
					}), 1000f, 1f, (Stat)null, (string)null, true);
					val = _003C_003E4__this._Tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003CRun_003Ed__6 obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRun_003Ed__6>(ref val, ref obj);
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
				TickSystem.Instance.Remove(_003Cticker_003E5__1.Id);
				result = true;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cticker_003E5__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cticker_003E5__1 = null;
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
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const float TotalTime = 10000f;

	private float _CurrentTime;

	private UniTaskCompletionSource<bool>? _Tcs = null;

	private TimerSystemInstance _TimerSystem = new TimerSystemInstance();

	public override string Name => "TimerTest";

	[AsyncStateMachine(typeof(_003CRun_003Ed__6))]
	[DebuggerStepThrough]
	public override UniTask<bool> Run(params object[] args)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__6 obj = new _003CRun_003Ed__6();
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.args = args;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Tick(float delta)
	{
		_TimerSystem.Tick((double)delta);
	}

	public TimerTest()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
	}
}
