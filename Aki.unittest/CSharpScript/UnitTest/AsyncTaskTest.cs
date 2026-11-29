using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.UnitTest;

[UnitTest]
public class AsyncTaskTest : UnitTestBase
{
	[CompilerGenerated]
	private sealed class _003CRun_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public object[] args;

		public AsyncTaskTest _003C_003E4__this;

		private Ticker _003Cticker_003E5__1;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0151;
					}
					_003Cticker_003E5__1 = TickSystem.Instance.Add((Action<float>)_003C_003E4__this.Tick, "TickTest", (ETickingGroup)0, true, 1, false);
					_003C_003E4__this._Tcs1 = new UniTaskCompletionSource<bool>();
					_003C_003E4__this._Tcs2 = new UniTaskCompletionSource<bool>();
					val2 = _003C_003E4__this.TestTask().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003CRun_003Ed__6 obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRun_003Ed__6>(ref val2, ref obj);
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
				TickSystem.Instance.Remove(_003Cticker_003E5__1.Id);
				UniTask val3 = UniTaskEx.Delay(100, false, (PlayerLoopTiming)0, default(CancellationToken), false);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003CRun_003Ed__6 obj = this;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRun_003Ed__6>(ref val, ref obj);
					return;
				}
				goto IL_0151;
				IL_0151:
				val.GetResult();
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

	[CompilerGenerated]
	private sealed class _003CTestTask_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public AsyncTaskTest _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = _003C_003E4__this._Tcs1.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003CTestTask_003Ed__7 obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTestTask_003Ed__7>(ref val, ref obj);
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
				_003C_003E4__this.Info("这是await后的log", default(ReadOnlySpan<(string, object)>));
				result = true;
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
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const float TotalTime = 5000f;

	private float _CurrentTime;

	private UniTaskCompletionSource<bool>? _Tcs1 = null;

	private UniTaskCompletionSource<bool>? _Tcs2 = null;

	public override string Name => "AsyncTaskTest";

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

	[AsyncStateMachine(typeof(_003CTestTask_003Ed__7))]
	[DebuggerStepThrough]
	private UniTask<bool> TestTask()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		_003CTestTask_003Ed__7 obj = new _003CTestTask_003Ed__7();
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTestTask_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Tick(float delta)
	{
		Info("TrySetResult 前", default(ReadOnlySpan<(string, object)>));
		_Tcs1.TrySetResult(true);
		Info("TrySetResult 后", default(ReadOnlySpan<(string, object)>));
		_Tcs2.TrySetResult(true);
	}
}
