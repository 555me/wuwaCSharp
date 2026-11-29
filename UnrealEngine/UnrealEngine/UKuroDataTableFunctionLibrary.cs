using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroPuertsWrapper.KuroDataTableFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroDataTableFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroPuertsWrapper.KuroDataTableFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroDataTableFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroDataTableFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RemoveOnDataTableChangedDelegateById(int HandleId);

	public static void RemoveOnDataTableChangedDelegate(UDataTable? Table, UObject? Object)
	{
		__RemoveOnDataTableChangedDelegate_Internal(Table?.NativePtr ?? IntPtr.Zero, Object?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool GetDataTableRowFromName(UDataTable? Table, string RowName, ref FTableRowBase? OutRow)
	{
		FString RowName2 = FString.AllocTemp(RowName);
		bool result = __GetDataTableRowFromName_Internal(Table?.NativePtr ?? IntPtr.Zero, in RowName2, (OutRow ?? new FTableRowBase()).NativePtr);
		FString.NativeDestruct(&RowName2);
		return result;
	}

	public static int AddOnDataTableChangedDelegate(UDataTable? Table, UObject? Object, in FOnDataTableChanged? OnDataTableChanged)
	{
		return __AddOnDataTableChangedDelegate_Internal(Table?.NativePtr ?? IntPtr.Zero, Object?.NativePtr ?? IntPtr.Zero, OnDataTableChanged?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveOnDataTableChangedDelegate_Internal(nint Table, nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetDataTableRowFromName_Internal(nint Table, in FString RowName, nint OutRow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddOnDataTableChangedDelegate_Internal(nint Table, nint Object, nint OnDataTableChanged);

	static UKuroDataTableFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroPuertsWrapper.KuroDataTableFunctionLibrary");
	}

	protected UKuroDataTableFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
