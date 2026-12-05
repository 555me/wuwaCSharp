using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Map.Container.MapOperation;

[StaticVariableRuleIgnore]
public static class MapOperationQueue
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRun_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass1_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0072: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass1_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0081;
					}
					if (obj.op.IsValidate())
					{
						UniTask val2 = obj.op.Execute();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRun_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0081;
					}
					goto end_IL_000e;
					IL_0081:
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

		public IMapOperation op;

		[AsyncStateMachine(typeof(_003C_003CRun_003Eb__0_003Ed))]
		internal UniTask _003CRun_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRun_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRun_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private static readonly UiAsyncTaskManager AsyncTaskManager = new UiAsyncTaskManager();

	public static void Run(IMapOperation op)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals3.op = op;
		UiAsyncTask task = new UiAsyncTask("MapOperationQueue." + CS_0024_003C_003E8__locals3.op.OpName, [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass1_0._003C_003CRun_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass1_0._003C_003CRun_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass1_0._003C_003CRun_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		AsyncTaskManager.RunTask(task);
	}

	public static void RunMapMark(IMapMarkOperation op)
	{
		if (op.OpName == null)
		{
			string text = (op.OpName = $"{op.MarkId}.{op.MarkType}");
		}
		Run(op);
	}

	public static void Clear()
	{
		AsyncTaskManager.CancelAllTask();
	}
}
