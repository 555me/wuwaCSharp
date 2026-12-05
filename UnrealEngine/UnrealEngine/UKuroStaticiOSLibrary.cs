using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroStaticiOSLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroStaticiOSLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OpenAppWithUrl_FunctionParams
	{
		[FieldOffset(0)]
		public FString url;

		[FieldOffset(16)]
		public FString failUrl;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetDeviceJailbroken_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/KuroUtility.KuroStaticiOSLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __OpenAppWithUrl_NativeFunctionPtr;

	private static nint __GetDeviceJailbroken_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroStaticiOSLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroStaticiOSLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void OpenAppWithUrl(string url, string failUrl)
	{
		__OpenAppWithUrl_FunctionParams* ptr = (__OpenAppWithUrl_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OpenAppWithUrl_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->url, url);
		FString.CopyFrom(&ptr->failUrl, failUrl);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenAppWithUrl_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__OpenAppWithUrl_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool GetDeviceJailbroken()
	{
		__GetDeviceJailbroken_FunctionParams* ptr = (__GetDeviceJailbroken_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDeviceJailbroken_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetDeviceJailbroken_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UKuroStaticiOSLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroStaticiOSLibrary");
	}

	protected UKuroStaticiOSLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
