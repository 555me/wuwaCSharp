using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AssetRegistry.AssetRegistryHelpers")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UAssetRegistryHelpers : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __ToSoftObjectPath_FunctionParams
	{
		[FieldOffset(0)]
		public byte InAssetData;

		[FieldOffset(112)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 496)]
	protected ref struct __SetFilterTagsAndValues_FunctionParams
	{
		[FieldOffset(0)]
		public byte InFilter;

		[FieldOffset(240)]
		public byte InTagsAndValues;

		[FieldOffset(256)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 120)]
	protected ref struct __IsValid_FunctionParams
	{
		[FieldOffset(0)]
		public byte InAssetData;

		[FieldOffset(112)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 120)]
	protected ref struct __IsUAsset_FunctionParams
	{
		[FieldOffset(0)]
		public byte InAssetData;

		[FieldOffset(112)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 120)]
	protected ref struct __IsRedirector_FunctionParams
	{
		[FieldOffset(0)]
		public byte InAssetData;

		[FieldOffset(112)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 120)]
	protected ref struct __IsAssetLoaded_FunctionParams
	{
		[FieldOffset(0)]
		public byte InAssetData;

		[FieldOffset(112)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 152)]
	protected ref struct __GetTagValue_FunctionParams
	{
		[FieldOffset(0)]
		public byte InAssetData;

		[FieldOffset(112)]
		public FName InTagName;

		[FieldOffset(128)]
		public FString OutTagValue;

		[FieldOffset(144)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __GetFullName_FunctionParams
	{
		[FieldOffset(0)]
		public byte InAssetData;

		[FieldOffset(112)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __GetExportTextName_FunctionParams
	{
		[FieldOffset(0)]
		public byte InAssetData;

		[FieldOffset(112)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 120)]
	protected ref struct __GetClass_FunctionParams
	{
		[FieldOffset(0)]
		public byte InAssetData;

		[FieldOffset(112)]
		public UClassStackOnlyPtr __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAssetRegistry_FunctionParams
	{
		[FieldOffset(0)]
		public FScriptInterface __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 120)]
	protected ref struct __GetAsset_FunctionParams
	{
		[FieldOffset(0)]
		public byte InAssetData;

		[FieldOffset(112)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __CreateAssetData_FunctionParams
	{
		[FieldOffset(0)]
		public nint InAsset;

		[FieldOffset(8)]
		public bool bAllowBlueprintClass;

		[FieldOffset(16)]
		public byte __Result;
	}

	public new const string __ObjectPath = "/Script/AssetRegistry.AssetRegistryHelpers";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __ToSoftObjectPath_NativeFunctionPtr;

	private static nint __SetFilterTagsAndValues_NativeFunctionPtr;

	private static nint __IsValid_NativeFunctionPtr;

	private static nint __IsUAsset_NativeFunctionPtr;

	private static nint __IsRedirector_NativeFunctionPtr;

	private static nint __IsAssetLoaded_NativeFunctionPtr;

	private static nint __GetTagValue_NativeFunctionPtr;

	private static nint __GetFullName_NativeFunctionPtr;

	private static nint __GetExportTextName_NativeFunctionPtr;

	private static nint __GetClass_NativeFunctionPtr;

	private static nint __GetAssetRegistry_NativeFunctionPtr;

	private static nint __GetAsset_NativeFunctionPtr;

	private static nint __CreateAssetData_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAssetRegistryHelpers()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAssetRegistryHelpers(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static FSoftObjectPath ToSoftObjectPath(in FAssetData? InAssetData)
	{
		__ToSoftObjectPath_FunctionParams* ptr = (__ToSoftObjectPath_FunctionParams*)(((long)stackalloc byte[159] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ToSoftObjectPath_NativeFunctionPtr, ptr);
		if (InAssetData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetData.StaticStruct(), (nint)(&ptr->InAssetData), InAssetData.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ToSoftObjectPath_NativeFunctionPtr, ptr);
		FSoftObjectPath result = new FSoftObjectPath((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__ToSoftObjectPath_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static FARFilter SetFilterTagsAndValues(in FARFilter? InFilter, in TArray<FTagAndValue>? InTagsAndValues)
	{
		__SetFilterTagsAndValues_FunctionParams* ptr = (__SetFilterTagsAndValues_FunctionParams*)(((long)stackalloc byte[511] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetFilterTagsAndValues_NativeFunctionPtr, ptr);
		if (InFilter != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FARFilter.StaticStruct(), (nint)(&ptr->InFilter), InFilter.NativePtr);
		}
		TArray<FTagAndValue>? obj = InTagsAndValues;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InTagsAndValues));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetFilterTagsAndValues_NativeFunctionPtr, ptr);
		InTagsAndValues?.MoveAssign((nint)(&ptr->InTagsAndValues));
		FARFilter result = new FARFilter((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__SetFilterTagsAndValues_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsValid(in FAssetData? InAssetData)
	{
		__IsValid_FunctionParams* ptr = (__IsValid_FunctionParams*)(((long)stackalloc byte[135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsValid_NativeFunctionPtr, ptr);
		if (InAssetData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetData.StaticStruct(), (nint)(&ptr->InAssetData), InAssetData.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsValid_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__IsValid_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsUAsset(in FAssetData? InAssetData)
	{
		__IsUAsset_FunctionParams* ptr = (__IsUAsset_FunctionParams*)(((long)stackalloc byte[135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsUAsset_NativeFunctionPtr, ptr);
		if (InAssetData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetData.StaticStruct(), (nint)(&ptr->InAssetData), InAssetData.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsUAsset_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__IsUAsset_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsRedirector(in FAssetData? InAssetData)
	{
		__IsRedirector_FunctionParams* ptr = (__IsRedirector_FunctionParams*)(((long)stackalloc byte[135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsRedirector_NativeFunctionPtr, ptr);
		if (InAssetData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetData.StaticStruct(), (nint)(&ptr->InAssetData), InAssetData.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsRedirector_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__IsRedirector_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsAssetLoaded(in FAssetData? InAssetData)
	{
		__IsAssetLoaded_FunctionParams* ptr = (__IsAssetLoaded_FunctionParams*)(((long)stackalloc byte[135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsAssetLoaded_NativeFunctionPtr, ptr);
		if (InAssetData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetData.StaticStruct(), (nint)(&ptr->InAssetData), InAssetData.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsAssetLoaded_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__IsAssetLoaded_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static bool GetTagValue(in FAssetData? InAssetData, in FName InTagName, ref string OutTagValue)
	{
		__GetTagValue_FunctionParams* ptr = (__GetTagValue_FunctionParams*)(((long)stackalloc byte[167] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTagValue_NativeFunctionPtr, ptr);
		if (InAssetData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetData.StaticStruct(), (nint)(&ptr->InAssetData), InAssetData.NativePtr);
		}
		ptr->InTagName = InTagName;
		FString.CopyFrom(&ptr->OutTagValue, OutTagValue);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetTagValue_NativeFunctionPtr, ptr);
		OutTagValue = FString.ToString(&ptr->OutTagValue);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetTagValue_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static string GetFullName(in FAssetData? InAssetData)
	{
		__GetFullName_FunctionParams* ptr = (__GetFullName_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetFullName_NativeFunctionPtr, ptr);
		if (InAssetData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetData.StaticStruct(), (nint)(&ptr->InAssetData), InAssetData.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetFullName_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetFullName_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static string GetExportTextName(in FAssetData? InAssetData)
	{
		__GetExportTextName_FunctionParams* ptr = (__GetExportTextName_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetExportTextName_NativeFunctionPtr, ptr);
		if (InAssetData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetData.StaticStruct(), (nint)(&ptr->InAssetData), InAssetData.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetExportTextName_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetExportTextName_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe static UClassStackOnlyPtr GetClass(in FAssetData? InAssetData)
	{
		__GetClass_FunctionParams* ptr = (__GetClass_FunctionParams*)(((long)stackalloc byte[135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetClass_NativeFunctionPtr, ptr);
		if (InAssetData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetData.StaticStruct(), (nint)(&ptr->InAssetData), InAssetData.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetClass_NativeFunctionPtr, ptr);
		UClassStackOnlyPtr _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetClass_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static IAssetRegistry? GetAssetRegistry()
	{
		__GetAssetRegistry_FunctionParams* ptr = (__GetAssetRegistry_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAssetRegistry_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAssetRegistry_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer(ptr->__Result.ObjectPointer) as IAssetRegistry;
	}

	[SkipLocalsInit]
	public unsafe static UObject? GetAsset(in FAssetData? InAssetData)
	{
		__GetAsset_FunctionParams* ptr = (__GetAsset_FunctionParams*)(((long)stackalloc byte[135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAsset_NativeFunctionPtr, ptr);
		if (InAssetData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FAssetData.StaticStruct(), (nint)(&ptr->InAssetData), InAssetData.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetAsset_NativeFunctionPtr, ptr);
		UObject? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetAsset_NativeFunctionPtr, ptr);
		return orCreateUObjectByNativePointer;
	}

	[SkipLocalsInit]
	public unsafe static FAssetData CreateAssetData(UObject? InAsset, bool bAllowBlueprintClass = false)
	{
		__CreateAssetData_FunctionParams* ptr = (__CreateAssetData_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CreateAssetData_NativeFunctionPtr, ptr);
		ptr->InAsset = InAsset?.NativePtr ?? IntPtr.Zero;
		ptr->bAllowBlueprintClass = bAllowBlueprintClass;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __CreateAssetData_NativeFunctionPtr, ptr);
		FAssetData result = new FAssetData((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__CreateAssetData_NativeFunctionPtr, ptr);
		return result;
	}

	static UAssetRegistryHelpers()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AssetRegistry.AssetRegistryHelpers");
	}

	protected UAssetRegistryHelpers(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
