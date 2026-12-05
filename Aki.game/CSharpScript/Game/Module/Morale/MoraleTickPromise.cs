using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Morale;

public class MoraleTickPromise
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayStart_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoraleTickPromise _003C_003E4__this;

		public float totalTime;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Expected Obj, but got Unknown
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoraleTickPromise moraleTickPromise = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0089;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0123;
				}
				UniTask promise;
				if (!moraleTickPromise.IsPlaying)
				{
					if (moraleTickPromise.Promise != null)
					{
						promise = moraleTickPromise.Promise.Promise;
						val = promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStart_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_0089;
					}
					goto IL_0090;
				}
				goto end_IL_000e;
				IL_0090:
				moraleTickPromise.Promise = new CustomPromise();
				moraleTickPromise.IsPlaying = true;
				moraleTickPromise.AddDeltaTime = 0f;
				moraleTickPromise.TotalTime = totalTime;
				moraleTickPromise.PlayStartCallback?.Invoke();
				promise = moraleTickPromise.Promise.Promise;
				val = promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayStart_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_0123;
				IL_0123:
				val.GetResult();
				goto end_IL_000e;
				IL_0089:
				val.GetResult();
				goto IL_0090;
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

	public CustomPromise? Promise;

	public bool IsPlaying;

	public float AddDeltaTime;

	public float TotalTime;

	public Action? PlayStartCallback;

	public Action<float>? PlayTickCallback;

	public Action? PlayEndCallback;

	private MoraleTickPromise()
	{
	}

	public static MoraleTickPromise Create(MoraleTickPromiseParams params_)
	{
		return new MoraleTickPromise
		{
			PlayStartCallback = params_.StartCallback,
			PlayTickCallback = params_.TickCallback,
			PlayEndCallback = params_.EndCallback
		};
	}

	[AsyncStateMachine(typeof(_003CPlayStart_003Ed__9))]
	public UniTask PlayStart(float totalTime)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayStart_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.totalTime = totalTime;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayStart_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Tick(float deltaTime)
	{
		if (IsPlaying)
		{
			AddDeltaTime += deltaTime;
			bool flag = AddDeltaTime >= TotalTime;
			PlayTickCallback?.Invoke(flag ? TotalTime : AddDeltaTime);
			if (flag)
			{
				Finish();
			}
		}
	}

	private void Finish()
	{
		IsPlaying = false;
		AddDeltaTime = TotalTime;
		CustomPromise? promise = Promise;
		if (promise != null)
		{
			promise.SetResult();
		}
		PlayEndCallback?.Invoke();
	}

	public void Stop()
	{
		if (IsPlaying)
		{
			Finish();
		}
	}

	public void Destroy()
	{
		PlayStartCallback = null;
		PlayTickCallback = null;
		PlayEndCallback = null;
		Stop();
	}
}
