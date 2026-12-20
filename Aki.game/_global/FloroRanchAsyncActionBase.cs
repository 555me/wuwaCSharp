using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class FloroRanchAsyncActionBase : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteAction_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchAsyncActionBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchAsyncActionBase floroRanchAsyncActionBase = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						floroRanchAsyncActionBase.ActionState = EFloroRanchActionState.Executing;
						UniTask val = floroRanchAsyncActionBase.OnExecute();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAction_003Ed__8>(ref val2, ref this);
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
					floroRanchAsyncActionBase.ActionState = EFloroRanchActionState.Finish;
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)249, (ELogAuthor)59, "FloroRanchAction Execute异常", ex, new ReadOnlySpan<(string, object)>(("error", (object)ex.Message)));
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
	private struct _003CWaitIfPause_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchAsyncActionBase _003C_003E4__this;

		private Awaiter<UniTaskVoid> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchAsyncActionBase floroRanchAsyncActionBase = _003C_003E4__this;
			try
			{
				Awaiter<UniTaskVoid> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0074;
				}
				if (floroRanchAsyncActionBase.PausePromise != null)
				{
					val = floroRanchAsyncActionBase.PausePromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003CWaitIfPause_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_0074;
				}
				goto end_IL_000e;
				IL_0074:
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

	protected EFloroRanchActionState ActionState;

	private CustomPromise<UniTaskVoid>? PausePromise;

	public readonly int ActionId;

	private static int SelfIncrementId;

	static FloroRanchAsyncActionBase()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public FloroRanchAsyncActionBase()
	{
		ActionId = ++SelfIncrementId;
	}

	public static void CreateStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		SelfIncrementId = 0;
	}

	[AsyncStateMachine(typeof(_003CExecuteAction_003Ed__8))]
	public UniTask ExecuteAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteAction_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteAction_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual UniTask OnExecute()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public void Pause()
	{
		if (ActionState == EFloroRanchActionState.Pause)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)59, GetType().Name + " action is already paused", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (PausePromise != null)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)59, GetType().Name + " PausePromise is already defined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)249, (ELogAuthor)59, GetType().Name + " Pause", new ReadOnlySpan<(string, object)>(("ActionId", (object)ActionId)));
		OnPause();
		ActionState = EFloroRanchActionState.Pause;
		PausePromise = new CustomPromise<UniTaskVoid>();
	}

	protected virtual void OnPause()
	{
	}

	[AsyncStateMachine(typeof(_003CWaitIfPause_003Ed__12))]
	public UniTask WaitIfPause()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitIfPause_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitIfPause_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool IsPause()
	{
		return ActionState == EFloroRanchActionState.Pause;
	}

	public bool IsExit()
	{
		return ActionState == EFloroRanchActionState.Exit;
	}

	public void Resume()
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (ActionState != EFloroRanchActionState.Pause)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)59, GetType().Name + " action is not paused", new ReadOnlySpan<(string, object)>(("ActionId", (object)ActionId)));
			return;
		}
		if (PausePromise == null)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)59, GetType().Name + " PausePromise is undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Log.Instance.Info((ELogModule)249, (ELogAuthor)59, GetType().Name + " Resume", new ReadOnlySpan<(string, object)>(("ActionId", (object)ActionId)));
		OnResume();
		ActionState = EFloroRanchActionState.Executing;
		PausePromise.SetResult(default(UniTaskVoid));
		PausePromise = null;
	}

	protected virtual void OnResume()
	{
	}

	public void Exit()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		OnExit();
		ActionState = EFloroRanchActionState.Exit;
		if (PausePromise != null)
		{
			PausePromise.SetResult(default(UniTaskVoid));
			PausePromise = null;
		}
	}

	protected virtual void OnExit()
	{
	}
}
