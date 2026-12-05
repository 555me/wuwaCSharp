using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Core.Define.TdConfigExtensions;

public static class RpcUniTaskHelper
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAwait_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

		public object result;

		private Awaiter<object> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			object obj;
			try
			{
				Awaiter val2;
				Awaiter<object> val;
				switch (num)
				{
				default:
					if (result != null)
					{
						if (result is UniTask<object>)
						{
							val = ((UniTask<object>)result).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CAwait_003Ed__2>(ref val, ref this);
								return;
							}
							goto IL_00b5;
						}
						if (result is UniTask)
						{
							UniTask val3 = (UniTask)result;
							val2 = val3.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAwait_003Ed__2>(ref val2, ref this);
								return;
							}
							goto IL_0115;
						}
						Type type = result.GetType();
						if (!type.IsGenericType || !(type.GetGenericTypeDefinition() == typeof(UniTask<>)))
						{
							break;
						}
						val = AwaitGeneric(result).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CAwait_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_01ab;
					}
					obj = null;
					goto end_IL_0007;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b5;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0115;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01ab;
					}
					IL_00b5:
					obj = val.GetResult();
					goto end_IL_0007;
					IL_01ab:
					obj = val.GetResult();
					goto end_IL_0007;
					IL_0115:
					val2.GetResult();
					obj = null;
					goto end_IL_0007;
				}
				obj = result;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(obj);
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
	private struct _003CAwaitGenericImpl_003Ed__4<T> : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

		public UniTask<T> task;

		private Awaiter<T> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			object result;
			try
			{
				Awaiter<T> val;
				if (num != 0)
				{
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<T>, _003CAwaitGenericImpl_003Ed__4<T>>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StaticVariableRuleIgnore]
	private static readonly MethodInfo AwaitGenericMethod = typeof(RpcUniTaskHelper).GetMethod("AwaitGenericImpl", BindingFlags.Static | BindingFlags.NonPublic);

	public static bool IsPending(object? result)
	{
		if ((result is UniTask || result is UniTask<object>) ? true : false)
		{
			return true;
		}
		if (result == null)
		{
			return false;
		}
		Type type = result.GetType();
		if (type.IsGenericType)
		{
			return type.GetGenericTypeDefinition() == typeof(UniTask<>);
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CAwait_003Ed__2))]
	public static UniTask<object?> Await(object? result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAwait_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
		obj.result = result;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAwait_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static UniTask<object?> AwaitGeneric(object uniTask)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		Type type = uniTask.GetType().GetGenericArguments()[0];
		return (UniTask<object>)AwaitGenericMethod.MakeGenericMethod(type).Invoke(null, new object[1] { uniTask });
	}

	[AsyncStateMachine(typeof(_003CAwaitGenericImpl_003Ed__4<>))]
	private static UniTask<object?> AwaitGenericImpl<T>(UniTask<T> task)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAwaitGenericImpl_003Ed__4<T> obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
		obj.task = task;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAwaitGenericImpl_003Ed__4<T>>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
