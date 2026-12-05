using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.HotPatchProcedure;

public abstract class BaseHotPatchProcedure : IHotPatchProcedure
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CDownloadIndexFile_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			private Awaiter<IDownloadResult> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
				IDoResult result2;
				try
				{
					Awaiter<IDownloadResult> val;
					if (num != 0)
					{
						val = obj.update.DownloadIndexFile().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003C_003CDownloadIndexFile_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IDownloadResult result = val.GetResult();
					result2 = new IDoResult
					{
						Success = result.Success,
						Others = result
					};
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result2);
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

		public BaseHotPatchProcedure _003C_003E4__this;

		public bool success;

		public ResourceUpdate update;

		[AsyncStateMachine(typeof(_003C_003CDownloadIndexFile_003Eb__1_003Ed))]
		internal UniTask<IDoResult> _003CDownloadIndexFile_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDownloadIndexFile_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDownloadIndexFile_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public BaseHotPatchProcedure _003C_003E4__this;

		public bool success;

		public ResourceUpdate update;

		internal IDoResult _003CResolveIndexFile_003Eb__1()
		{
			success = update.ResolveIndexFile();
			return new IDoResult
			{
				Success = success
			};
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CCheckResourceFiles_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public float progress;

			public _003C_003Ec__DisplayClass12_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0083: Unknown result type (might be due to invalid IL or missing references)
				//IL_0088: Unknown result type (might be due to invalid IL or missing references)
				//IL_008f: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0053: Unknown result type (might be due to invalid IL or missing references)
				//IL_0058: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass12_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						float num2 = progress * 100f;
						UniTask val = obj._003C_003E4__this.ViewMgr.UpdateProgress(true, progress, "CheckIntegrity", num2.ToString("F0"));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CCheckResourceFiles_003Eb__1_003Ed>(ref val2, ref this);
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
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CCheckResourceFiles_003Eb__2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass12_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0058: Unknown result type (might be due to invalid IL or missing references)
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass12_0 obj = _003C_003E4__this;
				IDoResult result2;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = obj.update.CheckResourceFiles(obj.cb).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CCheckResourceFiles_003Eb__2_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = val.GetResult();
					obj.success = result;
					result2 = new IDoResult
					{
						Success = obj.success
					};
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result2);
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

		public BaseHotPatchProcedure _003C_003E4__this;

		public bool success;

		public ResourceUpdate update;

		public Func<float, UniTask> cb;

		[AsyncStateMachine(typeof(_003C_003CCheckResourceFiles_003Eb__1_003Ed))]
		internal UniTask _003CCheckResourceFiles_003Eb__1(float progress)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CCheckResourceFiles_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.progress = progress;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CCheckResourceFiles_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CCheckResourceFiles_003Eb__2_003Ed))]
		internal UniTask<IDoResult> _003CCheckResourceFiles_003Eb__2()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CCheckResourceFiles_003Eb__2_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CCheckResourceFiles_003Eb__2_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public long lastSavedSize;

		public long totalUpdateSize;

		public BaseHotPatchProcedure _003C_003E4__this;

		public bool success;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_1
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CDownloadFiles_003Eb__3_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass14_1 _003C_003E4__this;

			private Awaiter<IDownloadResult> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0058: Unknown result type (might be due to invalid IL or missing references)
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0065: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass14_1 obj = _003C_003E4__this;
				IDoResult result2;
				try
				{
					Awaiter<IDownloadResult> val;
					if (num != 0)
					{
						val = Download(obj.item).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDownloadResult>, _003C_003CDownloadFiles_003Eb__3_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IDownloadResult result = val.GetResult();
					result2 = new IDoResult
					{
						Success = result.Success,
						Others = result
					};
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result2);
				[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_0._003C_003CDownloadFiles_003Eg__Download_007C1_003Ed))]
				UniTask<IDownloadResult> Download(ResourceUpdate item)
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0039: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass14_0._003C_003CDownloadFiles_003Eg__Download_007C1_003Ed obj2 = default;
					obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDownloadResult>.Create();
					obj2._003C_003E4__this = this;
					obj2.item = item;
					obj2._003C_003E1__state = -1;
					obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_0._003C_003CDownloadFiles_003Eg__Download_007C1_003Ed>(ref obj2);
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
				_003C_003Et__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public ResourceUpdate item;

		public _003C_003Ec__DisplayClass14_0 CS_0024_003C_003E8__locals1;

		[AsyncStateMachine(typeof(_003C_003CDownloadFiles_003Eb__3_003Ed))]
		internal UniTask<IDoResult> _003CDownloadFiles_003Eb__3()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CDownloadFiles_003Eb__3_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CDownloadFiles_003Eb__3_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public BaseHotPatchProcedure _003C_003E4__this;

		public bool success;

		public ResourceUpdate update;

		internal IDoResult _003CCheckNeedRestartApp_003Eb__1()
		{
			success = update.CheckNeedRestartApp();
			return new IDoResult
			{
				Success = success
			};
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CGetRemoteVersionConfig_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass6_0 _003C_003E4__this;

			private Awaiter<ERemoteConfigResult> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_006e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0076: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0053: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass6_0 obj = _003C_003E4__this;
				IDoResult result2;
				try
				{
					Awaiter<ERemoteConfigResult> val;
					if (num != 0)
					{
						bool ignoreOutDateAndIllegal = obj.result == ERemoteConfigResult.FieldIllegal || obj.result == ERemoteConfigResult.OutDate;
						val = obj._003C_003E4__this.InternalGetRemoteVersionConfig(ignoreOutDateAndIllegal).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<ERemoteConfigResult>, _003C_003CGetRemoteVersionConfig_003Eb__1_003Ed>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					ERemoteConfigResult result = val.GetResult();
					obj.result = result;
					obj.success = obj.result == ERemoteConfigResult.Success;
					result2 = new IDoResult
					{
						Success = obj.success
					};
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(result2);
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

		public ERemoteConfigResult result;

		public BaseHotPatchProcedure _003C_003E4__this;

		public bool success;

		[AsyncStateMachine(typeof(_003C_003CGetRemoteVersionConfig_003Eb__1_003Ed))]
		internal UniTask<IDoResult> _003CGetRemoteVersionConfig_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CGetRemoteVersionConfig_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CGetRemoteVersionConfig_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckNeedRestartApp_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		public ResourceUpdate update;

		private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass15_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.update = update;
					_003C_003E8__1.success = false;
					UniTask val = ProcedureUtil.whetherRepeatDoOnFailed(() =>
					{
						_003C_003E8__1.success = _003C_003E8__1.update.CheckNeedRestartApp();
						return new IDoResult
						{
							Success = _003C_003E8__1.success
						};
					}, FailedToRetry);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckNeedRestartApp_003Ed__15>(ref val2, ref this);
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
				result = _003C_003E8__1.success;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass15_0._003C_003CCheckNeedRestartApp_003Eg__FailedToRetry_007C0_003Ed))]
			UniTask<IDoResult> FailedToRetry(object resultArg, Func<IDoResult> doFunc)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass15_0._003C_003CCheckNeedRestartApp_003Eg__FailedToRetry_007C0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj.doFunc = doFunc;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass15_0._003C_003CCheckNeedRestartApp_003Eg__FailedToRetry_007C0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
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
	private struct _003CCheckResourceFiles_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		public ResourceUpdate update;

		private _003C_003Ec__DisplayClass12_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_014f;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass12_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.update = update;
					val2 = baseHotPatchProcedure.ViewMgr.ShowInfo(true, null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckResourceFiles_003Ed__12>(ref val, ref this);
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
				_003C_003E8__1.success = false;
				_003C_003E8__1.cb = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_0._003C_003CCheckResourceFiles_003Eb__1_003Ed))] (float progress) =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0039: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass12_0._003C_003CCheckResourceFiles_003Eb__1_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = _003C_003E8__1;
					obj.progress = progress;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_0._003C_003CCheckResourceFiles_003Eb__1_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				};
				val2 = ProcedureUtil.whetherRepeatDoOnFailedAsync([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_0._003C_003CCheckResourceFiles_003Eb__2_003Ed))] () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass12_0._003C_003CCheckResourceFiles_003Eb__2_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
					obj._003C_003E4__this = _003C_003E8__1;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_0._003C_003CCheckResourceFiles_003Eb__2_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				}, DownloadIndexFailedAsync);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckResourceFiles_003Ed__12>(ref val, ref this);
					return;
				}
				goto IL_014f;
				IL_014f:
				val.GetResult();
				result = _003C_003E8__1.success;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_0._003C_003CCheckResourceFiles_003Eg__DownloadIndexFailedAsync_007C0_003Ed))]
			UniTask<IDoResult> DownloadIndexFailedAsync(object resultArg, Func<UniTask<IDoResult>> doFunc)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass12_0._003C_003CCheckResourceFiles_003Eg__DownloadIndexFailedAsync_007C0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj.doFunc = doFunc;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_0._003C_003CCheckResourceFiles_003Eg__DownloadIndexFailedAsync_007C0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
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
	private struct _003CCheckResourceVersion_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		public ResourceUpdate update;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = baseHotPatchProcedure.ViewMgr.ShowInfo(false, "CheckResourceVersion", update.GetResType());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckResourceVersion_003Ed__9>(ref val2, ref this);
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
				result = update.CheckResourceVersion();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CComplete_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					HotPatchLog data = new HotPatchLog
					{
						s_step_id = "complete_hot_patch"
					};
					HotPatchLogReport.Instance.Report(data);
					UniTask val = baseHotPatchProcedure.ViewMgr.ShowInfo(false, "CompleteHotFix");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CComplete_003Ed__19>(ref val2, ref this);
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
	private struct _003CDoesSavedDirHaveEnoughSpace_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public long needSize;

		public BaseHotPatchProcedure _003C_003E4__this;

		private bool _003CbIsEnough_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (num != 1)
					{
						_003CbIsEnough_003E5__2 = false;
						goto IL_0022;
					}
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ab;
				}
				Awaiter<bool> val2 = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_013a;
				IL_01ab:
				val.GetResult();
				result = false;
				goto end_IL_000e;
				IL_0022:
				_003CbIsEnough_003E5__2 = UKuroLauncherLibrary.DoesDiskHaveEnoughSpace(UKuroLauncherLibrary.GameSavedDir(), needSize);
				HotPatchLog hotPatchLog = new HotPatchLog
				{
					s_step_id = "check_have_enough_space"
				};
				Dictionary<string, object> value = new Dictionary<string, object>
				{
					{ "IsEnough", _003CbIsEnough_003E5__2 },
					{
						"Path",
						UKuroLauncherLibrary.GameSavedDir()
					},
					{
						"NeedSize",
						needSize.ToString()
					}
				};
				hotPatchLog.s_step_result = LauncherJson.Stringify(value);
				HotPatchLogReport.Instance.Report(hotPatchLog);
				if (!_003CbIsEnough_003E5__2)
				{
					val2 = baseHotPatchProcedure.ViewMgr.ShowDialog(true, "HotFixTipsTitle", "HotFixNotEnoughSpace", "HotFixCancel", "HotFixContinue", null, LauncherTextLib.SpaceSizeFormat(needSize)).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDoesSavedDirHaveEnoughSpace_003Ed__13>(ref val2, ref this);
						return;
					}
					goto IL_013a;
				}
				goto IL_01b6;
				IL_01b6:
				if (!_003CbIsEnough_003E5__2)
				{
					goto IL_0022;
				}
				result = true;
				goto end_IL_000e;
				IL_013a:
				if (!val2.GetResult())
				{
					AppUtil.QuitGame("DoesSavedDirHaveEnoughSpace failed");
					UniTask val3 = baseHotPatchProcedure.ViewMgr.WaitFrame();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDoesSavedDirHaveEnoughSpace_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_01ab;
				}
				goto IL_01b6;
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CDownloadFiles_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

		public ResourceUpdate[] updates;

		private _003C_003Ec__DisplayClass14_1 _003C_003E8__2;

		private Awaiter _003C_003Eu__1;

		private ResourceUpdate[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val2;
				Awaiter val;
				ResourceUpdate[] array;
				switch (num)
				{
				default:
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass14_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					HotPatchLog data = new HotPatchLog
					{
						s_step_id = "hotpatch_procedure_download_file_start"
					};
					HotPatchLogReport.Instance.Report(data);
					val2 = baseHotPatchProcedure.ViewMgr.ShowInfo(true, null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadFiles_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_00bf;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bf;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fa;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01fa:
					val.GetResult();
					if (_003C_003E8__2.CS_0024_003C_003E8__locals1.success)
					{
						_003C_003E8__2.CS_0024_003C_003E8__locals1.lastSavedSize = _003C_003E8__2.CS_0024_003C_003E8__locals1.lastSavedSize + _003C_003E8__2.item.GetUpdateSize();
						_003C_003E8__2 = null;
						_003C_003E7__wrap2++;
						goto IL_0260;
					}
					result = false;
					goto end_IL_000e;
					IL_00bf:
					val.GetResult();
					_003C_003E8__1.totalUpdateSize = 0L;
					array = updates;
					foreach (ResourceUpdate resourceUpdate in array)
					{
						_003C_003E8__1.totalUpdateSize += resourceUpdate.GetUpdateSize();
					}
					_003C_003E8__1.lastSavedSize = 0L;
					_003C_003E8__1.success = true;
					_003C_003E7__wrap1 = updates;
					_003C_003E7__wrap2 = 0;
					goto IL_0260;
					IL_0260:
					if (_003C_003E7__wrap2 < _003C_003E7__wrap1.Length)
					{
						_003C_003E8__2 = new _003C_003Ec__DisplayClass14_1();
						_003C_003E8__2.CS_0024_003C_003E8__locals1 = _003C_003E8__1;
						_003C_003E8__2.item = _003C_003E7__wrap1[_003C_003E7__wrap2];
						val2 = ProcedureUtil.whetherRepeatDoOnFailedAsync([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_1._003C_003CDownloadFiles_003Eb__3_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec__DisplayClass14_1._003C_003CDownloadFiles_003Eb__3_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
							obj._003C_003E4__this = _003C_003E8__2;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_1._003C_003CDownloadFiles_003Eb__3_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						}, FailedToRetryDownload);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadFiles_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_01fa;
					}
					_003C_003E7__wrap1 = null;
					val2 = baseHotPatchProcedure.ViewMgr.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadFiles_003Ed__14>(ref val, ref this);
						return;
					}
					break;
				}
				val.GetResult();
				HotPatchLog data2 = new HotPatchLog
				{
					s_step_id = "hotpatch_procedure_download_file_end"
				};
				HotPatchLogReport.Instance.Report(data2);
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_0._003C_003CDownloadFiles_003Eg__FailedToRetryDownload_007C2_003Ed))]
			UniTask<IDoResult> FailedToRetryDownload(object resultArg, Func<UniTask<IDoResult>> doFunc)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass14_0._003C_003CDownloadFiles_003Eg__FailedToRetryDownload_007C2_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj.resultArg = resultArg;
				obj.doFunc = doFunc;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_0._003C_003CDownloadFiles_003Eg__FailedToRetryDownload_007C2_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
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
	private struct _003CDownloadIndexFile_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		public ResourceUpdate update;

		private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result2;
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
						goto IL_015b;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass10_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.update = update;
					_003C_003E8__1.success = false;
					long needSize = 1048576L;
					val2 = baseHotPatchProcedure.DoesSavedDirHaveEnoughSpace(needSize).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CDownloadIndexFile_003Ed__10>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val2.GetResult();
				_003C_003E8__1.success = result;
				if (_003C_003E8__1.success)
				{
					UniTask val3 = ProcedureUtil.whetherRepeatDoOnFailedAsync([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CDownloadIndexFile_003Eb__1_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass10_0._003C_003CDownloadIndexFile_003Eb__1_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
						obj._003C_003E4__this = _003C_003E8__1;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CDownloadIndexFile_003Eb__1_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}, DownloadIndexFailedAsync);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDownloadIndexFile_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_015b;
				}
				result2 = false;
				goto end_IL_000e;
				IL_015b:
				val.GetResult();
				result2 = _003C_003E8__1.success;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result2);
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CDownloadIndexFile_003Eg__DownloadIndexFailedAsync_007C0_003Ed))]
			UniTask<IDoResult> DownloadIndexFailedAsync(object resultArg, Func<UniTask<IDoResult>> doFunc)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass10_0._003C_003CDownloadIndexFile_003Eg__DownloadIndexFailedAsync_007C0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj.resultArg = resultArg;
				obj.doFunc = doFunc;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CDownloadIndexFile_003Eg__DownloadIndexFailedAsync_007C0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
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
	private struct _003CGetRemoteVersionConfig_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		private _003C_003Ec__DisplayClass6_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0132;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass6_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					val2 = baseHotPatchProcedure.ViewMgr.ShowInfo(false, "GetRemoteVersion");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetRemoteVersionConfig_003Ed__6>(ref val, ref this);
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
				_003C_003E8__1.success = false;
				_003C_003E8__1.result = ERemoteConfigResult.None;
				val2 = ProcedureUtil.whetherRepeatDoOnFailedAsync([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass6_0._003C_003CGetRemoteVersionConfig_003Eb__1_003Ed))] () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass6_0._003C_003CGetRemoteVersionConfig_003Eb__1_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
					obj._003C_003E4__this = _003C_003E8__1;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass6_0._003C_003CGetRemoteVersionConfig_003Eb__1_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				}, FailedToRetry);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetRemoteVersionConfig_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0132;
				IL_0132:
				val.GetResult();
				result = _003C_003E8__1.success;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass6_0._003C_003CGetRemoteVersionConfig_003Eg__FailedToRetry_007C0_003Ed))]
			UniTask<IDoResult> FailedToRetry(object resultArg, Func<UniTask<IDoResult>> doFunc)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass6_0._003C_003CGetRemoteVersionConfig_003Eg__FailedToRetry_007C0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj.doFunc = doFunc;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass6_0._003C_003CGetRemoteVersionConfig_003Eg__FailedToRetry_007C0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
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
	private struct _003CInternalGetRemoteVersionConfig_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ERemoteConfigResult> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		public bool ignoreOutDateAndIllegal;

		private long _003ClastUpdateTime_003E5__2;

		private Dictionary<string, RemoteConfig> _003CconfigMap_003E5__3;

		private Awaiter<RemoteConfig?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			ERemoteConfigResult result;
			try
			{
				Awaiter<RemoteConfig> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01e6;
				}
				string text = UBlueprintPathsLibrary.ProjectConfigDir() + "Kuro/RConfig.ini";
				string text2 = null;
				string text3 = null;
				if (UBlueprintPathsLibrary.FileExists(text) && UKuroStaticLibrary.LoadFileToString(ref text2, text) && UKuroLauncherLibrary.Decrypt(text2, ref text3))
				{
					LauncherLog.Instance.Info("灰度转版本...", default(ReadOnlySpan<(string, object)>));
					RemoteInfo.Instance.Config = LauncherJson.Parse<RemoteConfig>(text3);
					result = ERemoteConfigResult.Success;
				}
				else
				{
					string remoteConfigUrl = BaseConfigController.Instance.GetMixUri() + "/" + baseHotPatchProcedure.PathMisc.GetPlatform() + "/config.json";
					UrlPrefixSelector.Instance.Init();
					if (!baseHotPatchProcedure.IsInitUrlPrefix)
					{
						UrlPrefixSelector.Instance.Reset();
						baseHotPatchProcedure.IsInitUrlPrefix = true;
					}
					List<string> allPrefixList = UrlPrefixSelector.Instance.GetAllPrefixList();
					HotPatchLog data = new HotPatchLog
					{
						s_step_id = "start_download_remote_config"
					};
					HotPatchLogReport.Instance.Report(data);
					HotPatchLog hotPatchLog = new HotPatchLog();
					HotPatchLogResult hotPatchLogResult = new HotPatchLogResult
					{
						success = true
					};
					hotPatchLog.s_step_id = "end_download_remote_config";
					_003ClastUpdateTime_003E5__2 = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.RemoteVersionUpdate, 0L);
					if (_003ClastUpdateTime_003E5__2 != 0L)
					{
						_003CconfigMap_003E5__3 = new Dictionary<string, RemoteConfig>();
						val = baseHotPatchProcedure.RequestRemoteConfig(allPrefixList, remoteConfigUrl, _003CconfigMap_003E5__3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RemoteConfig>, _003CInternalGetRemoteVersionConfig_003Ed__22>(ref val, ref this);
							return;
						}
						goto IL_01e6;
					}
					LauncherLog.Instance.Info("获取远程配置上次更新的本地记录失败！", default(ReadOnlySpan<(string, object)>));
					hotPatchLogResult.success = false;
					hotPatchLogResult.info = "failed, can not get the last remote config update time from local record.";
					hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
					HotPatchLogReport.Instance.Report(hotPatchLog);
					result = ERemoteConfigResult.LocalDbError;
				}
				goto end_IL_000e;
				IL_01e6:
				RemoteConfig result2 = val.GetResult();
				result = baseHotPatchProcedure.SetRemoteConfigInfo(_003ClastUpdateTime_003E5__2, result2, _003CconfigMap_003E5__3, ignoreOutDateAndIllegal);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CconfigMap_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CconfigMap_003E5__3 = null;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CIsAppVersionChange_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = baseHotPatchProcedure.ViewMgr.ShowInfo(false, "CheckAppUpdate");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CIsAppVersionChange_003Ed__7>(ref val2, ref this);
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
				result = !(baseHotPatchProcedure.AppVersion == RemoteInfo.Instance.Config.PackageVersion);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CMountPak_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		public ResourceUpdate[] updates;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					HotPatchLog data = new HotPatchLog
					{
						s_step_id = "mount_update_paks"
					};
					HotPatchLogReport.Instance.Report(data);
					UniTask val = baseHotPatchProcedure.ViewMgr.ShowInfo(false, "MountPak");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CMountPak_003Ed__17>(ref val2, ref this);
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
				ResourceUpdate[] array = updates;
				for (int i = 0; i < array.Length; i++)
				{
					List<PatchFileInfo> pakList = array[i].GetPakList();
					if (pakList == null)
					{
						continue;
					}
					List<PatchFileInfo>.Enumerator enumerator = pakList.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							PatchFileInfo current = enumerator.Current;
							string text = current.SavePath + ".pak";
							UKuroPakMountStatic.MountPak(text, current.MountOrder);
							if (!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame() && CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsPlatform())
							{
								UKuroPakMountStatic.AddSha1Check(text, current.PakSha1);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
				}
				if (!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame() && CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsPlatform())
				{
					UKuroPakMountStatic.StartSha1Check();
				}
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
	private struct _003CRequestRemoteConfig_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RemoteConfig> _003C_003Et__builder;

		public List<string> prefixList;

		public string remoteConfigUrl;

		public Dictionary<string, RemoteConfig> configMapRef;

		private RemoteConfig _003CnewestConfig_003E5__2;

		private HotPatchLog _003CcheckLog_003E5__3;

		private List<string>.Enumerator _003C_003E7__wrap3;

		private string _003Cprefix_003E5__5;

		private Awaiter<IResponse> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RemoteConfig result2;
			try
			{
				if (num != 0)
				{
					_003CnewestConfig_003E5__2 = null;
					_003CcheckLog_003E5__3 = new HotPatchLog();
					_003CcheckLog_003E5__3.s_step_id = "check_remote_config";
					_003C_003E7__wrap3 = prefixList.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_03a7;
					}
					Awaiter<IResponse> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011e;
					IL_011e:
					IResponse result = val.GetResult();
					HotPatchLog hotPatchLog = new HotPatchLog
					{
						s_url_prefix = _003Cprefix_003E5__5,
						s_step_id = "request_remote_config"
					};
					HotPatchLogResult hotPatchLogResult = new HotPatchLogResult
					{
						success = true
					};
					if (result.Code != 200)
					{
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("reason", result.Result);
						buffer[1] = ("errorCode", result.Code);
						instance.Error("获取远程配置失败", buffer);
						Dictionary<string, object> info = new Dictionary<string, object>
						{
							{ "Success", "failed" },
							{ "Reason", result.Result },
							{ "HttpCode", result.Code }
						};
						hotPatchLogResult.success = false;
						hotPatchLogResult.info = info;
						hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
						HotPatchLogReport.Instance.Report(hotPatchLog);
					}
					else
					{
						LauncherLog.Instance.Info("获取远程配置文件成功", default(ReadOnlySpan<(string, object)>));
						hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
						HotPatchLogReport.Instance.Report(hotPatchLog);
						string empty = string.Empty;
						if (!UKuroLauncherLibrary.Decrypt(result.Result, ref empty))
						{
							LauncherLog.Instance.Error("远程配置文件内容无法解析！", default(ReadOnlySpan<(string, object)>));
							hotPatchLogResult.success = false;
							hotPatchLogResult.info = "failed, can not decrypt file";
							hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
							HotPatchLogReport.Instance.Report(hotPatchLog);
							_003CcheckLog_003E5__3.s_url_prefix = _003Cprefix_003E5__5;
							_003CcheckLog_003E5__3.s_step_result = "decrypt config failed";
							HotPatchLogReport.Instance.Report(_003CcheckLog_003E5__3);
						}
						else
						{
							RemoteConfig remoteConfig = new RemoteConfig(new Partial<RemoteConfig>(LauncherJson.Parse<RemoteConfig>(empty)));
							hotPatchLogResult.success = true;
							hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
							HotPatchLogReport.Instance.Report(hotPatchLog);
							configMapRef[_003Cprefix_003E5__5] = remoteConfig;
							if (remoteConfig.UpdateTime.HasValue)
							{
								if (_003CnewestConfig_003E5__2 == null || _003CnewestConfig_003E5__2.UpdateTime < remoteConfig.UpdateTime)
								{
									_003CnewestConfig_003E5__2 = remoteConfig;
								}
								_003Cprefix_003E5__5 = null;
							}
						}
					}
					goto IL_03a7;
					IL_03a7:
					if (_003C_003E7__wrap3.MoveNext())
					{
						_003Cprefix_003E5__5 = _003C_003E7__wrap3.Current;
						LauncherLog instance2 = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("prefix", _003Cprefix_003E5__5);
						buffer2[1] = ("configUrl", remoteConfigUrl);
						instance2.Info("开始获取远程配置文件", buffer2);
						val = UrlPrefixHttpRequest.httpRequest(_003Cprefix_003E5__5 + remoteConfigUrl).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CRequestRemoteConfig_003Ed__20>(ref val, ref this);
							return;
						}
						goto IL_011e;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap3/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap3 = default;
				result2 = _003CnewestConfig_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnewestConfig_003E5__2 = null;
				_003CcheckLog_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnewestConfig_003E5__2 = null;
			_003CcheckLog_003E5__3 = null;
			_003C_003Et__builder.SetResult(result2);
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
	private struct _003CResolveIndexFile_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		public ResourceUpdate update;

		private _003C_003Ec__DisplayClass11_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013a;
					}
					_003C_003E8__1 = new _003C_003Ec__DisplayClass11_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.update = update;
					val2 = baseHotPatchProcedure.ViewMgr.ShowInfo(false, "ResolveIndexFile");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResolveIndexFile_003Ed__11>(ref val, ref this);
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
				_003C_003E8__1.success = false;
				val2 = ProcedureUtil.whetherRepeatDoOnFailed(() =>
				{
					_003C_003E8__1.success = _003C_003E8__1.update.ResolveIndexFile();
					return new IDoResult
					{
						Success = _003C_003E8__1.success
					};
				}, FailedRetry);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CResolveIndexFile_003Ed__11>(ref val, ref this);
					return;
				}
				goto IL_013a;
				IL_013a:
				val.GetResult();
				result = _003C_003E8__1.success;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult(result);
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass11_0._003C_003CResolveIndexFile_003Eg__FailedRetry_007C0_003Ed))]
			UniTask<IDoResult> FailedRetry(object resultArg, Func<IDoResult> doFunc)
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass11_0._003C_003CResolveIndexFile_003Eg__FailedRetry_007C0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj.doFunc = doFunc;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass11_0._003C_003CResolveIndexFile_003Eg__FailedRetry_007C0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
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
	private struct _003CStart_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseHotPatchProcedure _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = baseHotPatchProcedure.ViewMgr.ShowInfo(false, "StartHotFix");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__5>(ref val2, ref this);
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
				baseHotPatchProcedure.AppVersion = UKuroLauncherLibrary.GetAppVersion();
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
	private struct _003CUpdateResource_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ResourceUpdate[] updates;

		public BaseHotPatchProcedure _003C_003E4__this;

		public bool bUseBgDownload;

		private bool _003Csuccess_003E5__2;

		private ResourceUpdate[] _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private ResourceUpdate _003Citem_003E5__5;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0458: Unknown result type (might be due to invalid IL or missing references)
			//IL_045d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0465: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0505: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_015f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_041a: Unknown result type (might be due to invalid IL or missing references)
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0423: Unknown result type (might be due to invalid IL or missing references)
			//IL_0428: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_043f: Unknown result type (might be due to invalid IL or missing references)
			//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseHotPatchProcedure baseHotPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				HotPatchLog data3;
				HotPatchLog data5;
				HotPatchLog data6;
				HotPatchLog data8;
				HotPatchLog data9;
				HotPatchLog data10;
				HotPatchLog data11;
				bool result2;
				HotPatchLog data12;
				long updateSize;
				long needSpace;
				switch (num)
				{
				default:
				{
					HotPatchLog data = new HotPatchLog
					{
						s_step_id = "hotpatch_procedure_update_res_start"
					};
					HotPatchLogReport.Instance.Report(data);
					_003Csuccess_003E5__2 = true;
					_003C_003E7__wrap2 = updates;
					_003C_003E7__wrap3 = 0;
					goto IL_0587;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00fe;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ab;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_024b;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02eb;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03c5;
				case 5:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0474;
				case 6:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0514;
					}
					IL_0587:
					if (_003C_003E7__wrap3 < _003C_003E7__wrap2.Length)
					{
						_003Citem_003E5__5 = _003C_003E7__wrap2[_003C_003E7__wrap3];
						HotPatchLog data2 = new HotPatchLog
						{
							s_step_id = "hotpatch_procedure_check_version"
						};
						HotPatchLogReport.Instance.Report(data2);
						val = baseHotPatchProcedure.CheckResourceVersion(_003Citem_003E5__5).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_00fe;
					}
					_003C_003E7__wrap2 = null;
					data3 = new HotPatchLog
					{
						s_step_id = "hotpatch_procedure_update_res_end"
					};
					HotPatchLogReport.Instance.Report(data3);
					result = _003Csuccess_003E5__2;
					break;
					IL_0514:
					result2 = val.GetResult();
					_003Csuccess_003E5__2 = result2;
					if (!_003Csuccess_003E5__2)
					{
						HotPatchLog data4 = new HotPatchLog
						{
							s_step_id = "hotpatch_procedure_check_need_restart_false"
						};
						HotPatchLogReport.Instance.Report(data4);
						result = false;
						break;
					}
					data5 = new HotPatchLog
					{
						s_step_id = "hotpatch_procedure_download_complete"
					};
					HotPatchLogReport.Instance.Report(data5);
					goto IL_0572;
					IL_0572:
					_003Citem_003E5__5 = null;
					goto IL_0579;
					IL_024b:
					result2 = val.GetResult();
					_003Csuccess_003E5__2 = result2;
					if (!_003Csuccess_003E5__2)
					{
						result = false;
						break;
					}
					data6 = new HotPatchLog
					{
						s_step_id = "hotpatch_procedure_check_resource_file"
					};
					HotPatchLogReport.Instance.Report(data6);
					val = baseHotPatchProcedure.CheckResourceFiles(_003Citem_003E5__5).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_02eb;
					IL_00fe:
					if (!val.GetResult())
					{
						HotPatchLog data7 = new HotPatchLog
						{
							s_step_id = "hotpatch_procedure_check_version_continue"
						};
						HotPatchLogReport.Instance.Report(data7);
						goto IL_0579;
					}
					data8 = new HotPatchLog
					{
						s_step_id = "hotpatch_procedure_download_index"
					};
					HotPatchLogReport.Instance.Report(data8);
					val = baseHotPatchProcedure.DownloadIndexFile(_003Citem_003E5__5).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_01ab;
					IL_0579:
					_003C_003E7__wrap3++;
					goto IL_0587;
					IL_0474:
					result2 = val.GetResult();
					_003Csuccess_003E5__2 = result2;
					if (!_003Csuccess_003E5__2)
					{
						result = false;
						break;
					}
					data9 = new HotPatchLog
					{
						s_step_id = "hotpatch_procedure_check_need_restart"
					};
					HotPatchLogReport.Instance.Report(data9);
					val = baseHotPatchProcedure.CheckNeedRestartApp(_003Citem_003E5__5).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0514;
					IL_03c5:
					result2 = val.GetResult();
					_003Csuccess_003E5__2 = result2;
					if (!_003Csuccess_003E5__2)
					{
						result = false;
						break;
					}
					data10 = new HotPatchLog
					{
						s_step_id = "hotpatch_procedure_download_file"
					};
					HotPatchLogReport.Instance.Report(data10);
					val = baseHotPatchProcedure.DownloadFiles(bUseBgDownload, _003Citem_003E5__5).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0474;
					IL_01ab:
					result2 = val.GetResult();
					_003Csuccess_003E5__2 = result2;
					if (!_003Csuccess_003E5__2)
					{
						result = false;
						break;
					}
					data11 = new HotPatchLog
					{
						s_step_id = "hotpatch_procedure_resolve_index"
					};
					HotPatchLogReport.Instance.Report(data11);
					val = baseHotPatchProcedure.ResolveIndexFile(_003Citem_003E5__5).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_024b;
					IL_02eb:
					result2 = val.GetResult();
					_003Csuccess_003E5__2 = result2;
					if (!_003Csuccess_003E5__2)
					{
						result = false;
						break;
					}
					data12 = new HotPatchLog
					{
						s_step_id = "hotpatch_procedure_check_resource_complete"
					};
					HotPatchLogReport.Instance.Report(data12);
					updateSize = _003Citem_003E5__5.GetUpdateSize();
					needSpace = _003Citem_003E5__5.GetNeedSpace();
					if (updateSize > 0)
					{
						HotPatchLog data13 = new HotPatchLog
						{
							s_step_id = "hotpatch_procedure_check_space"
						};
						HotPatchLogReport.Instance.Report(data13);
						val = baseHotPatchProcedure.DoesSavedDirHaveEnoughSpace(needSpace).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__8>(ref val, ref this);
							return;
						}
						goto IL_03c5;
					}
					goto IL_0572;
				}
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

	private bool IsInitUrlPrefix;

	private string? AppVersion;

	private readonly AppPathMisc? PathMisc;

	protected readonly HotFixManager? ViewMgr;

	public BaseHotPatchProcedure(AppPathMisc pathMisc, HotFixManager viewMgr)
	{
		PathMisc = pathMisc;
		ViewMgr = viewMgr;
	}

	[AsyncStateMachine(typeof(_003CStart_003Ed__5))]
	public virtual UniTask<bool> Start()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStart_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStart_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetRemoteVersionConfig_003Ed__6))]
	public UniTask<bool> GetRemoteVersionConfig()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetRemoteVersionConfig_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetRemoteVersionConfig_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CIsAppVersionChange_003Ed__7))]
	public UniTask<bool> IsAppVersionChange()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CIsAppVersionChange_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CIsAppVersionChange_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateResource_003Ed__8))]
	public virtual UniTask<bool> UpdateResource(bool bUseBgDownload, params ResourceUpdate[] updates)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateResource_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.bUseBgDownload = bUseBgDownload;
		obj.updates = updates;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateResource_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckResourceVersion_003Ed__9))]
	protected virtual UniTask<bool> CheckResourceVersion(ResourceUpdate update)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckResourceVersion_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.update = update;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckResourceVersion_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDownloadIndexFile_003Ed__10))]
	protected UniTask<bool> DownloadIndexFile(ResourceUpdate update)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadIndexFile_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.update = update;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadIndexFile_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CResolveIndexFile_003Ed__11))]
	protected UniTask<bool> ResolveIndexFile(ResourceUpdate update)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CResolveIndexFile_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.update = update;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CResolveIndexFile_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckResourceFiles_003Ed__12))]
	protected UniTask<bool> CheckResourceFiles(ResourceUpdate update)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckResourceFiles_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.update = update;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckResourceFiles_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDoesSavedDirHaveEnoughSpace_003Ed__13))]
	protected UniTask<bool> DoesSavedDirHaveEnoughSpace(long needSize)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDoesSavedDirHaveEnoughSpace_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.needSize = needSize;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDoesSavedDirHaveEnoughSpace_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CDownloadFiles_003Ed__14))]
	protected virtual UniTask<bool> DownloadFiles(bool bUseBgDownload, params ResourceUpdate[] updates)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CDownloadFiles_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.updates = updates;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDownloadFiles_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckNeedRestartApp_003Ed__15))]
	protected UniTask<bool> CheckNeedRestartApp(ResourceUpdate update)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckNeedRestartApp_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.update = update;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckNeedRestartApp_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool NeedRestart(params ResourceUpdate[] updates)
	{
		for (int i = 0; i < updates.Length; i++)
		{
			if (updates[i].GetNeedRestart())
			{
				return true;
			}
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CMountPak_003Ed__17))]
	public UniTask<bool> MountPak(params ResourceUpdate[] updates)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CMountPak_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.updates = updates;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CMountPak_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void PreComplete()
	{
		if (RemoteInfo.Instance.Config?.LauncherVersion != null)
		{
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.LauncherPatchVersion, RemoteInfo.Instance.Config.LauncherVersion);
		}
		if (RemoteInfo.Instance.Config?.ResourceVersion != null)
		{
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PatchVersion, RemoteInfo.Instance.Config.ResourceVersion);
		}
		if (RemoteInfo.Instance.Config?.ChangeList != null && RemoteInfo.Instance.Config.ChangeList.Length > 0)
		{
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PatchP4Version, RemoteInfo.Instance.Config.ChangeList);
		}
	}

	[AsyncStateMachine(typeof(_003CComplete_003Ed__19))]
	public virtual UniTask<bool> Complete()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CComplete_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CComplete_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRemoteConfig_003Ed__20))]
	private UniTask<RemoteConfig?> RequestRemoteConfig(List<string> prefixList, string remoteConfigUrl, Dictionary<string, RemoteConfig> configMapRef)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRemoteConfig_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RemoteConfig>.Create();
		obj.prefixList = prefixList;
		obj.remoteConfigUrl = remoteConfigUrl;
		obj.configMapRef = configMapRef;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRemoteConfig_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ERemoteConfigResult SetRemoteConfigInfo(long lastUpdateTime, RemoteConfig? newestConfig, Dictionary<string, RemoteConfig> configMap, bool ignoreOutDateAndIllegal)
	{
		HotPatchLog hotPatchLog = new HotPatchLog();
		HotPatchLogResult hotPatchLogResult = new HotPatchLogResult
		{
			success = true
		};
		hotPatchLog.s_step_id = "end_download_remote_config";
		HotPatchLog hotPatchLog2 = new HotPatchLog();
		hotPatchLog2.s_step_id = "check_remote_config";
		RemoteConfig remoteConfig = newestConfig;
		long? num;
		if (remoteConfig == null)
		{
			num = lastUpdateTime;
		}
		else
		{
			num = ((lastUpdateTime > remoteConfig.UpdateTime) ? new long?(lastUpdateTime) : remoteConfig.UpdateTime);
		}
		int num2 = 0;
		int num3 = 0;
		foreach (KeyValuePair<string, RemoteConfig> item in configMap)
		{
			string key = item.Key;
			RemoteConfig value = item.Value;
			if (!value.UpdateTime.HasValue)
			{
				LauncherLog.Instance.Error("远程配置文件UpdateTime字段非法！", default(ReadOnlySpan<(string, object)>));
				hotPatchLog2.s_url_prefix = key;
				hotPatchLog2.s_step_result = "remote config field is illegal. field: UpdateTime";
				HotPatchLogReport.Instance.Report(hotPatchLog2);
				num3++;
			}
			else if (value.UpdateTime < num)
			{
				LauncherLog.Instance.Error("远程配置文件已过时！", ("prefix", (object)key));
				hotPatchLog2.s_url_prefix = key;
				hotPatchLog2.s_step_result = "out date";
				hotPatchLog2.i_latest_time = num;
				hotPatchLog2.i_out_date_time = value.UpdateTime;
				HotPatchLogReport.Instance.Report(hotPatchLog2);
				num2++;
			}
		}
		if (remoteConfig == null)
		{
			if (num2 <= 0 && num3 <= 0)
			{
				hotPatchLogResult.success = false;
				hotPatchLogResult.info = "failed, get all remote configs failed.";
				hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
				HotPatchLogReport.Instance.Report(hotPatchLog);
				return ERemoteConfigResult.None;
			}
			if (!ignoreOutDateAndIllegal)
			{
				if (num2 > num3)
				{
					hotPatchLogResult.success = false;
					hotPatchLogResult.info = "failed, the most of remote configs is out of date.";
					hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
					HotPatchLogReport.Instance.Report(hotPatchLog);
					return ERemoteConfigResult.OutDate;
				}
				hotPatchLogResult.success = false;
				hotPatchLogResult.info = "failed, the most of remote config field is illegal.";
				hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
				HotPatchLogReport.Instance.Report(hotPatchLog);
				return ERemoteConfigResult.FieldIllegal;
			}
			LauncherLog.Instance.Info("所有远程配置更新时间戳字段都不可用，强行设置一个远程配置", ("configCount", (object)configMap.Count));
			if (configMap.Count <= 0)
			{
				LauncherLog.Instance.Error("所有远程配置更新时间戳字段都不可用，并且没有获取到有效的配置个数。", default(ReadOnlySpan<(string, object)>));
				hotPatchLogResult.success = false;
				hotPatchLogResult.info = "failed, can not assign a valid remote config.";
				hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
				HotPatchLogReport.Instance.Report(hotPatchLog);
				return ERemoteConfigResult.None;
			}
			using Dictionary<string, RemoteConfig>.Enumerator enumerator = configMap.GetEnumerator();
			if (enumerator.MoveNext())
			{
				remoteConfig = enumerator.Current.Value;
			}
		}
		hotPatchLogResult.success = true;
		hotPatchLogResult.info = "success";
		hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
		HotPatchLogReport.Instance.Report(hotPatchLog);
		RemoteInfo.Instance.Config = remoteConfig;
		if (!ignoreOutDateAndIllegal && RemoteInfo.Instance.Config.UpdateTime > lastUpdateTime)
		{
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.RemoteVersionUpdate, RemoteInfo.Instance.Config.UpdateTime);
		}
		return ERemoteConfigResult.Success;
	}

	[AsyncStateMachine(typeof(_003CInternalGetRemoteVersionConfig_003Ed__22))]
	private UniTask<ERemoteConfigResult> InternalGetRemoteVersionConfig(bool ignoreOutDateAndIllegal = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInternalGetRemoteVersionConfig_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ERemoteConfigResult>.Create();
		obj._003C_003E4__this = this;
		obj.ignoreOutDateAndIllegal = ignoreOutDateAndIllegal;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInternalGetRemoteVersionConfig_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
