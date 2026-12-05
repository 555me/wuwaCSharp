using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

[UnitTest]
public sealed class TickTest : UnitTestBase
{
	[CompilerGenerated]
	private sealed class _003CRun_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public object[] args;

		public TickTest _003C_003E4__this;

		private Ticker _003Cticker_003E5__1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Expected Obj, but got Unknown
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					TickSystem.Instance.Initialize((UGameInstance)args[0]);
					_003C_003E4__this._Tcs = new UniTaskCompletionSource<bool>();
					_003Cticker_003E5__1 = TickSystem.Instance.Add((Action<float>)_003C_003E4__this.Tick, "TickTest", (ETickingGroup)0, true, 1, false);
					_003C_003E4__this.Info("Tick(开始) 由Tick函数计算运行时间，时间够了就退出", default(ReadOnlySpan<(string, object)>));
					val = _003C_003E4__this._Tcs.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003CRun_003Ed__5 obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRun_003Ed__5>(ref val, ref obj);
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
				_003C_003E4__this.Info("Tick(结束)", default(ReadOnlySpan<(string, object)>));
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

	private const float TotalTime = 5000f;

	private float _CurrentTime;

	private UniTaskCompletionSource<bool>? _Tcs = null;

	public override string Name => "TickTest";

	[AsyncStateMachine(typeof(_003CRun_003Ed__5))]
	[DebuggerStepThrough]
	public override UniTask<bool> Run(params object[] args)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__5 obj = new _003CRun_003Ed__5();
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.args = args;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Tick(float delta)
	{
		_CurrentTime += delta;
		if (_CurrentTime > 5000f)
		{
			_Tcs.TrySetResult(true);
		}
	}
}
