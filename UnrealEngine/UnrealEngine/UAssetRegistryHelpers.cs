using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AssetRegistry.AssetRegistryHelpers")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UAssetRegistryHelpers : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AssetRegistry.AssetRegistryHelpers";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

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

	public static FSoftObjectPath ToSoftObjectPath(in FAssetData? InAssetData)
	{
		return new FSoftObjectPath(__ToSoftObjectPath_Internal((InAssetData ?? new FAssetData()).NativePtr), null);
	}

	public static FARFilter SetFilterTagsAndValues(in FARFilter? InFilter, in TArray<FTagAndValue>? InTagsAndValues)
	{
		return new FARFilter(__SetFilterTagsAndValues_Internal((InFilter ?? new FARFilter()).NativePtr, (InTagsAndValues ?? new TArray<FTagAndValue>()).NativePtr), null);
	}

	public static bool IsValid(in FAssetData? InAssetData)
	{
		return __IsValid_Internal((InAssetData ?? new FAssetData()).NativePtr);
	}

	public static bool IsUAsset(in FAssetData? InAssetData)
	{
		return __IsUAsset_Internal((InAssetData ?? new FAssetData()).NativePtr);
	}

	public static bool IsRedirector(in FAssetData? InAssetData)
	{
		return __IsRedirector_Internal((InAssetData ?? new FAssetData()).NativePtr);
	}

	public static bool IsAssetLoaded(in FAssetData? InAssetData)
	{
		return __IsAssetLoaded_Internal((InAssetData ?? new FAssetData()).NativePtr);
	}

	public unsafe static bool GetTagValue(in FAssetData? InAssetData, in FName InTagName, ref string OutTagValue)
	{
		FString OutTagValue2 = FString.AllocTemp(OutTagValue);
		fixed (FName* ptr = &InTagName)
		{
			void* ptr2 = ptr;
			bool result = __GetTagValue_Internal((InAssetData ?? new FAssetData()).NativePtr, in InTagName, ref OutTagValue2);
			OutTagValue = FString.ToString(in OutTagValue2);
			FString.NativeDestruct(&OutTagValue2);
			return result;
		}
	}

	public unsafe static string GetFullName(in FAssetData? InAssetData)
	{
		return FString.ToStringAndDeleteNativePtr(__GetFullName_Internal((InAssetData ?? new FAssetData()).NativePtr));
	}

	public unsafe static string GetExportTextName(in FAssetData? InAssetData)
	{
		return FString.ToStringAndDeleteNativePtr(__GetExportTextName_Internal((InAssetData ?? new FAssetData()).NativePtr));
	}

	public static UClassStackOnlyPtr GetClass(in FAssetData? InAssetData)
	{
		return __GetClass_Internal((InAssetData ?? new FAssetData()).NativePtr);
	}

	public static IAssetRegistry? GetAssetRegistry()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer(__GetAssetRegistry_Internal().ObjectPointer) as IAssetRegistry;
	}

	public static UObject? GetAsset(in FAssetData? InAssetData)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetAsset_Internal((InAssetData ?? new FAssetData()).NativePtr));
	}

	public static FAssetData CreateAssetData(UObject? InAsset, bool bAllowBlueprintClass = false)
	{
		return new FAssetData(__CreateAssetData_Internal(InAsset?.NativePtr ?? IntPtr.Zero, bAllowBlueprintClass), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __ToSoftObjectPath_Internal(nint InAssetData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetFilterTagsAndValues_Internal(nint InFilter, nint InTagsAndValues);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsValid_Internal(nint InAssetData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsUAsset_Internal(nint InAssetData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRedirector_Internal(nint InAssetData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAssetLoaded_Internal(nint InAssetData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetTagValue_Internal(nint InAssetData, in FName InTagName, ref FString OutTagValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetFullName_Internal(nint InAssetData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetExportTextName_Internal(nint InAssetData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetClass_Internal(nint InAssetData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FScriptInterface __GetAssetRegistry_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAsset_Internal(nint InAssetData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateAssetData_Internal(nint InAsset, bool bAllowBlueprintClass);

	static UAssetRegistryHelpers()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AssetRegistry.AssetRegistryHelpers");
	}

	protected UAssetRegistryHelpers(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
