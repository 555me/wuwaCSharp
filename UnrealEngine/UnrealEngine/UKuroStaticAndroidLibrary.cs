using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroStaticAndroidLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroStaticAndroidLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OpenAppWithUrl_FunctionParams
	{
		[FieldOffset(0)]
		public FString schema;

		[FieldOffset(16)]
		public FString failSchema;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsScreenFolded_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsHarmonyOS_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsFoldableScreen_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetHarmonyOSVersion_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetDeviceIsRooted_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetDeviceIsEmulator_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetCustomChannel_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AddAndroidScreenChangeDelegate_FunctionParams
	{
		[FieldOffset(0)]
		public byte Handler;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AddAndroidFoldStateChangeDelegate_FunctionParams
	{
		[FieldOffset(0)]
		public byte Handler;
	}

	public new const string __ObjectPath = "/Script/KuroUtility.KuroStaticAndroidLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __OpenAppWithUrl_NativeFunctionPtr;

	private static nint __IsScreenFolded_NativeFunctionPtr;

	private static nint __IsHarmonyOS_NativeFunctionPtr;

	private static nint __IsFoldableScreen_NativeFunctionPtr;

	private static nint __GetHarmonyOSVersion_NativeFunctionPtr;

	private static nint __GetDeviceIsRooted_NativeFunctionPtr;

	private static nint __GetDeviceIsEmulator_NativeFunctionPtr;

	private static nint __GetCustomChannel_NativeFunctionPtr;

	private static nint __ClearAndroidScreenChangeDelegate_NativeFunctionPtr;

	private static nint __ClearAndroidFoldStateChangeDelegate_NativeFunctionPtr;

	private static nint __AddAndroidScreenChangeDelegate_NativeFunctionPtr;

	private static nint __AddAndroidFoldStateChangeDelegate_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroStaticAndroidLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroStaticAndroidLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void OpenAppWithUrl(string schema, string failSchema)
	{
		__OpenAppWithUrl_FunctionParams* ptr = (__OpenAppWithUrl_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OpenAppWithUrl_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->schema, schema);
		FString.CopyFrom(&ptr->failSchema, failSchema);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __OpenAppWithUrl_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__OpenAppWithUrl_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool IsScreenFolded()
	{
		__IsScreenFolded_FunctionParams* ptr = (__IsScreenFolded_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsScreenFolded_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsScreenFolded_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsHarmonyOS()
	{
		__IsHarmonyOS_FunctionParams* ptr = (__IsHarmonyOS_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsHarmonyOS_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsHarmonyOS_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsFoldableScreen()
	{
		__IsFoldableScreen_FunctionParams* ptr = (__IsFoldableScreen_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsFoldableScreen_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsFoldableScreen_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetHarmonyOSVersion()
	{
		__GetHarmonyOSVersion_FunctionParams* ptr = (__GetHarmonyOSVersion_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetHarmonyOSVersion_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetHarmonyOSVersion_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetHarmonyOSVersion_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetDeviceIsRooted()
	{
		__GetDeviceIsRooted_FunctionParams* ptr = (__GetDeviceIsRooted_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDeviceIsRooted_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetDeviceIsRooted_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetDeviceIsEmulator()
	{
		__GetDeviceIsEmulator_FunctionParams* ptr = (__GetDeviceIsEmulator_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDeviceIsEmulator_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetDeviceIsEmulator_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetCustomChannel()
	{
		__GetCustomChannel_FunctionParams* ptr = (__GetCustomChannel_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCustomChannel_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetCustomChannel_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetCustomChannel_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static void ClearAndroidScreenChangeDelegate()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearAndroidScreenChangeDelegate_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void ClearAndroidFoldStateChangeDelegate()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearAndroidFoldStateChangeDelegate_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void AddAndroidScreenChangeDelegate(in FAndroidScreenChangeHandler? Handler)
	{
		__AddAndroidScreenChangeDelegate_FunctionParams* ptr = (__AddAndroidScreenChangeDelegate_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddAndroidScreenChangeDelegate_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->Handler), Handler?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddAndroidScreenChangeDelegate_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__AddAndroidScreenChangeDelegate_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void AddAndroidFoldStateChangeDelegate(in FAndroidFoldStateChangeHandler? Handler)
	{
		__AddAndroidFoldStateChangeDelegate_FunctionParams* ptr = (__AddAndroidFoldStateChangeDelegate_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddAndroidFoldStateChangeDelegate_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->Handler), Handler?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddAndroidFoldStateChangeDelegate_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__AddAndroidFoldStateChangeDelegate_NativeFunctionPtr, ptr);
	}

	static UKuroStaticAndroidLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroStaticAndroidLibrary");
	}

	protected UKuroStaticAndroidLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
