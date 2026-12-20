using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Controller;

public abstract class ExecutableUnitBase : IExecutableUnit
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteAction_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExecutableUnitBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExecutableUnitBase executableUnitBase = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					executableUnitBase.IsExecute = true;
					executableUnitBase.OnBeforeExecuteAction();
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = executableUnitBase.OnExecuteAction();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAction_003Ed__12>(ref val2, ref this);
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
				}
				finally
				{
					if (num < 0)
					{
						executableUnitBase.IsExecute = false;
						executableUnitBase.OnAfterExecuteAction();
					}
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

	public virtual bool EnableTick => false;

	public bool IsExecute { get; private set; }

	public abstract int Id { get; }

	public abstract Enum Type { get; }

	public bool Create()
	{
		return OnCreate();
	}

	public void Destroy()
	{
		OnDestroy();
	}

	[AsyncStateMachine(typeof(_003CExecuteAction_003Ed__12))]
	public UniTask ExecuteAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteAction_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteAction_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void OnTick(float delta)
	{
	}

	protected virtual bool OnCreate()
	{
		return true;
	}

	protected virtual void OnDestroy()
	{
	}

	protected abstract UniTask OnExecuteAction();

	protected virtual void OnBeforeExecuteAction()
	{
	}

	protected virtual void OnAfterExecuteAction()
	{
	}

	public virtual void OnRollbackRestore()
	{
	}
}
