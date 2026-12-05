using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Puerts.PuertsBlueprintLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UPuertsBlueprintLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __StartShareJsEnv_FunctionParams
	{
		[FieldOffset(0)]
		public FName ModuleName;

		[FieldOffset(16)]
		public nint GameInstance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetEnableBlueprintBind_FunctionParams
	{
		[FieldOffset(0)]
		public bool value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __ExecuteModuleInSharedJsEnv_FunctionParams
	{
		[FieldOffset(0)]
		public FName ModuleName;
	}

	public new const string __ObjectPath = "/Script/Puerts.PuertsBlueprintLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __StartShareJsEnv_NativeFunctionPtr;

	private static nint __SetEnableBlueprintBind_NativeFunctionPtr;

	private static nint __PreStartShareJsEnv_NativeFunctionPtr;

	private static nint __ExecuteModuleInSharedJsEnv_NativeFunctionPtr;

	private static nint __ClearJSCache_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPuertsBlueprintLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPuertsBlueprintLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void StartShareJsEnv(FName ModuleName, UGameInstance? GameInstance)
	{
		__StartShareJsEnv_FunctionParams* ptr = (__StartShareJsEnv_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartShareJsEnv_NativeFunctionPtr, ptr);
		ptr->ModuleName = ModuleName;
		ptr->GameInstance = GameInstance?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StartShareJsEnv_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetEnableBlueprintBind(bool value)
	{
		__SetEnableBlueprintBind_FunctionParams* ptr = (__SetEnableBlueprintBind_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEnableBlueprintBind_NativeFunctionPtr, ptr);
		ptr->value = value;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetEnableBlueprintBind_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void PreStartShareJsEnv()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PreStartShareJsEnv_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void ExecuteModuleInSharedJsEnv(FName ModuleName)
	{
		__ExecuteModuleInSharedJsEnv_FunctionParams* ptr = (__ExecuteModuleInSharedJsEnv_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ExecuteModuleInSharedJsEnv_NativeFunctionPtr, ptr);
		ptr->ModuleName = ModuleName;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ExecuteModuleInSharedJsEnv_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ClearJSCache()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearJSCache_NativeFunctionPtr, null);
	}

	static UPuertsBlueprintLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Puerts.PuertsBlueprintLibrary");
	}

	protected UPuertsBlueprintLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
