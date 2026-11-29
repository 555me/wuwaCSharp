using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.DataTableFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UDataTableFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetDataTableRowFromName_FunctionParams
	{
		[FieldOffset(0)]
		public nint Table;

		[FieldOffset(8)]
		public FName RowName;

		[FieldOffset(24)]
		public byte OutRow;

		[FieldOffset(32)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.DataTableFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __GetDataTableRowFromName_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDataTableFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDataTableFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void GetDataTableRowNames(UDataTable? Table, ref TArray<FName>? OutRowNames)
	{
		__GetDataTableRowNames_Internal(Table?.NativePtr ?? IntPtr.Zero, (OutRowNames ?? new TArray<FName>()).NativePtr);
	}

	[SkipLocalsInit]
	public unsafe static bool GetDataTableRowFromName(UDataTable? Table, FName RowName, ref FTableRowBase? OutRow)
	{
		__GetDataTableRowFromName_FunctionParams* ptr = (__GetDataTableRowFromName_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDataTableRowFromName_NativeFunctionPtr, ptr);
		ptr->Table = Table?.NativePtr ?? IntPtr.Zero;
		ptr->RowName = RowName;
		if (OutRow != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FTableRowBase.StaticStruct(), (nint)(&ptr->OutRow), OutRow.NativePtr);
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetDataTableRowFromName_NativeFunctionPtr, ptr);
		if (OutRow != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FTableRowBase.StaticStruct(), OutRow.NativePtr, (nint)(&ptr->OutRow));
		}
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetDataTableRowFromName_NativeFunctionPtr, ptr);
		return _Result;
	}

	public static TArray<string> GetDataTableColumnAsString(UDataTable? DataTable, FName PropertyName)
	{
		return new TArray<string>(__GetDataTableColumnAsString_Internal(DataTable?.NativePtr ?? IntPtr.Zero, PropertyName), null);
	}

	public static bool DoesDataTableRowExist(UDataTable? Table, FName RowName)
	{
		return __DoesDataTableRowExist_Internal(Table?.NativePtr ?? IntPtr.Zero, RowName);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetDataTableRowNames_Internal(nint Table, nint OutRowNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDataTableColumnAsString_Internal(nint DataTable, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DoesDataTableRowExist_Internal(nint Table, FName RowName);

	static UDataTableFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.DataTableFunctionLibrary");
	}

	protected UDataTableFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
