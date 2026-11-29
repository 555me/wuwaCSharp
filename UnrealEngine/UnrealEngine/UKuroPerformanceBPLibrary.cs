using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroPerformance.KuroPerformanceBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroPerformanceBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroPerformance.KuroPerformanceBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPerformanceBPLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPerformanceBPLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool UpdateGameConfigSceneTransition(bool Enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool UpdateGameConfigFPS(int FPS);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool UnregisterCriticalThreads(int GameTid, int RenderTid, int RHITid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int TickPerfReport();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int TickPerformanceReport();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Tick();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool SyncRenderingFrameID(int FrameId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool StopService(int Service);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool StopPerformanceAdaptiveService(int EServiceFlags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool StartService(int Service);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool StartPerformanceAdaptiveService(int EServiceFlags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool SetTargetFPS(int FPS, int ThreadId = 0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetPerformanceAdaptiveStatus(bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool SetForeground(bool bForeGround);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool RegisterCriticalThreads(int GameTid, int RenderTid, int RHITid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool PredictWorkload(int CPULoadScale, int GPULoadScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsPredictGPUWorkloadSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsPredictCPUWorkloadSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsPerformanceAdaptiveRunning();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsPerformanceAdaptiveInitialize();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool InitGameConfigSceneTransition(bool Enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool InitGameConfigFPS(int FPS);

	public static void GetTickedPerformanceReportAndAdvice(in FGetTickedPerformanceReportAndAdviceDelegate? ReportDelegate)
	{
		__GetTickedPerformanceReportAndAdvice_Internal(ReportDelegate?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetRegisterRHIThreadId();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetRegisterRenderThreadId();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetRegisterGameThreadId();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetMaxBoostDurationInSecondForGPU();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetMaxBoostDurationInSecondForCPU();

	public unsafe static string GetInitReturnMessage()
	{
		return FString.ToStringAndDeleteNativePtr(__GetInitReturnMessage_Internal());
	}

	public static void GetCurrentTemperatureData(in FGetCurrentTemperatureDataDelegate? Delegate)
	{
		__GetCurrentTemperatureData_Internal(Delegate?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetCurrentAndroidDeviceRequireAdaptiveModule();

	public unsafe static string GetCurrentActivePerformanceAdaptiveModuleName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurrentActivePerformanceAdaptiveModuleName_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool BoostGPU(int FrequencyPercentage, int BoostDurationInMilliSecond, bool bBoostMemory = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool BoostCPU(int FrequencyPercentage, int BoostDurationInMilliSecond, bool bBoostMemory = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetTickedPerformanceReportAndAdvice_Internal(nint ReportDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetInitReturnMessage_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetCurrentTemperatureData_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurrentActivePerformanceAdaptiveModuleName_Internal();

	static UKuroPerformanceBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroPerformance.KuroPerformanceBPLibrary");
	}

	protected UKuroPerformanceBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
