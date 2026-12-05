using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher.DiffPatch.Procedure;

public abstract class BaseDiffPatchProcedure : IDiffPatchProcedure
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CGetRemoteVersionConfig_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public object result;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			public Func<UniTask<IDoResult>> doFunc;

			private bool _003Cr_003E5__2;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter<IDoResult> _003C_003Eu__2;

			private Awaiter _003C_003Eu__3;

			private void MoveNext()
			{
				//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
				//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
				//IL_0473: Unknown result type (might be due to invalid IL or missing references)
				//IL_0478: Unknown result type (might be due to invalid IL or missing references)
				//IL_0480: Unknown result type (might be due to invalid IL or missing references)
				//IL_0438: Unknown result type (might be due to invalid IL or missing references)
				//IL_043d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0441: Unknown result type (might be due to invalid IL or missing references)
				//IL_0446: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
				//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
				//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
				//IL_045b: Unknown result type (might be due to invalid IL or missing references)
				//IL_045d: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
				//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0083: Unknown result type (might be due to invalid IL or missing references)
				//IL_0087: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_01af: Unknown result type (might be due to invalid IL or missing references)
				//IL_0164: Unknown result type (might be due to invalid IL or missing references)
				//IL_0169: Unknown result type (might be due to invalid IL or missing references)
				//IL_016d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0172: Unknown result type (might be due to invalid IL or missing references)
				//IL_0289: Unknown result type (might be due to invalid IL or missing references)
				//IL_028e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0296: Unknown result type (might be due to invalid IL or missing references)
				//IL_024b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0250: Unknown result type (might be due to invalid IL or missing references)
				//IL_0254: Unknown result type (might be due to invalid IL or missing references)
				//IL_0259: Unknown result type (might be due to invalid IL or missing references)
				//IL_034f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0354: Unknown result type (might be due to invalid IL or missing references)
				//IL_035c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0311: Unknown result type (might be due to invalid IL or missing references)
				//IL_0316: Unknown result type (might be due to invalid IL or missing references)
				//IL_031a: Unknown result type (might be due to invalid IL or missing references)
				//IL_031f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_0187: Unknown result type (might be due to invalid IL or missing references)
				//IL_0189: Unknown result type (might be due to invalid IL or missing references)
				//IL_026e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0270: Unknown result type (might be due to invalid IL or missing references)
				//IL_0334: Unknown result type (might be due to invalid IL or missing references)
				//IL_0336: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
				IDoResult doResult;
				try
				{
					Awaiter<IDoResult> val2;
					Awaiter val;
					UniTask val4;
					switch (num)
					{
					default:
						_003Cr_003E5__2 = false;
						if (result is ERemoteConfigResult && (ERemoteConfigResult)result == ERemoteConfigResult.LocalDbError)
						{
							goto case 0;
						}
						if (result is ERemoteConfigResult && (ERemoteConfigResult)result == ERemoteConfigResult.FieldIllegal)
						{
							goto case 1;
						}
						if (result is ERemoteConfigResult && (ERemoteConfigResult)result == ERemoteConfigResult.OutDate)
						{
							goto case 2;
						}
						goto case 3;
					case 0:
						try
						{
							Awaiter<bool> val3;
							if (num != 0)
							{
								val3 = obj._003C_003E4__this.ViewMgr.ShowDialog(true, "HotFixTipsTitle", "UpdateRecordFailed", "HotFixQuit", "HotFixRetry", null).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CGetRemoteVersionConfig_003Eb__0_003Ed>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
							}
							bool flag = val3.GetResult();
							_003Cr_003E5__2 = flag;
						}
						catch (Exception item2)
						{
							LauncherLog.Instance.Error("弹窗提示远程配置获取失败异常", ("exception", (object)item2));
						}
						goto IL_03a6;
					case 1:
						try
						{
							Awaiter<bool> val3;
							if (num != 1)
							{
								val3 = obj._003C_003E4__this.ViewMgr.ShowDialog(true, "HotFixTipsTitle", "ConfigValueError", "HotFixQuit", "HotFixRetry", null).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__1 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CGetRemoteVersionConfig_003Eb__0_003Ed>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
							}
							bool flag = val3.GetResult();
							_003Cr_003E5__2 = flag;
						}
						catch (Exception item3)
						{
							LauncherLog.Instance.Error("弹窗提示远程配置获取失败异常", ("exception", (object)item3));
						}
						goto IL_03a6;
					case 2:
						try
						{
							Awaiter<bool> val3;
							if (num != 2)
							{
								val3 = obj._003C_003E4__this.ViewMgr.ShowDialog(true, "HotFixTipsTitle", "CDNNotRefreshed", "HotFixQuit", "HotFixRetry", null).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__1 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CGetRemoteVersionConfig_003Eb__0_003Ed>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
							}
							bool flag = val3.GetResult();
							_003Cr_003E5__2 = flag;
						}
						catch (Exception item)
						{
							LauncherLog.Instance.Error("弹窗提示远程配置获取失败异常", ("exception", (object)item));
						}
						goto IL_03a6;
					case 3:
						try
						{
							Awaiter<bool> val3;
							if (num != 3)
							{
								val3 = obj._003C_003E4__this.ViewMgr.ShowDialog(true, "HotFixTipsTitle", "GetRemoteVersionFailed", "HotFixQuit", "HotFixRetry", null).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__1 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CGetRemoteVersionConfig_003Eb__0_003Ed>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
							}
							bool flag = val3.GetResult();
							_003Cr_003E5__2 = flag;
						}
						catch (Exception item4)
						{
							LauncherLog.Instance.Error("弹窗提示远程配置获取失败异常", ("exception", (object)item4));
						}
						goto IL_03a6;
					case 4:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_040e;
					case 5:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_040e:
						doResult = val2.GetResult();
						goto end_IL_000e;
						IL_03a6:
						if (_003Cr_003E5__2)
						{
							val2 = doFunc().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 4);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003C_003CGetRemoteVersionConfig_003Eb__0_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_040e;
						}
						obj.success = false;
						AppUtil.QuitGame("GetRemoteVersionConfig failed");
						val4 = obj._003C_003E4__this.ViewMgr.WaitFrame();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CGetRemoteVersionConfig_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						break;
					}
					val.GetResult();
					doResult = new IDoResult
					{
						Success = true
					};
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_003C_003E1__state = -2;
					_003C_003Et__builder.SetException(exception);
					return;
				}
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetResult(doResult);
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
		private struct _003C_003CGetRemoteVersionConfig_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			private Awaiter<ERemoteConfigResult> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_0079: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0053: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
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
						Success = obj.success,
						Others = obj.result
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

		public BaseDiffPatchProcedure _003C_003E4__this;

		public bool success;

		public ERemoteConfigResult result;

		[AsyncStateMachine(typeof(_003C_003CGetRemoteVersionConfig_003Eb__0_003Ed))]
		internal UniTask<IDoResult> _003CGetRemoteVersionConfig_003Eb__0(object? result, Func<UniTask<IDoResult>> doFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CGetRemoteVersionConfig_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj.result = result;
			obj.doFunc = doFunc;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CGetRemoteVersionConfig_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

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
	private struct _003CComplete_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseDiffPatchProcedure _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseDiffPatchProcedure baseDiffPatchProcedure = _003C_003E4__this;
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
						goto IL_0104;
					}
					HotPatchLog data = new HotPatchLog
					{
						s_step_id = "complete_hot_patch"
					};
					HotPatchLogReport.Instance.Report(data);
					val2 = baseDiffPatchProcedure.ViewMgr.ShowInfo(false, "CompleteHotFix");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CComplete_003Ed__22>(ref val, ref this);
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
				val2 = baseDiffPatchProcedure.ViewMgr.WaitFrame();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CComplete_003Ed__22>(ref val, ref this);
					return;
				}
				goto IL_0104;
				IL_0104:
				val.GetResult();
				LauncherFileLib.ClearOldPackageResDir();
				baseDiffPatchProcedure.HadOldResCleaned = LauncherFileLib.HadDeletion;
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
	private struct _003CGetRemoteVersionConfig_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseDiffPatchProcedure _003C_003E4__this;

		private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseDiffPatchProcedure baseDiffPatchProcedure = _003C_003E4__this;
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
					_003C_003E8__1 = new _003C_003Ec__DisplayClass10_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					val2 = baseDiffPatchProcedure.ViewMgr.ShowInfo(false, "GetRemoteVersion");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetRemoteVersionConfig_003Ed__10>(ref val, ref this);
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
				Func<object, Func<UniTask<IDoResult>>, UniTask<IDoResult>> postDoFailed = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CGetRemoteVersionConfig_003Eb__0_003Ed))] (object? result2, Func<UniTask<IDoResult>> doFunc) =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0041: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass10_0._003C_003CGetRemoteVersionConfig_003Eb__0_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
					obj._003C_003E4__this = _003C_003E8__1;
					obj.result = result2;
					obj.doFunc = doFunc;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CGetRemoteVersionConfig_003Eb__0_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				};
				val2 = ProcedureUtil.whetherRepeatDoOnFailedAsync([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CGetRemoteVersionConfig_003Eb__1_003Ed))] () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass10_0._003C_003CGetRemoteVersionConfig_003Eb__1_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
					obj._003C_003E4__this = _003C_003E8__1;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CGetRemoteVersionConfig_003Eb__1_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				}, postDoFailed);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CGetRemoteVersionConfig_003Ed__10>(ref val, ref this);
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
	private struct _003CInternalGetRemoteVersionConfig_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<ERemoteConfigResult> _003C_003Et__builder;

		public BaseDiffPatchProcedure _003C_003E4__this;

		public bool ignoreOutDateAndIllegal;

		private string _003CurlPath_003E5__2;

		private List<string> _003CprefixList_003E5__3;

		private int _003ClastUpdateTime_003E5__4;

		private Dictionary<string, RemoteVersionConfig> _003CconfigMap_003E5__5;

		private ERemoteConfigResult _003Cret_003E5__6;

		private Awaiter<RemoteVersionConfig?> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseDiffPatchProcedure baseDiffPatchProcedure = _003C_003E4__this;
			ERemoteConfigResult result;
			try
			{
				Awaiter<RemoteVersionConfig> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c6;
				}
				Awaiter<bool> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0265;
				}
				string text = UBlueprintPathsLibrary.ProjectConfigDir() + "Kuro/RConfig.ini";
				string text2 = null;
				string text3 = null;
				if (!UBlueprintPathsLibrary.FileExists(text) || !UKuroStaticLibrary.LoadFileToString(ref text2, text) || !UKuroLauncherLibrary.Decrypt(text2, ref text3))
				{
					_003CurlPath_003E5__2 = BaseConfigController.Instance.GetMixUri();
					string remoteConfigUrl = _003CurlPath_003E5__2 + "/" + baseDiffPatchProcedure.PathMisc.GetPlatform() + "/config.json";
					UrlPrefixSelector.Instance.Init();
					if (!baseDiffPatchProcedure.IsInitUrlPrefix)
					{
						UrlPrefixSelector.Instance.Reset();
						baseDiffPatchProcedure.IsInitUrlPrefix = true;
					}
					_003CprefixList_003E5__3 = UrlPrefixSelector.Instance.GetAllPrefixList();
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
					_003ClastUpdateTime_003E5__4 = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.RemoteVersionUpdate, 0);
					_003CconfigMap_003E5__5 = new Dictionary<string, RemoteVersionConfig>();
					val = baseDiffPatchProcedure.RequestRemoteConfig(_003CprefixList_003E5__3, remoteConfigUrl, _003CconfigMap_003E5__5).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RemoteVersionConfig>, _003CInternalGetRemoteVersionConfig_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_01c6;
				}
				LauncherLog.Instance.Info("灰度转版本...", default(ReadOnlySpan<(string, object)>));
				RemoteInfo.Instance.NewConfig = LauncherJson.Parse<RemoteVersionConfig>(text3);
				RemoteInfo.Instance.NewTierConfig.Clear();
				RemoteInfo.Instance.ActiveTier = ETier.None;
				result = ERemoteConfigResult.Success;
				goto end_IL_000e;
				IL_0265:
				bool flag = !val2.GetResult();
				goto IL_0271;
				IL_01c6:
				RemoteVersionConfig result2 = val.GetResult();
				_003Cret_003E5__6 = baseDiffPatchProcedure.SetRemoteConfigInfo(_003ClastUpdateTime_003E5__4, result2, _003CconfigMap_003E5__5, ignoreOutDateAndIllegal);
				flag = _003Cret_003E5__6 == ERemoteConfigResult.Success;
				if (flag)
				{
					val2 = baseDiffPatchProcedure.RequestTierVersionConfig(_003CurlPath_003E5__2, _003CprefixList_003E5__3).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInternalGetRemoteVersionConfig_003Ed__25>(ref val2, ref this);
						return;
					}
					goto IL_0265;
				}
				goto IL_0271;
				IL_0271:
				result = ((!flag) ? _003Cret_003E5__6 : ERemoteConfigResult.TierConfigError);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CurlPath_003E5__2 = null;
				_003CprefixList_003E5__3 = null;
				_003CconfigMap_003E5__5 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CurlPath_003E5__2 = null;
			_003CprefixList_003E5__3 = null;
			_003CconfigMap_003E5__5 = null;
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
	private struct _003CIsAppVersionChange_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseDiffPatchProcedure _003C_003E4__this;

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
			BaseDiffPatchProcedure baseDiffPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = baseDiffPatchProcedure.ViewMgr.ShowInfo(false, "CheckAppUpdate");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CIsAppVersionChange_003Ed__14>(ref val2, ref this);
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
				result = !(baseDiffPatchProcedure.AppVersion == RemoteInfo.Instance.NewConfig.PackageVersion);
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
	private struct _003CIsPostUpdateAppVersionChange_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseDiffPatchProcedure _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseDiffPatchProcedure baseDiffPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = baseDiffPatchProcedure.ViewMgr.ShowInfo(false, "CheckAppUpdate");
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CIsPostUpdateAppVersionChange_003Ed__15>(ref val2, ref this);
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
				result = !(RemoteInfo.Instance.NewConfig.LauncherPackageVersion == "") && !(baseDiffPatchProcedure.AppVersion == RemoteInfo.Instance.NewConfig.LauncherPackageVersion);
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
	private struct _003CRequestRemoteConfig_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<RemoteVersionConfig> _003C_003Et__builder;

		public List<string> prefixList;

		public string remoteConfigUrl;

		public Dictionary<string, RemoteVersionConfig> configMapRef;

		private RemoteVersionConfig _003CnewestConfig_003E5__2;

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
			RemoteVersionConfig result2;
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
						goto IL_03c5;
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
						string text = null;
						if (!UKuroLauncherLibrary.Decrypt(result.Result, ref text))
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
							RemoteVersionConfig remoteVersionConfig = new RemoteVersionConfig(new Partial<RemoteVersionConfig>(LauncherJson.Parse<RemoteVersionConfig>(text)));
							hotPatchLogResult.success = true;
							hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
							HotPatchLogReport.Instance.Report(hotPatchLog);
							configMapRef[_003Cprefix_003E5__5] = remoteVersionConfig;
							if (remoteVersionConfig.UpdateTime.HasValue && !(remoteVersionConfig.UpdateTime.GetType() != typeof(long)))
							{
								if (_003CnewestConfig_003E5__2 == null || _003CnewestConfig_003E5__2.UpdateTime < remoteVersionConfig.UpdateTime)
								{
									_003CnewestConfig_003E5__2 = remoteVersionConfig;
								}
								_003Cprefix_003E5__5 = null;
							}
						}
					}
					goto IL_03c5;
					IL_03c5:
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CRequestRemoteConfig_003Ed__23>(ref val, ref this);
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
	private struct _003CRequestTierVersionConfig_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string urlPath;

		public BaseDiffPatchProcedure _003C_003E4__this;

		public List<string> prefixList;

		private ETier _003CactiveTier_003E5__2;

		private bool _003CisUnsupportedActiveTier_003E5__3;

		private List<ETier>.Enumerator _003C_003E7__wrap3;

		private ETier _003Ctier_003E5__5;

		private string _003CtierLabel_003E5__6;

		private Awaiter<RemoteVersionConfig?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseDiffPatchProcedure baseDiffPatchProcedure = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_01de;
				}
				RemoteInfo.Instance.NewTierConfig.Clear();
				RemoteInfo.Instance.ActiveTier = ETier.None;
				if (!RemoteInfo.Instance.IsResourceQualityTierEnabled())
				{
					result = true;
				}
				else
				{
					_003CactiveTier_003E5__2 = LauncherDeviceTierLib.GetActiveTier();
					List<ETier> deviceSupportTiers = LauncherDeviceTierLib.GetDeviceSupportTiers();
					_003CisUnsupportedActiveTier_003E5__3 = CSharpScript.Launcher.Platform.Platform.Instance.IsMobilePlatform() && _003CactiveTier_003E5__2 != ETier.None && !deviceSupportTiers.Contains(_003CactiveTier_003E5__2);
					if (_003CisUnsupportedActiveTier_003E5__3)
					{
						LauncherLog.Instance.Warn("本地资源档位不受当前设备支持，将重新选择档位", ("activeTier", (object)LauncherDeviceTierLib.TierToLabel(_003CactiveTier_003E5__2)));
					}
					if (_003CactiveTier_003E5__2 != ETier.None || !CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsPlatform())
					{
						List<ETier> list;
						if (_003CisUnsupportedActiveTier_003E5__3)
						{
							list = new List<ETier> { _003CactiveTier_003E5__2 };
							List<ETier>.Enumerator enumerator = deviceSupportTiers.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									ETier current = enumerator.Current;
									if (!list.Contains(current))
									{
										list.Add(current);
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
						else if (_003CactiveTier_003E5__2 != ETier.None)
						{
							if (HotFixManager.GetTargetResourceQualityTier().HasValue)
							{
								list = new List<ETier> { _003CactiveTier_003E5__2 };
								List<ETier>.Enumerator enumerator = deviceSupportTiers.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										ETier current2 = enumerator.Current;
										if (!list.Contains(current2))
										{
											list.Add(current2);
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
							else
							{
								list = new List<ETier> { _003CactiveTier_003E5__2 };
							}
						}
						else
						{
							list = deviceSupportTiers;
						}
						_003C_003E7__wrap3 = list.GetEnumerator();
						goto IL_01de;
					}
					LauncherLog.Instance.Error("分级开关已开启但未取得档位标签（Win 启动器未带 -krqlv 参数？）", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
				goto end_IL_000e;
				IL_01de:
				try
				{
					if (num != 0)
					{
						goto IL_03e0;
					}
					Awaiter<RemoteVersionConfig> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02df;
					IL_02df:
					RemoteVersionConfig result2 = val.GetResult();
					if (result2 == null)
					{
						LauncherLog.Instance.Error("分级配置拉取失败", ("tier", (object)_003CtierLabel_003E5__6));
						result = false;
					}
					else
					{
						if (!(result2.PackageVersion != RemoteInfo.Instance.NewConfig.PackageVersion))
						{
							RemoteInfo.Instance.NewTierConfig[_003Ctier_003E5__5] = result2;
							_003CtierLabel_003E5__6 = null;
							goto IL_03e0;
						}
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("tier", _003CtierLabel_003E5__6);
						buffer[1] = ("tierPkg", result2.PackageVersion);
						buffer[2] = ("pkg", RemoteInfo.Instance.NewConfig.PackageVersion);
						instance.Error("分级配置母包版本与common不一致（CDN可能未刷新）", buffer);
						result = false;
					}
					goto end_IL_000e;
					IL_03e0:
					if (_003C_003E7__wrap3.MoveNext())
					{
						_003Ctier_003E5__5 = _003C_003E7__wrap3.Current;
						_003CtierLabel_003E5__6 = LauncherDeviceTierLib.TierToLabel(_003Ctier_003E5__5);
						string remoteConfigUrl = $"{urlPath}/{baseDiffPatchProcedure.PathMisc.GetPlatform()}/config_{_003CtierLabel_003E5__6.ToLower()}.json";
						Dictionary<string, RemoteVersionConfig> configMapRef = new Dictionary<string, RemoteVersionConfig>();
						val = baseDiffPatchProcedure.RequestRemoteConfig(prefixList, remoteConfigUrl, configMapRef).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RemoteVersionConfig>, _003CRequestTierVersionConfig_003Ed__26>(ref val, ref this);
							return;
						}
						goto IL_02df;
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
				RemoteInfo.Instance.ActiveTier = ((!_003CisUnsupportedActiveTier_003E5__3) ? _003CactiveTier_003E5__2 : ETier.None);
				LauncherLog instance2 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				ref(string, object) reference = ref buffer2[0];
				string text = LauncherDeviceTierLib.TierToLabel(RemoteInfo.Instance.ActiveTier);
				reference = ("activeTier", (text != null && text.Length > 0) ? text : "(未选定)");
				buffer2[1] = ("count", RemoteInfo.Instance.NewTierConfig.Count);
				instance2.Info("分级配置拉取成功", buffer2);
				result = true;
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
	private struct _003CStart_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public BaseDiffPatchProcedure _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseDiffPatchProcedure baseDiffPatchProcedure = _003C_003E4__this;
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
						goto IL_00e2;
					}
					val2 = baseDiffPatchProcedure.ViewMgr.ShowInfo(false, "StartHotFix");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__9>(ref val, ref this);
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
				val2 = baseDiffPatchProcedure.ViewMgr.WaitFrame();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_00e2;
				IL_00e2:
				val.GetResult();
				baseDiffPatchProcedure.AppVersion = UKuroLauncherLibrary.GetAppVersion();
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
	private struct _003CUpdateResource_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DiffUpdate update;

		public BaseDiffPatchProcedure _003C_003E4__this;

		public bool bIsLauncher;

		private bool _003Csuccess_003E5__2;

		private List<RequireFileInfo> _003CresFiles_003E5__3;

		private long _003CneedSize_003E5__4;

		private bool _003Cret_003E5__5;

		private List<RequireFileInfo> _003CmissFiles_003E5__6;

		private long _003CneedSpace_003E5__7;

		private Awaiter<List<RequestFileInfo>> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> _003C_003Eu__4;

		private Awaiter<(bool, List<RequireFileInfo>, long)> _003C_003Eu__5;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_032d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0335: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0441: Unknown result type (might be due to invalid IL or missing references)
			//IL_0449: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0514: Unknown result type (might be due to invalid IL or missing references)
			//IL_0519: Unknown result type (might be due to invalid IL or missing references)
			//IL_0521: Unknown result type (might be due to invalid IL or missing references)
			//IL_057c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0581: Unknown result type (might be due to invalid IL or missing references)
			//IL_0589: Unknown result type (might be due to invalid IL or missing references)
			//IL_0621: Unknown result type (might be due to invalid IL or missing references)
			//IL_0626: Unknown result type (might be due to invalid IL or missing references)
			//IL_062e: Unknown result type (might be due to invalid IL or missing references)
			//IL_069c: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0704: Unknown result type (might be due to invalid IL or missing references)
			//IL_070c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0767: Unknown result type (might be due to invalid IL or missing references)
			//IL_076c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0774: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0216: Unknown result type (might be due to invalid IL or missing references)
			//IL_021b: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0224: Unknown result type (might be due to invalid IL or missing references)
			//IL_0289: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0297: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_0472: Unknown result type (might be due to invalid IL or missing references)
			//IL_0477: Unknown result type (might be due to invalid IL or missing references)
			//IL_047b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0480: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04da: Unknown result type (might be due to invalid IL or missing references)
			//IL_04de: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_053d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0542: Unknown result type (might be due to invalid IL or missing references)
			//IL_0546: Unknown result type (might be due to invalid IL or missing references)
			//IL_054b: Unknown result type (might be due to invalid IL or missing references)
			//IL_065d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0662: Unknown result type (might be due to invalid IL or missing references)
			//IL_0666: Unknown result type (might be due to invalid IL or missing references)
			//IL_066b: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0728: Unknown result type (might be due to invalid IL or missing references)
			//IL_072d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0731: Unknown result type (might be due to invalid IL or missing references)
			//IL_0736: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_030d: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_038a: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0403: Unknown result type (might be due to invalid IL or missing references)
			//IL_0407: Unknown result type (might be due to invalid IL or missing references)
			//IL_040c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0496: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0561: Unknown result type (might be due to invalid IL or missing references)
			//IL_0563: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0681: Unknown result type (might be due to invalid IL or missing references)
			//IL_0683: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_074c: Unknown result type (might be due to invalid IL or missing references)
			//IL_074e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0421: Unknown result type (might be due to invalid IL or missing references)
			//IL_0423: Unknown result type (might be due to invalid IL or missing references)
			//IL_0606: Unknown result type (might be due to invalid IL or missing references)
			//IL_0608: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseDiffPatchProcedure baseDiffPatchProcedure = _003C_003E4__this;
			bool result4;
			try
			{
				if ((uint)num > 15u)
				{
					_003Csuccess_003E5__2 = true;
				}
				try
				{
					Awaiter<List<RequestFileInfo>> val5;
					Awaiter val2;
					Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)> val4;
					Awaiter<(bool, List<RequireFileInfo>, long)> val3;
					Awaiter<bool> val;
					(bool, List<RequireFileInfo>, long, EUpdateMode, long, long) result;
					UniTask val6;
					List<RequestFileInfo> result2;
					bool result3;
					EUpdateMode patchUpdateMode;
					switch (num)
					{
					default:
						val5 = update.HasContentOnRemote().GetAwaiter();
						if (!val5.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val5;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<List<RequestFileInfo>>, _003CUpdateResource_003Ed__16>(ref val5, ref this);
							return;
						}
						goto IL_00c1;
					case 0:
						val5 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00c1;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_012c;
					case 2:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_019d;
					case 3:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0208;
					case 4:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0270;
					case 5:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02e3;
					case 6:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0344;
					case 7:
						val4 = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03c1;
					case 8:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0458;
					case 9:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04cd;
					case 10:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0530;
					case 11:
						val3 = _003C_003Eu__5;
						_003C_003Eu__5 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0598;
					case 12:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_063d;
					case 13:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_06b8;
					case 14:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_071b;
					case 15:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_03c1:
						result = val4.GetResult();
						_003CresFiles_003E5__3 = result.Item2;
						_003CneedSize_003E5__4 = result.Item3;
						if (_003CresFiles_003E5__3.Count > 0)
						{
							update.HadDiskChange = true;
						}
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 8);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_0458;
						IL_00c1:
						result2 = val5.GetResult();
						val = update.DownloadManifests(result2).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_012c;
						IL_06b8:
						val.GetResult();
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 14);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_071b;
						IL_012c:
						result3 = val.GetResult();
						_003Csuccess_003E5__2 = result3;
						val = update.ResolveManifests().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_019d;
						IL_0530:
						val2.GetResult();
						val3 = update.ExecutePatch().GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 11);
							_003C_003Eu__5 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long)>, _003CUpdateResource_003Ed__16>(ref val3, ref this);
							return;
						}
						goto IL_0598;
						IL_019d:
						result3 = val.GetResult();
						_003Csuccess_003E5__2 = result3;
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_0208;
						IL_0598:
						(_003Cret_003E5__5, _003CmissFiles_003E5__6, _003CneedSpace_003E5__7) = val3.GetResult();
						if (_003CmissFiles_003E5__6.Count > 0)
						{
							update.HadDiskChange = true;
						}
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 12);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_063d;
						IL_0208:
						val2.GetResult();
						val6 = baseDiffPatchProcedure.OnAfterResolveManifests(update);
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_0270;
						IL_0458:
						val2.GetResult();
						val = update.DownloadFiles(_003CresFiles_003E5__3, _003CneedSize_003E5__4).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 9);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_04cd;
						IL_0270:
						val2.GetResult();
						val6 = baseDiffPatchProcedure.RegistryExtraPack(update, baseDiffPatchProcedure.ViewMgr);
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_02e3;
						IL_071b:
						val2.GetResult();
						val = update.MoveSameFiles().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 15);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__16>(ref val, ref this);
							return;
						}
						break;
						IL_02e3:
						val2.GetResult();
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 6);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_0344;
						IL_04cd:
						val.GetResult();
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 10);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_0530;
						IL_0344:
						val2.GetResult();
						patchUpdateMode = baseDiffPatchProcedure.GetPatchUpdateMode();
						val4 = update.AnalyzeRequireFiles(patchUpdateMode, baseDiffPatchProcedure.IsFirstTimeUpdateForPackage(), bIsLauncher).GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 7);
							_003C_003Eu__4 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long, EUpdateMode, long, long)>, _003CUpdateResource_003Ed__16>(ref val4, ref this);
							return;
						}
						goto IL_03c1;
						IL_063d:
						val2.GetResult();
						val = update.DownloadMissFiles(_003CmissFiles_003E5__6, _003CneedSpace_003E5__7, _003Cret_003E5__5).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 13);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_06b8;
					}
					val.GetResult();
					update.ProcessRecord();
					_003CresFiles_003E5__3 = null;
					_003CmissFiles_003E5__6 = null;
				}
				catch (Exception ex)
				{
					_003Csuccess_003E5__2 = false;
					if (ex != null)
					{
						LauncherLog.Instance.Error("下载资源出异常", ("exception", (object)ex));
					}
					else
					{
						LauncherLog.Instance.Error("下载资源出异常", ("error", (object)ex));
					}
				}
				result4 = _003Csuccess_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result4);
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

	public bool HadOldResCleaned { get; private set; }

	public Func<DiffUpdate, HotFixManager, UniTask> RegistryExtraPack { get; set; } = (DiffUpdate update, HotFixManager hotFixManager) =>
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	};

	public BaseDiffPatchProcedure(AppPathMisc pathMisc, HotFixManager viewMgr)
	{
		PathMisc = pathMisc;
		ViewMgr = viewMgr;
	}

	[AsyncStateMachine(typeof(_003CStart_003Ed__9))]
	public UniTask<bool> Start()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CStart_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStart_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CGetRemoteVersionConfig_003Ed__10))]
	public UniTask<bool> GetRemoteVersionConfig()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CGetRemoteVersionConfig_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CGetRemoteVersionConfig_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool HasPreDownloadData()
	{
		if (LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadRecord, "") == RemoteInfo.Instance.NewConfig.PackageVersion)
		{
			return true;
		}
		if (LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadState, "") != "")
		{
			return true;
		}
		return false;
	}

	public bool IsFirstTimeUpdateForPackage()
	{
		return ProcedureUtil.IsFirstTimeUpdateForPackage();
	}

	public EUpdateMode GetPatchUpdateMode()
	{
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsMobilePlatform())
		{
			return EUpdateMode.All;
		}
		bool flag = IsFirstTimeUpdateForPackage();
		if (flag)
		{
			EUpdateMode eUpdateMode = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.MajorVerPatchMode, EUpdateMode.All);
			bool flag2 = HasPreDownloadData();
			if (flag2)
			{
				eUpdateMode = EUpdateMode.Diff;
			}
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("firstTimeUpdate", flag);
			buffer[1] = ("hasPreDownloadData", flag2);
			buffer[2] = ("patchMode", eUpdateMode);
			instance.Info("get patch update mode", buffer);
			return eUpdateMode;
		}
		return EUpdateMode.All;
	}

	[AsyncStateMachine(typeof(_003CIsAppVersionChange_003Ed__14))]
	public UniTask<bool> IsAppVersionChange()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CIsAppVersionChange_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CIsAppVersionChange_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CIsPostUpdateAppVersionChange_003Ed__15))]
	public UniTask<bool> IsPostUpdateAppVersionChange()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CIsPostUpdateAppVersionChange_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CIsPostUpdateAppVersionChange_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CUpdateResource_003Ed__16))]
	public virtual UniTask<bool> UpdateResource(bool bUseBgDownload, DiffUpdate update, bool bIsLauncher)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CUpdateResource_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.update = update;
		obj.bIsLauncher = bIsLauncher;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUpdateResource_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void PreComplete()
	{
		VersionItem versionItem = RemoteInfo.Instance?.NewConfig?.ResVersions.GetValueOrDefault("launcher");
		if (versionItem != null)
		{
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.LauncherPatchVersion, versionItem.Version);
		}
		VersionItem versionItem2 = RemoteInfo.Instance?.NewConfig?.ResVersions.GetValueOrDefault("resource");
		if (versionItem2 != null)
		{
			string version = versionItem2.Version;
			VersionItem versionItem3 = RemoteInfo.Instance.NewTierConfig.GetValueOrDefault(RemoteInfo.Instance.ActiveTier)?.ResVersions.GetValueOrDefault("resource");
			if (versionItem3 != null)
			{
				var (flag, b) = VersionInfo.TryParse(versionItem2.Version);
				var (flag2, a) = VersionInfo.TryParse(versionItem3.Version);
				if ((flag & flag2) && !VersionInfo.LessThanOrEqual(a, b))
				{
					version = versionItem3.Version;
				}
			}
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PatchVersion, version);
		}
		if (RemoteInfo.Instance?.NewConfig?.ChangeList != null && RemoteInfo.Instance.NewConfig.ChangeList.Length > 0)
		{
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PatchP4Version, RemoteInfo.Instance.NewConfig.ChangeList);
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsMobilePlatform() && IsFirstTimeUpdateForPackage())
		{
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.MajorVerPatchMode, EUpdateMode.All);
		}
	}

	[AsyncStateMachine(typeof(_003CComplete_003Ed__22))]
	public UniTask<bool> Complete()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CComplete_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CComplete_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestRemoteConfig_003Ed__23))]
	private UniTask<RemoteVersionConfig?> RequestRemoteConfig(List<string> prefixList, string remoteConfigUrl, Dictionary<string, RemoteVersionConfig> configMapRef)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRemoteConfig_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RemoteVersionConfig>.Create();
		obj.prefixList = prefixList;
		obj.remoteConfigUrl = remoteConfigUrl;
		obj.configMapRef = configMapRef;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRemoteConfig_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private ERemoteConfigResult SetRemoteConfigInfo(int lastUpdateTime, RemoteVersionConfig? newestConfig, Dictionary<string, RemoteVersionConfig> configMap, bool ignoreOutDateAndIllegal)
	{
		HotPatchLog hotPatchLog = new HotPatchLog();
		HotPatchLogResult hotPatchLogResult = new HotPatchLogResult
		{
			success = true
		};
		hotPatchLog.s_step_id = "end_download_remote_config";
		HotPatchLog hotPatchLog2 = new HotPatchLog();
		hotPatchLog2.s_step_id = "check_remote_config";
		RemoteVersionConfig remoteVersionConfig = newestConfig;
		long? num;
		if (remoteVersionConfig == null)
		{
			num = lastUpdateTime;
		}
		else
		{
			num = ((lastUpdateTime > remoteVersionConfig.UpdateTime) ? new long?(lastUpdateTime) : remoteVersionConfig.UpdateTime);
		}
		int num2 = 0;
		int num3 = 0;
		foreach (KeyValuePair<string, RemoteVersionConfig> item in configMap)
		{
			string key = item.Key;
			RemoteVersionConfig value = item.Value;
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
		if (remoteVersionConfig == null)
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
			using Dictionary<string, RemoteVersionConfig>.Enumerator enumerator = configMap.GetEnumerator();
			if (enumerator.MoveNext())
			{
				remoteVersionConfig = enumerator.Current.Value;
			}
		}
		hotPatchLogResult.success = true;
		hotPatchLogResult.info = "success";
		hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
		HotPatchLogReport.Instance.Report(hotPatchLog);
		RemoteInfo.Instance.NewConfig = remoteVersionConfig;
		if (!ignoreOutDateAndIllegal && RemoteInfo.Instance.NewConfig.UpdateTime > lastUpdateTime)
		{
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.RemoteVersionUpdate, RemoteInfo.Instance.NewConfig.UpdateTime);
		}
		return ERemoteConfigResult.Success;
	}

	[AsyncStateMachine(typeof(_003CInternalGetRemoteVersionConfig_003Ed__25))]
	private UniTask<ERemoteConfigResult> InternalGetRemoteVersionConfig(bool ignoreOutDateAndIllegal = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInternalGetRemoteVersionConfig_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ERemoteConfigResult>.Create();
		obj._003C_003E4__this = this;
		obj.ignoreOutDateAndIllegal = ignoreOutDateAndIllegal;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInternalGetRemoteVersionConfig_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTierVersionConfig_003Ed__26))]
	private UniTask<bool> RequestTierVersionConfig(string urlPath, List<string> prefixList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTierVersionConfig_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.urlPath = urlPath;
		obj.prefixList = prefixList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTierVersionConfig_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual UniTask OnAfterResolveManifests(DiffUpdate _update)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}
}
