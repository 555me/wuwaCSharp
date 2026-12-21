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
	private struct _003CComplete_003Ed__26 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CComplete_003Ed__26>(ref val, ref this);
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
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CComplete_003Ed__26>(ref val, ref this);
					return;
				}
				goto IL_0104;
				IL_0104:
				val.GetResult();
				LauncherFileLib.ClearOldPackageResDir();
				bool flag = baseDiffPatchProcedure.ClearOtherLauncherVersionDirs();
				baseDiffPatchProcedure.HadOldResCleaned = LauncherFileLib.HadDeletion | flag;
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
	private struct _003CInternalGetRemoteVersionConfig_003Ed__30 : IAsyncStateMachine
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RemoteVersionConfig>, _003CInternalGetRemoteVersionConfig_003Ed__30>(ref val, ref this);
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInternalGetRemoteVersionConfig_003Ed__30>(ref val2, ref this);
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
	private struct _003CRequestRemoteConfig_003Ed__28 : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IResponse>, _003CRequestRemoteConfig_003Ed__28>(ref val, ref this);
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
	private struct _003CRequestTierVersionConfig_003Ed__31 : IAsyncStateMachine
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<RemoteVersionConfig>, _003CRequestTierVersionConfig_003Ed__31>(ref val, ref this);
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
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0331: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0438: Unknown result type (might be due to invalid IL or missing references)
			//IL_043d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0445: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0529: Unknown result type (might be due to invalid IL or missing references)
			//IL_052e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0536: Unknown result type (might be due to invalid IL or missing references)
			//IL_058c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0591: Unknown result type (might be due to invalid IL or missing references)
			//IL_0599: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0601: Unknown result type (might be due to invalid IL or missing references)
			//IL_0699: Unknown result type (might be due to invalid IL or missing references)
			//IL_069e: Unknown result type (might be due to invalid IL or missing references)
			//IL_06a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0714: Unknown result type (might be due to invalid IL or missing references)
			//IL_0719: Unknown result type (might be due to invalid IL or missing references)
			//IL_0721: Unknown result type (might be due to invalid IL or missing references)
			//IL_0777: Unknown result type (might be due to invalid IL or missing references)
			//IL_077c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0784: Unknown result type (might be due to invalid IL or missing references)
			//IL_07df: Unknown result type (might be due to invalid IL or missing references)
			//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_021a: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_0228: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0292: Unknown result type (might be due to invalid IL or missing references)
			//IL_0296: Unknown result type (might be due to invalid IL or missing references)
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0370: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0379: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0403: Unknown result type (might be due to invalid IL or missing references)
			//IL_0408: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_054d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0552: Unknown result type (might be due to invalid IL or missing references)
			//IL_0556: Unknown result type (might be due to invalid IL or missing references)
			//IL_055b: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_05be: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_06da: Unknown result type (might be due to invalid IL or missing references)
			//IL_06de: Unknown result type (might be due to invalid IL or missing references)
			//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0738: Unknown result type (might be due to invalid IL or missing references)
			//IL_073d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0741: Unknown result type (might be due to invalid IL or missing references)
			//IL_0746: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0313: Unknown result type (might be due to invalid IL or missing references)
			//IL_038e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Unknown result type (might be due to invalid IL or missing references)
			//IL_041f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Unknown result type (might be due to invalid IL or missing references)
			//IL_047a: Unknown result type (might be due to invalid IL or missing references)
			//IL_047e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0483: Unknown result type (might be due to invalid IL or missing references)
			//IL_050e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0510: Unknown result type (might be due to invalid IL or missing references)
			//IL_0571: Unknown result type (might be due to invalid IL or missing references)
			//IL_0573: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05db: Unknown result type (might be due to invalid IL or missing references)
			//IL_065a: Unknown result type (might be due to invalid IL or missing references)
			//IL_065f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0663: Unknown result type (might be due to invalid IL or missing references)
			//IL_0668: Unknown result type (might be due to invalid IL or missing references)
			//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_075c: Unknown result type (might be due to invalid IL or missing references)
			//IL_075e: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0499: Unknown result type (might be due to invalid IL or missing references)
			//IL_049b: Unknown result type (might be due to invalid IL or missing references)
			//IL_067e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0680: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BaseDiffPatchProcedure baseDiffPatchProcedure = _003C_003E4__this;
			bool result4;
			try
			{
				if ((uint)num > 16u)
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
					List<RequestFileInfo> result;
					UniTask val6;
					bool result2;
					EUpdateMode patchUpdateMode;
					(bool, List<RequireFileInfo>, long, EUpdateMode, long, long) result3;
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
						goto IL_00c5;
					case 0:
						val5 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00c5;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0130;
					case 2:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a1;
					case 3:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_020c;
					case 4:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0274;
					case 5:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_02e7;
					case 6:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0348;
					case 7:
						val4 = _003C_003Eu__4;
						_003C_003Eu__4 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03c5;
					case 8:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0454;
					case 9:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_04d0;
					case 10:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0545;
					case 11:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_05a8;
					case 12:
						val3 = _003C_003Eu__5;
						_003C_003Eu__5 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0610;
					case 13:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_06b5;
					case 14:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0730;
					case 15:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0793;
					case 16:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_06b5:
						val2.GetResult();
						val = update.DownloadMissFiles(_003CmissFiles_003E5__6, _003CneedSpace_003E5__7, _003Cret_003E5__5).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 14);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0730;
						IL_00c5:
						result = val5.GetResult();
						val = update.DownloadManifests(result).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0130;
						IL_0454:
						val2.GetResult();
						if (_003CresFiles_003E5__3.Count > 0)
						{
							update.HadDiskChange = true;
						}
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 9);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_04d0;
						IL_0130:
						result2 = val.GetResult();
						_003Csuccess_003E5__2 = result2;
						val = update.ResolveManifests().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_01a1;
						IL_0730:
						val.GetResult();
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 15);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_0793;
						IL_01a1:
						result2 = val.GetResult();
						_003Csuccess_003E5__2 = result2;
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_020c;
						IL_05a8:
						val2.GetResult();
						val3 = update.ExecutePatch().GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 12);
							_003C_003Eu__5 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(bool, List<RequireFileInfo>, long)>, _003CUpdateResource_003Ed__16>(ref val3, ref this);
							return;
						}
						goto IL_0610;
						IL_020c:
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
						goto IL_0274;
						IL_0610:
						(_003Cret_003E5__5, _003CmissFiles_003E5__6, _003CneedSpace_003E5__7) = val3.GetResult();
						if (_003CmissFiles_003E5__6.Count > 0)
						{
							update.HadDiskChange = true;
						}
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 13);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_06b5;
						IL_0274:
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
						goto IL_02e7;
						IL_04d0:
						val2.GetResult();
						val = update.DownloadFiles(_003CresFiles_003E5__3, _003CneedSize_003E5__4).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 10);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0545;
						IL_02e7:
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
						goto IL_0348;
						IL_0793:
						val2.GetResult();
						val = update.MoveSameFiles().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 16);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUpdateResource_003Ed__16>(ref val, ref this);
							return;
						}
						break;
						IL_0348:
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
						goto IL_03c5;
						IL_0545:
						val.GetResult();
						val6 = NearbyQuitGate.ParkIfPending();
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 11);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_05a8;
						IL_03c5:
						result3 = val4.GetResult();
						_003CresFiles_003E5__3 = result3.Item2;
						_003CneedSize_003E5__4 = result3.Item3;
						val6 = baseDiffPatchProcedure.OnAfterAnalyzeRequireFiles(update, bIsLauncher);
						val2 = val6.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 8);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CUpdateResource_003Ed__16>(ref val2, ref this);
							return;
						}
						goto IL_0454;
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

	public Func<DiffUpdate, bool, UniTask> OnAfterAnalyzeRequireFiles { get; set; } = (DiffUpdate _, bool _) =>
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

	[AsyncStateMachine(typeof(_003CComplete_003Ed__26))]
	public UniTask<bool> Complete()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CComplete_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CComplete_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool ClearOtherLauncherVersionDirs()
	{
		ResVersionInfo resourceVersionInfo = ResPackageInfo.LauncherInfo.ResourceVersionInfo;
		string currentVersion = resourceVersionInfo.CurrentVersion;
		if (string.IsNullOrEmpty(currentVersion) || !string.Equals(currentVersion, resourceVersionInfo.LatestVersion, StringComparison.Ordinal))
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("currentVersion", currentVersion);
			buffer[1] = ("targetVersion", resourceVersionInfo.LatestVersion);
			instance.Warn("Launcher 当前版本与本轮目标版本不一致，跳过目录清理", buffer);
			return false;
		}
		string resFileDir = PathMisc.GetResFileDir(resourceVersionInfo.GetPackageVersion(), "", resourceVersionInfo.GetResType());
		string text = resFileDir.Substring(0, resFileDir.Length - 1);
		bool flag = false;
		TArray<string> directories = UKuroStaticLibrary.GetDirectories(text);
		for (int i = 0; i < directories.Num(); i++)
		{
			string text2 = directories.Get(i);
			if (!string.Equals(text2, "Base", StringComparison.OrdinalIgnoreCase) && !string.Equals(text2, currentVersion, StringComparison.OrdinalIgnoreCase))
			{
				bool flag2 = UKuroLauncherLibrary.DeleteDirectory(text + text2);
				LauncherLog instance2 = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("version", text2);
				buffer2[1] = ("currentVersion", currentVersion);
				buffer2[2] = ("success", flag2);
				instance2.Info("热更完成后清理 Launcher 非当前版本目录", buffer2);
				flag |= flag2;
			}
		}
		return flag;
	}

	[AsyncStateMachine(typeof(_003CRequestRemoteConfig_003Ed__28))]
	private UniTask<RemoteVersionConfig?> RequestRemoteConfig(List<string> prefixList, string remoteConfigUrl, Dictionary<string, RemoteVersionConfig> configMapRef)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestRemoteConfig_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<RemoteVersionConfig>.Create();
		obj.prefixList = prefixList;
		obj.remoteConfigUrl = remoteConfigUrl;
		obj.configMapRef = configMapRef;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestRemoteConfig_003Ed__28>(ref obj);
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

	[AsyncStateMachine(typeof(_003CInternalGetRemoteVersionConfig_003Ed__30))]
	private UniTask<ERemoteConfigResult> InternalGetRemoteVersionConfig(bool ignoreOutDateAndIllegal = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInternalGetRemoteVersionConfig_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<ERemoteConfigResult>.Create();
		obj._003C_003E4__this = this;
		obj.ignoreOutDateAndIllegal = ignoreOutDateAndIllegal;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInternalGetRemoteVersionConfig_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestTierVersionConfig_003Ed__31))]
	private UniTask<bool> RequestTierVersionConfig(string urlPath, List<string> prefixList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestTierVersionConfig_003Ed__31 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.urlPath = urlPath;
		obj.prefixList = prefixList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestTierVersionConfig_003Ed__31>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected virtual UniTask OnAfterResolveManifests(DiffUpdate _update)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}
}
