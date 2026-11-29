using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;

namespace CSharpScript.UnitTest;

public class NativeTaskUsageCompileTest
{
	[CompilerGenerated]
	private sealed class _003C_003CLocalFunctionTests_003Eg__GoodLocalUniTaskInt_007C16_1_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			int result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.Delay(100, false, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003CLocalFunctionTests_003Eg__GoodLocalUniTaskInt_007C16_1_003Ed obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLocalFunctionTests_003Eg__GoodLocalUniTaskInt_007C16_1_003Ed>(ref val2, ref obj);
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
				result = 1;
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

	[CompilerGenerated]
	private sealed class _003C_003CLocalFunctionTests_003Eg__GoodLocalUniTask_007C16_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.Delay(100, false, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003CLocalFunctionTests_003Eg__GoodLocalUniTask_007C16_0_003Ed obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLocalFunctionTests_003Eg__GoodLocalUniTask_007C16_0_003Ed>(ref val2, ref obj);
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
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		private sealed class _003C_003CBadAsyncAnonymousMethods_003Eb__15_0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = UniTaskEx.Delay(100, false, (PlayerLoopTiming)0, default(CancellationToken), false);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003CBadAsyncAnonymousMethods_003Eb__15_0_003Ed obj = this;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CBadAsyncAnonymousMethods_003Eb__15_0_003Ed>(ref val2, ref obj);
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
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private sealed class _003C_003CBadAsyncLambdas_003Eb__14_0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = UniTaskEx.Delay(100, false, (PlayerLoopTiming)0, default(CancellationToken), false);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003CBadAsyncLambdas_003Eb__14_0_003Ed obj = this;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CBadAsyncLambdas_003Eb__14_0_003Ed>(ref val2, ref obj);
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
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private sealed class _003C_003CBadAsyncLambdas_003Eb__14_1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<int> _003C_003Et__builder;

			public _003C_003Ec _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0060: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				int result;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = UniTaskEx.Delay(100, false, (PlayerLoopTiming)0, default(CancellationToken), false);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003CBadAsyncLambdas_003Eb__14_1_003Ed obj = this;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CBadAsyncLambdas_003Eb__14_1_003Ed>(ref val2, ref obj);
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
					result = 42;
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

		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Func<UniTask> _003C_003E9__14_0;

		public static Func<UniTask<int>> _003C_003E9__14_1;

		public static Func<UniTask> _003C_003E9__15_0;

		[AsyncStateMachine(typeof(_003C_003CBadAsyncLambdas_003Eb__14_0_003Ed))]
		[DebuggerStepThrough]
		internal UniTask _003CBadAsyncLambdas_003Eb__14_0()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CBadAsyncLambdas_003Eb__14_0_003Ed obj = new _003C_003CBadAsyncLambdas_003Eb__14_0_003Ed
			{
				_003C_003Et__builder = AsyncUniTaskMethodBuilder.Create(),
				_003C_003E4__this = this,
				_003C_003E1__state = -1
			};
			obj._003C_003Et__builder.Start<_003C_003CBadAsyncLambdas_003Eb__14_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CBadAsyncLambdas_003Eb__14_1_003Ed))]
		[DebuggerStepThrough]
		internal UniTask<int> _003CBadAsyncLambdas_003Eb__14_1()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CBadAsyncLambdas_003Eb__14_1_003Ed obj = new _003C_003CBadAsyncLambdas_003Eb__14_1_003Ed();
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CBadAsyncLambdas_003Eb__14_1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CBadAsyncAnonymousMethods_003Eb__15_0_003Ed))]
		[DebuggerStepThrough]
		internal UniTask _003CBadAsyncAnonymousMethods_003Eb__15_0()
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CBadAsyncAnonymousMethods_003Eb__15_0_003Ed obj = new _003C_003CBadAsyncAnonymousMethods_003Eb__15_0_003Ed
			{
				_003C_003Et__builder = AsyncUniTaskMethodBuilder.Create(),
				_003C_003E4__this = this,
				_003C_003E1__state = -1
			};
			obj._003C_003Et__builder.Start<_003C_003CBadAsyncAnonymousMethods_003Eb__15_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003CBadUniTaskRun_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NativeTaskUsageCompileTest _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.Delay(10, false, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003CBadUniTaskRun_003Ed__13 obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBadUniTaskRun_003Ed__13>(ref val2, ref obj);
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
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private sealed class _003CGoodAsyncUniTaskBoolMethod_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public NativeTaskUsageCompileTest _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.Delay(100, false, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003CGoodAsyncUniTaskBoolMethod_003Ed__7 obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGoodAsyncUniTaskBoolMethod_003Ed__7>(ref val2, ref obj);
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

	[CompilerGenerated]
	private sealed class _003CGoodAsyncUniTaskMethod_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NativeTaskUsageCompileTest _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTaskEx.Delay(100, false, (PlayerLoopTiming)0, default(CancellationToken), false);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003CGoodAsyncUniTaskMethod_003Ed__6 obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGoodAsyncUniTaskMethod_003Ed__6>(ref val2, ref obj);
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
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private sealed class _003CGoodStaticUniTaskMethodCalls_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NativeTaskUsageCompileTest _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				UniTask val2;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0104;
					}
					val2 = UniTaskEx.Delay(100, false, (PlayerLoopTiming)0, default(CancellationToken), false);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003CGoodStaticUniTaskMethodCalls_003Ed__11 obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGoodStaticUniTaskMethodCalls_003Ed__11>(ref val3, ref obj);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val2 = UniTask.WhenAll(new UniTask[2]
				{
					UniTask.CompletedTask,
					UniTask.CompletedTask
				});
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003CGoodStaticUniTaskMethodCalls_003Ed__11 obj = this;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGoodStaticUniTaskMethodCalls_003Ed__11>(ref val, ref obj);
					return;
				}
				goto IL_0104;
				IL_0104:
				val.GetResult();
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
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private sealed class _003CGoodStaticUniTaskPropertyAccess_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NativeTaskUsageCompileTest _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003CGoodStaticUniTaskPropertyAccess_003Ed__12 obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGoodStaticUniTaskPropertyAccess_003Ed__12>(ref val, ref obj);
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
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[CompilerGenerated]
	private sealed class _003CLocalFunctionTests_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NativeTaskUsageCompileTest _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<int> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<int> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00d9;
					}
					UniTask val2 = GoodLocalUniTask();
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003CLocalFunctionTests_003Ed__16 obj = this;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLocalFunctionTests_003Ed__16>(ref val3, ref obj);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				val = GoodLocalUniTaskInt().GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003CLocalFunctionTests_003Ed__16 obj = this;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CLocalFunctionTests_003Ed__16>(ref val, ref obj);
					return;
				}
				goto IL_00d9;
				IL_00d9:
				val.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
			[AsyncStateMachine(typeof(_003C_003CLocalFunctionTests_003Eg__GoodLocalUniTask_007C16_0_003Ed))]
			[DebuggerStepThrough]
			static UniTask GoodLocalUniTask()
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CLocalFunctionTests_003Eg__GoodLocalUniTask_007C16_0_003Ed obj2 = new _003C_003CLocalFunctionTests_003Eg__GoodLocalUniTask_007C16_0_003Ed
				{
					_003C_003Et__builder = AsyncUniTaskMethodBuilder.Create(),
					_003C_003E1__state = -1
				};
				obj2._003C_003Et__builder.Start<_003C_003CLocalFunctionTests_003Eg__GoodLocalUniTask_007C16_0_003Ed>(ref obj2);
				return obj2._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003CLocalFunctionTests_003Eg__GoodLocalUniTaskInt_007C16_1_003Ed))]
			[DebuggerStepThrough]
			static UniTask<int> GoodLocalUniTaskInt()
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				_003C_003CLocalFunctionTests_003Eg__GoodLocalUniTaskInt_007C16_1_003Ed obj2 = new _003C_003CLocalFunctionTests_003Eg__GoodLocalUniTaskInt_007C16_1_003Ed();
				obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
				obj2._003C_003E1__state = -1;
				obj2._003C_003Et__builder.Start<_003C_003CLocalFunctionTests_003Eg__GoodLocalUniTaskInt_007C16_1_003Ed>(ref obj2);
				return obj2._003C_003Et__builder.Task;
			}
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

	private UniTask _goodUniTaskField;

	private UniTask<int> _goodUniTaskIntField;

	private List<UniTask> _goodUniTaskList = new List<UniTask>();

	public UniTask GoodReturnUniTask()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public UniTask<int> GoodReturnUniTaskInt()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.FromResult<int>(0);
	}

	public void GoodSyncVoidMethod()
	{
	}

	public int GoodSyncIntMethod()
	{
		return 42;
	}

	[AsyncStateMachine(typeof(_003CGoodAsyncUniTaskMethod_003Ed__6))]
	[DebuggerStepThrough]
	public UniTask GoodAsyncUniTaskMethod()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		_003CGoodAsyncUniTaskMethod_003Ed__6 obj = new _003CGoodAsyncUniTaskMethod_003Ed__6();
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGoodAsyncUniTaskMethod_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGoodAsyncUniTaskBoolMethod_003Ed__7))]
	[DebuggerStepThrough]
	public UniTask<bool> GoodAsyncUniTaskBoolMethod()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		_003CGoodAsyncUniTaskBoolMethod_003Ed__7 obj = new _003CGoodAsyncUniTaskBoolMethod_003Ed__7();
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGoodAsyncUniTaskBoolMethod_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void GoodUniTaskParameter(UniTask task)
	{
	}

	public void GoodUniTaskIntParameter(UniTask<int> task)
	{
	}

	[AsyncStateMachine(typeof(_003CGoodStaticUniTaskMethodCalls_003Ed__11))]
	[DebuggerStepThrough]
	public UniTask GoodStaticUniTaskMethodCalls()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		_003CGoodStaticUniTaskMethodCalls_003Ed__11 obj = new _003CGoodStaticUniTaskMethodCalls_003Ed__11();
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGoodStaticUniTaskMethodCalls_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGoodStaticUniTaskPropertyAccess_003Ed__12))]
	[DebuggerStepThrough]
	public UniTask GoodStaticUniTaskPropertyAccess()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		_003CGoodStaticUniTaskPropertyAccess_003Ed__12 obj = new _003CGoodStaticUniTaskPropertyAccess_003Ed__12();
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGoodStaticUniTaskPropertyAccess_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBadUniTaskRun_003Ed__13))]
	[DebuggerStepThrough]
	public UniTask BadUniTaskRun()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		_003CBadUniTaskRun_003Ed__13 obj = new _003CBadUniTaskRun_003Ed__13();
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBadUniTaskRun_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void BadAsyncLambdas()
	{
		Func<UniTask> func = [AsyncStateMachine(typeof(_003C_003Ec._003C_003CBadAsyncLambdas_003Eb__14_0_003Ed))] [DebuggerStepThrough] () =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CBadAsyncLambdas_003Eb__14_0_003Ed obj = new _003C_003Ec._003C_003CBadAsyncLambdas_003Eb__14_0_003Ed
			{
				_003C_003Et__builder = AsyncUniTaskMethodBuilder.Create(),
				_003C_003E4__this = _003C_003Ec._003C_003E9,
				_003C_003E1__state = -1
			};
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CBadAsyncLambdas_003Eb__14_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
		Func<UniTask<int>> func2 = [AsyncStateMachine(typeof(_003C_003Ec._003C_003CBadAsyncLambdas_003Eb__14_1_003Ed))] [DebuggerStepThrough] () =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CBadAsyncLambdas_003Eb__14_1_003Ed obj = new _003C_003Ec._003C_003CBadAsyncLambdas_003Eb__14_1_003Ed();
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<int>.Create();
			obj._003C_003E4__this = _003C_003Ec._003C_003E9;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CBadAsyncLambdas_003Eb__14_1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
	}

	public void BadAsyncAnonymousMethods()
	{
		Func<UniTask> func = [AsyncStateMachine(typeof(_003C_003Ec._003C_003CBadAsyncAnonymousMethods_003Eb__15_0_003Ed))] [DebuggerStepThrough] () =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CBadAsyncAnonymousMethods_003Eb__15_0_003Ed obj = new _003C_003Ec._003C_003CBadAsyncAnonymousMethods_003Eb__15_0_003Ed
			{
				_003C_003Et__builder = AsyncUniTaskMethodBuilder.Create(),
				_003C_003E4__this = _003C_003Ec._003C_003E9,
				_003C_003E1__state = -1
			};
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CBadAsyncAnonymousMethods_003Eb__15_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		};
	}

	[AsyncStateMachine(typeof(_003CLocalFunctionTests_003Ed__16))]
	[DebuggerStepThrough]
	public UniTask LocalFunctionTests()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		_003CLocalFunctionTests_003Ed__16 obj = new _003CLocalFunctionTests_003Ed__16();
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLocalFunctionTests_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
