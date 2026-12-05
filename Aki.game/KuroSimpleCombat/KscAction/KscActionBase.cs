using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.KuroSimpleCombat;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace KuroSimpleCombat.KscAction;

public abstract class KscActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRun_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscActionBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected Obj, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscActionBase kscActionBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0094;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f4;
				}
				UniTask val2;
				if (kscActionBase.PromiseInternal == null && !kscActionBase.IsCancel)
				{
					kscActionBase.PromiseInternal = new UniTaskCompletionSource();
					val2 = kscActionBase.RunContent();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRun_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0094;
				}
				goto end_IL_000e;
				IL_0094:
				val.GetResult();
				val2 = kscActionBase.PromiseInternal.Task;
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRun_003Ed__8>(ref val, ref this);
					return;
				}
				goto IL_00f4;
				IL_00f4:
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

	public long EntityId;

	protected UniTaskCompletionSource? PromiseInternal;

	protected bool IsCancel;

	protected UiAsyncTask? TaskInternal;

	protected KuroSimpleCombatController KscCtrl;

	public string Name => $"KscAction_[{EntityId}]";

	public UiAsyncTask Task
	{
		get
		{
			if (TaskInternal == null)
			{
				TaskInternal = new UiAsyncTask(Name, Run, Cancel);
			}
			return TaskInternal;
		}
	}

	public KscActionBase(long entityId)
	{
		EntityId = entityId;
		KscCtrl = KuroSimpleCombatController.Instance;
	}

	[AsyncStateMachine(typeof(_003CRun_003Ed__8))]
	public UniTask Run()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Cancel()
	{
		IsCancel = true;
		CancelContent();
	}

	protected void SetResult()
	{
		UniTaskCompletionSource? promiseInternal = PromiseInternal;
		if (promiseInternal != null)
		{
			promiseInternal.TrySetResult();
		}
	}

	public string LogInfo()
	{
		return $"{GetType().Name}[S: {TaskInternal?.Status}]";
	}

	[Conditional("DEBUG")]
	protected void Debug(KscLog.EModule flag, string log, params ReadOnlySpan<(string, object?)> pairs)
	{
	}

	protected void Info(KscLog.EModule flag, string log, params ReadOnlySpan<(string, object?)> pairs)
	{
		KscLog.Info(flag, (ELogAuthor)70, (UObject?)(object)KscEnv.Instance.KscWorld, log, pairs);
	}

	protected void Warn(KscLog.EModule flag, string log, params ReadOnlySpan<(string, object?)> pairs)
	{
		KscLog.Warn(flag, (ELogAuthor)70, (UObject?)(object)KscEnv.Instance.KscWorld, log, pairs);
	}

	protected void Error(KscLog.EModule flag, string log, params ReadOnlySpan<(string, object?)> pairs)
	{
		KscLog.Error(flag, (ELogAuthor)70, (UObject?)(object)KscEnv.Instance.KscWorld, log, pairs);
	}

	protected abstract UniTask RunContent();

	protected virtual void CancelContent()
	{
	}
}
