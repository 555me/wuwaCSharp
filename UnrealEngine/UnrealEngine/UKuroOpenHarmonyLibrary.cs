using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroOpenHarmonyLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroOpenHarmonyLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __UpdateGameConfigInfo_FunctionParams
	{
		[FieldOffset(0)]
		public byte ConfigInfo;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __JumpToAppGalleryStore_FunctionParams
	{
		[FieldOffset(0)]
		public FString BundleName;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsScreenFolded_FunctionParams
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

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __InitGamePerformance_FunctionParams
	{
		[FieldOffset(0)]
		public byte PackageInfo;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __AddFoldStateChangeDelegate_FunctionParams
	{
		[FieldOffset(0)]
		public byte Handler;
	}

	public new const string __ObjectPath = "/Script/KuroUtility.KuroOpenHarmonyLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __UpdateGameConfigInfo_NativeFunctionPtr;

	private static nint __JumpToAppGalleryStore_NativeFunctionPtr;

	private static nint __IsScreenFolded_NativeFunctionPtr;

	private static nint __IsFoldableScreen_NativeFunctionPtr;

	private static nint __InitGamePerformance_NativeFunctionPtr;

	private static nint __ClearFoldStateChangeDelegate_NativeFunctionPtr;

	private static nint __AddFoldStateChangeDelegate_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroOpenHarmonyLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroOpenHarmonyLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void UpdateGameConfigInfo(in FKuroHarmonyGameConfigInfo? ConfigInfo)
	{
		__UpdateGameConfigInfo_FunctionParams* ptr = (__UpdateGameConfigInfo_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__UpdateGameConfigInfo_NativeFunctionPtr, ptr);
		if (ConfigInfo != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroHarmonyGameConfigInfo.StaticStruct(), (nint)(&ptr->ConfigInfo), ConfigInfo.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __UpdateGameConfigInfo_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__UpdateGameConfigInfo_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool JumpToAppGalleryStore(string BundleName)
	{
		__JumpToAppGalleryStore_FunctionParams* ptr = (__JumpToAppGalleryStore_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__JumpToAppGalleryStore_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->BundleName, BundleName);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __JumpToAppGalleryStore_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__JumpToAppGalleryStore_NativeFunctionPtr, ptr);
		return _Result;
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
	public unsafe static bool IsFoldableScreen()
	{
		__IsFoldableScreen_FunctionParams* ptr = (__IsFoldableScreen_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsFoldableScreen_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsFoldableScreen_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void InitGamePerformance(in FKuroHarmonyGamePackageInfo? PackageInfo)
	{
		__InitGamePerformance_FunctionParams* ptr = (__InitGamePerformance_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__InitGamePerformance_NativeFunctionPtr, ptr);
		if (PackageInfo != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroHarmonyGamePackageInfo.StaticStruct(), (nint)(&ptr->PackageInfo), PackageInfo.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __InitGamePerformance_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__InitGamePerformance_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ClearFoldStateChangeDelegate()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearFoldStateChangeDelegate_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void AddFoldStateChangeDelegate(in FOpenHarmonyFoldStateChangeHandler? Handler)
	{
		__AddFoldStateChangeDelegate_FunctionParams* ptr = (__AddFoldStateChangeDelegate_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddFoldStateChangeDelegate_NativeFunctionPtr, ptr);
		FScriptDelegate.NativeCopy((nint)(&ptr->Handler), Handler?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddFoldStateChangeDelegate_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__AddFoldStateChangeDelegate_NativeFunctionPtr, ptr);
	}

	static UKuroOpenHarmonyLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroOpenHarmonyLibrary");
	}

	protected UKuroOpenHarmonyLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
