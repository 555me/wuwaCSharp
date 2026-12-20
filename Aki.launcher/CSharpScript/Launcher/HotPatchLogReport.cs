using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.HotPatchKuroSdk;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Platform.PlatformSdk;
using CSharpScript.Launcher.ThinkDataReport;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Launcher;

public class HotPatchLogReport : Singleton
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CReportEarlyShaderCompileStart_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HotPatchLogReport _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Invalid comparison between Unknown and I4
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatchLogReport hotPatchLogReport = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00e4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0168;
				}
				int consoleVariableIntValue;
				if (!IsWatchingEarlyShaderCompileStart && !string.IsNullOrEmpty(hotPatchLogReport.StartupTraceId) && UKuroLauncherLibrary.IsFirstIntoLauncher())
				{
					IsWatchingEarlyShaderCompileStart = true;
					consoleVariableIntValue = UKismetSystemLibrary.GetConsoleVariableIntValue("Kuro.PSO.EarlyPrecompileAcceptedSeconds");
					goto IL_00f6;
				}
				goto end_IL_000e;
				IL_00f6:
				UniTask val2;
				if (consoleVariableIntValue != 0)
				{
					int num2 = consoleVariableIntValue - 1;
					hotPatchLogReport.ReportStartupTiming(EStartupTimingStep.EarlyShaderCompileStart, null, num2);
					val2 = hotPatchLogReport.WatchEarlyShaderCompileEnd(num2);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReportEarlyShaderCompileStart_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_0168;
				}
				EKuroShaderReadinessState state = UKuroShaderReadinessLibrary.GetState();
				if (((int)state != 0 && (int)state != 8) || 1 == 0)
				{
					val2 = UniTaskEx.Delay(250, (DelayType)2, (PlayerLoopTiming)0, default(CancellationToken), false);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CReportEarlyShaderCompileStart_003Ed__34>(ref val, ref this);
						return;
					}
					goto IL_00e4;
				}
				IsWatchingEarlyShaderCompileStart = false;
				goto end_IL_000e;
				IL_00e4:
				val.GetResult();
				consoleVariableIntValue = UKismetSystemLibrary.GetConsoleVariableIntValue("Kuro.PSO.EarlyPrecompileAcceptedSeconds");
				goto IL_00f6;
				IL_0168:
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
	private struct _003CWatchEarlyShaderCompileEnd_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int acceptedElapsedSeconds;

		public HotPatchLogReport _003C_003E4__this;

		private bool _003CsawZeroRemainAfterCompileStarted_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Invalid comparison between Unknown and I4
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Invalid comparison between Unknown and I4
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HotPatchLogReport hotPatchLogReport = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					_003CsawZeroRemainAfterCompileStarted_003E5__2 = false;
					goto IL_001b;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0122;
				IL_00b9:
				UniTask val2 = UniTaskEx.Delay(250, (DelayType)2, (PlayerLoopTiming)0, default(CancellationToken), false);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 0);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWatchEarlyShaderCompileEnd_003Ed__35>(ref val, ref this);
					return;
				}
				goto IL_0122;
				IL_0122:
				val.GetResult();
				goto IL_001b;
				IL_001b:
				int consoleVariableIntValue = UKismetSystemLibrary.GetConsoleVariableIntValue("Kuro.PSO.EarlyPrecompileCompletedSeconds");
				if (consoleVariableIntValue > 0)
				{
					int value = Math.Max(acceptedElapsedSeconds, consoleVariableIntValue - 1);
					hotPatchLogReport.ReportStartupTiming(EStartupTimingStep.EarlyShaderCompileEnd, null, value);
				}
				else
				{
					EKuroShaderReadinessState state = UKuroShaderReadinessLibrary.GetState();
					if (((int)state != 0 && (int)state != 8) || 1 == 0)
					{
						if ((int)state != 6 || UKuroLauncherLibrary.GetRemainPrecompileShaders() > 0)
						{
							_003CsawZeroRemainAfterCompileStarted_003E5__2 = false;
							goto IL_00b9;
						}
						if (!_003CsawZeroRemainAfterCompileStarted_003E5__2)
						{
							_003CsawZeroRemainAfterCompileStarted_003E5__2 = true;
							goto IL_00b9;
						}
						int value2 = Math.Max(acceptedElapsedSeconds, (int)UKuroStaticLibrary.GetTimeSinceGameStartInSeconds());
						hotPatchLogReport.ReportStartupTiming(EStartupTimingStep.EarlyShaderCompileEnd, null, value2);
					}
				}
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

	private readonly string? UniqueId;

	private string? DeviceIdInternal;

	private string? VersionInternal;

	private string? PlatformInternal;

	private UWorld? WorldInternal;

	private bool IsSet;

	private string StartupTraceId = "";

	public string StartupUserId = "";

	private string? StartupCpuInfo;

	private string? StartupDeviceInfo;

	private string StartupDeviceId = "";

	[StaticVariableRuleIgnore]
	private static bool IsWatchingEarlyShaderCompileStart;

	private static HotPatchLogReport? _instance;

	public UWorld? World
	{
		get
		{
			return WorldInternal;
		}
		set
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			WorldInternal = value;
			if (value != null)
			{
				UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)value, TSubclassOf<UWorldSubsystem>.op_Implicit(UKuroPlayerPrefsSystem.StaticClass()));
				UKuroPlayerPrefsSystem val = (UKuroPlayerPrefsSystem)(object)((subsystem is UKuroPlayerPrefsSystem) ? subsystem : null);
				if (val != null && ((UnrealObject)val).IsValid())
				{
					string text = val.GetString("LoginDeviceId", ((object)UKismetGuidLibrary.NewGuid()/*cast due to constrained. prefix*/).ToString());
					val.SetString("LoginDeviceId", text);
					DeviceIdInternal = text;
					LauncherLog.Instance.Info("launcher login device id", ("id", (object)text));
					val.Save();
				}
				VersionInternal = UKuroLauncherLibrary.GetAppVersion() + "(" + BaseConfigController.Instance.GetPackageConfigOrDefault(TBuildInfoKey.Changelist, "") + ")";
				PlatformInternal = KuroApplication.IniPlatformName();
			}
		}
	}

	public string DeviceId => DeviceIdInternal ?? "";

	public string Platform => PlatformInternal ?? "";

	public string Version => VersionInternal ?? "";

	public static HotPatchLogReport Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new HotPatchLogReport();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init(string traceId)
	{
		StartupTraceId = traceId;
	}

	public static Dictionary<string, string> GetCustomerServiceDeviceInfo()
	{
		string text = (CSharpScript.Launcher.Platform.Platform.Instance.IsGamepadPlatform() ? UKuroStaticLibrary.GetConsoleModelName() : UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIDeviceName());
		return new Dictionary<string, string>
		{
			["device_os"] = KuroApplication.IniPlatformName() ?? "",
			["device_info"] = text ?? "",
			["cpu_info"] = UKuroStaticLibrary.GetDeviceCPU() ?? ""
		};
	}

	private string GetReportNetStatus()
	{
		if (PlatformInternal == "Android" || PlatformInternal == "IOS" || PlatformInternal == "OpenHarmony")
		{
			return (ENetworkType)UKuroLauncherLibrary.GetNetworkConnectionType() switch
			{
				ENetworkType.WiFi => "Wifi", 
				ENetworkType.Cell => "Stream", 
				_ => "Other", 
			};
		}
		if (PlatformInternal == "Windows" || PlatformInternal == "Mac" || PlatformInternal == "Linux")
		{
			return "Wired";
		}
		return "Other";
	}

	public void Report(CSharpScript.Launcher.Define.HotPatchLog? data)
	{
		if (data == null)
		{
			return;
		}
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		data.device_id = DeviceIdInternal;
		data.event_time = num.ToString();
		data.l_trigger_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		data.s_version = VersionInternal ?? "";
		data.net_status = GetReportNetStatus();
		data.client_platform = PlatformInternal ?? "";
		if (CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.CanUseSdk())
		{
			data.s_device_id = UKuroSDKManager.GetBasicInfo().DeviceId;
			if (!IsSet)
			{
				LauncherLog.Instance.Info("launcher sdk device id", ("id", (object)data.s_device_id));
				IsSet = true;
			}
		}
		data.s_client_version = ThinkDataLaunchReporter.Instance.ClientVersion;
		ThinkDataLaunchReporter.Instance.Report("c" + data.event_id, LauncherJson.Stringify(data));
	}

	public void Report(HotPatchLog data)
	{
		if (data == null)
		{
			return;
		}
		long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		data.device_id = DeviceIdInternal;
		data.event_time = num.ToString();
		data.l_trigger_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		data.s_version = VersionInternal ?? "";
		data.net_status = GetReportNetStatus();
		data.client_platform = PlatformInternal ?? "";
		if (CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.CanUseSdk())
		{
			data.s_device_id = UKuroSDKManager.GetBasicInfo().DeviceId;
			if (!IsSet)
			{
				LauncherLog.Instance.Info("launcher sdk device id", ("id", (object)data.s_device_id));
				IsSet = true;
			}
		}
		data.s_client_version = ThinkDataLaunchReporter.Instance.ClientVersion;
		ThinkDataLaunchReporter.Instance.Report("c" + data.event_id, LauncherJson.Stringify(data));
	}

	public void Report(PakKeyLog data)
	{
		if (data != null)
		{
			long num = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
			data.device_id = DeviceIdInternal ?? "";
			data.event_time = num.ToString();
			data.l_trigger_time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			data.s_version = VersionInternal ?? "";
			data.net_status = GetReportNetStatus();
			data.client_platform = PlatformInternal ?? "";
			data.s_client_version = ThinkDataLaunchReporter.Instance.ClientVersion;
			ThinkDataLaunchReporter.Instance.Report("c" + data.event_id, LauncherJson.Stringify(data));
		}
	}

	public void ReportLogin(int stepId, string stepResult)
	{
		LoginLogEvent loginLogEvent = new LoginLogEvent();
		loginLogEvent.i_step_id = stepId.ToString();
		loginLogEvent.s_step_result = stepResult;
		if (WorldInternal != null)
		{
			loginLogEvent.f_time = UGameplayStatics.GetTimeSeconds((UObject)(object)WorldInternal).ToString();
		}
		loginLogEvent.event_time = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
		loginLogEvent.device_id = DeviceIdInternal;
		loginLogEvent.s_tag = UniqueId;
		loginLogEvent.s_client_version = ThinkDataLaunchReporter.Instance.ClientVersion;
		ThinkDataLaunchReporter.Instance.Report("c" + loginLogEvent.event_id, LauncherJson.Stringify(loginLogEvent));
	}

	public void ReportAppLinksEvent(string deepvalue, string source)
	{
		AppLinksLog appLinksLog = new AppLinksLog();
		appLinksLog.s_step_id = "launch_by_deeplink";
		appLinksLog.s_deepvalue = deepvalue;
		appLinksLog.s_source = source;
		appLinksLog.event_time = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
		appLinksLog.device_id = DeviceIdInternal;
		appLinksLog.s_client_version = ThinkDataLaunchReporter.Instance.ClientVersion;
		appLinksLog.client_platform = PlatformInternal ?? "";
		ThinkDataLaunchReporter.Instance.Report("c" + appLinksLog.event_id, LauncherJson.Stringify(appLinksLog));
	}

	public void ReportHotPatchLog(HotPatchLogData data)
	{
		ThinkDataLaunchReporter.Instance.Report("c" + data.event_id, LauncherJson.Stringify(data));
	}

	public void ReportNetworkDetection(LauncherNetworkDetectionBaseLog logData)
	{
		logData.device_id = DeviceIdInternal ?? "";
		logData.s_client_version = ThinkDataLaunchReporter.Instance.ClientVersion;
		logData.client_platform = PlatformInternal ?? "";
		logData.event_time = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
		ThinkDataLaunchReporter.Instance.Report("c" + logData.event_id, LauncherJson.Stringify(logData) ?? "");
	}

	public void ReportVersionFirstDownloadType(bool typeIsAdd, int diffSpace, int allSpace, int needSpace)
	{
		LauncherVersionFirstDownloadTypeLog launcherVersionFirstDownloadTypeLog = new LauncherVersionFirstDownloadTypeLog();
		launcherVersionFirstDownloadTypeLog.i_download_type = ((!typeIsAdd) ? 1 : 2);
		launcherVersionFirstDownloadTypeLog.i_required_space_add = diffSpace;
		launcherVersionFirstDownloadTypeLog.i_required_space_all = allSpace;
		launcherVersionFirstDownloadTypeLog.i_required_space = needSpace;
		ThinkDataLaunchReporter.Instance.Report("c" + launcherVersionFirstDownloadTypeLog.event_id, LauncherJson.Stringify(launcherVersionFirstDownloadTypeLog));
	}

	public void ReportLoginProcessLink(string traceId, string userId, string userName, string loginStep, int errorCode)
	{
		LoginProcessLink loginProcessLink = new LoginProcessLink();
		loginProcessLink.s_trace_id = traceId;
		loginProcessLink.s_user_id = userId;
		loginProcessLink.s_user_name = userName;
		loginProcessLink.s_app_version = UKuroLauncherLibrary.GetAppVersion();
		loginProcessLink.s_launcher_version = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.LauncherPatchVersion, "") ?? "";
		loginProcessLink.s_resource_version = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PatchVersion, "") ?? "";
		loginProcessLink.s_client_version = BaseConfigController.Instance.GetVersionString();
		loginProcessLink.i_error_code = errorCode;
		loginProcessLink.s_cpu_info = UKuroStaticLibrary.GetDeviceCPU();
		loginProcessLink.s_device_info = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIDeviceName();
		loginProcessLink.s_driver_date = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIDriverDate();
		if (CSharpScript.Launcher.HotPatchKuroSdk.HotPatchKuroSdk.Instance.CanUseSdk())
		{
			loginProcessLink.s_device_id = UKuroSDKManager.GetBasicInfo().DeviceId;
		}
		loginProcessLink.s_command_line = KuroApplication.GetCommandLine();
		loginProcessLink.s_login_step = loginStep;
		int num = (int)HotFixManager.LocalResourceQualityTier;
		if (num == 0)
		{
			num = (int)LauncherDeviceTierLib.GetActiveTier();
		}
		loginProcessLink.s_quality_version = num;
		ThinkDataLaunchReporter.Instance.Report("c" + loginProcessLink.event_id, LauncherJson.Stringify(loginProcessLink));
	}

	public void ReportKeyListConfig(PakKeyLog? data, long timeOffset)
	{
		if (data != null)
		{
			long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
			data.device_id = DeviceId ?? "";
			data.event_time = ((num + timeOffset) / 1000).ToString();
			data.l_trigger_time = num + timeOffset;
			data.s_version = Version;
			data.net_status = GetReportNetStatus();
			data.client_platform = Platform;
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("device_id", data.device_id);
			buffer[1] = ("event_time", data.event_time);
			buffer[2] = ("timeOffset", timeOffset);
			instance.Info("ReportKeyListConfig", buffer);
			data.s_client_version = ThinkDataLaunchReporter.Instance.ClientVersion;
			ThinkDataLaunchReporter.Instance.Report("c" + data.event_id, LauncherJson.Stringify(data));
		}
	}

	[AsyncStateMachine(typeof(_003CReportEarlyShaderCompileStart_003Ed__34))]
	public UniTask ReportEarlyShaderCompileStart()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CReportEarlyShaderCompileStart_003Ed__34 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReportEarlyShaderCompileStart_003Ed__34>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWatchEarlyShaderCompileEnd_003Ed__35))]
	private UniTask WatchEarlyShaderCompileEnd(int acceptedElapsedSeconds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWatchEarlyShaderCompileEnd_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.acceptedElapsedSeconds = acceptedElapsedSeconds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWatchEarlyShaderCompileEnd_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ReportStartupTiming(EStartupTimingStep step, string? stepResult = null)
	{
		ReportStartupTiming(step, stepResult, null);
	}

	private void ReportStartupTiming(EStartupTimingStep step, string? stepResult, int? elapsedSecondsAtEvent)
	{
		if (step != EStartupTimingStep.EarlyShaderCompileStart && step != EStartupTimingStep.EarlyShaderCompileEnd && !UKuroLauncherLibrary.IsFirstIntoLauncher())
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Step", step);
			buffer[1] = ("stepResult", stepResult);
			instance.Info("二次启动不上报LOG", buffer);
		}
		else
		{
			if (string.IsNullOrEmpty(StartupTraceId))
			{
				return;
			}
			try
			{
				int i_cost_time = elapsedSecondsAtEvent ?? ((int)UKuroStaticLibrary.GetTimeSinceGameStartInSeconds());
				string text = StartupDeviceId;
				if (string.IsNullOrEmpty(text))
				{
					text = DeviceId;
					if (PlatformSdkManagerNew.Instance.IsSdkOn)
					{
						string deviceId = PlatformSdkManagerNew.Instance.GetPlatformSdk().GetDeviceId();
						if (!string.IsNullOrEmpty(deviceId))
						{
							text = deviceId;
						}
					}
					else if (LauncherSdk.canUseSdk())
					{
						FBasicInfo basicInfo = UKuroSDKManager.GetBasicInfo();
						string text2 = ((basicInfo != null) ? basicInfo.DeviceId : null);
						if (!string.IsNullOrEmpty(text2))
						{
							text = text2;
						}
					}
					StartupDeviceId = text;
				}
				string appVersion = UKuroLauncherLibrary.GetAppVersion();
				string text3 = LauncherJson.Stringify(new StartupTimingLog
				{
					s_step_id = step.ToString(),
					s_step_result = stepResult,
					i_cost_time = i_cost_time,
					os = KuroApplication.IniPlatformName(),
					s_device_info = (StartupDeviceInfo ?? (StartupDeviceInfo = UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIDeviceName())),
					s_cpu_info = (StartupCpuInfo ?? (StartupCpuInfo = UKuroStaticLibrary.GetDeviceCPU())),
					s_trace_id = StartupTraceId,
					s_user_id = StartupUserId,
					s_device_id = text,
					i_vulkan = ((CSharpScript.Launcher.Platform.Platform.Instance.IsAndroidPlatform() && UKuroRenderingRuntimeBPPluginBPLibrary.GetRHIName().Contains("Vulkan")) ? 1 : 0),
					s_appversion = appVersion,
					s_launcher_version = (LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.LauncherPatchVersion, appVersion) ?? appVersion),
					s_resource_version = (LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PatchVersion, appVersion) ?? appVersion)
				});
				if (text3 != null)
				{
					ThinkDataLaunchReporter.Instance.Report("c17", text3);
				}
			}
			catch (Exception item)
			{
				LauncherLog instance2 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("step", step);
				buffer2[1] = ("exception", item);
				instance2.Warn("启动耗时埋点上报失败", buffer2);
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		HotPatchLogReport? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static HotPatchLogReport()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}
}
