using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CrashSight.CrashSightProxyLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UCrashSightProxyLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetUserId_FunctionParams
	{
		[FieldOffset(0)]
		public FString UserId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetCustomDataCache_FunctionParams
	{
		[FieldOffset(0)]
		public FString Key;

		[FieldOffset(16)]
		public FString Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetCustomDataByFName_FunctionParams
	{
		[FieldOffset(0)]
		public FName Key;

		[FieldOffset(16)]
		public FString Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetCustomData_FunctionParams
	{
		[FieldOffset(0)]
		public FString Key;

		[FieldOffset(16)]
		public FString Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetBranchInfo_FunctionParams
	{
		[FieldOffset(0)]
		public FString Stream;

		[FieldOffset(16)]
		public FString Changelist;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __ReportException_FunctionParams
	{
		[FieldOffset(0)]
		public int Type;

		[FieldOffset(8)]
		public FString Name;

		[FieldOffset(24)]
		public FString Message;

		[FieldOffset(40)]
		public FString Stack;

		[FieldOffset(56)]
		public FString Extras;

		[FieldOffset(72)]
		public bool Async;

		[FieldOffset(73)]
		public bool Quit;

		[FieldOffset(76)]
		public int DumpNativeType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSdkDeviceId_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	public new const string __ObjectPath = "/Script/CrashSight.CrashSightProxyLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __TestCriticalError_NativeFunctionPtr;

	private static nint __Test_NativeFunctionPtr;

	private static nint __SetUserId_NativeFunctionPtr;

	private static nint __SetCustomDataCache_NativeFunctionPtr;

	private static nint __SetCustomDataByFName_NativeFunctionPtr;

	private static nint __SetCustomData_NativeFunctionPtr;

	private static nint __SetBranchInfo_NativeFunctionPtr;

	private static nint __ReportException_NativeFunctionPtr;

	private static nint __GetSdkDeviceId_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCrashSightProxyLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCrashSightProxyLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void TestCriticalError()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TestCriticalError_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void Test()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Test_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void SetUserId(string UserId)
	{
		__SetUserId_FunctionParams* ptr = (__SetUserId_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetUserId_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->UserId, UserId);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetUserId_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetUserId_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetCustomDataCache(string Key, string Value)
	{
		__SetCustomDataCache_FunctionParams* ptr = (__SetCustomDataCache_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCustomDataCache_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Key, Key);
		FString.CopyFrom(&ptr->Value, Value);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetCustomDataCache_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetCustomDataCache_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetCustomDataByFName(in FName Key, string Value)
	{
		__SetCustomDataByFName_FunctionParams* ptr = (__SetCustomDataByFName_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCustomDataByFName_NativeFunctionPtr, ptr);
		ptr->Key = Key;
		FString.CopyFrom(&ptr->Value, Value);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetCustomDataByFName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetCustomDataByFName_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetCustomData(string Key, string Value)
	{
		__SetCustomData_FunctionParams* ptr = (__SetCustomData_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCustomData_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Key, Key);
		FString.CopyFrom(&ptr->Value, Value);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetCustomData_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetCustomData_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetBranchInfo(string Stream, string Changelist)
	{
		__SetBranchInfo_FunctionParams* ptr = (__SetBranchInfo_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetBranchInfo_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->Stream, Stream);
		FString.CopyFrom(&ptr->Changelist, Changelist);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetBranchInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetBranchInfo_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ReportException(int Type, string Name, string Message, string Stack, string Extras, bool Async, bool Quit, int DumpNativeType)
	{
		__ReportException_FunctionParams* ptr = (__ReportException_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ReportException_NativeFunctionPtr, ptr);
		ptr->Type = Type;
		FString.CopyFrom(&ptr->Name, Name);
		FString.CopyFrom(&ptr->Message, Message);
		FString.CopyFrom(&ptr->Stack, Stack);
		FString.CopyFrom(&ptr->Extras, Extras);
		ptr->Async = Async;
		ptr->Quit = Quit;
		ptr->DumpNativeType = DumpNativeType;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ReportException_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__ReportException_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static string GetSdkDeviceId()
	{
		__GetSdkDeviceId_FunctionParams* ptr = (__GetSdkDeviceId_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSdkDeviceId_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetSdkDeviceId_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetSdkDeviceId_NativeFunctionPtr, ptr);
		return result;
	}

	static UCrashSightProxyLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/CrashSight.CrashSightProxyLibrary");
	}

	protected UCrashSightProxyLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
