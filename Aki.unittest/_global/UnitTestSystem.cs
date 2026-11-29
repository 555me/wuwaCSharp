using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[StaticVariableRuleIgnore]
public static class UnitTestSystem
{
	[CompilerGenerated]
	private sealed class _003CRun_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool, int)> _003C_003Et__builder;

		public Type type;

		public object[] args;

		private Stopwatch _003Cstopwatch_003E5__1;

		private bool _003Cresult_003E5__2;

		private bool _003C_003Es__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			(bool, int) result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0180;
				}
				if (Running)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("执行中的单元测试", CurrentUnitTest.Name);
					buffer[1] = ("Type", type.Name);
					instance.Info((ELogModule)86, (ELogAuthor)3, "[测试用例] 测试用例正在执行中", (ReadOnlySpan<(string, object)>)buffer);
					result = (false, 0);
				}
				else
				{
					Running = true;
					CurrentUnitTest = Activator.CreateInstance(type) as UnitTestBase;
					if (CurrentUnitTest != null)
					{
						Log.Instance.Info((ELogModule)86, (ELogAuthor)3, "[测试用例] 开始", new ReadOnlySpan<(string, object)>(("Name", (object)CurrentUnitTest.Name)));
						_003Cstopwatch_003E5__1 = new Stopwatch();
						_003Cstopwatch_003E5__1.Start();
						val = CurrentUnitTest.Run(args).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003CRun_003Ed__8 obj = this;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRun_003Ed__8>(ref val, ref obj);
							return;
						}
						goto IL_0180;
					}
					Running = false;
					result = (false, 0);
				}
				goto end_IL_0007;
				IL_0180:
				_003C_003Es__3 = val.GetResult();
				_003Cresult_003E5__2 = _003C_003Es__3;
				_003Cstopwatch_003E5__1.Stop();
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("Name", CurrentUnitTest.Name);
				buffer2[1] = ("是否通过", _003Cresult_003E5__2);
				buffer2[2] = ("耗时(MS)", _003Cstopwatch_003E5__1.ElapsedMilliseconds);
				instance2.Info((ELogModule)86, (ELogAuthor)3, "[测试用例] 结束", (ReadOnlySpan<(string, object)>)buffer2);
				CurrentUnitTest = null;
				Running = false;
				result = (_003Cresult_003E5__2, (int)_003Cstopwatch_003E5__1.ElapsedMilliseconds);
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cstopwatch_003E5__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cstopwatch_003E5__1 = null;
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
	private sealed class _003CRunAll_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public object[] args;

		private List<UnitTestBase> _003CunitTests_003E5__1;

		private bool _003Csuccess_003E5__2;

		private List<Type>.Enumerator _003C_003Es__3;

		private Type _003Ctype_003E5__4;

		private bool _003Cresult_003E5__5;

		private int _003Ccost_003E5__6;

		private (bool, int) _003C_003Es__7;

		private (bool, int) _003C_003Es__8;

		private Awaiter<(bool, int)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				if (num != 0)
				{
					_003CunitTests_003E5__1 = new List<UnitTestBase>();
					_003Csuccess_003E5__2 = true;
					_003C_003Es__3 = UnitTestTypes.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_0111;
					}
					Awaiter<(bool, int)> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
					IL_00b8:
					_003C_003Es__7 = val.GetResult();
					_003C_003Es__8 = _003C_003Es__7;
					_003Cresult_003E5__5 = _003C_003Es__8.Item1;
					_003Ccost_003E5__6 = _003C_003Es__8.Item2;
					if (!_003Cresult_003E5__5)
					{
						_003Csuccess_003E5__2 = false;
					}
					_003Ctype_003E5__4 = null;
					goto IL_0111;
					IL_0111:
					if (_003C_003Es__3.MoveNext())
					{
						_003Ctype_003E5__4 = _003C_003Es__3.Current;
						val = Run(_003Ctype_003E5__4, args).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003CRunAll_003Ed__7 obj = this;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, int)>, _003CRunAll_003Ed__7>(ref val, ref obj);
							return;
						}
						goto IL_00b8;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003Es__3/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003Es__3 = default;
				result = _003Csuccess_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CunitTests_003E5__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CunitTests_003E5__1 = null;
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

	public static readonly List<Type> UnitTestTypes = new List<Type>();

	private static UnitTestBase? CurrentUnitTest = null;

	public static bool Running { get; private set; }

	public static void Initialize(bool run, params object[] args)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Type[] types = typeof(UnitTestSystem).Assembly.GetTypes();
		foreach (Type type in types)
		{
			if (type.IsDefined(typeof(UnitTestAttribute)))
			{
				UnitTestTypes.Add(type);
			}
		}
		if (run)
		{
			RunAll(args);
		}
	}

	[AsyncStateMachine(typeof(_003CRunAll_003Ed__7))]
	[DebuggerStepThrough]
	public static UniTask<bool> RunAll(params object[] args)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		_003CRunAll_003Ed__7 obj = new _003CRunAll_003Ed__7();
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.args = args;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunAll_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRun_003Ed__8))]
	[DebuggerStepThrough]
	public static UniTask<(bool, int)> Run(Type type, params object[] args)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__8 obj = new _003CRun_003Ed__8();
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(bool, int)>.Create();
		obj.type = type;
		obj.args = args;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public static void Debug(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Debug((ELogModule)86, (ELogAuthor)3, "[测试用例] [" + CurrentUnitTest?.Name + "] " + message, pairs);
	}

	public static void Info(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Info((ELogModule)86, (ELogAuthor)3, "[测试用例] [" + CurrentUnitTest?.Name + "] " + message, pairs);
	}

	public static void Warn(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Warn((ELogModule)86, (ELogAuthor)3, "[测试用例] [" + CurrentUnitTest?.Name + "] " + message, pairs);
	}

	public static void Error(string message, params ReadOnlySpan<(string, object?)> pairs)
	{
		Log.Instance.Error((ELogModule)86, (ELogAuthor)3, "[测试用例] [" + CurrentUnitTest?.Name + "] " + message, pairs);
	}
}
