using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using AkiClient.Game.Aki.Core;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.DiffPatch.Procedure;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Download;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.HotPatchPushSdk;
using CSharpScript.Launcher.LogUpload;
using CSharpScript.Launcher.PackageUpdate;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.PlayerInput;
using CSharpScript.Launcher.PreDownload;
using CSharpScript.Launcher.Server;
using CSharpScript.Launcher.ThinkDataReport;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Launcher;

public class HotPatch : Singleton
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CProcessLineDiff_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			public Func<UniTask<IDoResult>> doFunc;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter<IDoResult> _003C_003Eu__2;

			private void MoveNext()
			{
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_0076: Unknown result type (might be due to invalid IL or missing references)
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_009a: Unknown result type (might be due to invalid IL or missing references)
				//IL_009f: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00da: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0043: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_0058: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
				IDoResult result;
				try
				{
					Awaiter<IDoResult> val;
					Awaiter<bool> val2;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_00f1;
						}
						val2 = obj.hotFixViewManager.ShowDialog(false, "HotFixTipsTitle", "GetRemoteConfigFailed", null, null, "HotFixRetry").GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CProcessLineDiff_003Eb__1_003Ed>(ref val2, ref this);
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
					val = doFunc().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003C_003CProcessLineDiff_003Eb__1_003Ed>(ref val, ref this);
						return;
					}
					goto IL_00f1;
					IL_00f1:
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

		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CProcessLineDiff_003Eb__2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<IDoResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			public Func<UniTask<IDoResult>> doFunc;

			private Awaiter<bool> _003C_003Eu__1;

			private Awaiter<IDoResult> _003C_003Eu__2;

			private Awaiter _003C_003Eu__3;

			private void MoveNext()
			{
				//IL_007d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0082: Unknown result type (might be due to invalid IL or missing references)
				//IL_0089: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
				//IL_015a: Unknown result type (might be due to invalid IL or missing references)
				//IL_015f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0167: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				//IL_011f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0124: Unknown result type (might be due to invalid IL or missing references)
				//IL_0128: Unknown result type (might be due to invalid IL or missing references)
				//IL_012d: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
				//IL_0142: Unknown result type (might be due to invalid IL or missing references)
				//IL_0144: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
				//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
				IDoResult result;
				try
				{
					Awaiter<bool> val3;
					Awaiter<IDoResult> val2;
					Awaiter val;
					UniTask val4;
					switch (num)
					{
					default:
						val3 = obj.hotFixViewManager.ShowDialog(true, "HotFixTipsTitle", "GetRemoteConfigFailed", "HotFixQuit", "HotFixRetry", null).GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CProcessLineDiff_003Eb__2_003Ed>(ref val3, ref this);
							return;
						}
						goto IL_0098;
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0098;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0101;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_0101:
						result = val2.GetResult();
						goto end_IL_000e;
						IL_0098:
						if (val3.GetResult())
						{
							val2 = doFunc().GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IDoResult>, _003C_003CProcessLineDiff_003Eb__2_003Ed>(ref val2, ref this);
								return;
							}
							goto IL_0101;
						}
						AppUtil.QuitGame("ProcessLine");
						val4 = obj.hotFixViewManager.WaitFrame();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CProcessLineDiff_003Eb__2_003Ed>(ref val, ref this);
							return;
						}
						break;
					}
					val.GetResult();
					result = new IDoResult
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

		public HotPatch _003C_003E4__this;

		public HotFixManager hotFixViewManager;

		public ShaderReadinessCoordinator shaderCoordinator;

		internal void _003CProcessLineDiff_003Eb__0(ETier oldTier, ETier newTier)
		{
			_003C_003E4__this.ApplyTierChange(oldTier, newTier);
		}

		[AsyncStateMachine(typeof(_003C_003CProcessLineDiff_003Eb__1_003Ed))]
		internal UniTask<IDoResult> _003CProcessLineDiff_003Eb__1(object? result, Func<UniTask<IDoResult>> doFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CProcessLineDiff_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj.doFunc = doFunc;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CProcessLineDiff_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CProcessLineDiff_003Eb__2_003Ed))]
		internal UniTask<IDoResult> _003CProcessLineDiff_003Eb__2(object? result, Func<UniTask<IDoResult>> doFunc)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CProcessLineDiff_003Eb__2_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
			obj._003C_003E4__this = this;
			obj.doFunc = doFunc;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CProcessLineDiff_003Eb__2_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		internal UniTask _003CProcessLineDiff_003Eb__6(DiffUpdate update, bool isLauncher)
		{
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			shaderCoordinator?.AddAnalyzedTargets(update);
			if (!isLauncher && shaderCoordinator != null)
			{
				shaderCoordinator.RegisterOnce(UKuroLauncherLibrary.GetAppVersion());
				UniTaskExtensions.Forget(HotPatchLogReport.Instance.ReportEarlyShaderCompileStart());
			}
			return UniTask.CompletedTask;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckGLDriver_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotPatch _003C_003E4__this;

		public HotFixManager view;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatch hotPatch = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				if (!(KuroApplication.IniPlatformName() != "Android"))
				{
					int gLDriverVersion = hotPatch.GetGLDriverVersion(-1, onlyAdreno: false);
					if (gLDriverVersion > 0 && gLDriverVersion < 378)
					{
						val = view.ShowDialog(false, "HotFixTipsTitle", "MobileDriverOutOfVersion", null, null, "ConfirmText").GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckGLDriver_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_00b3;
					}
				}
				goto end_IL_000e;
				IL_00b3:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckIosDeviceSupport_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string platform;

		public bool noHotPatchProcedure;

		public HotFixManager view;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025f: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01fe;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_026e;
				}
				HotPatchLog hotPatchLog = new HotPatchLog
				{
					s_step_id = "launcher_hp_check_ios_devive_support"
				};
				HotPatchLogResult hotPatchLogResult = new HotPatchLogResult
				{
					success = true
				};
				if (platform != "IOS")
				{
					hotPatchLogResult.info = new Dictionary<string, object>
					{
						{ "platform", platform },
						{ "noHotPatchProcedure", noHotPatchProcedure }
					};
					hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
					HotPatchLogReport.Instance.Report(hotPatchLog);
					result = true;
				}
				else
				{
					HashSet<string> hashSet = new HashSet<string> { "iPadMini4", "iPadAir2" };
					string deviceProfileProfileName = UKuroRenderingRuntimeBPPluginBPLibrary.GetDeviceProfileProfileName();
					hotPatchLogResult.info = new Dictionary<string, object>
					{
						{ "platform", platform },
						{ "device", deviceProfileProfileName },
						{ "noHotPatchProcedure", noHotPatchProcedure }
					};
					LauncherLog.Instance.Info("print ios device info.", ("device", (object)deviceProfileProfileName));
					if (hashSet.Contains(deviceProfileProfileName))
					{
						hotPatchLogResult.success = false;
						hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
						HotPatchLogReport.Instance.Report(hotPatchLog);
						LauncherLog.Instance.Info("ios device is not support! app will quit.", ("device", (object)deviceProfileProfileName));
						val = view.ShowDialog(false, "HotFixTipsTitle", "MobileChipOutOfVersion", null, null, "ConfirmText").GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCheckIosDeviceSupport_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_01fe;
					}
					hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
					HotPatchLogReport.Instance.Report(hotPatchLog);
					result = true;
				}
				goto end_IL_0007;
				IL_026e:
				val2.GetResult();
				result = false;
				goto end_IL_0007;
				IL_01fe:
				val.GetResult();
				AppUtil.QuitGame("DeviceSupport");
				UniTask val3 = view.WaitFrame();
				val2 = val3.GetAwaiter();
				if (!val2.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val2;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckIosDeviceSupport_003Ed__12>(ref val2, ref this);
					return;
				}
				goto IL_026e;
				end_IL_0007:;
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
	private struct _003CProcessLineDiff_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotPatch _003C_003E4__this;

		public UObject worldContext;

		private _003C_003Ec__DisplayClass10_0 _003C_003E8__1;

		private bool _003CneedHotPatch_003E5__2;

		private Func<object?, Func<UniTask<IDoResult>>, UniTask<IDoResult>> _003CfailedRetry_003E5__3;

		private string _003CappPlatform_003E5__4;

		private HotPatchLog _003CendLog_003E5__5;

		private HotPatchLogResult _003Cend_ret_003E5__6;

		private bool _003CneedBackToGame_003E5__7;

		private IDiffPatchProcedure _003ChotPatchProcedure_003E5__8;

		private HotPatchLog _003CcheckAppVersionLog_003E5__9;

		private DiffUpdate _003ClauncherDiff_003E5__10;

		private bool _003CenableShaderEarlyCompile_003E5__11;

		private bool _003ClauncherNeedRestart_003E5__12;

		private bool _003CbRepairLangMountFile_003E5__13;

		private DiffUpdate _003CresourceDiff_003E5__14;

		private bool _003CneedRestart_003E5__15;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private bool _003CbIsWinAutoRestartPlatform_003E5__16;

		private Awaiter<EKuroShaderReadinessState> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0390: Unknown result type (might be due to invalid IL or missing references)
			//IL_0395: Unknown result type (might be due to invalid IL or missing references)
			//IL_039d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0404: Unknown result type (might be due to invalid IL or missing references)
			//IL_0481: Unknown result type (might be due to invalid IL or missing references)
			//IL_0486: Unknown result type (might be due to invalid IL or missing references)
			//IL_048e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0503: Unknown result type (might be due to invalid IL or missing references)
			//IL_050b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0581: Unknown result type (might be due to invalid IL or missing references)
			//IL_0586: Unknown result type (might be due to invalid IL or missing references)
			//IL_058e: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_08f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_095c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0961: Unknown result type (might be due to invalid IL or missing references)
			//IL_0969: Unknown result type (might be due to invalid IL or missing references)
			//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c25: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c2a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c32: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d80: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d85: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d8d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ed0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ed5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0edd: Unknown result type (might be due to invalid IL or missing references)
			//IL_1066: Unknown result type (might be due to invalid IL or missing references)
			//IL_106b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1073: Unknown result type (might be due to invalid IL or missing references)
			//IL_10d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_10d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_10e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_1203: Unknown result type (might be due to invalid IL or missing references)
			//IL_1208: Unknown result type (might be due to invalid IL or missing references)
			//IL_1210: Unknown result type (might be due to invalid IL or missing references)
			//IL_1353: Unknown result type (might be due to invalid IL or missing references)
			//IL_1358: Unknown result type (might be due to invalid IL or missing references)
			//IL_1360: Unknown result type (might be due to invalid IL or missing references)
			//IL_13c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_13ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_13d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_15d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_15db: Unknown result type (might be due to invalid IL or missing references)
			//IL_15e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_1646: Unknown result type (might be due to invalid IL or missing references)
			//IL_164b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1653: Unknown result type (might be due to invalid IL or missing references)
			//IL_17d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_17d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_17e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_1866: Unknown result type (might be due to invalid IL or missing references)
			//IL_186b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1873: Unknown result type (might be due to invalid IL or missing references)
			//IL_18f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_18fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_1906: Unknown result type (might be due to invalid IL or missing references)
			//IL_19e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_19eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_19f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a5c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a61: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a69: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c21: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c26: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c2e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c91: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c96: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c9e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e13: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e18: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e20: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f38: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f3d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f45: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fcf: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fd4: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fdc: Unknown result type (might be due to invalid IL or missing references)
			//IL_205d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2062: Unknown result type (might be due to invalid IL or missing references)
			//IL_206a: Unknown result type (might be due to invalid IL or missing references)
			//IL_21eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_21f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_21f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_22e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_22eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_22f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_246c: Unknown result type (might be due to invalid IL or missing references)
			//IL_2471: Unknown result type (might be due to invalid IL or missing references)
			//IL_2479: Unknown result type (might be due to invalid IL or missing references)
			//IL_24da: Unknown result type (might be due to invalid IL or missing references)
			//IL_24df: Unknown result type (might be due to invalid IL or missing references)
			//IL_24e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_2608: Unknown result type (might be due to invalid IL or missing references)
			//IL_260d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2615: Unknown result type (might be due to invalid IL or missing references)
			//IL_2702: Unknown result type (might be due to invalid IL or missing references)
			//IL_2707: Unknown result type (might be due to invalid IL or missing references)
			//IL_270f: Unknown result type (might be due to invalid IL or missing references)
			//IL_27d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_27d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_27dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_285c: Unknown result type (might be due to invalid IL or missing references)
			//IL_2861: Unknown result type (might be due to invalid IL or missing references)
			//IL_2869: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_05af: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_098c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0991: Unknown result type (might be due to invalid IL or missing references)
			//IL_0995: Unknown result type (might be due to invalid IL or missing references)
			//IL_099a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1095: Unknown result type (might be due to invalid IL or missing references)
			//IL_109a: Unknown result type (might be due to invalid IL or missing references)
			//IL_109e: Unknown result type (might be due to invalid IL or missing references)
			//IL_10a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_1607: Unknown result type (might be due to invalid IL or missing references)
			//IL_160c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1610: Unknown result type (might be due to invalid IL or missing references)
			//IL_1615: Unknown result type (might be due to invalid IL or missing references)
			//IL_18ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_18bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_18c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_18c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c52: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c57: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c5b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c60: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f56: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f5b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f5d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f60: Invalid comparison between Unknown and I4
			//IL_201e: Unknown result type (might be due to invalid IL or missing references)
			//IL_2023: Unknown result type (might be due to invalid IL or missing references)
			//IL_2027: Unknown result type (might be due to invalid IL or missing references)
			//IL_202c: Unknown result type (might be due to invalid IL or missing references)
			//IL_249b: Unknown result type (might be due to invalid IL or missing references)
			//IL_24a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_24a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_24a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_26c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_26c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_26cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_26d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_281d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2822: Unknown result type (might be due to invalid IL or missing references)
			//IL_2826: Unknown result type (might be due to invalid IL or missing references)
			//IL_282b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_091d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0922: Unknown result type (might be due to invalid IL or missing references)
			//IL_0926: Unknown result type (might be due to invalid IL or missing references)
			//IL_092b: Unknown result type (might be due to invalid IL or missing references)
			//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_09b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d41: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d46: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d4a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d4f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e91: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e96: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e9a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e9f: Unknown result type (might be due to invalid IL or missing references)
			//IL_11c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_11c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_11cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_11d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_1027: Unknown result type (might be due to invalid IL or missing references)
			//IL_102c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1030: Unknown result type (might be due to invalid IL or missing references)
			//IL_1035: Unknown result type (might be due to invalid IL or missing references)
			//IL_10b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_10bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_138a: Unknown result type (might be due to invalid IL or missing references)
			//IL_138f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1393: Unknown result type (might be due to invalid IL or missing references)
			//IL_1398: Unknown result type (might be due to invalid IL or missing references)
			//IL_162b: Unknown result type (might be due to invalid IL or missing references)
			//IL_162d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1827: Unknown result type (might be due to invalid IL or missing references)
			//IL_182c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1830: Unknown result type (might be due to invalid IL or missing references)
			//IL_1835: Unknown result type (might be due to invalid IL or missing references)
			//IL_18de: Unknown result type (might be due to invalid IL or missing references)
			//IL_18e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a1d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a22: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a26: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a2b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c76: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c78: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f90: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f95: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f99: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f9e: Unknown result type (might be due to invalid IL or missing references)
			//IL_2042: Unknown result type (might be due to invalid IL or missing references)
			//IL_2044: Unknown result type (might be due to invalid IL or missing references)
			//IL_242d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2432: Unknown result type (might be due to invalid IL or missing references)
			//IL_2436: Unknown result type (might be due to invalid IL or missing references)
			//IL_243b: Unknown result type (might be due to invalid IL or missing references)
			//IL_24bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_24c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_26e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_26e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_2841: Unknown result type (might be due to invalid IL or missing references)
			//IL_2843: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_0543: Unknown result type (might be due to invalid IL or missing references)
			//IL_0548: Unknown result type (might be due to invalid IL or missing references)
			//IL_054c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0551: Unknown result type (might be due to invalid IL or missing references)
			//IL_0941: Unknown result type (might be due to invalid IL or missing references)
			//IL_0943: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d65: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d67: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eb5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eb7: Unknown result type (might be due to invalid IL or missing references)
			//IL_11e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_11ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_104b: Unknown result type (might be due to invalid IL or missing references)
			//IL_104d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1314: Unknown result type (might be due to invalid IL or missing references)
			//IL_1319: Unknown result type (might be due to invalid IL or missing references)
			//IL_131d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1322: Unknown result type (might be due to invalid IL or missing references)
			//IL_13ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_13b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_1794: Unknown result type (might be due to invalid IL or missing references)
			//IL_1799: Unknown result type (might be due to invalid IL or missing references)
			//IL_179d: Unknown result type (might be due to invalid IL or missing references)
			//IL_17a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_184b: Unknown result type (might be due to invalid IL or missing references)
			//IL_184d: Unknown result type (might be due to invalid IL or missing references)
			//IL_19a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_19ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_19b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_19b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a41: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a43: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fb4: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fb6: Unknown result type (might be due to invalid IL or missing references)
			//IL_25c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_25ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_25d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_25d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_2451: Unknown result type (might be due to invalid IL or missing references)
			//IL_2453: Unknown result type (might be due to invalid IL or missing references)
			//IL_2791: Unknown result type (might be due to invalid IL or missing references)
			//IL_2796: Unknown result type (might be due to invalid IL or missing references)
			//IL_279a: Unknown result type (might be due to invalid IL or missing references)
			//IL_279f: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0443: Unknown result type (might be due to invalid IL or missing references)
			//IL_0448: Unknown result type (might be due to invalid IL or missing references)
			//IL_044c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0451: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_0377: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0566: Unknown result type (might be due to invalid IL or missing references)
			//IL_0568: Unknown result type (might be due to invalid IL or missing references)
			//IL_1338: Unknown result type (might be due to invalid IL or missing references)
			//IL_133a: Unknown result type (might be due to invalid IL or missing references)
			//IL_17b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_17ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_19cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_19cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dd4: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dd9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ddd: Unknown result type (might be due to invalid IL or missing references)
			//IL_1de2: Unknown result type (might be due to invalid IL or missing references)
			//IL_22a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_22ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_22b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_22b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_25ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_25ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_27b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_27b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_025e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0466: Unknown result type (might be due to invalid IL or missing references)
			//IL_0468: Unknown result type (might be due to invalid IL or missing references)
			//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0beb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bf4: Unknown result type (might be due to invalid IL or missing references)
			//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_1df8: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dfa: Unknown result type (might be due to invalid IL or missing references)
			//IL_22cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_22cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c0a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c0c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1597: Unknown result type (might be due to invalid IL or missing references)
			//IL_159c: Unknown result type (might be due to invalid IL or missing references)
			//IL_15a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_15a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_1ef9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1efe: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f02: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f07: Unknown result type (might be due to invalid IL or missing references)
			//IL_21ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_21b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_21b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_21ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_15bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_15bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f1d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f1f: Unknown result type (might be due to invalid IL or missing references)
			//IL_21d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_21d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_1be2: Unknown result type (might be due to invalid IL or missing references)
			//IL_1be7: Unknown result type (might be due to invalid IL or missing references)
			//IL_1beb: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bf0: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c06: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c08: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatch hotPatch = _003C_003E4__this;
			try
			{
				UniTask val4;
				Awaiter val;
				Awaiter<EKuroShaderReadinessState> val3;
				Awaiter<bool> val2;
				APlayerController playerController;
				HotPatchLog data;
				HotPatchLog data2;
				HotPatchLog data3;
				HotPatchLog data4;
				HotPatchLog data5;
				bool flag;
				bool result;
				HotPatchLog data7;
				bool result2;
				HotPatchLog data12;
				HotPatchLog hotPatchLog;
				HotPatchLogResult hotPatchLogResult;
				bool isSeparateVideo;
				HotPatchLog data13;
				HotPatchLog data14;
				TArray<string> val5;
				bool flag3;
				HotPatchLog data15;
				HotPatchLog data16;
				HotPatchLog data17;
				UrlPrefixDownload downloader;
				UpdateReportEvent reportEvent;
				UpdateUiEvent uiEvent;
				List<ResPackageInfo> list;
				ResPackageInfo shaderInfo;
				List<ResPackageInfo> allLanguageInfos;
				List<ResPackageInfo>.Enumerator enumerator;
				EKuroShaderReadinessState result3;
				bool iosAuditFirstDownloadTip;
				bool iosAuditFirstDownloadTipWithSkip;
				string item;
				LauncherLog instance3;
				_003C_003Ey__InlineArray4<(string, object)> buffer3;
				HotPatchLog data19;
				UrlPrefixDownload downloader2;
				UpdateReportEvent reportEvent2;
				UpdateUiEvent uiEvent2;
				List<ResPackageInfo> resPackageInfos;
				Dictionary<string, bool> value3;
				switch (num)
				{
				default:
					_003C_003E8__1 = new _003C_003Ec__DisplayClass10_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					UKismetSystemLibrary.ControlScreensaver(false);
					LauncherLog.Instance.Info("热更开始", default(ReadOnlySpan<(string, object)>));
					hotPatch.State = EHotPatchState.Checking;
					_003CneedHotPatch_003E5__2 = UKuroLauncherLibrary.NeedHotPatch();
					LauncherLog.Instance.Info("包的构建类型是否需要执行热更流程", ("needHotPatch", (object)_003CneedHotPatch_003E5__2));
					hotPatch.ProcessPendingTierClear();
					HotFixManager.ApplyTierChangeHandler = (ETier oldTier, ETier newTier) =>
					{
						_003C_003E8__1._003C_003E4__this.ApplyTierChange(oldTier, newTier);
					};
					_003C_003E8__1.hotFixViewManager = new HotFixManager();
					val4 = _003C_003E8__1.hotFixViewManager.Init(worldContext);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_01c9;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c9;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0295;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_031a;
				case 3:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03ac;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0413;
				case 5:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_049d;
				case 6:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_051a;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_059d;
				case 8:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0609;
				case 9:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0903;
				case 10:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0978;
				case 11:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_09e7;
				case 12:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0c41;
				case 13:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0d9c;
				case 14:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0eec;
				case 15:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1082;
				case 16:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_10f0;
				case 17:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_121f;
				case 18:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_136f;
				case 19:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_13e5;
				case 20:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_15f2;
				case 21:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1662;
				case 22:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_17ef;
				case 23:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1882;
				case 24:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1915;
				case 25:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1a02;
				case 26:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1a78;
				case 27:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1c3d;
				case 28:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1cad;
				case 29:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1e2f;
				case 30:
					val3 = _003C_003Eu__3;
					_003C_003Eu__3 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1f54;
				case 31:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1feb;
				case 32:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_2079;
				case 33:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_2207;
				case 34:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_2302;
				case 35:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_2488;
				case 36:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_24f6;
				case 37:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_2624;
				case 38:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_271e;
				case 39:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_27ec;
				case 40:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_2488:
					val.GetResult();
					val4 = _003C_003E8__1.hotFixViewManager.WaitFrame();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 36);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_24f6;
					IL_01c9:
					val.GetResult();
					playerController = UGameplayStatics.GetPlayerController(worldContext, 0);
					if (playerController != null)
					{
						playerController.bShowMouseCursor = true;
					}
					if (CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
					{
						_003CfailedRetry_003E5__3 = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eb__1_003Ed))] (object? obj2, Func<UniTask<IDoResult>> doFunc) =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0039: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eb__1_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
							obj._003C_003E4__this = _003C_003E8__1;
							obj.doFunc = doFunc;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eb__1_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						};
					}
					else
					{
						_003CfailedRetry_003E5__3 = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eb__2_003Ed))] (object? obj2, Func<UniTask<IDoResult>> doFunc) =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0039: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eb__2_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
							obj._003C_003E4__this = _003C_003E8__1;
							obj.doFunc = doFunc;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eb__2_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						};
					}
					val4 = ProcedureUtil.whetherRepeatDoOnFailedAsync(requestBaseData, _003CfailedRetry_003E5__3);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0295;
					IL_27ec:
					val.GetResult();
					data = new HotPatchLog
					{
						s_step_id = "launcher_hp_close_view"
					};
					HotPatchLogReport.Instance.Report(data);
					val4 = _003C_003E8__1.hotFixViewManager.CloseHotFix();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 40);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_0903:
					if (val2.GetResult())
					{
						val4 = hotPatch.CheckGLDriver(_003C_003E8__1.hotFixViewManager);
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 10);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_0978;
					}
					goto end_IL_000e;
					IL_0978:
					val.GetResult();
					val4 = hotPatch.ShowCompileShadersProgress(_003C_003E8__1.hotFixViewManager);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 11);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_09e7;
					IL_2302:
					if (val2.GetResult())
					{
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("CurAppVer", UKuroLauncherLibrary.GetAppVersion());
						buffer[1] = ("LatestAppVer", RemoteInfo.Instance.NewConfig.LauncherPackageVersion);
						instance.Info("需要更新app", buffer);
						Dictionary<string, bool> value = new Dictionary<string, bool> { { "NeedUpdateApp", true } };
						_003CcheckAppVersionLog_003E5__9.s_step_result = LauncherJson.Stringify(value);
						HotPatchLogReport.Instance.Report(_003CcheckAppVersionLog_003E5__9);
						HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
						_003Cend_ret_003E5__6.success = false;
						_003Cend_ret_003E5__6.info = "app need update";
						_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
						HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckFail, new Dictionary<string, string> { ["eventParams"] = "check_app_version_failed" }));
						val4 = PackageUpdateController.Instance.TryOpenPackageUpdateTipsView(_003C_003E8__1.hotFixViewManager);
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 35);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_2488;
					}
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadStart, new Dictionary<string, string> { ["eventParams"] = "mount_pak" }));
					data2 = new HotPatchLog
					{
						s_step_id = "launcher_hp_mount_resource"
					};
					HotPatchLogReport.Instance.Report(data2);
					_003CresourceDiff_003E5__14.MountFiles();
					if (VideoResUpdate.Instance.GetIsSeparateVideo())
					{
						VideoResUpdate.Instance.MountPaks();
					}
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadEnd, new Dictionary<string, string> { ["eventParams"] = "mount_pak" }));
					data3 = new HotPatchLog
					{
						s_step_id = "launcher_hp_procedure_complete"
					};
					HotPatchLogReport.Instance.Report(data3);
					HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("update_check_passed", "success"));
					val2 = _003ChotPatchProcedure_003E5__8.Complete().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 37);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_2624;
					IL_1a78:
					val2.GetResult();
					goto IL_1a80;
					IL_09e7:
					val.GetResult();
					_003C_003E8__1.hotFixViewManager.Destroy();
					hotPatch.OnHotPatchFinish(updated: false, null);
					goto end_IL_000e;
					IL_0295:
					val.GetResult();
					if (PlatformSdkManagerNew.Instance.IfNeedPlatformSdkConfig)
					{
						val4 = ProcedureUtil.whetherRepeatDoOnFailedAsync(requestPlatformBaseData, _003CfailedRetry_003E5__3);
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_031a;
					}
					goto IL_0321;
					IL_1feb:
					val.GetResult();
					data4 = new HotPatchLog
					{
						s_step_id = "launcher_hp_compile_shader_n"
					};
					HotPatchLogReport.Instance.Report(data4);
					val4 = hotPatch.ShowCompileShadersProgress(_003C_003E8__1.hotFixViewManager);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 32);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_2079;
					IL_2624:
					val2.GetResult();
					HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchEnd, "Completed");
					LauncherLog.Instance.Info("热更流程执行完毕，开始进入游戏场景", default(ReadOnlySpan<(string, object)>));
					HotPatchLogReport.Instance.ReportLogin(3, "update_success");
					_003Cend_ret_003E5__6.success = true;
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					data5 = new HotPatchLog
					{
						s_step_id = "launcher_hp_check_driver"
					};
					HotPatchLogReport.Instance.Report(data5);
					val4 = hotPatch.CheckGLDriver(_003C_003E8__1.hotFixViewManager);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 38);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_271e;
					IL_031a:
					val.GetResult();
					goto IL_0321;
					IL_0321:
					flag = PlatformSdkManagerNew.Instance.Initialize(worldContext);
					if (!flag)
					{
						if (CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
						{
							goto IL_0435;
						}
						val2 = showFailedDialogFunc().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_049d;
					}
					goto IL_04b5;
					IL_1cad:
					result = val2.GetResult();
					ResourceDiffUpdaterManager.Instance.ReportInitialResDownloadState(result);
					if (result)
					{
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadEnd, new Dictionary<string, string> { ["eventParams"] = "update_voice" }));
						HotPatchLog data6 = new HotPatchLog
						{
							s_step_id = "launcher_hp_pre_complete"
						};
						HotPatchLogReport.Instance.Report(data6);
						if ((UnrealScriptStructProxy)(object)HotFixManager.LoginData != (UnrealScriptStructProxy)null)
						{
							HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("update_finish", "success", "update_finish", HotFixManager.LoginData.Uid));
						}
						else
						{
							HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("update_finish", "success"));
						}
						val4 = NearbyQuitGate.ParkIfPending();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 29);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_1e2f;
					}
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadFail, new Dictionary<string, string> { ["eventParams"] = "update_voice_update_resource_fail" }));
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "update game resources failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					goto end_IL_000e;
					IL_0435:
					if (!flag)
					{
						val2 = showFailedDialogFunc().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_03ac;
					}
					goto IL_04b5;
					IL_20b1:
					HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchEnd, "RestartRequired");
					data7 = new HotPatchLog
					{
						s_step_id = "need_restart_app_to_complete_update"
					};
					HotPatchLogReport.Instance.Report(data7);
					_003Cend_ret_003E5__6.success = true;
					_003Cend_ret_003E5__6.info = "need restart app to complete update";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					if (!CloudGameManagerLauncher.Instance.IsPreLaunch)
					{
						_003CbIsWinAutoRestartPlatform_003E5__16 = hotPatch.IsWinAutoRestartPlatform();
						ERestartTipType eRestartTipType = ((!_003CneedRestart_003E5__15 || !_003CresourceDiff_003E5__14.IsHotFixOrNot()) ? ERestartTipType.RepairFilesComplete : ERestartTipType.HotFixComplete);
						EHotFixTextId eHotFixTextId = EHotFixTextId.HotFixQuit;
						if (_003CbIsWinAutoRestartPlatform_003E5__16)
						{
							eRestartTipType = ((eRestartTipType == ERestartTipType.HotFixComplete) ? ERestartTipType.HotFixCompleteWin : ERestartTipType.RepairFilesCompleteWin);
							eHotFixTextId = EHotFixTextId.ConfirmText;
						}
						val2 = _003C_003E8__1.hotFixViewManager.ShowDialog(false, "HotFixTipsTitle", eRestartTipType.ToEnumString(), null, null, eHotFixTextId.ToString()).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 33);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_2207;
					}
					AppUtil.QuitGame("ProcessLine");
					goto end_IL_000e;
					IL_1a02:
					val2.GetResult();
					if (VideoResUpdate.Instance.GetIsSeparateVideo())
					{
						val2 = PakKeyUpdate.Instance.CheckVideoPakKey(null, null).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 26);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_1a78;
					}
					goto IL_1a80;
					IL_03ac:
					val2.GetResult();
					val4 = HotPatchInputManager.Instance.WaitAnyKeyPress();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0413;
					IL_136f:
					val2.GetResult();
					if (VideoResUpdate.Instance.GetIsSeparateVideo())
					{
						val2 = PakKeyUpdate.Instance.CheckVideoPakKey(null, null).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 19);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_13e5;
					}
					goto IL_13ed;
					IL_0413:
					val.GetResult();
					PlatformSdkManagerNew.Instance.UnInitialize();
					flag = PlatformSdkManagerNew.Instance.Initialize(worldContext);
					goto IL_0435;
					IL_13e5:
					val2.GetResult();
					goto IL_13ed;
					IL_13ed:
					LanguageUpdateManager.Instance.Init(hotPatch.WorldContext);
					if (RemoteInfo.Instance.IsResourceQualityTierEnabled() && RemoteInfo.Instance.ActiveTier == ETier.None)
					{
						RemoteInfo.Instance.ActiveTier = LauncherDeviceTierLib.GetHighestSupportTier();
						LauncherLog.Instance.Info("跳过热更, 未定档自动取最高支持档位", ("tier", (object)RemoteInfo.Instance.ActiveTier));
					}
					HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchEnd, _003CneedBackToGame_003E5__7 ? "BackToGame" : "IosAuditSkip");
					_003C_003E8__1.hotFixViewManager.Destroy();
					hotPatch.OnHotPatchFinish(updated: false, null);
					goto end_IL_000e;
					IL_049d:
					if (val2.GetResult())
					{
						AppUtil.QuitGame("ProcessLine");
					}
					goto end_IL_000e;
					IL_1c3d:
					val.GetResult();
					val2 = _003ChotPatchProcedure_003E5__8.UpdateResource(bUseBgDownload: true, _003CresourceDiff_003E5__14, bIsLauncher: false).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 28);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_1cad;
					IL_04b5:
					val2 = _003C_003E8__1.hotFixViewManager.ShowPrivacyProtocolView().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_051a;
					IL_0c41:
					if (val2.GetResult())
					{
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckEnd, new Dictionary<string, string> { ["eventParams"] = "update_start" }));
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckStart, new Dictionary<string, string> { ["eventParams"] = "update_remote" }));
						hotPatch.State = EHotPatchState.Downloading;
						HotPatchLog data8 = new HotPatchLog
						{
							s_step_id = "launcher_hp_get_remote_ver_config"
						};
						HotPatchLogReport.Instance.Report(data8);
						val2 = _003ChotPatchProcedure_003E5__8.GetRemoteVersionConfig().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 13);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_0d9c;
					}
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "get local app version failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckFail, new Dictionary<string, string> { ["eventParams"] = "update_start_failed" }));
					goto end_IL_000e;
					IL_051a:
					result2 = val2.GetResult();
					if (result2)
					{
						goto IL_062a;
					}
					if (CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
					{
						goto IL_0612;
					}
					AppUtil.QuitGame("ProcessLine");
					goto end_IL_000e;
					IL_1662:
					if (val2.GetResult())
					{
						HotPatchLog data9 = new HotPatchLog
						{
							s_step_id = "launcher_hp_mount_launcher"
						};
						HotPatchLogReport.Instance.Report(data9);
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadEnd, new Dictionary<string, string> { ["eventParams"] = "update_launcher" }));
						HotPatchLog data10 = new HotPatchLog
						{
							s_step_id = "launcher_hp_wether_reboot_launcher"
						};
						HotPatchLogReport.Instance.Report(data10);
						_003ClauncherNeedRestart_003E5__12 = _003ClauncherDiff_003E5__10.NeedReboot();
						if (_003ClauncherNeedRestart_003E5__12)
						{
							LauncherLog.Instance.Info("热更器有更新需要重启，延迟到资源热更完成后统一重启！", default(ReadOnlySpan<(string, object)>));
						}
						val2 = hotPatch.CheckIosDeviceSupport(_003CappPlatform_003E5__4, _003C_003E8__1.hotFixViewManager).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 22);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_17ef;
					}
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "update launcher failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadFail, new Dictionary<string, string> { ["eventParams"] = "update_launcher_updateResource_failed" }));
					goto end_IL_000e;
					IL_0612:
					if (!result2)
					{
						val4 = HotPatchInputManager.Instance.WaitAnyKeyPress();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 7);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_059d;
					}
					goto IL_062a;
					IL_17ef:
					if (val2.GetResult())
					{
						HotPatchLog data11 = new HotPatchLog
						{
							s_step_id = "log_sdk_login"
						};
						HotPatchLogReport.Instance.Report(data11);
						val4 = _003C_003E8__1.hotFixViewManager.ShowEmptyInfo();
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 23);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_1882;
					}
					goto end_IL_000e;
					IL_0d9c:
					if (val2.GetResult())
					{
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckEnd, new Dictionary<string, string> { ["eventParams"] = "update_remote" }));
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckStart, new Dictionary<string, string> { ["eventParams"] = "check_app_version" }));
						_003CcheckAppVersionLog_003E5__9 = new HotPatchLog();
						_003CcheckAppVersionLog_003E5__9.s_step_id = "check_app_version";
						val2 = _003ChotPatchProcedure_003E5__8.IsAppVersionChange().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 14);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_0eec;
					}
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "get remmote version config failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckFail, new Dictionary<string, string> { ["eventParams"] = "update_remote_failed" }));
					goto end_IL_000e;
					IL_059d:
					val.GetResult();
					val2 = _003C_003E8__1.hotFixViewManager.ShowPrivacyProtocolView().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_0609;
					IL_24f6:
					val.GetResult();
					goto end_IL_000e;
					IL_0609:
					result2 = val2.GetResult();
					goto IL_0612;
					IL_2079:
					val.GetResult();
					goto IL_20b1;
					IL_062a:
					ThinkDataLaunchReporter.Instance.InitializeInstance();
					LauncherLogUploadHelper.InitLogUpload();
					AppLinks.Instance.Init();
					LauncherAudio.Instance.InitIosAuditPackage();
					_003CappPlatform_003E5__4 = KuroApplication.IniPlatformNameIncludeEditor();
					HotPatchLogReport.Instance.ReportLogin(3, "update_start");
					HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchStart);
					data12 = new HotPatchLog
					{
						s_step_id = "start_hot_patch"
					};
					HotPatchLogReport.Instance.Report(data12);
					_003CendLog_003E5__5 = new HotPatchLog();
					_003Cend_ret_003E5__6 = new HotPatchLogResult
					{
						success = true
					};
					_003CendLog_003E5__5.s_step_id = "end_hot_patch";
					hotPatchLog = new HotPatchLog();
					_003CneedBackToGame_003E5__7 = UKuroVariableFunctionLibrary.HasStringValue("back_to_game");
					hotPatchLog.s_step_id = "need_hot_patch_logic";
					hotPatchLogResult = new HotPatchLogResult
					{
						success = true
					};
					hotPatchLogResult.info = new Dictionary<string, bool>
					{
						{ "NeedHotPatch", _003CneedHotPatch_003E5__2 },
						{ "NeedBackToGame", _003CneedBackToGame_003E5__7 }
					};
					if (!_003CneedHotPatch_003E5__2)
					{
						hotPatchLogResult.success = false;
						hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
						HotPatchLogReport.Instance.Report(hotPatchLog);
						_003Cend_ret_003E5__6.info = hotPatchLogResult.info;
						_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
						HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
						HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchEnd, "HotPatchDisabled");
						LauncherLog.Instance.Info("应用配置了不需要执行热更流程，直接进入游戏", ("NeedHotPatch", (object)_003CneedHotPatch_003E5__2));
						if (RemoteInfo.Instance.IsResourceQualityTierEnabled())
						{
							ETier activeTier = LauncherDeviceTierLib.GetActiveTier();
							bool flag2 = activeTier == ETier.None;
							RemoteInfo.Instance.ActiveTier = (flag2 ? LauncherDeviceTierLib.GetHighestSupportTier() : activeTier);
							LauncherLog instance2 = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							buffer2[0] = ("tier", (LauncherDeviceTierLib.TierToLabel(RemoteInfo.Instance.ActiveTier) != "") ? LauncherDeviceTierLib.TierToLabel(RemoteInfo.Instance.ActiveTier) : "None");
							buffer2[1] = ("source", flag2 ? "最高支持档位" : "启动参数或本地记录");
							instance2.Info("非热更包初始化资源档位", buffer2);
						}
						LanguageUpdateManager.Instance.Init(hotPatch.WorldContext);
						val2 = hotPatch.CheckIosDeviceSupport(_003CappPlatform_003E5__4, _003C_003E8__1.hotFixViewManager, noHotPatchProcedure: true).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 9);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_0903;
					}
					hotPatchLog.s_step_result = LauncherJson.Stringify(hotPatchLogResult);
					HotPatchLogReport.Instance.Report(hotPatchLog);
					isSeparateVideo = UKuroLauncherLibrary.IsSeparateVideo();
					_003ChotPatchProcedure_003E5__8 = null;
					if (_003CappPlatform_003E5__4 == "Android")
					{
						_003ChotPatchProcedure_003E5__8 = new AndroidDiffPatchProcedure(hotPatch.PathModule, _003C_003E8__1.hotFixViewManager);
						VideoResUpdate.Instance.Init(hotPatch.PathModule, isSeparateVideo, !UKuroStaticLibrary.DirectoryExists(hotPatch.PathModule.GetPatchSaveDir()));
					}
					else if (_003CappPlatform_003E5__4 == "OpenHarmony")
					{
						_003ChotPatchProcedure_003E5__8 = new OpenHarmonyDiffPatchProcedure(hotPatch.PathModule, _003C_003E8__1.hotFixViewManager);
						VideoResUpdate.Instance.Init(hotPatch.PathModule, isSeparateVideo, !UKuroStaticLibrary.DirectoryExists(hotPatch.PathModule.GetPatchSaveDir()));
					}
					else if (_003CappPlatform_003E5__4 == "IOS")
					{
						_003ChotPatchProcedure_003E5__8 = new IosDiffPatchProcedure(hotPatch.PathModule, _003C_003E8__1.hotFixViewManager);
						VideoResUpdate.Instance.Init(hotPatch.PathModule, isSeparateVideo, !UKuroStaticLibrary.DirectoryExists(hotPatch.PathModule.GetPatchSaveDir()));
					}
					else
					{
						_003ChotPatchProcedure_003E5__8 = new OthersDiffPatchProcedure(hotPatch.PathModule, _003C_003E8__1.hotFixViewManager);
						VideoResUpdate.Instance.Init(hotPatch.PathModule, isSeparateVideo, !UKuroStaticLibrary.DirectoryExists(hotPatch.PathModule.GetPatchSaveDir()));
					}
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckStart, new Dictionary<string, string> { ["eventParams"] = "update_start" }));
					data13 = new HotPatchLog
					{
						s_step_id = "launcher_hp_pre_start"
					};
					HotPatchLogReport.Instance.Report(data13);
					HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("update_start", "success"));
					val2 = _003ChotPatchProcedure_003E5__8.Start().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 12);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_0c41;
					IL_1e2f:
					val.GetResult();
					_003ChotPatchProcedure_003E5__8.PreComplete();
					data14 = new HotPatchLog
					{
						s_step_id = "launcher_hp_wether_restart_app"
					};
					HotPatchLogReport.Instance.Report(data14);
					_003CneedRestart_003E5__15 = _003CresourceDiff_003E5__14.NeedReboot() | _003ClauncherNeedRestart_003E5__12;
					val5 = new TArray<string>();
					UKuroLauncherLibrary.GetMountedPaks(ref val5);
					if (val5 != null && _003CresourceDiff_003E5__14.HasMountedRestartRequiredPak18(val5))
					{
						_003CneedRestart_003E5__15 = true;
					}
					flag3 = UKuroLauncherLibrary.IsStartupMountSuccess();
					if ((_003CneedRestart_003E5__15 | _003CbRepairLangMountFile_003E5__13) || !flag3)
					{
						if (_003CenableShaderEarlyCompile_003E5__11 && _003C_003E8__1.shaderCoordinator != null && _003C_003E8__1.shaderCoordinator.IsRegistered)
						{
							val3 = hotPatch.WaitForEarlyCompileHandoff(_003C_003E8__1.hotFixViewManager).GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 30);
								_003C_003Eu__3 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EKuroShaderReadinessState>, _003CProcessLineDiff_003Ed__10>(ref val3, ref this);
								return;
							}
							goto IL_1f54;
						}
						goto IL_20b1;
					}
					val2 = _003ChotPatchProcedure_003E5__8.IsPostUpdateAppVersionChange().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 34);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_2302;
					IL_1882:
					val.GetResult();
					_003C_003E8__1.hotFixViewManager.RefreshViewLoginStateBeforeLogin();
					LauncherServer.Instance.PingAllRegion();
					val4 = HotFixManager.SdkLogin(_003C_003E8__1.hotFixViewManager.RefreshViewLoginStateOnLoginSuccess);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 24);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_1915;
					IL_1082:
					val.GetResult();
					val4 = _003C_003E8__1.hotFixViewManager.WaitFrame();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 16);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_10f0;
					IL_15f2:
					val.GetResult();
					val2 = _003ChotPatchProcedure_003E5__8.UpdateResource(bUseBgDownload: false, _003ClauncherDiff_003E5__10, bIsLauncher: true).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 21);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_1662;
					IL_2207:
					if (val2.GetResult())
					{
						if (_003CappPlatform_003E5__4 == "Windows")
						{
							if (_003CbIsWinAutoRestartPlatform_003E5__16)
							{
								UKuroLauncherLibrary.CreateRestartFile();
							}
							AppUtil.QuitGame("ProcessLine");
						}
						else if (_003CappPlatform_003E5__4 == "IOS" || _003CappPlatform_003E5__4 == "Mac" || _003CappPlatform_003E5__4 == "OpenHarmony" || _003CappPlatform_003E5__4 == "WinGDK")
						{
							AppUtil.QuitGame("ProcessLine");
						}
						else
						{
							UKuroLauncherLibrary.RestartApplication("@echo off\nset /a \"pid=%~1\"\nset \"exe_path=%~2\"\n:waitloop\ntasklist | findstr /C:\" %pid% \" >nul\nif errorlevel 1 (\n\tgoto launch\n) else (\n\ttaskkill /pid %pid% /f >nul\n\ttimeout /t 1 /nobreak >nul\n\tgoto waitloop\n)\n:launch\nstart \"\" \"%exe_path%\"\nexit 0");
						}
					}
					goto end_IL_000e;
					IL_271e:
					val.GetResult();
					if (_003CappPlatform_003E5__4 == "Android" || _003CappPlatform_003E5__4 == "IOS" || _003CappPlatform_003E5__4 == "OpenHarmony")
					{
						UKuroLauncherLibrary.ReloadShaderLibrary();
					}
					data15 = new HotPatchLog
					{
						s_step_id = "launcher_hp_compile_shader"
					};
					HotPatchLogReport.Instance.Report(data15);
					val4 = hotPatch.ShowCompileShadersProgress(_003C_003E8__1.hotFixViewManager, _003CenableShaderEarlyCompile_003E5__11);
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 39);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_27ec;
					IL_1915:
					val.GetResult();
					LauncherLog.Instance.Info("HotFix阶段-完成登录", default(ReadOnlySpan<(string, object)>));
					if ((UnrealScriptStructProxy)(object)HotFixManager.LoginData != (UnrealScriptStructProxy)null)
					{
						HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("pre_login_initial", "success", "pre_login_initial", HotFixManager.LoginData.Uid));
					}
					else
					{
						HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("pre_login_initial", "fail"));
					}
					data16 = new HotPatchLog
					{
						s_step_id = "launcher_hp_pak_key_update"
					};
					HotPatchLogReport.Instance.Report(data16);
					val2 = PakKeyUpdate.Instance.CheckPakKey(null, null).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 25);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_1a02;
					IL_10f0:
					val.GetResult();
					goto end_IL_000e;
					IL_1a80:
					LanguageUpdateManager.Instance.Init(hotPatch.WorldContext);
					data17 = new HotPatchLog
					{
						s_step_id = "launcher_hp_update_resource"
					};
					HotPatchLogReport.Instance.Report(data17);
					downloader = new UrlPrefixDownload();
					reportEvent = new UpdateReportEvent("resource");
					uiEvent = new UpdateUiEvent(_003C_003E8__1.hotFixViewManager, "resource");
					list = new List<ResPackageInfo>();
					shaderInfo = ResPackageInfo.ShaderInfo;
					if (shaderInfo != null)
					{
						list.Add(shaderInfo);
					}
					list.Add(ResPackageInfo.ResourceInfo);
					allLanguageInfos = ResPackageInfo.GetAllLanguageInfos();
					_003CbRepairLangMountFile_003E5__13 = false;
					enumerator = allLanguageInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.SkipLangUpdateButMountFileModify())
							{
								_003CbRepairLangMountFile_003E5__13 = true;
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
					list.AddRange(allLanguageInfos);
					_003CresourceDiff_003E5__14 = new DiffUpdate(list, downloader, uiEvent, reportEvent);
					_003CresourceDiff_003E5__14.AddSpaceNotEnoughHandler((long needSize, long freeSize, bool isRetry) =>
					{
						ResourceDiffUpdaterManager.Instance.ReportResDownloadDeviceStorageState(needSize, freeSize, isRetry);
					});
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadStart, new Dictionary<string, string> { ["eventParams"] = "update_voice" }));
					_003ChotPatchProcedure_003E5__8.RegistryExtraPack = [AsyncStateMachine(typeof(_003C_003Ec._003C_003CProcessLineDiff_003Eb__10_8_003Ed))] (DiffUpdate diffUpdate, HotFixManager viewMgr) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec._003C_003CProcessLineDiff_003Eb__10_8_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj.diffUpdate = diffUpdate;
						obj.viewMgr = viewMgr;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CProcessLineDiff_003Eb__10_8_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					};
					val4 = NearbyQuitGate.ParkIfPending();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 27);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_1c3d;
					IL_1f54:
					result3 = val3.GetResult();
					if ((int)result3 == 6)
					{
						HotPatchLog data18 = new HotPatchLog
						{
							s_step_id = "launcher_hp_check_driver_n"
						};
						HotPatchLogReport.Instance.Report(data18);
						val4 = hotPatch.CheckGLDriver(_003C_003E8__1.hotFixViewManager);
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 31);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_1feb;
					}
					LauncherLog.Instance.Warn("提前预编译未成功接管，跳过重启前着色器编译，直接弹窗重启", ("state", (object)((object)result3/*cast due to constrained. prefix*/).ToString()));
					goto IL_20b1;
					IL_121f:
					val.GetResult();
					iosAuditFirstDownloadTip = BaseConfigController.Instance.GetIosAuditFirstDownloadTip();
					iosAuditFirstDownloadTipWithSkip = BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip();
					item = KuroApplication.IniPlatformName();
					instance3 = LauncherLog.Instance;
					buffer3 = default;
					buffer3[0] = ("needBackToGame", _003CneedBackToGame_003E5__7);
					buffer3[1] = ("iosAuditFirstDownloadTip", iosAuditFirstDownloadTip);
					buffer3[2] = ("iosAuditFirstDownloadTipWithSkip", iosAuditFirstDownloadTipWithSkip);
					buffer3[3] = ("platformName", item);
					instance3.Info("[iOS母包] [BackToGame] [ProcessLineDiff] 是否跳过热更", buffer3);
					if (_003CneedBackToGame_003E5__7 | iosAuditFirstDownloadTipWithSkip)
					{
						if (_003CneedBackToGame_003E5__7)
						{
							LauncherLog.Instance.Info("跳过热更时取 pak 数据.", default(ReadOnlySpan<(string, object)>));
							val2 = PakKeyUpdate.Instance.CheckPakKey(null, null).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 18);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
								return;
							}
							goto IL_136f;
						}
						goto IL_13ed;
					}
					_003C_003E8__1.hotFixViewManager.TryShowNoticeBtn();
					data19 = new HotPatchLog
					{
						s_step_id = "launcher_hp_update_launcher"
					};
					HotPatchLogReport.Instance.Report(data19);
					downloader2 = new UrlPrefixDownload();
					reportEvent2 = new UpdateReportEvent("launcher");
					uiEvent2 = new UpdateUiEvent(_003C_003E8__1.hotFixViewManager, "launcher");
					resPackageInfos = new List<ResPackageInfo> { ResPackageInfo.LauncherInfo };
					_003ClauncherDiff_003E5__10 = new DiffUpdate(resPackageInfos, downloader2, uiEvent2, reportEvent2);
					_003CenableShaderEarlyCompile_003E5__11 = BaseConfigController.Instance.IsShaderEarlyCompileEnabled() && (_003CappPlatform_003E5__4 == "Android" || _003CappPlatform_003E5__4 == "IOS");
					UKuroShaderReadinessLibrary.SetEarlyCompileEnabled(_003CenableShaderEarlyCompile_003E5__11);
					_003C_003E8__1.shaderCoordinator = (_003CenableShaderEarlyCompile_003E5__11 ? new ShaderReadinessCoordinator() : null);
					_003ChotPatchProcedure_003E5__8.OnAfterAnalyzeRequireFiles = (DiffUpdate update, bool isLauncher) =>
					{
						//IL_003c: Unknown result type (might be due to invalid IL or missing references)
						//IL_0032: Unknown result type (might be due to invalid IL or missing references)
						_003C_003E8__1.shaderCoordinator?.AddAnalyzedTargets(update);
						if (!isLauncher && _003C_003E8__1.shaderCoordinator != null)
						{
							_003C_003E8__1.shaderCoordinator.RegisterOnce(UKuroLauncherLibrary.GetAppVersion());
							UniTaskExtensions.Forget(HotPatchLogReport.Instance.ReportEarlyShaderCompileStart());
						}
						return UniTask.CompletedTask;
					};
					val4 = NearbyQuitGate.ParkIfPending();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 20);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_15f2;
					IL_0eec:
					if (val2.GetResult())
					{
						HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchEnd, "AppUpdateRequired");
						LauncherLog instance4 = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
						buffer4[0] = ("CurAppVer", UKuroLauncherLibrary.GetAppVersion());
						buffer4[1] = ("LatestAppVer", RemoteInfo.Instance.NewConfig.PackageVersion);
						instance4.Info("需要更新app", buffer4);
						Dictionary<string, bool> value2 = new Dictionary<string, bool> { { "NeedUpdateApp", true } };
						_003CcheckAppVersionLog_003E5__9.s_step_result = LauncherJson.Stringify(value2);
						HotPatchLogReport.Instance.Report(_003CcheckAppVersionLog_003E5__9);
						HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
						_003Cend_ret_003E5__6.success = false;
						_003Cend_ret_003E5__6.info = "app need update";
						_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
						HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckFail, new Dictionary<string, string> { ["eventParams"] = "check_app_version_failed" }));
						val4 = PackageUpdateController.Instance.TryOpenPackageUpdateTipsView(_003C_003E8__1.hotFixViewManager);
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 15);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_1082;
					}
					value3 = new Dictionary<string, bool> { { "NeedUpdateApp", false } };
					_003CcheckAppVersionLog_003E5__9.s_step_result = LauncherJson.Stringify(value3);
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckEnd, new Dictionary<string, string> { ["eventParams"] = "check_app_version" }));
					_003CcheckAppVersionLog_003E5__9.s_step_result = LauncherJson.Stringify(value3);
					HotPatchLogReport.Instance.Report(_003CcheckAppVersionLog_003E5__9);
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadStart, new Dictionary<string, string> { ["eventParams"] = "update_launcher" }));
					ResPackageInfo.Init(hotPatch.PathModule);
					PakKeyUpdate.Instance.Init(hotPatch.PathModule);
					VideoResUpdate.Instance.SetViewMgr(_003C_003E8__1.hotFixViewManager);
					val4 = ResourceDiffUpdaterManager.Instance.Init();
					val = val4.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 17);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_121f;
				}
				val.GetResult();
				HotPatchLog data20 = new HotPatchLog
				{
					s_step_id = "launcher_hp_call_finish"
				};
				HotPatchLogReport.Instance.Report(data20);
				bool flag4 = _003ClauncherDiff_003E5__10.HadDiskChange || _003CresourceDiff_003E5__14.HadDiskChange || _003ChotPatchProcedure_003E5__8.HadOldResCleaned;
				LauncherLog instance5 = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer5 = default;
				buffer5[0] = ("launcherDiff.HadDiskChange", _003ClauncherDiff_003E5__10.HadDiskChange);
				buffer5[1] = ("resourceDiff.HadDiskChange", _003CresourceDiff_003E5__14.HadDiskChange);
				buffer5[2] = ("HadOldResCleaned", _003ChotPatchProcedure_003E5__8.HadOldResCleaned);
				buffer5[3] = ("hasAnyDiskChange", flag4);
				instance5.Info("[ExitCode] final summary", buffer5);
				hotPatch.OnHotPatchFinish(updated: true, _003ChotPatchProcedure_003E5__8, flag4);
				HotPatchLog data21 = new HotPatchLog
				{
					s_step_id = "launcher_hp_all_complete"
				};
				HotPatchLogReport.Instance.Report(data21);
				if ((UnrealScriptStructProxy)(object)HotFixManager.LoginData != (UnrealScriptStructProxy)null)
				{
					HotPatchLoginReport.ReportGameLoadComplete(HotPatchLoginReport.CreateHotPatchLog("game_load_complete", "success", "game_load_complete", HotFixManager.LoginData.Uid));
				}
				PreDownloadManager.Get();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CfailedRetry_003E5__3 = null;
				_003CappPlatform_003E5__4 = null;
				_003CendLog_003E5__5 = null;
				_003Cend_ret_003E5__6 = null;
				_003ChotPatchProcedure_003E5__8 = null;
				_003CcheckAppVersionLog_003E5__9 = null;
				_003ClauncherDiff_003E5__10 = null;
				_003CresourceDiff_003E5__14 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CfailedRetry_003E5__3 = null;
			_003CappPlatform_003E5__4 = null;
			_003CendLog_003E5__5 = null;
			_003Cend_ret_003E5__6 = null;
			_003ChotPatchProcedure_003E5__8 = null;
			_003CcheckAppVersionLog_003E5__9 = null;
			_003ClauncherDiff_003E5__10 = null;
			_003CresourceDiff_003E5__14 = null;
			_003C_003Et__builder.SetResult();
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eg__requestBaseData_007C3_003Ed))]
			UniTask<IDoResult> requestBaseData()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eg__requestBaseData_007C3_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eg__requestBaseData_007C3_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eg__requestPlatformBaseData_007C4_003Ed))]
			UniTask<IDoResult> requestPlatformBaseData()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eg__requestPlatformBaseData_007C4_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IDoResult>.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eg__requestPlatformBaseData_007C4_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}
			[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eg__showFailedDialogFunc_007C5_003Ed))]
			UniTask<bool> showFailedDialogFunc()
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eg__showFailedDialogFunc_007C5_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
				obj._003C_003E4__this = this;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003CProcessLineDiff_003Eg__showFailedDialogFunc_007C5_003Ed>(ref obj);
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
	private struct _003CShowCompileShadersProgress_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool waitForEarlyCompile;

		public HotPatch _003C_003E4__this;

		public HotFixManager view;

		private int _003Cremain_003E5__2;

		private int _003Ctotal_003E5__3;

		private Awaiter<EKuroShaderReadinessState> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_0299: Unknown result type (might be due to invalid IL or missing references)
			//IL_042a: Unknown result type (might be due to invalid IL or missing references)
			//IL_042f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0437: Unknown result type (might be due to invalid IL or missing references)
			//IL_0493: Unknown result type (might be due to invalid IL or missing references)
			//IL_0498: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_052a: Unknown result type (might be due to invalid IL or missing references)
			//IL_052f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0537: Unknown result type (might be due to invalid IL or missing references)
			//IL_058f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0594: Unknown result type (might be due to invalid IL or missing references)
			//IL_059c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_0455: Unknown result type (might be due to invalid IL or missing references)
			//IL_045a: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0463: Unknown result type (might be due to invalid IL or missing references)
			//IL_0554: Unknown result type (might be due to invalid IL or missing references)
			//IL_0559: Unknown result type (might be due to invalid IL or missing references)
			//IL_055d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0562: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0478: Unknown result type (might be due to invalid IL or missing references)
			//IL_047a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0577: Unknown result type (might be due to invalid IL or missing references)
			//IL_0579: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_050f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0511: Unknown result type (might be due to invalid IL or missing references)
			//IL_0271: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatch hotPatch = _003C_003E4__this;
			try
			{
				Awaiter<EKuroShaderReadinessState> val2;
				Awaiter val;
				UniTask val3;
				switch (num)
				{
				default:
					if (waitForEarlyCompile)
					{
						val2 = hotPatch.WaitForEarlyCompileHandoff(view).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EKuroShaderReadinessState>, _003CShowCompileShadersProgress_003Ed__15>(ref val2, ref this);
							return;
						}
						goto IL_0095;
					}
					goto IL_009d;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02a8;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0446;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04af;
				case 4:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0546;
				case 5:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0446:
					val.GetResult();
					val3 = view.WaitFrame(15);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_04af;
					IL_0546:
					val.GetResult();
					val3 = view.WaitFrame();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__15>(ref val, ref this);
						return;
					}
					break;
					IL_0095:
					val2.GetResult();
					goto IL_009d;
					IL_009d:
					UKuroLauncherLibrary.ResumeCompileShader();
					_003Cremain_003E5__2 = UKuroLauncherLibrary.GetRemainPrecompileShaders();
					if (_003Cremain_003E5__2 <= 0)
					{
						LauncherLog.Instance.Info("precompile shaders remain <= 0", ("remain", (object)_003Cremain_003E5__2));
					}
					else
					{
						_003Ctotal_003E5__3 = UKuroLauncherLibrary.GetTotalPrecompileShaders();
						if (_003Ctotal_003E5__3 >= _003Cremain_003E5__2)
						{
							string text = LauncherJson.Stringify(new Dictionary<string, object>
							{
								{ "remain", _003Cremain_003E5__2 },
								{ "total", _003Ctotal_003E5__3 }
							});
							HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.ShaderCompileStart, text);
							HotPatchLog data = new HotPatchLog
							{
								s_step_id = "start_show_precompile_shader",
								s_step_result = text
							};
							HotPatchLogReport.Instance.Report(data);
							view.ShowInfo(true, null);
							LauncherLog instance = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("remain", _003Cremain_003E5__2);
							buffer[1] = ("total", _003Ctotal_003E5__3);
							instance.Info("begin show precompile shaders progress.", buffer);
							val3 = view.WaitFrame(15);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__15>(ref val, ref this);
								return;
							}
							goto IL_02a8;
						}
						LauncherLog instance2 = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("remain", _003Cremain_003E5__2);
						buffer2[1] = ("total", _003Ctotal_003E5__3);
						instance2.Error("precompile shaders total < remain.", buffer2);
					}
					goto end_IL_000e;
					IL_02a8:
					val.GetResult();
					UKuroLauncherLibrary.SetPrecompileShaderBatchMode(2);
					goto IL_04c1;
					IL_04c1:
					if (_003Cremain_003E5__2 > 0)
					{
						if (_003Cremain_003E5__2 > _003Ctotal_003E5__3)
						{
							int totalPrecompileShaders = UKuroLauncherLibrary.GetTotalPrecompileShaders();
							_003Ctotal_003E5__3 = ((totalPrecompileShaders >= _003Cremain_003E5__2) ? totalPrecompileShaders : _003Cremain_003E5__2);
						}
						float num2 = (float)(_003Ctotal_003E5__3 - _003Cremain_003E5__2) * 1f / (float)_003Ctotal_003E5__3;
						string text2 = $"{num2 * 100f:F0}%";
						LauncherLog instance3 = LauncherLog.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
						buffer3[0] = ("remain", _003Cremain_003E5__2);
						buffer3[1] = ("total", _003Ctotal_003E5__3);
						buffer3[2] = ("rate", num2);
						buffer3[3] = ("percent", text2);
						instance3.Debug("precompile shaders progress.", buffer3);
						val3 = view.UpdateProgress(true, num2, "CompilingShader", text2);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_0446;
					}
					val3 = view.UpdateProgress(true, 1f, "CompilingShader", "100%");
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0546;
					IL_04af:
					val.GetResult();
					_003Cremain_003E5__2 = UKuroLauncherLibrary.GetRemainPrecompileShaders();
					goto IL_04c1;
				}
				val.GetResult();
				HotPatchLog data2 = new HotPatchLog
				{
					s_step_id = "end_show_precompile_shader"
				};
				HotPatchLogReport.Instance.Report(data2);
				HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.ShaderCompileEnd);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CWaitForEarlyCompileHandoff_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EKuroShaderReadinessState> _003C_003Et__builder;

		public HotFixManager view;

		private DateTime _003ChandoffStart_003E5__2;

		private bool _003ChandoffWarningLogged_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Invalid comparison between Unknown and I4
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EKuroShaderReadinessState result;
			try
			{
				if (num != 0)
				{
					_003ChandoffStart_003E5__2 = DateTime.UtcNow;
					_003ChandoffWarningLogged_003E5__3 = false;
					goto IL_001f;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0134;
				IL_0134:
				val.GetResult();
				goto IL_001f;
				IL_001f:
				EKuroShaderReadinessState state = UKuroShaderReadinessLibrary.GetState();
				if (state - 2 <= 3)
				{
					double totalSeconds = (DateTime.UtcNow - _003ChandoffStart_003E5__2).TotalSeconds;
					if (!_003ChandoffWarningLogged_003E5__3 && totalSeconds >= 15.0)
					{
						_003ChandoffWarningLogged_003E5__3 = true;
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("state", ((object)state/*cast due to constrained. prefix*/).ToString());
						buffer[1] = ("waitedSeconds", totalSeconds);
						instance.Warn("Shader 提前编译交接等待较久，继续等待", buffer);
					}
					UniTask val2 = view.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForEarlyCompileHandoff_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0134;
				}
				result = state;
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
	public static Action? OnClearPatch;

	private UObject? WorldContext;

	private BP_MainGameInstance_C? GameInstance;

	protected EHotPatchState State;

	private readonly AppPathMisc PathModule = new AppPathMisc();

	public readonly HotFixSceneManager HotFixSceneManager = new HotFixSceneManager();

	private readonly HotFixGameSettingManager HotFixGameSettingManager = new HotFixGameSettingManager();

	private const string PendingClearTierDirsKey = "PendingClearTierDirs";

	private static HotPatch? _instance;

	public static HotPatch Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new HotPatch();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Start(UObject worldContext, UGameInstance gameInstance)
	{
		UKuroRenderingRuntimeBPPluginBPLibrary.SetSceneRenderingState(worldContext, true);
		UKismetSystemLibrary.ExecuteConsoleCommand(worldContext, "r.fog 1", (APlayerController)null);
		WorldContext = worldContext;
		GameInstance = gameInstance as BP_MainGameInstance_C;
		LauncherLog.Instance.Info("初始化Push", default(ReadOnlySpan<(string, object)>));
		CSharpScript.Launcher.HotPatchPushSdk.HotPatchPushSdk.StartPush();
		LauncherLog.Instance.Info("结束Push", default(ReadOnlySpan<(string, object)>));
		CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.Init();
		LauncherAudio.Instance.Init();
		HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("device_startup", "success"));
		HotFixSceneManager.SetupScene(worldContext);
		HotFixGameSettingManager.ApplyGameSettings();
		LauncherLog.Instance.Info("播放启动进入镜头(睁开眼睛)", default(ReadOnlySpan<(string, object)>));
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame())
		{
			LauncherLog.Instance.Info("CloudGame HotPatchEnterGame", default(ReadOnlySpan<(string, object)>));
			UKuroCloudGameWrapper.SendDataToPipeBinary("HotPatchEnterGame");
		}
		HotFixSceneManager.PlayStartLaunchSeq();
		HotFixSceneManager.PlayBlackSeq(() =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			ProcessLineDiff(worldContext);
		});
	}

	public void StartLogin()
	{
		GameInstance.MountGamePak();
		UCSharpBlueprintFunctionLibrary.LoadDeferredRuntimeAssemblies();
		LauncherLog.Instance.Info("Game Pak mounted, preloading Blueprint Types.", default(ReadOnlySpan<(string, object)>));
		UKuroLauncherLibrary.ReloadShaderLibrary();
		UKuroLauncherLibrary.PreloadRequiredBp();
		if (!UKuroStaticLibrary.IsEditor((UObject)(object)GameInstance))
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)UObjectGlobals.GetWorld((UObject)(object)GameInstance), "DisableAllScreenMessages", (APlayerController)null);
		}
		AActor.SetKuroNetMode((EKuroNetMode)1);
		LauncherLog.Instance.Info("Launch success, ready to call main. Byebye launcher.", default(ReadOnlySpan<(string, object)>));
		BaseConfigController.Instance.LoadConfigVersion();
		BaseConfigController.Instance.LoadPatchBuildInfo(isReload: true);
		UWwiseExternalSourceStatics.InitExternalSourceConfigs();
		UPuertsBlueprintLibrary.SetEnableBlueprintBind(true);
		UCSharpBlueprintFunctionLibrary.CSharpDoMain((UGameInstance)(object)GameInstance);
	}

	private void OnHotPatchFinish(bool updated, IDiffPatchProcedure? procedure, bool? hasDiskChange = null)
	{
		UKismetSystemLibrary.ControlScreensaver(true);
		State = EHotPatchState.Finish;
		LauncherLog.Instance.Info("热更完成", default(ReadOnlySpan<(string, object)>));
		HotFixSceneManager.Destroy();
		if (updated && procedure != null && procedure is OpenHarmonyDiffPatchProcedure)
		{
			(procedure as OpenHarmonyDiffPatchProcedure).CleanupPresetResources();
		}
		if (CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGameRunningHotPatch())
		{
			AppUtil.QuitGameOnPatchSuccess("HotPatchFinish", hasDiskChange ?? updated);
		}
		else
		{
			StartLogin();
		}
	}

	[AsyncStateMachine(typeof(_003CProcessLineDiff_003Ed__10))]
	public UniTask ProcessLineDiff(UObject worldContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CProcessLineDiff_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.worldContext = worldContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CProcessLineDiff_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private int GetGLDriverVersion(int derfaultVersion, bool onlyAdreno)
	{
		string rHIDeviceName = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIDeviceName();
		if (onlyAdreno && !rHIDeviceName.Contains("Adreno"))
		{
			return derfaultVersion;
		}
		string rHIDriverVersion = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIDriverVersion();
		string[] array = rHIDriverVersion.Split(new string[1] { "V@" }, StringSplitOptions.None);
		string input = "";
		if (array.Length > 1)
		{
			input = array[1];
		}
		int num = derfaultVersion;
		MatchCollection matchCollection = Regex.Matches(input, "\\d+");
		if (matchCollection.Count > 0)
		{
			num = int.Parse(matchCollection[0].Value);
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("DriverVersion", rHIDriverVersion);
		buffer[1] = ("glVersion", num);
		instance.Info("", buffer);
		return num;
	}

	[AsyncStateMachine(typeof(_003CCheckIosDeviceSupport_003Ed__12))]
	private UniTask<bool> CheckIosDeviceSupport(string platform, HotFixManager view, bool noHotPatchProcedure = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckIosDeviceSupport_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.platform = platform;
		obj.view = view;
		obj.noHotPatchProcedure = noHotPatchProcedure;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckIosDeviceSupport_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCheckGLDriver_003Ed__13))]
	private UniTask CheckGLDriver(HotFixManager view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckGLDriver_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckGLDriver_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForEarlyCompileHandoff_003Ed__14))]
	private UniTask<EKuroShaderReadinessState> WaitForEarlyCompileHandoff(HotFixManager view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForEarlyCompileHandoff_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EKuroShaderReadinessState>.Create();
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForEarlyCompileHandoff_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowCompileShadersProgress_003Ed__15))]
	private UniTask ShowCompileShadersProgress(HotFixManager view, bool waitForEarlyCompile = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCompileShadersProgress_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.view = view;
		obj.waitForEarlyCompile = waitForEarlyCompile;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCompileShadersProgress_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearPatch()
	{
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		LauncherLog.Instance.Info("开始清理补丁！", default(ReadOnlySpan<(string, object)>));
		HotPatchLog hotPatchLog = new HotPatchLog();
		hotPatchLog.s_step_id = "clear_patch_resources";
		HotPatchLogReport.Instance.Report(hotPatchLog);
		PatchTaskRecord.ClearAll();
		ResPackageInfo.LauncherInfo.ClearRecord();
		ResPackageInfo.ShaderInfo?.ClearRecord();
		ResPackageInfo.ResourceInfo.ClearRecord();
		foreach (ResPackageInfo allLanguageInfo in ResPackageInfo.GetAllLanguageInfos())
		{
			allLanguageInfo.ClearRecord();
		}
		foreach (KeyValuePair<string, ResPackageInfo> item2 in ResPackageInfo.OptionalDownLoadInfo)
		{
			item2.Value.ClearRecord();
		}
		LauncherLog.Instance.Info("清理全量包,精简包选择记录", default(ReadOnlySpan<(string, object)>));
		LauncherPackageStateLib.ClearSavedPackageTypes();
		foreach (ResPackageInfo allTierableBaseInfo in ResPackageInfo.GetAllTierableBaseInfos())
		{
			foreach (ResPackageInfo allTierPackageInfo in allTierableBaseInfo.GetAllTierPackageInfos())
			{
				allTierPackageInfo.ClearRecord();
			}
		}
		LauncherLog.Instance.Info("清理资源档位选择记录", default(ReadOnlySpan<(string, object)>));
		LauncherStorageLib.Instance.DeleteDeviceSaved(ELauncherStorageDeviceKey.ResourceQualityTier);
		LauncherStorageLib.Instance.DeleteDeviceSaved(ELauncherStorageDeviceKey.TargetResourceQualityTier);
		LauncherStorageLib.Instance.DeleteDeviceSavedString("PendingClearTierDirs");
		HotPatchLog hotPatchLog2 = new HotPatchLog();
		hotPatchLog2.s_step_id = "clear_patch_check";
		List<string> list = new List<string>();
		Enumerator<string> enumerator4 = UKuroStaticLibrary.GetFilesRecursive(UKuroLauncherLibrary.GameSavedDir() + "Resources/" + UKuroLauncherLibrary.GetAppVersion(), "*", true, false).GetEnumerator();
		try
		{
			while (enumerator4.MoveNext())
			{
				string current = enumerator4.Current;
				list.Add(current);
			}
		}
		finally
		{
			((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
		}
		string text = (hotPatchLog2.s_step_result = LauncherJson.Stringify(list));
		HotPatchLogReport.Instance.Report(hotPatchLog2);
		string item = null;
		if (UKuroLauncherLibrary.Encrypt(text, ref item))
		{
			LauncherLog.Instance.Info("clear patch!", ("ret", (object)item));
		}
		else
		{
			LauncherLog.Instance.Info("clear patch!", ("ret", (object)text));
		}
		bool flag = UKuroLauncherLibrary.ShouldDestroyCSharpEnvOnClearPatch();
		bool flag2 = IsWinAutoRestartPlatform();
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("destroyCSharpEnv", flag);
		buffer[1] = ("winAutoRestart", flag2);
		instance.Info("清补丁后重启方式", buffer);
		if (flag & flag2)
		{
			UKuroLauncherLibrary.CreateRestartFile();
		}
		RestartToBootstrap(notifyClearPatch: true);
	}

	private bool IsWinAutoRestartPlatform()
	{
		if (KuroApplication.IniPlatformNameIncludeEditor() != "Windows")
		{
			return false;
		}
		string channelId = CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.GetChannelId();
		bool flag = channelId == 172.ToString() || channelId == 170.ToString();
		if (!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame())
		{
			return !flag;
		}
		return false;
	}

	private void RestartToBootstrap(bool notifyClearPatch, bool bClearAll = true)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		LauncherProcedure.Destroy();
		UKuroSqliteLibrary.CloseAllConnections();
		UKuroPrepareStatementLib.CloseAllConnection();
		UKuroGameBudgetBlueprintDefine.Clear();
		if (notifyClearPatch)
		{
			OnClearPatch?.Invoke();
		}
		CSharpScript.Launcher.Ui.HotFix.HotFixSceneManager.StopHotPatchBgm();
		if (bClearAll)
		{
			UKuroLauncherLibrary.WillClearPatchPaks();
		}
		UGameplayStatics.OpenLevel(WorldContext, new FName("/Game/Aki/Map/Launch/Bootstrap"), true, "");
	}

	private void ProcessPendingTierClear()
	{
		string deviceSavedString = LauncherStorageLib.Instance.GetDeviceSavedString("PendingClearTierDirs", "");
		if (string.IsNullOrEmpty(deviceSavedString))
		{
			return;
		}
		try
		{
			List<string> list = LauncherJson.Parse<List<string>>(deviceSavedString);
			if (list != null)
			{
				List<string> list2 = new List<string>();
				foreach (string item in list)
				{
					if (UBlueprintPathsLibrary.DirectoryExists(item))
					{
						LauncherLog.Instance.Info("补删旧档位目录", ("dir", (object)item));
						UKuroLauncherLibrary.DeleteDirectory(item);
						if (UBlueprintPathsLibrary.DirectoryExists(item))
						{
							list2.Add(item);
						}
					}
				}
				if (list2.Count > 0)
				{
					LauncherLog.Instance.Warn("部分旧档位目录未能删除，保留记录待下次重试", ("count", (object)list2.Count));
					LauncherStorageLib.Instance.SetDeviceSavedString("PendingClearTierDirs", LauncherJson.Stringify(list2));
					return;
				}
			}
		}
		catch (Exception)
		{
			LauncherLog.Instance.Error("解析待补删旧档目录记录失败", ("record", (object)deviceSavedString));
		}
		LauncherStorageLib.Instance.DeleteDeviceSavedString("PendingClearTierDirs");
	}

	public void ApplyTierChange(ETier oldTier, ETier newTier)
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("old", oldTier);
		buffer[1] = ("new", newTier);
		instance.Info("开始切换资源档位", buffer);
		HotPatchLog hotPatchLog = new HotPatchLog();
		hotPatchLog.s_step_id = "apply_tier_change";
		HotPatchLogReport.Instance.Report(hotPatchLog);
		List<string> list = new List<string>();
		foreach (ResPackageInfo allTierableBaseInfo in ResPackageInfo.GetAllTierableBaseInfos())
		{
			ResPackageInfo tierPackageInfo = allTierableBaseInfo.GetTierPackageInfo(newTier);
			foreach (ResPackageInfo allTierPackageInfo in allTierableBaseInfo.GetAllTierPackageInfos())
			{
				if (allTierPackageInfo != tierPackageInfo)
				{
					allTierPackageInfo.ClearRecord();
					list.AddRange(allTierPackageInfo.DeleteTierLocalFiles());
				}
			}
		}
		ETier[] array = new ETier[3]
		{
			ETier.SD,
			ETier.HD,
			ETier.UHD
		};
		foreach (ETier eTier in array)
		{
			if (eTier != newTier)
			{
				list.Add(VideoResUpdate.Instance.DeleteTierVideoDir(eTier));
			}
		}
		if (list.Count > 0)
		{
			LauncherStorageLib.Instance.SetDeviceSavedString("PendingClearTierDirs", LauncherJson.Stringify(list));
		}
		if (oldTier != newTier)
		{
			ResetPreDownloadForTierChange();
		}
		LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.ResourceQualityTier, newTier);
		LauncherStorageLib.Instance.DeleteDeviceSaved(ELauncherStorageDeviceKey.TargetResourceQualityTier);
		RestartToBootstrap(notifyClearPatch: false, bClearAll: false);
	}

	private void ResetPreDownloadForTierChange()
	{
		if (!string.IsNullOrEmpty(LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadRecord, "")))
		{
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadRecord, "");
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadState, "1");
			LauncherLog.Instance.Info("切档已重置预下载完成标记，预下载将重新可用", default(ReadOnlySpan<(string, object)>));
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		HotPatch? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static HotPatch()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
