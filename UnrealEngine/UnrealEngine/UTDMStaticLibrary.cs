using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroTDM.TDMStaticLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UTDMStaticLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetRouterAddress_FunctionParams
	{
		[FieldOffset(0)]
		public bool isTest;

		[FieldOffset(8)]
		public FString address;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __Initialize_FunctionParams
	{
		[FieldOffset(0)]
		public FString appId;

		[FieldOffset(16)]
		public FString appChannel;

		[FieldOffset(32)]
		public FString appKey;

		[FieldOffset(48)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetDeviceInfo_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EnableDeviceInfoCollect_FunctionParams
	{
		[FieldOffset(0)]
		public FString model;

		[FieldOffset(16)]
		public bool state;

		[FieldOffset(20)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __EnableDeviceInfo_FunctionParams
	{
		[FieldOffset(0)]
		public bool enable;
	}

	public new const string __ObjectPath = "/Script/KuroTDM.TDMStaticLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __SetRouterAddress_NativeFunctionPtr;

	private static nint __RegisterLifeCycle_NativeFunctionPtr;

	private static nint __Initialize_NativeFunctionPtr;

	private static nint __GetDeviceInfo_NativeFunctionPtr;

	private static nint __EnableDeviceInfoCollect_NativeFunctionPtr;

	private static nint __EnableDeviceInfo_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTDMStaticLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTDMStaticLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void SetRouterAddress(bool isTest, string address)
	{
		__SetRouterAddress_FunctionParams* ptr = (__SetRouterAddress_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetRouterAddress_NativeFunctionPtr, ptr);
		ptr->isTest = isTest;
		FString.CopyFrom(&ptr->address, address);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetRouterAddress_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SetRouterAddress_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RegisterLifeCycle()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RegisterLifeCycle_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static bool Initialize(string appId, string appChannel, string appKey)
	{
		__Initialize_FunctionParams* ptr = (__Initialize_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Initialize_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->appId, appId);
		FString.CopyFrom(&ptr->appChannel, appChannel);
		FString.CopyFrom(&ptr->appKey, appKey);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Initialize_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__Initialize_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetDeviceInfo()
	{
		__GetDeviceInfo_FunctionParams* ptr = (__GetDeviceInfo_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDeviceInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetDeviceInfo_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetDeviceInfo_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static int EnableDeviceInfoCollect(string model, bool state)
	{
		__EnableDeviceInfoCollect_FunctionParams* ptr = (__EnableDeviceInfoCollect_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__EnableDeviceInfoCollect_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->model, model);
		ptr->state = state;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __EnableDeviceInfoCollect_NativeFunctionPtr, ptr);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__EnableDeviceInfoCollect_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void EnableDeviceInfo(bool enable)
	{
		__EnableDeviceInfo_FunctionParams* ptr = (__EnableDeviceInfo_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__EnableDeviceInfo_NativeFunctionPtr, ptr);
		ptr->enable = enable;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __EnableDeviceInfo_NativeFunctionPtr, ptr);
	}

	static UTDMStaticLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroTDM.TDMStaticLibrary");
	}

	protected UTDMStaticLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
