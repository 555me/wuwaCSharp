using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using AkiClient.Game.Aki.Core;
using CSharpScript.Launcher.BaseConfig;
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
using UnrealEngine.Extension;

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

		private void MoveNext()
		{
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0399: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0400: Unknown result type (might be due to invalid IL or missing references)
			//IL_047d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0482: Unknown result type (might be due to invalid IL or missing references)
			//IL_048a: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0507: Unknown result type (might be due to invalid IL or missing references)
			//IL_057d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0582: Unknown result type (might be due to invalid IL or missing references)
			//IL_058a: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_08f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0958: Unknown result type (might be due to invalid IL or missing references)
			//IL_095d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0965: Unknown result type (might be due to invalid IL or missing references)
			//IL_09c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_09d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c21: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c26: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c2e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d7c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d89: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ecc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ed1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ed9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1062: Unknown result type (might be due to invalid IL or missing references)
			//IL_1067: Unknown result type (might be due to invalid IL or missing references)
			//IL_106f: Unknown result type (might be due to invalid IL or missing references)
			//IL_10d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_10d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_10dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_11ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_1204: Unknown result type (might be due to invalid IL or missing references)
			//IL_120c: Unknown result type (might be due to invalid IL or missing references)
			//IL_134f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1354: Unknown result type (might be due to invalid IL or missing references)
			//IL_135c: Unknown result type (might be due to invalid IL or missing references)
			//IL_13c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_13ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_13d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_15d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_15d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_15df: Unknown result type (might be due to invalid IL or missing references)
			//IL_1642: Unknown result type (might be due to invalid IL or missing references)
			//IL_1647: Unknown result type (might be due to invalid IL or missing references)
			//IL_164f: Unknown result type (might be due to invalid IL or missing references)
			//IL_17cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_17d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_17dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_1862: Unknown result type (might be due to invalid IL or missing references)
			//IL_1867: Unknown result type (might be due to invalid IL or missing references)
			//IL_186f: Unknown result type (might be due to invalid IL or missing references)
			//IL_18f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_18fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_1902: Unknown result type (might be due to invalid IL or missing references)
			//IL_19e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_19e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_19ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a58: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a5d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a65: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c1d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c22: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c2a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c8d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c92: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c9a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e0f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e14: Unknown result type (might be due to invalid IL or missing references)
			//IL_1e1c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f4d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f52: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f5a: Unknown result type (might be due to invalid IL or missing references)
			//IL_201b: Unknown result type (might be due to invalid IL or missing references)
			//IL_2020: Unknown result type (might be due to invalid IL or missing references)
			//IL_2028: Unknown result type (might be due to invalid IL or missing references)
			//IL_2178: Unknown result type (might be due to invalid IL or missing references)
			//IL_217d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2185: Unknown result type (might be due to invalid IL or missing references)
			//IL_225e: Unknown result type (might be due to invalid IL or missing references)
			//IL_2263: Unknown result type (might be due to invalid IL or missing references)
			//IL_226b: Unknown result type (might be due to invalid IL or missing references)
			//IL_23e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_23e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_23f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_2452: Unknown result type (might be due to invalid IL or missing references)
			//IL_2457: Unknown result type (might be due to invalid IL or missing references)
			//IL_245f: Unknown result type (might be due to invalid IL or missing references)
			//IL_2580: Unknown result type (might be due to invalid IL or missing references)
			//IL_2585: Unknown result type (might be due to invalid IL or missing references)
			//IL_258d: Unknown result type (might be due to invalid IL or missing references)
			//IL_267a: Unknown result type (might be due to invalid IL or missing references)
			//IL_267f: Unknown result type (might be due to invalid IL or missing references)
			//IL_2687: Unknown result type (might be due to invalid IL or missing references)
			//IL_2748: Unknown result type (might be due to invalid IL or missing references)
			//IL_274d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2755: Unknown result type (might be due to invalid IL or missing references)
			//IL_27d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_27d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_27e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0988: Unknown result type (might be due to invalid IL or missing references)
			//IL_098d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0991: Unknown result type (might be due to invalid IL or missing references)
			//IL_0996: Unknown result type (might be due to invalid IL or missing references)
			//IL_1091: Unknown result type (might be due to invalid IL or missing references)
			//IL_1096: Unknown result type (might be due to invalid IL or missing references)
			//IL_109a: Unknown result type (might be due to invalid IL or missing references)
			//IL_109f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1603: Unknown result type (might be due to invalid IL or missing references)
			//IL_1608: Unknown result type (might be due to invalid IL or missing references)
			//IL_160c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1611: Unknown result type (might be due to invalid IL or missing references)
			//IL_18b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_18bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_18bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_18c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c4e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c53: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c57: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c5c: Unknown result type (might be due to invalid IL or missing references)
			//IL_2413: Unknown result type (might be due to invalid IL or missing references)
			//IL_2418: Unknown result type (might be due to invalid IL or missing references)
			//IL_241c: Unknown result type (might be due to invalid IL or missing references)
			//IL_2421: Unknown result type (might be due to invalid IL or missing references)
			//IL_263b: Unknown result type (might be due to invalid IL or missing references)
			//IL_2640: Unknown result type (might be due to invalid IL or missing references)
			//IL_2644: Unknown result type (might be due to invalid IL or missing references)
			//IL_2649: Unknown result type (might be due to invalid IL or missing references)
			//IL_2795: Unknown result type (might be due to invalid IL or missing references)
			//IL_279a: Unknown result type (might be due to invalid IL or missing references)
			//IL_279e: Unknown result type (might be due to invalid IL or missing references)
			//IL_27a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03da: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0919: Unknown result type (might be due to invalid IL or missing references)
			//IL_091e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0922: Unknown result type (might be due to invalid IL or missing references)
			//IL_0927: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d3d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d42: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d46: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d4b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e8d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e92: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e96: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e9b: Unknown result type (might be due to invalid IL or missing references)
			//IL_11c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_11c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_11c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_11ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_1023: Unknown result type (might be due to invalid IL or missing references)
			//IL_1028: Unknown result type (might be due to invalid IL or missing references)
			//IL_102c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1031: Unknown result type (might be due to invalid IL or missing references)
			//IL_10b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_10b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_1386: Unknown result type (might be due to invalid IL or missing references)
			//IL_138b: Unknown result type (might be due to invalid IL or missing references)
			//IL_138f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1394: Unknown result type (might be due to invalid IL or missing references)
			//IL_1627: Unknown result type (might be due to invalid IL or missing references)
			//IL_1629: Unknown result type (might be due to invalid IL or missing references)
			//IL_1823: Unknown result type (might be due to invalid IL or missing references)
			//IL_1828: Unknown result type (might be due to invalid IL or missing references)
			//IL_182c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1831: Unknown result type (might be due to invalid IL or missing references)
			//IL_18da: Unknown result type (might be due to invalid IL or missing references)
			//IL_18dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a19: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a1e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a22: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a27: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c72: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c74: Unknown result type (might be due to invalid IL or missing references)
			//IL_23a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_23aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_23ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_23b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_2437: Unknown result type (might be due to invalid IL or missing references)
			//IL_2439: Unknown result type (might be due to invalid IL or missing references)
			//IL_265f: Unknown result type (might be due to invalid IL or missing references)
			//IL_2661: Unknown result type (might be due to invalid IL or missing references)
			//IL_27b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_27bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_034e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0357: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_053f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0544: Unknown result type (might be due to invalid IL or missing references)
			//IL_0548: Unknown result type (might be due to invalid IL or missing references)
			//IL_054d: Unknown result type (might be due to invalid IL or missing references)
			//IL_093d: Unknown result type (might be due to invalid IL or missing references)
			//IL_093f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d61: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d63: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eb1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eb3: Unknown result type (might be due to invalid IL or missing references)
			//IL_11e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_11e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_1047: Unknown result type (might be due to invalid IL or missing references)
			//IL_1049: Unknown result type (might be due to invalid IL or missing references)
			//IL_1310: Unknown result type (might be due to invalid IL or missing references)
			//IL_1315: Unknown result type (might be due to invalid IL or missing references)
			//IL_1319: Unknown result type (might be due to invalid IL or missing references)
			//IL_131e: Unknown result type (might be due to invalid IL or missing references)
			//IL_13aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_13ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_1790: Unknown result type (might be due to invalid IL or missing references)
			//IL_1795: Unknown result type (might be due to invalid IL or missing references)
			//IL_1799: Unknown result type (might be due to invalid IL or missing references)
			//IL_179e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1847: Unknown result type (might be due to invalid IL or missing references)
			//IL_1849: Unknown result type (might be due to invalid IL or missing references)
			//IL_19a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_19a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_19ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_19b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a3d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1a3f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f0e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f13: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f17: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f1c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fdc: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fe1: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fe5: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fea: Unknown result type (might be due to invalid IL or missing references)
			//IL_2541: Unknown result type (might be due to invalid IL or missing references)
			//IL_2546: Unknown result type (might be due to invalid IL or missing references)
			//IL_254a: Unknown result type (might be due to invalid IL or missing references)
			//IL_254f: Unknown result type (might be due to invalid IL or missing references)
			//IL_23c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_23cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_2709: Unknown result type (might be due to invalid IL or missing references)
			//IL_270e: Unknown result type (might be due to invalid IL or missing references)
			//IL_2712: Unknown result type (might be due to invalid IL or missing references)
			//IL_2717: Unknown result type (might be due to invalid IL or missing references)
			//IL_0237: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_04df: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_043f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0444: Unknown result type (might be due to invalid IL or missing references)
			//IL_0448: Unknown result type (might be due to invalid IL or missing references)
			//IL_044d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0371: Unknown result type (might be due to invalid IL or missing references)
			//IL_0373: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0562: Unknown result type (might be due to invalid IL or missing references)
			//IL_0564: Unknown result type (might be due to invalid IL or missing references)
			//IL_1334: Unknown result type (might be due to invalid IL or missing references)
			//IL_1336: Unknown result type (might be due to invalid IL or missing references)
			//IL_17b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_17b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_19c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_19c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dd0: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dd5: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dd9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1dde: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f32: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f34: Unknown result type (might be due to invalid IL or missing references)
			//IL_221f: Unknown result type (might be due to invalid IL or missing references)
			//IL_2224: Unknown result type (might be due to invalid IL or missing references)
			//IL_2228: Unknown result type (might be due to invalid IL or missing references)
			//IL_222d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2000: Unknown result type (might be due to invalid IL or missing references)
			//IL_2002: Unknown result type (might be due to invalid IL or missing references)
			//IL_2565: Unknown result type (might be due to invalid IL or missing references)
			//IL_2567: Unknown result type (might be due to invalid IL or missing references)
			//IL_272d: Unknown result type (might be due to invalid IL or missing references)
			//IL_272f: Unknown result type (might be due to invalid IL or missing references)
			//IL_025a: Unknown result type (might be due to invalid IL or missing references)
			//IL_025c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0462: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0beb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bf0: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_08ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_1df4: Unknown result type (might be due to invalid IL or missing references)
			//IL_1df6: Unknown result type (might be due to invalid IL or missing references)
			//IL_2243: Unknown result type (might be due to invalid IL or missing references)
			//IL_2245: Unknown result type (might be due to invalid IL or missing references)
			//IL_2139: Unknown result type (might be due to invalid IL or missing references)
			//IL_213e: Unknown result type (might be due to invalid IL or missing references)
			//IL_2142: Unknown result type (might be due to invalid IL or missing references)
			//IL_2147: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c08: Unknown result type (might be due to invalid IL or missing references)
			//IL_1593: Unknown result type (might be due to invalid IL or missing references)
			//IL_1598: Unknown result type (might be due to invalid IL or missing references)
			//IL_159c: Unknown result type (might be due to invalid IL or missing references)
			//IL_15a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_215d: Unknown result type (might be due to invalid IL or missing references)
			//IL_215f: Unknown result type (might be due to invalid IL or missing references)
			//IL_15b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_15b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bde: Unknown result type (might be due to invalid IL or missing references)
			//IL_1be3: Unknown result type (might be due to invalid IL or missing references)
			//IL_1be7: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bec: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c02: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c04: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatch hotPatch = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				APlayerController playerController;
				HotPatchLog data;
				HotPatchLog data2;
				HotPatchLog data3;
				TArray<string> val4;
				bool flag;
				bool flag2;
				HotPatchLog data6;
				UrlPrefixDownload downloader;
				UpdateReportEvent reportEvent;
				UpdateUiEvent uiEvent;
				List<ResPackageInfo> list;
				ResPackageInfo shaderInfo;
				List<ResPackageInfo> allLanguageInfos;
				List<ResPackageInfo>.Enumerator enumerator;
				HotPatchLog data7;
				HotPatchLog data10;
				bool result;
				bool result2;
				HotPatchLog data13;
				HotPatchLog hotPatchLog;
				HotPatchLogResult hotPatchLogResult;
				bool isSeparateVideo;
				HotPatchLog data14;
				HotPatchLog data15;
				HotPatchLog data16;
				HotPatchLog data17;
				Dictionary<string, bool> value3;
				HotPatchLog data19;
				bool iosAuditFirstDownloadTip;
				bool iosAuditFirstDownloadTipWithSkip;
				string item;
				LauncherLog instance4;
				_003C_003Ey__InlineArray4<(string, object)> buffer4;
				HotPatchLog data20;
				UrlPrefixDownload downloader2;
				UpdateReportEvent reportEvent2;
				UpdateUiEvent uiEvent2;
				List<ResPackageInfo> resPackageInfos;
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
					val3 = _003C_003E8__1.hotFixViewManager.Init(worldContext);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_01c5;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01c5;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0291;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0316;
				case 3:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03a8;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_040f;
				case 5:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0499;
				case 6:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0516;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0599;
				case 8:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0605;
				case 9:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_08ff;
				case 10:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0974;
				case 11:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_09e3;
				case 12:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0c3d;
				case 13:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0d98;
				case 14:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0ee8;
				case 15:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_107e;
				case 16:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_10ec;
				case 17:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_121b;
				case 18:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_136b;
				case 19:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_13e1;
				case 20:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_15ee;
				case 21:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_165e;
				case 22:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_17eb;
				case 23:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_187e;
				case 24:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1911;
				case 25:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_19fe;
				case 26:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1a74;
				case 27:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1c39;
				case 28:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1ca9;
				case 29:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1e2b;
				case 30:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1f69;
				case 31:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_2037;
				case 32:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_2194;
				case 33:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_227a;
				case 34:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_2400;
				case 35:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_246e;
				case 36:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_259c;
				case 37:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_2696;
				case 38:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_2764;
				case 39:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_1a74:
					val2.GetResult();
					goto IL_1a7c;
					IL_01c5:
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
					val3 = ProcedureUtil.whetherRepeatDoOnFailedAsync(requestBaseData, _003CfailedRetry_003E5__3);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_0291;
					IL_187e:
					val.GetResult();
					_003C_003E8__1.hotFixViewManager.RefreshViewLoginStateBeforeLogin();
					LauncherServer.Instance.PingAllRegion();
					val3 = HotFixManager.SdkLogin(_003C_003E8__1.hotFixViewManager.RefreshViewLoginStateOnLoginSuccess);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 24);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_1911;
					IL_227a:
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
						val3 = PackageUpdateController.Instance.TryOpenPackageUpdateTipsView(_003C_003E8__1.hotFixViewManager);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 34);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_2400;
					}
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadStart, new Dictionary<string, string> { ["eventParams"] = "mount_pak" }));
					data = new HotPatchLog
					{
						s_step_id = "launcher_hp_mount_resource"
					};
					HotPatchLogReport.Instance.Report(data);
					_003CresourceDiff_003E5__14.MountFiles();
					if (VideoResUpdate.Instance.GetIsSeparateVideo())
					{
						VideoResUpdate.Instance.MountPaks();
					}
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadEnd, new Dictionary<string, string> { ["eventParams"] = "mount_pak" }));
					data2 = new HotPatchLog
					{
						s_step_id = "launcher_hp_procedure_complete"
					};
					HotPatchLogReport.Instance.Report(data2);
					HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("update_check_passed", "success"));
					val2 = _003ChotPatchProcedure_003E5__8.Complete().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 36);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_259c;
					IL_1e2b:
					val.GetResult();
					_003ChotPatchProcedure_003E5__8.PreComplete();
					data3 = new HotPatchLog
					{
						s_step_id = "launcher_hp_wether_restart_app"
					};
					HotPatchLogReport.Instance.Report(data3);
					_003CneedRestart_003E5__15 = _003CresourceDiff_003E5__14.NeedReboot() | _003ClauncherNeedRestart_003E5__12;
					val4 = new TArray<string>();
					UKuroLauncherLibrary.GetMountedPaks(ref val4);
					if (val4 != null && _003CresourceDiff_003E5__14.HasMountedRestartRequiredPak18(val4))
					{
						_003CneedRestart_003E5__15 = true;
					}
					flag = UKuroLauncherLibrary.IsStartupMountSuccess();
					if ((_003CneedRestart_003E5__15 | _003CbRepairLangMountFile_003E5__13) || !flag)
					{
						HotPatchLog data4 = new HotPatchLog
						{
							s_step_id = "launcher_hp_mount_resource_n"
						};
						HotPatchLogReport.Instance.Report(data4);
						_003CresourceDiff_003E5__14.MountFiles();
						HotPatchLog data5 = new HotPatchLog
						{
							s_step_id = "launcher_hp_check_driver_n"
						};
						HotPatchLogReport.Instance.Report(data5);
						val3 = hotPatch.CheckGLDriver(_003C_003E8__1.hotFixViewManager);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 30);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_1f69;
					}
					val2 = _003ChotPatchProcedure_003E5__8.IsPostUpdateAppVersionChange().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 33);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_227a;
					IL_246e:
					val.GetResult();
					goto end_IL_000e;
					IL_08ff:
					if (val2.GetResult())
					{
						val3 = hotPatch.CheckGLDriver(_003C_003E8__1.hotFixViewManager);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 10);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_0974;
					}
					goto end_IL_000e;
					IL_0974:
					val.GetResult();
					val3 = hotPatch.ShowCompileShadersProgress(_003C_003E8__1.hotFixViewManager);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 11);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_09e3;
					IL_0291:
					val.GetResult();
					if (PlatformSdkManagerNew.Instance.IfNeedPlatformSdkConfig)
					{
						val3 = ProcedureUtil.whetherRepeatDoOnFailedAsync(requestPlatformBaseData, _003CfailedRetry_003E5__3);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_0316;
					}
					goto IL_031d;
					IL_19fe:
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
						goto IL_1a74;
					}
					goto IL_1a7c;
					IL_09e3:
					val.GetResult();
					_003C_003E8__1.hotFixViewManager.Destroy();
					hotPatch.OnHotPatchFinish(updated: false, null);
					goto end_IL_000e;
					IL_0316:
					val.GetResult();
					goto IL_031d;
					IL_031d:
					flag2 = PlatformSdkManagerNew.Instance.Initialize(worldContext);
					if (!flag2)
					{
						if (CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
						{
							goto IL_0431;
						}
						val2 = showFailedDialogFunc().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_0499;
					}
					goto IL_04b1;
					IL_1a7c:
					LanguageUpdateManager.Instance.Init(hotPatch.WorldContext);
					data6 = new HotPatchLog
					{
						s_step_id = "launcher_hp_update_resource"
					};
					HotPatchLogReport.Instance.Report(data6);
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
					val3 = NearbyQuitGate.ParkIfPending();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 27);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_1c39;
					IL_0431:
					if (!flag2)
					{
						val2 = showFailedDialogFunc().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_03a8;
					}
					goto IL_04b1;
					IL_2194:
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
						else if (_003CappPlatform_003E5__4 == "IOS" || _003CappPlatform_003E5__4 == "Mac" || _003CappPlatform_003E5__4 == "OpenHarmony")
						{
							AppUtil.QuitGame("ProcessLine");
						}
						else
						{
							UKuroLauncherLibrary.RestartApplication("@echo off\nset /a \"pid=%~1\"\nset \"exe_path=%~2\"\n:waitloop\ntasklist | findstr /C:\" %pid% \" >nul\nif errorlevel 1 (\n\tgoto launch\n) else (\n\ttaskkill /pid %pid% /f >nul\n\ttimeout /t 1 /nobreak >nul\n\tgoto waitloop\n)\n:launch\nstart \"\" \"%exe_path%\"\nexit 0");
						}
					}
					goto end_IL_000e;
					IL_1911:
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
					data7 = new HotPatchLog
					{
						s_step_id = "launcher_hp_pak_key_update"
					};
					HotPatchLogReport.Instance.Report(data7);
					val2 = PakKeyUpdate.Instance.CheckPakKey(null, null).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 25);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_19fe;
					IL_03a8:
					val2.GetResult();
					val3 = HotPatchInputManager.Instance.WaitAnyKeyPress();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_040f;
					IL_13e1:
					val2.GetResult();
					goto IL_13e9;
					IL_040f:
					val.GetResult();
					PlatformSdkManagerNew.Instance.UnInitialize();
					flag2 = PlatformSdkManagerNew.Instance.Initialize(worldContext);
					goto IL_0431;
					IL_165e:
					if (val2.GetResult())
					{
						HotPatchLog data8 = new HotPatchLog
						{
							s_step_id = "launcher_hp_mount_launcher"
						};
						HotPatchLogReport.Instance.Report(data8);
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadEnd, new Dictionary<string, string> { ["eventParams"] = "update_launcher" }));
						HotPatchLog data9 = new HotPatchLog
						{
							s_step_id = "launcher_hp_wether_reboot_launcher"
						};
						HotPatchLogReport.Instance.Report(data9);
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
						goto IL_17eb;
					}
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "update launcher failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadFail, new Dictionary<string, string> { ["eventParams"] = "update_launcher_updateResource_failed" }));
					goto end_IL_000e;
					IL_136b:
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
						goto IL_13e1;
					}
					goto IL_13e9;
					IL_0499:
					if (val2.GetResult())
					{
						AppUtil.QuitGame("ProcessLine");
					}
					goto end_IL_000e;
					IL_13e9:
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
					IL_04b1:
					val2 = _003C_003E8__1.hotFixViewManager.ShowPrivacyProtocolView().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_0516;
					IL_2696:
					val.GetResult();
					if (_003CappPlatform_003E5__4 == "Android" || _003CappPlatform_003E5__4 == "IOS" || _003CappPlatform_003E5__4 == "OpenHarmony")
					{
						UKuroLauncherLibrary.ReloadShaderLibrary();
					}
					data10 = new HotPatchLog
					{
						s_step_id = "launcher_hp_compile_shader"
					};
					HotPatchLogReport.Instance.Report(data10);
					val3 = hotPatch.ShowCompileShadersProgress(_003C_003E8__1.hotFixViewManager, _003CenableShaderEarlyCompile_003E5__11);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 38);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_2764;
					IL_0516:
					result = val2.GetResult();
					if (result)
					{
						goto IL_0626;
					}
					if (CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
					{
						goto IL_060e;
					}
					AppUtil.QuitGame("ProcessLine");
					goto end_IL_000e;
					IL_1c39:
					val.GetResult();
					val2 = _003ChotPatchProcedure_003E5__8.UpdateResource(bUseBgDownload: true, _003CresourceDiff_003E5__14, bIsLauncher: false).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 28);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_1ca9;
					IL_060e:
					if (!result)
					{
						val3 = HotPatchInputManager.Instance.WaitAnyKeyPress();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 7);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_0599;
					}
					goto IL_0626;
					IL_1ca9:
					result2 = val2.GetResult();
					ResourceDiffUpdaterManager.Instance.ReportInitialResDownloadState(result2);
					if (result2)
					{
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadEnd, new Dictionary<string, string> { ["eventParams"] = "update_voice" }));
						HotPatchLog data11 = new HotPatchLog
						{
							s_step_id = "launcher_hp_pre_complete"
						};
						HotPatchLogReport.Instance.Report(data11);
						if ((UnrealScriptStructProxy)(object)HotFixManager.LoginData != (UnrealScriptStructProxy)null)
						{
							HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("update_finish", "success", "update_finish", HotFixManager.LoginData.Uid));
						}
						else
						{
							HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("update_finish", "success"));
						}
						val3 = NearbyQuitGate.ParkIfPending();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 29);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_1e2b;
					}
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadFail, new Dictionary<string, string> { ["eventParams"] = "update_voice_update_resource_fail" }));
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "update game resources failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					goto end_IL_000e;
					IL_2400:
					val.GetResult();
					val3 = _003C_003E8__1.hotFixViewManager.WaitFrame();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 35);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_246e;
					IL_0599:
					val.GetResult();
					val2 = _003C_003E8__1.hotFixViewManager.ShowPrivacyProtocolView().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_0605;
					IL_15ee:
					val.GetResult();
					val2 = _003ChotPatchProcedure_003E5__8.UpdateResource(bUseBgDownload: false, _003ClauncherDiff_003E5__10, bIsLauncher: true).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 21);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_165e;
					IL_0605:
					result = val2.GetResult();
					goto IL_060e;
					IL_0c3d:
					if (val2.GetResult())
					{
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckEnd, new Dictionary<string, string> { ["eventParams"] = "update_start" }));
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckStart, new Dictionary<string, string> { ["eventParams"] = "update_remote" }));
						hotPatch.State = EHotPatchState.Downloading;
						HotPatchLog data12 = new HotPatchLog
						{
							s_step_id = "launcher_hp_get_remote_ver_config"
						};
						HotPatchLogReport.Instance.Report(data12);
						val2 = _003ChotPatchProcedure_003E5__8.GetRemoteVersionConfig().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 13);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_0d98;
					}
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "get local app version failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckFail, new Dictionary<string, string> { ["eventParams"] = "update_start_failed" }));
					goto end_IL_000e;
					IL_0626:
					ThinkDataLaunchReporter.Instance.InitializeInstance();
					LauncherLogUploadHelper.InitLogUpload();
					AppLinks.Instance.Init();
					LauncherAudio.Instance.InitIosAuditPackage();
					_003CappPlatform_003E5__4 = KuroApplication.IniPlatformNameIncludeEditor();
					HotPatchLogReport.Instance.ReportLogin(3, "update_start");
					HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchStart);
					data13 = new HotPatchLog
					{
						s_step_id = "start_hot_patch"
					};
					HotPatchLogReport.Instance.Report(data13);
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
							bool flag3 = activeTier == ETier.None;
							RemoteInfo.Instance.ActiveTier = (flag3 ? LauncherDeviceTierLib.GetHighestSupportTier() : activeTier);
							LauncherLog instance2 = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							buffer2[0] = ("tier", (LauncherDeviceTierLib.TierToLabel(RemoteInfo.Instance.ActiveTier) != "") ? LauncherDeviceTierLib.TierToLabel(RemoteInfo.Instance.ActiveTier) : "None");
							buffer2[1] = ("source", flag3 ? "最高支持档位" : "启动参数或本地记录");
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
						goto IL_08ff;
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
					data14 = new HotPatchLog
					{
						s_step_id = "launcher_hp_pre_start"
					};
					HotPatchLogReport.Instance.Report(data14);
					HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("update_start", "success"));
					val2 = _003ChotPatchProcedure_003E5__8.Start().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 12);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_0c3d;
					IL_0d98:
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
						goto IL_0ee8;
					}
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "get remmote version config failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckFail, new Dictionary<string, string> { ["eventParams"] = "update_remote_failed" }));
					goto end_IL_000e;
					IL_2764:
					val.GetResult();
					data15 = new HotPatchLog
					{
						s_step_id = "launcher_hp_close_view"
					};
					HotPatchLogReport.Instance.Report(data15);
					val3 = _003C_003E8__1.hotFixViewManager.CloseHotFix();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 39);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_1f69:
					val.GetResult();
					if (_003CappPlatform_003E5__4 == "Android" || _003CappPlatform_003E5__4 == "IOS" || _003CappPlatform_003E5__4 == "OpenHarmony")
					{
						UKuroLauncherLibrary.ReloadShaderLibrary();
					}
					data16 = new HotPatchLog
					{
						s_step_id = "launcher_hp_compile_shader_n"
					};
					HotPatchLogReport.Instance.Report(data16);
					val3 = hotPatch.ShowCompileShadersProgress(_003C_003E8__1.hotFixViewManager, _003CenableShaderEarlyCompile_003E5__11);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 31);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_2037;
					IL_259c:
					val2.GetResult();
					HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchEnd, "Completed");
					LauncherLog.Instance.Info("热更流程执行完毕，开始进入游戏场景", default(ReadOnlySpan<(string, object)>));
					HotPatchLogReport.Instance.ReportLogin(3, "update_success");
					_003Cend_ret_003E5__6.success = true;
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					data17 = new HotPatchLog
					{
						s_step_id = "launcher_hp_check_driver"
					};
					HotPatchLogReport.Instance.Report(data17);
					val3 = hotPatch.CheckGLDriver(_003C_003E8__1.hotFixViewManager);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 37);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_2696;
					IL_0ee8:
					if (val2.GetResult())
					{
						HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchEnd, "AppUpdateRequired");
						LauncherLog instance3 = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("CurAppVer", UKuroLauncherLibrary.GetAppVersion());
						buffer3[1] = ("LatestAppVer", RemoteInfo.Instance.NewConfig.PackageVersion);
						instance3.Info("需要更新app", buffer3);
						Dictionary<string, bool> value2 = new Dictionary<string, bool> { { "NeedUpdateApp", true } };
						_003CcheckAppVersionLog_003E5__9.s_step_result = LauncherJson.Stringify(value2);
						HotPatchLogReport.Instance.Report(_003CcheckAppVersionLog_003E5__9);
						HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
						_003Cend_ret_003E5__6.success = false;
						_003Cend_ret_003E5__6.info = "app need update";
						_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
						HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckFail, new Dictionary<string, string> { ["eventParams"] = "check_app_version_failed" }));
						val3 = PackageUpdateController.Instance.TryOpenPackageUpdateTipsView(_003C_003E8__1.hotFixViewManager);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 15);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_107e;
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
					val3 = ResourceDiffUpdaterManager.Instance.Init();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 17);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_121b;
					IL_17eb:
					if (val2.GetResult())
					{
						HotPatchLog data18 = new HotPatchLog
						{
							s_step_id = "log_sdk_login"
						};
						HotPatchLogReport.Instance.Report(data18);
						val3 = _003C_003E8__1.hotFixViewManager.ShowEmptyInfo();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 23);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_187e;
					}
					goto end_IL_000e;
					IL_10ec:
					val.GetResult();
					goto end_IL_000e;
					IL_107e:
					val.GetResult();
					val3 = _003C_003E8__1.hotFixViewManager.WaitFrame();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 16);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_10ec;
					IL_2037:
					val.GetResult();
					HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchEnd, "RestartRequired");
					data19 = new HotPatchLog
					{
						s_step_id = "need_restart_app_to_complete_update"
					};
					HotPatchLogReport.Instance.Report(data19);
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
							num = (_003C_003E1__state = 32);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_2194;
					}
					AppUtil.QuitGame("ProcessLine");
					goto end_IL_000e;
					IL_121b:
					val.GetResult();
					iosAuditFirstDownloadTip = BaseConfigController.Instance.GetIosAuditFirstDownloadTip();
					iosAuditFirstDownloadTipWithSkip = BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip();
					item = KuroApplication.IniPlatformName();
					instance4 = LauncherLog.Instance;
					buffer4 = default;
					buffer4[0] = ("needBackToGame", _003CneedBackToGame_003E5__7);
					buffer4[1] = ("iosAuditFirstDownloadTip", iosAuditFirstDownloadTip);
					buffer4[2] = ("iosAuditFirstDownloadTipWithSkip", iosAuditFirstDownloadTipWithSkip);
					buffer4[3] = ("platformName", item);
					instance4.Info("[iOS母包] [BackToGame] [ProcessLineDiff] 是否跳过热更", buffer4);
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
							goto IL_136b;
						}
						goto IL_13e9;
					}
					_003C_003E8__1.hotFixViewManager.TryShowNoticeBtn();
					data20 = new HotPatchLog
					{
						s_step_id = "launcher_hp_update_launcher"
					};
					HotPatchLogReport.Instance.Report(data20);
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
					val3 = NearbyQuitGate.ParkIfPending();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 20);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_15ee;
				}
				val.GetResult();
				HotPatchLog data21 = new HotPatchLog
				{
					s_step_id = "launcher_hp_call_finish"
				};
				HotPatchLogReport.Instance.Report(data21);
				bool flag4 = _003ClauncherDiff_003E5__10.HadDiskChange || _003CresourceDiff_003E5__14.HadDiskChange || _003ChotPatchProcedure_003E5__8.HadOldResCleaned;
				LauncherLog instance5 = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer5 = default;
				buffer5[0] = ("launcherDiff.HadDiskChange", _003ClauncherDiff_003E5__10.HadDiskChange);
				buffer5[1] = ("resourceDiff.HadDiskChange", _003CresourceDiff_003E5__14.HadDiskChange);
				buffer5[2] = ("HadOldResCleaned", _003ChotPatchProcedure_003E5__8.HadOldResCleaned);
				buffer5[3] = ("hasAnyDiskChange", flag4);
				instance5.Info("[ExitCode] final summary", buffer5);
				hotPatch.OnHotPatchFinish(updated: true, _003ChotPatchProcedure_003E5__8, flag4);
				HotPatchLog data22 = new HotPatchLog
				{
					s_step_id = "launcher_hp_all_complete"
				};
				HotPatchLogReport.Instance.Report(data22);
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
	private struct _003CShowCompileShadersProgress_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotFixManager view;

		public bool waitForEarlyCompile;

		private DateTime _003ChandoffStart_003E5__2;

		private bool _003ChandoffWarningLogged_003E5__3;

		private int _003Cremain_003E5__4;

		private int _003Ctotal_003E5__5;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0353: Unknown result type (might be due to invalid IL or missing references)
			//IL_0358: Unknown result type (might be due to invalid IL or missing references)
			//IL_0360: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_055a: Unknown result type (might be due to invalid IL or missing references)
			//IL_055f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0567: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0656: Unknown result type (might be due to invalid IL or missing references)
			//IL_065b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0663: Unknown result type (might be due to invalid IL or missing references)
			//IL_051c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0521: Unknown result type (might be due to invalid IL or missing references)
			//IL_0525: Unknown result type (might be due to invalid IL or missing references)
			//IL_052a: Unknown result type (might be due to invalid IL or missing references)
			//IL_061b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0620: Unknown result type (might be due to invalid IL or missing references)
			//IL_0624: Unknown result type (might be due to invalid IL or missing references)
			//IL_0629: Unknown result type (might be due to invalid IL or missing references)
			//IL_053f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0541: Unknown result type (might be due to invalid IL or missing references)
			//IL_063e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0640: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Invalid comparison between Unknown and I4
			//IL_05b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0315: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_031e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0323: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0338: Unknown result type (might be due to invalid IL or missing references)
			//IL_033a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				UniTask val2;
				switch (num)
				{
				default:
					_003ChandoffStart_003E5__2 = DateTime.UtcNow;
					_003ChandoffWarningLogged_003E5__3 = false;
					goto IL_0159;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0152;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_036f;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_050d;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0576;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_060d;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0159:
					if (waitForEarlyCompile)
					{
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
							val2 = view.WaitFrame();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__14>(ref val, ref this);
								return;
							}
							goto IL_0152;
						}
					}
					UKuroLauncherLibrary.ResumeCompileShader();
					_003Cremain_003E5__4 = UKuroLauncherLibrary.GetRemainPrecompileShaders();
					if (_003Cremain_003E5__4 <= 0)
					{
						LauncherLog.Instance.Info("precompile shaders remain <= 0", ("remain", (object)_003Cremain_003E5__4));
					}
					else
					{
						_003Ctotal_003E5__5 = UKuroLauncherLibrary.GetTotalPrecompileShaders();
						if (_003Ctotal_003E5__5 >= _003Cremain_003E5__4)
						{
							string text = LauncherJson.Stringify(new Dictionary<string, object>
							{
								{ "remain", _003Cremain_003E5__4 },
								{ "total", _003Ctotal_003E5__5 }
							});
							HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.ShaderCompileStart, text);
							HotPatchLog data = new HotPatchLog
							{
								s_step_id = "start_show_precompile_shader",
								s_step_result = text
							};
							HotPatchLogReport.Instance.Report(data);
							view.ShowInfo(true, null);
							LauncherLog instance2 = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							buffer2[0] = ("remain", _003Cremain_003E5__4);
							buffer2[1] = ("total", _003Ctotal_003E5__5);
							instance2.Info("begin show precompile shaders progress.", buffer2);
							val2 = view.WaitFrame(15);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__14>(ref val, ref this);
								return;
							}
							goto IL_036f;
						}
						LauncherLog instance3 = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("remain", _003Cremain_003E5__4);
						buffer3[1] = ("total", _003Ctotal_003E5__5);
						instance3.Error("precompile shaders total < remain.", buffer3);
					}
					goto end_IL_0007;
					IL_0588:
					if (_003Cremain_003E5__4 > 0)
					{
						if (_003Cremain_003E5__4 > _003Ctotal_003E5__5)
						{
							int totalPrecompileShaders = UKuroLauncherLibrary.GetTotalPrecompileShaders();
							_003Ctotal_003E5__5 = ((totalPrecompileShaders >= _003Cremain_003E5__4) ? totalPrecompileShaders : _003Cremain_003E5__4);
						}
						float num2 = (float)(_003Ctotal_003E5__5 - _003Cremain_003E5__4) * 1f / (float)_003Ctotal_003E5__5;
						string text2 = $"{num2 * 100f:F0}%";
						LauncherLog instance4 = LauncherLog.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer4 = default;
						buffer4[0] = ("remain", _003Cremain_003E5__4);
						buffer4[1] = ("total", _003Ctotal_003E5__5);
						buffer4[2] = ("rate", num2);
						buffer4[3] = ("percent", text2);
						instance4.Debug("precompile shaders progress.", buffer4);
						val2 = view.UpdateProgress(true, num2, "CompilingShader", text2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_050d;
					}
					val2 = view.UpdateProgress(true, 1f, "CompilingShader", "100%");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_060d;
					IL_0152:
					val.GetResult();
					goto IL_0159;
					IL_050d:
					val.GetResult();
					val2 = view.WaitFrame(15);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0576;
					IL_060d:
					val.GetResult();
					val2 = view.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__14>(ref val, ref this);
						return;
					}
					break;
					IL_036f:
					val.GetResult();
					UKuroLauncherLibrary.SetPrecompileShaderBatchMode(2);
					goto IL_0588;
					IL_0576:
					val.GetResult();
					_003Cremain_003E5__4 = UKuroLauncherLibrary.GetRemainPrecompileShaders();
					goto IL_0588;
				}
				val.GetResult();
				HotPatchLog data2 = new HotPatchLog
				{
					s_step_id = "end_show_precompile_shader"
				};
				HotPatchLogReport.Instance.Report(data2);
				HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.ShaderCompileEnd);
				end_IL_0007:;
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
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)UObjectExtensions.GetWorld((UObject)(object)GameInstance), "DisableAllScreenMessages", (APlayerController)null);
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

	[AsyncStateMachine(typeof(_003CShowCompileShadersProgress_003Ed__14))]
	private UniTask ShowCompileShadersProgress(HotFixManager view, bool waitForEarlyCompile = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCompileShadersProgress_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.view = view;
		obj.waitForEarlyCompile = waitForEarlyCompile;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCompileShadersProgress_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearPatch()
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		LauncherLog.Instance.Info("开始清理补丁！", default(ReadOnlySpan<(string, object)>));
		HotPatchLog hotPatchLog = new HotPatchLog();
		hotPatchLog.s_step_id = "clear_patch_resources";
		HotPatchLogReport.Instance.Report(hotPatchLog);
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
		bool flag = channelId == 172.ToString() || channelId == 170.ToString() || channelId == 205.ToString();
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
