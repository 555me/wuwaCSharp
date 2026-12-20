using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroPerfSightExt.KuroPerfSightExtLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroPerfSightExtLibrary : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetCaptureEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnabled;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __RequestFrameCapture_FunctionParams
	{
		[FieldOffset(0)]
		public long StatsFrameNumber;

		[FieldOffset(8)]
		public double MeasuredFrameMs;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RequestCurrentFrameCapture_FunctionParams
	{
		[FieldOffset(0)]
		public double MeasuredFrameMs;

		[FieldOffset(8)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetStatusJson_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetCurrentStatsFrameNumber_FunctionParams
	{
		[FieldOffset(0)]
		public long __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __Configure_FunctionParams
	{
		[FieldOffset(0)]
		public FString ConfigJson;

		[FieldOffset(16)]
		public FString __Result;
	}

	public new const string __ObjectPath = "/Script/KuroPerfSightExt.KuroPerfSightExtLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SetCaptureEnabled_NativeFunctionPtr;

	private static nint __RequestFrameCapture_NativeFunctionPtr;

	private static nint __RequestCurrentFrameCapture_NativeFunctionPtr;

	private static nint __GetStatusJson_NativeFunctionPtr;

	private static nint __GetCurrentStatsFrameNumber_NativeFunctionPtr;

	private static nint __Configure_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPerfSightExtLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPerfSightExtLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void SetCaptureEnabled(bool bEnabled)
	{
		__SetCaptureEnabled_FunctionParams* ptr = (__SetCaptureEnabled_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCaptureEnabled_NativeFunctionPtr, ptr);
		ptr->bEnabled = bEnabled;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetCaptureEnabled_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool RequestFrameCapture(long StatsFrameNumber, double MeasuredFrameMs)
	{
		__RequestFrameCapture_FunctionParams* ptr = (__RequestFrameCapture_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RequestFrameCapture_NativeFunctionPtr, ptr);
		ptr->StatsFrameNumber = StatsFrameNumber;
		ptr->MeasuredFrameMs = MeasuredFrameMs;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RequestFrameCapture_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static long RequestCurrentFrameCapture(double MeasuredFrameMs)
	{
		__RequestCurrentFrameCapture_FunctionParams* ptr = (__RequestCurrentFrameCapture_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RequestCurrentFrameCapture_NativeFunctionPtr, ptr);
		ptr->MeasuredFrameMs = MeasuredFrameMs;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RequestCurrentFrameCapture_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetStatusJson()
	{
		__GetStatusJson_FunctionParams* ptr = (__GetStatusJson_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStatusJson_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetStatusJson_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetStatusJson_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static long GetCurrentStatsFrameNumber()
	{
		__GetCurrentStatsFrameNumber_FunctionParams* ptr = (__GetCurrentStatsFrameNumber_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCurrentStatsFrameNumber_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetCurrentStatsFrameNumber_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string Configure(string ConfigJson)
	{
		__Configure_FunctionParams* ptr = (__Configure_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Configure_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->ConfigJson, ConfigJson);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Configure_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__Configure_NativeFunctionPtr, ptr);
		return result;
	}

	static UKuroPerfSightExtLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroPerfSightExt.KuroPerfSightExtLibrary");
	}

	protected UKuroPerfSightExtLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
