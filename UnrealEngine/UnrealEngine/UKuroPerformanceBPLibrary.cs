using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroPerformance.KuroPerformanceBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroPerformanceBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __UpdateGameConfigSceneTransition_FunctionParams
	{
		[FieldOffset(0)]
		public bool Enable;

		[FieldOffset(1)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __UpdateGameConfigFPS_FunctionParams
	{
		[FieldOffset(0)]
		public int FPS;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __UnregisterCriticalThreads_FunctionParams
	{
		[FieldOffset(0)]
		public int GameTid;

		[FieldOffset(4)]
		public int RenderTid;

		[FieldOffset(8)]
		public int RHITid;

		[FieldOffset(12)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __TickPerfReport_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __TickPerformanceReport_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __Tick_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SyncRenderingFrameID_FunctionParams
	{
		[FieldOffset(0)]
		public int FrameId;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __StopService_FunctionParams
	{
		[FieldOffset(0)]
		public int Service;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __StopPerformanceAdaptiveService_FunctionParams
	{
		[FieldOffset(0)]
		public int EServiceFlags;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __StartService_FunctionParams
	{
		[FieldOffset(0)]
		public int Service;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __StartPerformanceAdaptiveService_FunctionParams
	{
		[FieldOffset(0)]
		public int EServiceFlags;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __SetTargetFPS_FunctionParams
	{
		[FieldOffset(0)]
		public int FPS;

		[FieldOffset(4)]
		public int ThreadId;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetPerformanceAdaptiveStatus_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __SetForeground_FunctionParams
	{
		[FieldOffset(0)]
		public bool bForeGround;

		[FieldOffset(1)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RegisterCriticalThreads_FunctionParams
	{
		[FieldOffset(0)]
		public int GameTid;

		[FieldOffset(4)]
		public int RenderTid;

		[FieldOffset(8)]
		public int RHITid;

		[FieldOffset(12)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __PredictWorkload_FunctionParams
	{
		[FieldOffset(0)]
		public int CPULoadScale;

		[FieldOffset(4)]
		public int GPULoadScale;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsPredictGPUWorkloadSupported_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsPredictCPUWorkloadSupported_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsPerformanceAdaptiveRunning_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsPerformanceAdaptiveInitialize_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __InitGameConfigSceneTransition_FunctionParams
	{
		[FieldOffset(0)]
		public bool Enable;

		[FieldOffset(1)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __InitGameConfigFPS_FunctionParams
	{
		[FieldOffset(0)]
		public int FPS;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetTickedPerformanceReportAndAdvice_FunctionParams
	{
		[FieldOffset(0)]
		public byte ReportDelegate;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetRegisterRHIThreadId_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetRegisterRenderThreadId_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetRegisterGameThreadId_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetMaxBoostDurationInSecondForGPU_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetMaxBoostDurationInSecondForCPU_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetInitReturnMessage_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetCurrentTemperatureData_FunctionParams
	{
		[FieldOffset(0)]
		public byte Delegate;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetCurrentAndroidDeviceRequireAdaptiveModule_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetCurrentActivePerformanceAdaptiveModuleName_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __BoostGPU_FunctionParams
	{
		[FieldOffset(0)]
		public int FrequencyPercentage;

		[FieldOffset(4)]
		public int BoostDurationInMilliSecond;

		[FieldOffset(8)]
		public bool bBoostMemory;

		[FieldOffset(9)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __BoostCPU_FunctionParams
	{
		[FieldOffset(0)]
		public int FrequencyPercentage;

		[FieldOffset(4)]
		public int BoostDurationInMilliSecond;

		[FieldOffset(8)]
		public bool bBoostMemory;

		[FieldOffset(9)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/KuroPerformance.KuroPerformanceBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __UpdateGameConfigSceneTransition_NativeFunctionPtr;

	private static nint __UpdateGameConfigFPS_NativeFunctionPtr;

	private static nint __UnregisterCriticalThreads_NativeFunctionPtr;

	private static nint __TickPerfReport_NativeFunctionPtr;

	private static nint __TickPerformanceReport_NativeFunctionPtr;

	private static nint __Tick_NativeFunctionPtr;

	private static nint __SyncRenderingFrameID_NativeFunctionPtr;

	private static nint __StopService_NativeFunctionPtr;

	private static nint __StopPerformanceAdaptiveService_NativeFunctionPtr;

	private static nint __StartService_NativeFunctionPtr;

	private static nint __StartPerformanceAdaptiveService_NativeFunctionPtr;

	private static nint __SetTargetFPS_NativeFunctionPtr;

	private static nint __SetPerformanceAdaptiveStatus_NativeFunctionPtr;

	private static nint __SetForeground_NativeFunctionPtr;

	private static nint __RegisterCriticalThreads_NativeFunctionPtr;

	private static nint __PredictWorkload_NativeFunctionPtr;

	private static nint __IsPredictGPUWorkloadSupported_NativeFunctionPtr;

	private static nint __IsPredictCPUWorkloadSupported_NativeFunctionPtr;

	private static nint __IsPerformanceAdaptiveRunning_NativeFunctionPtr;

	private static nint __IsPerformanceAdaptiveInitialize_NativeFunctionPtr;

	private static nint __InitGameConfigSceneTransition_NativeFunctionPtr;

	private static nint __InitGameConfigFPS_NativeFunctionPtr;

	private static nint __GetTickedPerformanceReportAndAdvice_NativeFunctionPtr;

	private static nint __GetRegisterRHIThreadId_NativeFunctionPtr;

	private static nint __GetRegisterRenderThreadId_NativeFunctionPtr;

	private static nint __GetRegisterGameThreadId_NativeFunctionPtr;

	private static nint __GetMaxBoostDurationInSecondForGPU_NativeFunctionPtr;

	private static nint __GetMaxBoostDurationInSecondForCPU_NativeFunctionPtr;

	private static nint __GetInitReturnMessage_NativeFunctionPtr;

	private static nint __GetCurrentTemperatureData_NativeFunctionPtr;

	private static nint __GetCurrentAndroidDeviceRequireAdaptiveModule_NativeFunctionPtr;

	private static nint __GetCurrentActivePerformanceAdaptiveModuleName_NativeFunctionPtr;

	private static nint __BoostGPU_NativeFunctionPtr;

	private static nint __BoostCPU_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static bool UpdateGameConfigSceneTransition(bool Enable)
	{
		__UpdateGameConfigSceneTransition_FunctionParams* ptr = (__UpdateGameConfigSceneTransition_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateGameConfigSceneTransition_NativeFunctionPtr, ptr);
		ptr->Enable = Enable;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UpdateGameConfigSceneTransition_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool UpdateGameConfigFPS(int FPS)
	{
		__UpdateGameConfigFPS_FunctionParams* ptr = (__UpdateGameConfigFPS_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateGameConfigFPS_NativeFunctionPtr, ptr);
		ptr->FPS = FPS;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UpdateGameConfigFPS_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool UnregisterCriticalThreads(int GameTid, int RenderTid, int RHITid)
	{
		__UnregisterCriticalThreads_FunctionParams* ptr = (__UnregisterCriticalThreads_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UnregisterCriticalThreads_NativeFunctionPtr, ptr);
		ptr->GameTid = GameTid;
		ptr->RenderTid = RenderTid;
		ptr->RHITid = RHITid;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UnregisterCriticalThreads_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int TickPerfReport()
	{
		__TickPerfReport_FunctionParams* ptr = (__TickPerfReport_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TickPerfReport_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TickPerfReport_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int TickPerformanceReport()
	{
		__TickPerformanceReport_FunctionParams* ptr = (__TickPerformanceReport_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TickPerformanceReport_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TickPerformanceReport_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int Tick()
	{
		__Tick_FunctionParams* ptr = (__Tick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Tick_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Tick_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool SyncRenderingFrameID(int FrameId)
	{
		__SyncRenderingFrameID_FunctionParams* ptr = (__SyncRenderingFrameID_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SyncRenderingFrameID_NativeFunctionPtr, ptr);
		ptr->FrameId = FrameId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SyncRenderingFrameID_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool StopService(int Service)
	{
		__StopService_FunctionParams* ptr = (__StopService_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StopService_NativeFunctionPtr, ptr);
		ptr->Service = Service;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StopService_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool StopPerformanceAdaptiveService(int EServiceFlags)
	{
		__StopPerformanceAdaptiveService_FunctionParams* ptr = (__StopPerformanceAdaptiveService_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StopPerformanceAdaptiveService_NativeFunctionPtr, ptr);
		ptr->EServiceFlags = EServiceFlags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StopPerformanceAdaptiveService_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool StartService(int Service)
	{
		__StartService_FunctionParams* ptr = (__StartService_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartService_NativeFunctionPtr, ptr);
		ptr->Service = Service;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StartService_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool StartPerformanceAdaptiveService(int EServiceFlags)
	{
		__StartPerformanceAdaptiveService_FunctionParams* ptr = (__StartPerformanceAdaptiveService_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartPerformanceAdaptiveService_NativeFunctionPtr, ptr);
		ptr->EServiceFlags = EServiceFlags;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StartPerformanceAdaptiveService_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool SetTargetFPS(int FPS, int ThreadId = 0)
	{
		__SetTargetFPS_FunctionParams* ptr = (__SetTargetFPS_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTargetFPS_NativeFunctionPtr, ptr);
		ptr->FPS = FPS;
		ptr->ThreadId = ThreadId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetTargetFPS_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void SetPerformanceAdaptiveStatus(bool bEnable)
	{
		__SetPerformanceAdaptiveStatus_FunctionParams* ptr = (__SetPerformanceAdaptiveStatus_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetPerformanceAdaptiveStatus_NativeFunctionPtr, ptr);
		ptr->bEnable = bEnable;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetPerformanceAdaptiveStatus_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool SetForeground(bool bForeGround)
	{
		__SetForeground_FunctionParams* ptr = (__SetForeground_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetForeground_NativeFunctionPtr, ptr);
		ptr->bForeGround = bForeGround;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetForeground_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool RegisterCriticalThreads(int GameTid, int RenderTid, int RHITid)
	{
		__RegisterCriticalThreads_FunctionParams* ptr = (__RegisterCriticalThreads_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RegisterCriticalThreads_NativeFunctionPtr, ptr);
		ptr->GameTid = GameTid;
		ptr->RenderTid = RenderTid;
		ptr->RHITid = RHITid;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterCriticalThreads_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool PredictWorkload(int CPULoadScale, int GPULoadScale)
	{
		__PredictWorkload_FunctionParams* ptr = (__PredictWorkload_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PredictWorkload_NativeFunctionPtr, ptr);
		ptr->CPULoadScale = CPULoadScale;
		ptr->GPULoadScale = GPULoadScale;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PredictWorkload_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsPredictGPUWorkloadSupported()
	{
		__IsPredictGPUWorkloadSupported_FunctionParams* ptr = (__IsPredictGPUWorkloadSupported_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsPredictGPUWorkloadSupported_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsPredictGPUWorkloadSupported_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsPredictCPUWorkloadSupported()
	{
		__IsPredictCPUWorkloadSupported_FunctionParams* ptr = (__IsPredictCPUWorkloadSupported_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsPredictCPUWorkloadSupported_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsPredictCPUWorkloadSupported_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsPerformanceAdaptiveRunning()
	{
		__IsPerformanceAdaptiveRunning_FunctionParams* ptr = (__IsPerformanceAdaptiveRunning_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsPerformanceAdaptiveRunning_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsPerformanceAdaptiveRunning_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsPerformanceAdaptiveInitialize()
	{
		__IsPerformanceAdaptiveInitialize_FunctionParams* ptr = (__IsPerformanceAdaptiveInitialize_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsPerformanceAdaptiveInitialize_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsPerformanceAdaptiveInitialize_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool InitGameConfigSceneTransition(bool Enable)
	{
		__InitGameConfigSceneTransition_FunctionParams* ptr = (__InitGameConfigSceneTransition_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InitGameConfigSceneTransition_NativeFunctionPtr, ptr);
		ptr->Enable = Enable;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __InitGameConfigSceneTransition_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool InitGameConfigFPS(int FPS)
	{
		__InitGameConfigFPS_FunctionParams* ptr = (__InitGameConfigFPS_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InitGameConfigFPS_NativeFunctionPtr, ptr);
		ptr->FPS = FPS;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __InitGameConfigFPS_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void GetTickedPerformanceReportAndAdvice(in FGetTickedPerformanceReportAndAdviceDelegate? ReportDelegate)
	{
		__GetTickedPerformanceReportAndAdvice_FunctionParams* ptr = (__GetTickedPerformanceReportAndAdvice_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTickedPerformanceReportAndAdvice_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->ReportDelegate), ReportDelegate?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetTickedPerformanceReportAndAdvice_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__GetTickedPerformanceReportAndAdvice_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int GetRegisterRHIThreadId()
	{
		__GetRegisterRHIThreadId_FunctionParams* ptr = (__GetRegisterRHIThreadId_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRegisterRHIThreadId_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetRegisterRHIThreadId_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int GetRegisterRenderThreadId()
	{
		__GetRegisterRenderThreadId_FunctionParams* ptr = (__GetRegisterRenderThreadId_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRegisterRenderThreadId_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetRegisterRenderThreadId_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int GetRegisterGameThreadId()
	{
		__GetRegisterGameThreadId_FunctionParams* ptr = (__GetRegisterGameThreadId_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRegisterGameThreadId_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetRegisterGameThreadId_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int GetMaxBoostDurationInSecondForGPU()
	{
		__GetMaxBoostDurationInSecondForGPU_FunctionParams* ptr = (__GetMaxBoostDurationInSecondForGPU_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetMaxBoostDurationInSecondForGPU_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetMaxBoostDurationInSecondForGPU_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int GetMaxBoostDurationInSecondForCPU()
	{
		__GetMaxBoostDurationInSecondForCPU_FunctionParams* ptr = (__GetMaxBoostDurationInSecondForCPU_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetMaxBoostDurationInSecondForCPU_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetMaxBoostDurationInSecondForCPU_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetInitReturnMessage()
	{
		__GetInitReturnMessage_FunctionParams* ptr = (__GetInitReturnMessage_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetInitReturnMessage_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetInitReturnMessage_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetInitReturnMessage_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void GetCurrentTemperatureData(in FGetCurrentTemperatureDataDelegate? Delegate)
	{
		__GetCurrentTemperatureData_FunctionParams* ptr = (__GetCurrentTemperatureData_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCurrentTemperatureData_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->Delegate), Delegate?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetCurrentTemperatureData_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__GetCurrentTemperatureData_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int GetCurrentAndroidDeviceRequireAdaptiveModule()
	{
		__GetCurrentAndroidDeviceRequireAdaptiveModule_FunctionParams* ptr = (__GetCurrentAndroidDeviceRequireAdaptiveModule_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCurrentAndroidDeviceRequireAdaptiveModule_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetCurrentAndroidDeviceRequireAdaptiveModule_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetCurrentActivePerformanceAdaptiveModuleName()
	{
		__GetCurrentActivePerformanceAdaptiveModuleName_FunctionParams* ptr = (__GetCurrentActivePerformanceAdaptiveModuleName_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCurrentActivePerformanceAdaptiveModuleName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetCurrentActivePerformanceAdaptiveModuleName_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetCurrentActivePerformanceAdaptiveModuleName_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static bool BoostGPU(int FrequencyPercentage, int BoostDurationInMilliSecond, bool bBoostMemory = false)
	{
		__BoostGPU_FunctionParams* ptr = (__BoostGPU_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__BoostGPU_NativeFunctionPtr, ptr);
		ptr->FrequencyPercentage = FrequencyPercentage;
		ptr->BoostDurationInMilliSecond = BoostDurationInMilliSecond;
		ptr->bBoostMemory = bBoostMemory;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __BoostGPU_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool BoostCPU(int FrequencyPercentage, int BoostDurationInMilliSecond, bool bBoostMemory = false)
	{
		__BoostCPU_FunctionParams* ptr = (__BoostCPU_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__BoostCPU_NativeFunctionPtr, ptr);
		ptr->FrequencyPercentage = FrequencyPercentage;
		ptr->BoostDurationInMilliSecond = BoostDurationInMilliSecond;
		ptr->bBoostMemory = bBoostMemory;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __BoostCPU_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UKuroPerformanceBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroPerformance.KuroPerformanceBPLibrary");
	}

	protected UKuroPerformanceBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
