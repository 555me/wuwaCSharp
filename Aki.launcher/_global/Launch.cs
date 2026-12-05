using System;
using System.Globalization;
using AkiClient.Game.Aki.Core;
using CSharpScript.Launcher;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.InputDevice;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using CSharpScript.ThirdParty.UniTaskExtensions;
using CSharpScript.Typing;
using UnrealEngine;
using UnrealEngine.Extension;

public class Launch
{
	[StaticVariableRuleIgnore]
	public static string StartupTraceId;

	[StaticVariableRuleIgnore]
	public static BP_MainGameInstance_C? LaunchGameInstance;

	public static void DoLaunch(UGameInstance gameInstance)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		StaticVariableRegister.ResetRequiredStaticDefaultValue();
		DelegateUtils.CreateStaticDefaultValue();
		UnobservedExceptionHandler.Initialize(gameInstance);
		LauncherLog.Instance.Info($"[ScriptBuildInfo] Optimize: {CSharpScriptBuildInfo.Optimized}", default(ReadOnlySpan<(string, object)>));
		bool flag = true;
		bool flag2 = SharpherealNativeWrapper.IsEnabled();
		LauncherLog.Instance.Info($"[ScriptBuildInfo] ENABLE_SHARPHEREAL_NATIVE_WRAPPER: C# compile-time={flag}, C++ runtime={flag2}", default(ReadOnlySpan<(string, object)>));
		if (flag && !flag2)
		{
			LauncherLog.Instance.Error("[ScriptBuildInfo] 非编辑器环境 C++ 未开启 NativeWrapper,请检查 SharpherealWrapper.Build.cs 的 bCompileCppNativeWrapper 是否为 true。", default(ReadOnlySpan<(string, object)>));
		}
		BP_MainGameInstance_C? bP_MainGameInstance_C = (LaunchGameInstance = gameInstance as BP_MainGameInstance_C);
		UWorld world = UObjectExtensions.GetWorld((UObject)(object)bP_MainGameInstance_C);
		StaticVariableRegister.CreateRequiredStaticDefaultValue();
		StartupTraceId = ((object)UKismetGuidLibrary.NewGuid()/*cast due to constrained. prefix*/).ToString();
		HotPatchLogReport.Instance.Init(StartupTraceId);
		bP_MainGameInstance_C.IsStartFromLaunch = true;
		AppUtil.SetWorldContext((UObject)(object)world);
		InputDevice.Instance.Initialize();
		CloudGameManagerLauncher.Instance.Init();
		LauncherStorageLib.Instance.Initialize();
		LauncherConfigLib.Instance.Initialize();
		LauncherLanguageLib.Instance.Initialize(UKuroStaticLibrary.IsEditor((UObject)(object)world));
		LauncherResourceLib.Instance.Initialize();
		LauncherGameSettingLib.Instance.InitInLaunch(world);
		LauncherLog.Instance.Info("cs launch called, starting HotPatch 进入c#环境", default(ReadOnlySpan<(string, object)>));
		HotPatchLogReport.Instance.World = world;
		HotPatch.Instance.Start((UObject)(object)world, gameInstance);
	}
}
