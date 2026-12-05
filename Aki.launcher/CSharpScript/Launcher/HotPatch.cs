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

		private bool _003ClauncherNeedRestart_003E5__11;

		private bool _003CbRepairLangMountFile_003E5__12;

		private DiffUpdate _003CresourceDiff_003E5__13;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private bool _003CbIsWinAutoRestartPlatform_003E5__14;

		private void MoveNext()
		{
			//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_026d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Unknown result type (might be due to invalid IL or missing references)
			//IL_047a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0482: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0575: Unknown result type (might be due to invalid IL or missing references)
			//IL_057a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0582: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_05e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_08db: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_08e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0950: Unknown result type (might be due to invalid IL or missing references)
			//IL_0955: Unknown result type (might be due to invalid IL or missing references)
			//IL_095d: Unknown result type (might be due to invalid IL or missing references)
			//IL_09be: Unknown result type (might be due to invalid IL or missing references)
			//IL_09c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c18: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c1d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0c25: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d73: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d78: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d80: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ec3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ec8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ed0: Unknown result type (might be due to invalid IL or missing references)
			//IL_1059: Unknown result type (might be due to invalid IL or missing references)
			//IL_105e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1066: Unknown result type (might be due to invalid IL or missing references)
			//IL_10c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_10cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_10d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_11f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_11fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_1203: Unknown result type (might be due to invalid IL or missing references)
			//IL_1346: Unknown result type (might be due to invalid IL or missing references)
			//IL_134b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1353: Unknown result type (might be due to invalid IL or missing references)
			//IL_13bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_13c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_13c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_154d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1552: Unknown result type (might be due to invalid IL or missing references)
			//IL_155a: Unknown result type (might be due to invalid IL or missing references)
			//IL_15bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_15c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_15ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_174a: Unknown result type (might be due to invalid IL or missing references)
			//IL_174f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1757: Unknown result type (might be due to invalid IL or missing references)
			//IL_17dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_17e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_17ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_1870: Unknown result type (might be due to invalid IL or missing references)
			//IL_1875: Unknown result type (might be due to invalid IL or missing references)
			//IL_187d: Unknown result type (might be due to invalid IL or missing references)
			//IL_195d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1962: Unknown result type (might be due to invalid IL or missing references)
			//IL_196a: Unknown result type (might be due to invalid IL or missing references)
			//IL_19d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_19d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_19e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b83: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b88: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b90: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bf3: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bf8: Unknown result type (might be due to invalid IL or missing references)
			//IL_1c00: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d75: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d7a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d82: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fc1: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fc6: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fce: Unknown result type (might be due to invalid IL or missing references)
			//IL_20a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_20ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_20b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_222d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2232: Unknown result type (might be due to invalid IL or missing references)
			//IL_223a: Unknown result type (might be due to invalid IL or missing references)
			//IL_229b: Unknown result type (might be due to invalid IL or missing references)
			//IL_22a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_22a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_23c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_23ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_23d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_24c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_24c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_24d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_258b: Unknown result type (might be due to invalid IL or missing references)
			//IL_2590: Unknown result type (might be due to invalid IL or missing references)
			//IL_2598: Unknown result type (might be due to invalid IL or missing references)
			//IL_2617: Unknown result type (might be due to invalid IL or missing references)
			//IL_261c: Unknown result type (might be due to invalid IL or missing references)
			//IL_2624: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_05b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_097f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0984: Unknown result type (might be due to invalid IL or missing references)
			//IL_0988: Unknown result type (might be due to invalid IL or missing references)
			//IL_098d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1088: Unknown result type (might be due to invalid IL or missing references)
			//IL_108d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1091: Unknown result type (might be due to invalid IL or missing references)
			//IL_1096: Unknown result type (might be due to invalid IL or missing references)
			//IL_157e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1583: Unknown result type (might be due to invalid IL or missing references)
			//IL_1587: Unknown result type (might be due to invalid IL or missing references)
			//IL_158c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1831: Unknown result type (might be due to invalid IL or missing references)
			//IL_1836: Unknown result type (might be due to invalid IL or missing references)
			//IL_183a: Unknown result type (might be due to invalid IL or missing references)
			//IL_183f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bb4: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bb9: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bbd: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bc2: Unknown result type (might be due to invalid IL or missing references)
			//IL_225c: Unknown result type (might be due to invalid IL or missing references)
			//IL_2261: Unknown result type (might be due to invalid IL or missing references)
			//IL_2265: Unknown result type (might be due to invalid IL or missing references)
			//IL_226a: Unknown result type (might be due to invalid IL or missing references)
			//IL_2484: Unknown result type (might be due to invalid IL or missing references)
			//IL_2489: Unknown result type (might be due to invalid IL or missing references)
			//IL_248d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2492: Unknown result type (might be due to invalid IL or missing references)
			//IL_25d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_25dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_25e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_25e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0911: Unknown result type (might be due to invalid IL or missing references)
			//IL_0916: Unknown result type (might be due to invalid IL or missing references)
			//IL_091a: Unknown result type (might be due to invalid IL or missing references)
			//IL_091f: Unknown result type (might be due to invalid IL or missing references)
			//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_09a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d34: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d39: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d3d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d42: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e84: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e89: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e8d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0e92: Unknown result type (might be due to invalid IL or missing references)
			//IL_11b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_11bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_11c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_11c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_101a: Unknown result type (might be due to invalid IL or missing references)
			//IL_101f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1023: Unknown result type (might be due to invalid IL or missing references)
			//IL_1028: Unknown result type (might be due to invalid IL or missing references)
			//IL_10ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_10ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_150e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1513: Unknown result type (might be due to invalid IL or missing references)
			//IL_1517: Unknown result type (might be due to invalid IL or missing references)
			//IL_151c: Unknown result type (might be due to invalid IL or missing references)
			//IL_137d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1382: Unknown result type (might be due to invalid IL or missing references)
			//IL_1386: Unknown result type (might be due to invalid IL or missing references)
			//IL_138b: Unknown result type (might be due to invalid IL or missing references)
			//IL_15a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_15a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_179e: Unknown result type (might be due to invalid IL or missing references)
			//IL_17a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_17a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_17ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_1855: Unknown result type (might be due to invalid IL or missing references)
			//IL_1857: Unknown result type (might be due to invalid IL or missing references)
			//IL_1994: Unknown result type (might be due to invalid IL or missing references)
			//IL_1999: Unknown result type (might be due to invalid IL or missing references)
			//IL_199d: Unknown result type (might be due to invalid IL or missing references)
			//IL_19a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bd8: Unknown result type (might be due to invalid IL or missing references)
			//IL_1bda: Unknown result type (might be due to invalid IL or missing references)
			//IL_21ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_21f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_21f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_21fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_2280: Unknown result type (might be due to invalid IL or missing references)
			//IL_2282: Unknown result type (might be due to invalid IL or missing references)
			//IL_24a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_24aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_25fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_25fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_034b: Unknown result type (might be due to invalid IL or missing references)
			//IL_034f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_0537: Unknown result type (might be due to invalid IL or missing references)
			//IL_053c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0540: Unknown result type (might be due to invalid IL or missing references)
			//IL_0545: Unknown result type (might be due to invalid IL or missing references)
			//IL_0935: Unknown result type (might be due to invalid IL or missing references)
			//IL_0937: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d58: Unknown result type (might be due to invalid IL or missing references)
			//IL_0d5a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0ea8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0eaa: Unknown result type (might be due to invalid IL or missing references)
			//IL_11db: Unknown result type (might be due to invalid IL or missing references)
			//IL_11dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_103e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1040: Unknown result type (might be due to invalid IL or missing references)
			//IL_1532: Unknown result type (might be due to invalid IL or missing references)
			//IL_1534: Unknown result type (might be due to invalid IL or missing references)
			//IL_1307: Unknown result type (might be due to invalid IL or missing references)
			//IL_130c: Unknown result type (might be due to invalid IL or missing references)
			//IL_1310: Unknown result type (might be due to invalid IL or missing references)
			//IL_1315: Unknown result type (might be due to invalid IL or missing references)
			//IL_13a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_13a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_170b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1710: Unknown result type (might be due to invalid IL or missing references)
			//IL_1714: Unknown result type (might be due to invalid IL or missing references)
			//IL_1719: Unknown result type (might be due to invalid IL or missing references)
			//IL_17c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_17c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_191e: Unknown result type (might be due to invalid IL or missing references)
			//IL_1923: Unknown result type (might be due to invalid IL or missing references)
			//IL_1927: Unknown result type (might be due to invalid IL or missing references)
			//IL_192c: Unknown result type (might be due to invalid IL or missing references)
			//IL_19b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_19ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_238a: Unknown result type (might be due to invalid IL or missing references)
			//IL_238f: Unknown result type (might be due to invalid IL or missing references)
			//IL_2393: Unknown result type (might be due to invalid IL or missing references)
			//IL_2398: Unknown result type (might be due to invalid IL or missing references)
			//IL_2212: Unknown result type (might be due to invalid IL or missing references)
			//IL_2214: Unknown result type (might be due to invalid IL or missing references)
			//IL_254c: Unknown result type (might be due to invalid IL or missing references)
			//IL_2551: Unknown result type (might be due to invalid IL or missing references)
			//IL_2555: Unknown result type (might be due to invalid IL or missing references)
			//IL_255a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0238: Unknown result type (might be due to invalid IL or missing references)
			//IL_023d: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0437: Unknown result type (might be due to invalid IL or missing references)
			//IL_043c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0440: Unknown result type (might be due to invalid IL or missing references)
			//IL_0445: Unknown result type (might be due to invalid IL or missing references)
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_089c: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_08aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_055a: Unknown result type (might be due to invalid IL or missing references)
			//IL_055c: Unknown result type (might be due to invalid IL or missing references)
			//IL_132b: Unknown result type (might be due to invalid IL or missing references)
			//IL_132d: Unknown result type (might be due to invalid IL or missing references)
			//IL_172f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1731: Unknown result type (might be due to invalid IL or missing references)
			//IL_1942: Unknown result type (might be due to invalid IL or missing references)
			//IL_1944: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d36: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d3b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d3f: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d44: Unknown result type (might be due to invalid IL or missing references)
			//IL_2068: Unknown result type (might be due to invalid IL or missing references)
			//IL_206d: Unknown result type (might be due to invalid IL or missing references)
			//IL_2071: Unknown result type (might be due to invalid IL or missing references)
			//IL_2076: Unknown result type (might be due to invalid IL or missing references)
			//IL_23ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_23b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_2570: Unknown result type (might be due to invalid IL or missing references)
			//IL_2572: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0254: Unknown result type (might be due to invalid IL or missing references)
			//IL_045a: Unknown result type (might be due to invalid IL or missing references)
			//IL_045c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bd9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bde: Unknown result type (might be due to invalid IL or missing references)
			//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_08c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d5a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1d5c: Unknown result type (might be due to invalid IL or missing references)
			//IL_208c: Unknown result type (might be due to invalid IL or missing references)
			//IL_208e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bfd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0bff: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b44: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b49: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b4d: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b52: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f82: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f87: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f8b: Unknown result type (might be due to invalid IL or missing references)
			//IL_1f90: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b68: Unknown result type (might be due to invalid IL or missing references)
			//IL_1b6a: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fa6: Unknown result type (might be due to invalid IL or missing references)
			//IL_1fa8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatch hotPatch = _003C_003E4__this;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<bool> val2;
				APlayerController playerController;
				bool result;
				HotPatchLog data2;
				bool flag;
				HotPatchLog data3;
				bool flag2;
				TArray<string> val4;
				bool flag3;
				HotPatchLog data4;
				HotPatchLog data5;
				UrlPrefixDownload downloader;
				UpdateReportEvent reportEvent;
				UpdateUiEvent uiEvent;
				List<ResPackageInfo> list;
				List<ResPackageInfo> allLanguageInfos;
				List<ResPackageInfo>.Enumerator enumerator;
				HotPatchLog data6;
				HotPatchLog data8;
				bool result2;
				HotPatchLog data10;
				HotPatchLog data11;
				bool iosAuditFirstDownloadTip;
				bool iosAuditFirstDownloadTipWithSkip;
				string item;
				LauncherLog instance2;
				_003C_003Ey__InlineArray4<(string, object)> buffer2;
				HotPatchLog data12;
				UrlPrefixDownload downloader2;
				UpdateReportEvent reportEvent2;
				UpdateUiEvent uiEvent2;
				List<ResPackageInfo> resPackageInfos;
				HotPatchLog data13;
				HotPatchLog hotPatchLog;
				HotPatchLogResult hotPatchLogResult;
				bool isSeparateVideo;
				HotPatchLog data14;
				HotPatchLog data15;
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
					val3 = _003C_003E8__1.hotFixViewManager.Init(worldContext);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_01bd;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bd;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0289;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_030e;
				case 3:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03a0;
				case 4:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0407;
				case 5:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0491;
				case 6:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_050e;
				case 7:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0591;
				case 8:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_05fd;
				case 9:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_08f7;
				case 10:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_096c;
				case 11:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_09da;
				case 12:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0c34;
				case 13:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0d8f;
				case 14:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0edf;
				case 15:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1075;
				case 16:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_10e3;
				case 17:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1212;
				case 18:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1362;
				case 19:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_13d8;
				case 20:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1569;
				case 21:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_15d9;
				case 22:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1766;
				case 23:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_17f9;
				case 24:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_188c;
				case 25:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1979;
				case 26:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_19ef;
				case 27:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1b9f;
				case 28:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1c0f;
				case 29:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1d91;
				case 30:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_1fdd;
				case 31:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_20c3;
				case 32:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_2249;
				case 33:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_22b7;
				case 34:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_23e5;
				case 35:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_24df;
				case 36:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_25a7;
				case 37:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_10e3:
					val.GetResult();
					goto end_IL_000e;
					IL_01bd:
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
					goto IL_0289;
					IL_2249:
					val.GetResult();
					val3 = _003C_003E8__1.hotFixViewManager.WaitFrame();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 33);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_22b7;
					IL_1979:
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
						goto IL_19ef;
					}
					goto IL_19f7;
					IL_1c0f:
					result = val2.GetResult();
					ResourceDiffUpdaterManager.Instance.ReportInitialResDownloadState(result);
					if (result)
					{
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadEnd, new Dictionary<string, string> { ["eventParams"] = "update_voice" }));
						HotPatchLog data = new HotPatchLog
						{
							s_step_id = "launcher_hp_pre_complete"
						};
						HotPatchLogReport.Instance.Report(data);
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
						goto IL_1d91;
					}
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadFail, new Dictionary<string, string> { ["eventParams"] = "update_voice_update_resource_fail" }));
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "update game resources failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					goto end_IL_000e;
					IL_08f7:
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
						goto IL_096c;
					}
					goto end_IL_000e;
					IL_0d8f:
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
						goto IL_0edf;
					}
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "get remmote version config failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckFail, new Dictionary<string, string> { ["eventParams"] = "update_remote_failed" }));
					goto end_IL_000e;
					IL_13e0:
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
					IL_0289:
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
						goto IL_030e;
					}
					goto IL_0315;
					IL_188c:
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
					data2 = new HotPatchLog
					{
						s_step_id = "launcher_hp_pak_key_update"
					};
					HotPatchLogReport.Instance.Report(data2);
					val2 = PakKeyUpdate.Instance.CheckPakKey(null, null).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 25);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_1979;
					IL_096c:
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
					goto IL_09da;
					IL_030e:
					val.GetResult();
					goto IL_0315;
					IL_0315:
					flag = PlatformSdkManagerNew.Instance.Initialize(worldContext);
					if (!flag)
					{
						if (CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
						{
							goto IL_0429;
						}
						val2 = showFailedDialogFunc().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 5);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_0491;
					}
					goto IL_04a9;
					IL_1d91:
					val.GetResult();
					_003ChotPatchProcedure_003E5__8.PreComplete();
					data3 = new HotPatchLog
					{
						s_step_id = "launcher_hp_wether_restart_app"
					};
					HotPatchLogReport.Instance.Report(data3);
					flag2 = _003CresourceDiff_003E5__13.NeedReboot() | _003ClauncherNeedRestart_003E5__11;
					val4 = new TArray<string>();
					UKuroLauncherLibrary.GetMountedPaks(ref val4);
					if (val4 != null && _003CresourceDiff_003E5__13.HasMountedRestartRequiredPak18(val4))
					{
						flag2 = true;
					}
					flag3 = UKuroLauncherLibrary.IsStartupMountSuccess();
					if (!(flag2 | _003CbRepairLangMountFile_003E5__12) && flag3)
					{
						val2 = _003ChotPatchProcedure_003E5__8.IsPostUpdateAppVersionChange().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 31);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_20c3;
					}
					HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchEnd, "RestartRequired");
					data4 = new HotPatchLog
					{
						s_step_id = "need_restart_app_to_complete_update"
					};
					HotPatchLogReport.Instance.Report(data4);
					_003Cend_ret_003E5__6.success = true;
					_003Cend_ret_003E5__6.info = "need restart app to complete update";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					if (!CloudGameManagerLauncher.Instance.IsPreLaunch)
					{
						_003CbIsWinAutoRestartPlatform_003E5__14 = false;
						if (_003CappPlatform_003E5__4 == "Windows")
						{
							string channelId = CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.GetChannelId();
							bool flag4 = channelId == 172.ToString() || channelId == 170.ToString() || channelId == 205.ToString();
							if (!CSharpScript.Launcher.Platform.Platform.Instance.IsCloudGame() && !flag4)
							{
								_003CbIsWinAutoRestartPlatform_003E5__14 = true;
							}
						}
						ERestartTipType eRestartTipType = ((!flag2 || !_003CresourceDiff_003E5__13.IsHotFixOrNot()) ? ERestartTipType.RepairFilesComplete : ERestartTipType.HotFixComplete);
						EHotFixTextId eHotFixTextId = EHotFixTextId.HotFixQuit;
						if (_003CbIsWinAutoRestartPlatform_003E5__14)
						{
							eRestartTipType = ((eRestartTipType == ERestartTipType.HotFixComplete) ? ERestartTipType.HotFixCompleteWin : ERestartTipType.RepairFilesCompleteWin);
							eHotFixTextId = EHotFixTextId.ConfirmText;
						}
						val2 = _003C_003E8__1.hotFixViewManager.ShowDialog(false, "HotFixTipsTitle", eRestartTipType.ToEnumString(), null, null, eHotFixTextId.ToString()).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 30);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_1fdd;
					}
					AppUtil.QuitGame("ProcessLine");
					goto end_IL_000e;
					IL_0429:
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
						goto IL_03a0;
					}
					goto IL_04a9;
					IL_19f7:
					LanguageUpdateManager.Instance.Init(hotPatch.WorldContext);
					data5 = new HotPatchLog
					{
						s_step_id = "launcher_hp_update_resource"
					};
					HotPatchLogReport.Instance.Report(data5);
					downloader = new UrlPrefixDownload();
					reportEvent = new UpdateReportEvent("resource");
					uiEvent = new UpdateUiEvent(_003C_003E8__1.hotFixViewManager, "resource");
					list = new List<ResPackageInfo> { ResPackageInfo.ResourceInfo };
					allLanguageInfos = ResPackageInfo.GetAllLanguageInfos();
					_003CbRepairLangMountFile_003E5__12 = false;
					enumerator = allLanguageInfos.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.SkipLangUpdateButMountFileModify())
							{
								_003CbRepairLangMountFile_003E5__12 = true;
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
					_003CresourceDiff_003E5__13 = new DiffUpdate(list, downloader, uiEvent, reportEvent);
					_003CresourceDiff_003E5__13.AddSpaceNotEnoughHandler((long needSize, long freeSize, bool isRetry) =>
					{
						ResourceDiffUpdaterManager.Instance.ReportResDownloadDeviceStorageState(needSize, freeSize, isRetry);
					});
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadStart, new Dictionary<string, string> { ["eventParams"] = "update_voice" }));
					_003ChotPatchProcedure_003E5__8.RegistryExtraPack = [AsyncStateMachine(typeof(_003C_003Ec._003C_003CProcessLineDiff_003Eb__10_7_003Ed))] (DiffUpdate diffUpdate, HotFixManager viewMgr) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec._003C_003CProcessLineDiff_003Eb__10_7_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj.diffUpdate = diffUpdate;
						obj.viewMgr = viewMgr;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CProcessLineDiff_003Eb__10_7_003Ed>(ref obj);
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
					goto IL_1b9f;
					IL_24df:
					val.GetResult();
					if (_003CappPlatform_003E5__4 == "Android" || _003CappPlatform_003E5__4 == "IOS" || _003CappPlatform_003E5__4 == "OpenHarmony")
					{
						UKuroLauncherLibrary.ReloadShaderLibrary();
					}
					data6 = new HotPatchLog
					{
						s_step_id = "launcher_hp_compile_shader"
					};
					HotPatchLogReport.Instance.Report(data6);
					val3 = hotPatch.ShowCompileShadersProgress(_003C_003E8__1.hotFixViewManager);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 36);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_25a7;
					IL_03a0:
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
					goto IL_0407;
					IL_1766:
					if (val2.GetResult())
					{
						HotPatchLog data7 = new HotPatchLog
						{
							s_step_id = "log_sdk_login"
						};
						HotPatchLogReport.Instance.Report(data7);
						val3 = _003C_003E8__1.hotFixViewManager.ShowEmptyInfo();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 23);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_17f9;
					}
					goto end_IL_000e;
					IL_0407:
					val.GetResult();
					PlatformSdkManagerNew.Instance.UnInitialize();
					flag = PlatformSdkManagerNew.Instance.Initialize(worldContext);
					goto IL_0429;
					IL_09da:
					val.GetResult();
					_003C_003E8__1.hotFixViewManager.Destroy();
					hotPatch.OnHotPatchFinish(updated: false, null);
					goto end_IL_000e;
					IL_1fdd:
					if (val2.GetResult())
					{
						if (_003CappPlatform_003E5__4 == "Windows")
						{
							if (_003CbIsWinAutoRestartPlatform_003E5__14)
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
					IL_0491:
					if (val2.GetResult())
					{
						AppUtil.QuitGame("ProcessLine");
					}
					goto end_IL_000e;
					IL_1362:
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
						goto IL_13d8;
					}
					goto IL_13e0;
					IL_04a9:
					val2 = _003C_003E8__1.hotFixViewManager.ShowPrivacyProtocolView().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 6);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_050e;
					IL_23e5:
					val2.GetResult();
					HotPatchLogReport.Instance.ReportStartupTiming(EStartupTimingStep.HotPatchEnd, "Completed");
					LauncherLog.Instance.Info("热更流程执行完毕，开始进入游戏场景", default(ReadOnlySpan<(string, object)>));
					HotPatchLogReport.Instance.ReportLogin(3, "update_success");
					_003Cend_ret_003E5__6.success = true;
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					data8 = new HotPatchLog
					{
						s_step_id = "launcher_hp_check_driver"
					};
					HotPatchLogReport.Instance.Report(data8);
					val3 = hotPatch.CheckGLDriver(_003C_003E8__1.hotFixViewManager);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 35);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_24df;
					IL_050e:
					result2 = val2.GetResult();
					if (result2)
					{
						goto IL_061e;
					}
					if (CSharpScript.Launcher.Platform.Platform.Instance.IsPs5Platform())
					{
						goto IL_0606;
					}
					AppUtil.QuitGame("ProcessLine");
					goto end_IL_000e;
					IL_17f9:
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
					goto IL_188c;
					IL_0606:
					if (!result2)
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
						goto IL_0591;
					}
					goto IL_061e;
					IL_13d8:
					val2.GetResult();
					goto IL_13e0;
					IL_0c34:
					if (val2.GetResult())
					{
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckEnd, new Dictionary<string, string> { ["eventParams"] = "update_start" }));
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckStart, new Dictionary<string, string> { ["eventParams"] = "update_remote" }));
						hotPatch.State = EHotPatchState.Downloading;
						HotPatchLog data9 = new HotPatchLog
						{
							s_step_id = "launcher_hp_get_remote_ver_config"
						};
						HotPatchLogReport.Instance.Report(data9);
						val2 = _003ChotPatchProcedure_003E5__8.GetRemoteVersionConfig().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 13);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_0d8f;
					}
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "get local app version failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.VersionCheckFail, new Dictionary<string, string> { ["eventParams"] = "update_start_failed" }));
					goto end_IL_000e;
					IL_0591:
					val.GetResult();
					val2 = _003C_003E8__1.hotFixViewManager.ShowPrivacyProtocolView().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 8);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_05fd;
					IL_20c3:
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
							num = (_003C_003E1__state = 32);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_2249;
					}
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadStart, new Dictionary<string, string> { ["eventParams"] = "mount_pak" }));
					data10 = new HotPatchLog
					{
						s_step_id = "launcher_hp_mount_resource"
					};
					HotPatchLogReport.Instance.Report(data10);
					_003CresourceDiff_003E5__13.MountFiles();
					if (VideoResUpdate.Instance.GetIsSeparateVideo())
					{
						VideoResUpdate.Instance.MountPaks();
					}
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadEnd, new Dictionary<string, string> { ["eventParams"] = "mount_pak" }));
					data11 = new HotPatchLog
					{
						s_step_id = "launcher_hp_procedure_complete"
					};
					HotPatchLogReport.Instance.Report(data11);
					HotPatchLoginReport.Report(HotPatchLoginReport.CreateHotPatchLog("update_check_passed", "success"));
					val2 = _003ChotPatchProcedure_003E5__8.Complete().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 34);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_23e5;
					IL_05fd:
					result2 = val2.GetResult();
					goto IL_0606;
					IL_1212:
					val.GetResult();
					iosAuditFirstDownloadTip = BaseConfigController.Instance.GetIosAuditFirstDownloadTip();
					iosAuditFirstDownloadTipWithSkip = BaseConfigController.Instance.GetIosAuditFirstDownloadTipWithSkip();
					item = KuroApplication.IniPlatformName();
					instance2 = LauncherLog.Instance;
					buffer2 = default;
					buffer2[0] = ("needBackToGame", _003CneedBackToGame_003E5__7);
					buffer2[1] = ("iosAuditFirstDownloadTip", iosAuditFirstDownloadTip);
					buffer2[2] = ("iosAuditFirstDownloadTipWithSkip", iosAuditFirstDownloadTipWithSkip);
					buffer2[3] = ("platformName", item);
					instance2.Info("[iOS母包] [BackToGame] [ProcessLineDiff] 是否跳过热更", buffer2);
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
							goto IL_1362;
						}
						goto IL_13e0;
					}
					_003C_003E8__1.hotFixViewManager.TryShowNoticeBtn();
					data12 = new HotPatchLog
					{
						s_step_id = "launcher_hp_update_launcher"
					};
					HotPatchLogReport.Instance.Report(data12);
					downloader2 = new UrlPrefixDownload();
					reportEvent2 = new UpdateReportEvent("launcher");
					uiEvent2 = new UpdateUiEvent(_003C_003E8__1.hotFixViewManager, "launcher");
					resPackageInfos = new List<ResPackageInfo> { ResPackageInfo.LauncherInfo };
					_003ClauncherDiff_003E5__10 = new DiffUpdate(resPackageInfos, downloader2, uiEvent2, reportEvent2);
					val3 = NearbyQuitGate.ParkIfPending();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 20);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_1569;
					IL_061e:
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
							bool flag5 = activeTier == ETier.None;
							RemoteInfo.Instance.ActiveTier = (flag5 ? LauncherDeviceTierLib.GetHighestSupportTier() : activeTier);
							LauncherLog instance3 = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
							buffer3[0] = ("tier", (LauncherDeviceTierLib.TierToLabel(RemoteInfo.Instance.ActiveTier) != "") ? LauncherDeviceTierLib.TierToLabel(RemoteInfo.Instance.ActiveTier) : "None");
							buffer3[1] = ("source", flag5 ? "最高支持档位" : "启动参数或本地记录");
							instance3.Info("非热更包初始化资源档位", buffer3);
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
						goto IL_08f7;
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
					goto IL_0c34;
					IL_22b7:
					val.GetResult();
					goto end_IL_000e;
					IL_1b9f:
					val.GetResult();
					val2 = _003ChotPatchProcedure_003E5__8.UpdateResource(bUseBgDownload: true, _003CresourceDiff_003E5__13, bIsLauncher: false).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 28);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_1c0f;
					IL_25a7:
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
						num = (_003C_003E1__state = 37);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_0edf:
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
						val3 = PackageUpdateController.Instance.TryOpenPackageUpdateTipsView(_003C_003E8__1.hotFixViewManager);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 15);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CProcessLineDiff_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_1075;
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
					goto IL_1212;
					IL_19ef:
					val2.GetResult();
					goto IL_19f7;
					IL_15d9:
					if (val2.GetResult())
					{
						HotPatchLog data16 = new HotPatchLog
						{
							s_step_id = "launcher_hp_mount_launcher"
						};
						HotPatchLogReport.Instance.Report(data16);
						CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadEnd, new Dictionary<string, string> { ["eventParams"] = "update_launcher" }));
						HotPatchLog data17 = new HotPatchLog
						{
							s_step_id = "launcher_hp_wether_reboot_launcher"
						};
						HotPatchLogReport.Instance.Report(data17);
						_003ClauncherNeedRestart_003E5__11 = _003ClauncherDiff_003E5__10.NeedReboot();
						if (_003ClauncherNeedRestart_003E5__11)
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
						goto IL_1766;
					}
					HotPatchLogReport.Instance.ReportLogin(3, "update_failed");
					_003Cend_ret_003E5__6.success = false;
					_003Cend_ret_003E5__6.info = "update launcher failed";
					_003CendLog_003E5__5.s_step_result = LauncherJson.Stringify(_003Cend_ret_003E5__6);
					HotPatchLogReport.Instance.Report(_003CendLog_003E5__5);
					CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.ReportEvent(HotPatchReportData.CreateData(ESdkHotPatchReportEnum.ResourceDownloadFail, new Dictionary<string, string> { ["eventParams"] = "update_launcher_updateResource_failed" }));
					goto end_IL_000e;
					IL_1075:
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
					goto IL_10e3;
					IL_1569:
					val.GetResult();
					val2 = _003ChotPatchProcedure_003E5__8.UpdateResource(bUseBgDownload: false, _003ClauncherDiff_003E5__10, bIsLauncher: true).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 21);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CProcessLineDiff_003Ed__10>(ref val2, ref this);
						return;
					}
					goto IL_15d9;
				}
				val.GetResult();
				HotPatchLog data18 = new HotPatchLog
				{
					s_step_id = "launcher_hp_call_finish"
				};
				HotPatchLogReport.Instance.Report(data18);
				bool flag6 = _003ClauncherDiff_003E5__10.HadDiskChange || _003CresourceDiff_003E5__13.HadDiskChange || _003ChotPatchProcedure_003E5__8.HadOldResCleaned;
				LauncherLog instance5 = LauncherLog.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer5 = default;
				buffer5[0] = ("launcherDiff.HadDiskChange", _003ClauncherDiff_003E5__10.HadDiskChange);
				buffer5[1] = ("resourceDiff.HadDiskChange", _003CresourceDiff_003E5__13.HadDiskChange);
				buffer5[2] = ("HadOldResCleaned", _003ChotPatchProcedure_003E5__8.HadOldResCleaned);
				buffer5[3] = ("hasAnyDiskChange", flag6);
				instance5.Info("[ExitCode] final summary", buffer5);
				hotPatch.OnHotPatchFinish(updated: true, _003ChotPatchProcedure_003E5__8, flag6);
				HotPatchLog data19 = new HotPatchLog
				{
					s_step_id = "launcher_hp_all_complete"
				};
				HotPatchLogReport.Instance.Report(data19);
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
				_003CresourceDiff_003E5__13 = null;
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
			_003CresourceDiff_003E5__13 = null;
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

		private int _003Cremain_003E5__2;

		private int _003Ctotal_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0215: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_037f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0384: Unknown result type (might be due to invalid IL or missing references)
			//IL_038c: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_047f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0484: Unknown result type (might be due to invalid IL or missing references)
			//IL_048c: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_03af: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_0346: Unknown result type (might be due to invalid IL or missing references)
			//IL_034a: Unknown result type (might be due to invalid IL or missing references)
			//IL_034f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0441: Unknown result type (might be due to invalid IL or missing references)
			//IL_0446: Unknown result type (might be due to invalid IL or missing references)
			//IL_044a: Unknown result type (might be due to invalid IL or missing references)
			//IL_044f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0364: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_0464: Unknown result type (might be due to invalid IL or missing references)
			//IL_0466: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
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
							val2 = view.WaitFrame(15);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__14>(ref val, ref this);
								return;
							}
							goto IL_022c;
						}
						LauncherLog instance2 = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("remain", _003Cremain_003E5__2);
						buffer2[1] = ("total", _003Ctotal_003E5__3);
						instance2.Error("precompile shaders total < remain.", buffer2);
					}
					goto end_IL_0007;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022c;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_039b;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0404;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_049b;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_022c:
					val.GetResult();
					UKuroLauncherLibrary.SetPrecompileShaderBatchMode(2);
					goto IL_0416;
					IL_0416:
					if (_003Cremain_003E5__2 > 0)
					{
						float num2 = (float)(_003Ctotal_003E5__3 - _003Cremain_003E5__2) * 1f / (float)_003Ctotal_003E5__3;
						string text2 = $"{num2 * 100f:F0}%";
						LauncherLog instance3 = LauncherLog.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
						buffer3[0] = ("remain", _003Cremain_003E5__2);
						buffer3[1] = ("total", _003Ctotal_003E5__3);
						buffer3[2] = ("rate", num2);
						buffer3[3] = ("percent", text2);
						instance3.Debug("precompile shaders progress.", buffer3);
						val2 = view.UpdateProgress(true, num2, "CompilingShader", text2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__14>(ref val, ref this);
							return;
						}
						goto IL_039b;
					}
					val2 = view.UpdateProgress(true, 1f, "CompilingShader", "100%");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_049b;
					IL_0404:
					val.GetResult();
					_003Cremain_003E5__2 = UKuroLauncherLibrary.GetRemainPrecompileShaders();
					goto IL_0416;
					IL_039b:
					val.GetResult();
					val2 = view.WaitFrame(15);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_0404;
					IL_049b:
					val.GetResult();
					val2 = view.WaitFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowCompileShadersProgress_003Ed__14>(ref val, ref this);
						return;
					}
					break;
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
	private UniTask ShowCompileShadersProgress(HotFixManager view)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowCompileShadersProgress_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.view = view;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowCompileShadersProgress_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearPatch()
	{
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		LauncherLog.Instance.Info("开始清理补丁！", default(ReadOnlySpan<(string, object)>));
		HotPatchLog hotPatchLog = new HotPatchLog();
		hotPatchLog.s_step_id = "clear_patch_resources";
		HotPatchLogReport.Instance.Report(hotPatchLog);
		ResPackageInfo.LauncherInfo.ClearRecord();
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
		RestartToBootstrap(notifyClearPatch: true);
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
