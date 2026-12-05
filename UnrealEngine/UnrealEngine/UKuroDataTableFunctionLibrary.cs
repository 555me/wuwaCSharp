using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroPuertsWrapper.KuroDataTableFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroDataTableFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __RemoveOnDataTableChangedDelegateById_FunctionParams
	{
		[FieldOffset(0)]
		public int HandleId;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __RemoveOnDataTableChangedDelegate_FunctionParams
	{
		[FieldOffset(0)]
		public nint Table;

		[FieldOffset(8)]
		public nint Object;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __GetDataTableRowFromName_FunctionParams
	{
		[FieldOffset(0)]
		public nint Table;

		[FieldOffset(8)]
		public FString RowName;

		[FieldOffset(24)]
		public byte OutRow;

		[FieldOffset(32)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __AddOnDataTableChangedDelegate_FunctionParams
	{
		[FieldOffset(0)]
		public nint Table;

		[FieldOffset(8)]
		public nint Object;

		[FieldOffset(16)]
		public byte OnDataTableChanged;

		[FieldOffset(56)]
		public int __Result;
	}

	public new const string __ObjectPath = "/Script/KuroPuertsWrapper.KuroDataTableFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __RemoveOnDataTableChangedDelegateById_NativeFunctionPtr;

	private static nint __RemoveOnDataTableChangedDelegate_NativeFunctionPtr;

	private static nint __GetDataTableRowFromName_NativeFunctionPtr;

	private static nint __AddOnDataTableChangedDelegate_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static void RemoveOnDataTableChangedDelegateById(int HandleId)
	{
		__RemoveOnDataTableChangedDelegateById_FunctionParams* ptr = (__RemoveOnDataTableChangedDelegateById_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RemoveOnDataTableChangedDelegateById_NativeFunctionPtr, ptr);
		ptr->HandleId = HandleId;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RemoveOnDataTableChangedDelegateById_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void RemoveOnDataTableChangedDelegate(UDataTable? Table, UObject? Object)
	{
		__RemoveOnDataTableChangedDelegate_FunctionParams* ptr = (__RemoveOnDataTableChangedDelegate_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RemoveOnDataTableChangedDelegate_NativeFunctionPtr, ptr);
		ptr->Table = Table?.NativePtr ?? IntPtr.Zero;
		ptr->Object = Object?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __RemoveOnDataTableChangedDelegate_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool GetDataTableRowFromName(UDataTable? Table, string RowName, ref FTableRowBase? OutRow)
	{
		__GetDataTableRowFromName_FunctionParams* ptr = (__GetDataTableRowFromName_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDataTableRowFromName_NativeFunctionPtr, ptr);
		ptr->Table = Table?.NativePtr ?? IntPtr.Zero;
		FString.CopyFrom(&ptr->RowName, RowName);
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

	[SkipLocalsInit]
	public unsafe static int AddOnDataTableChangedDelegate(UDataTable? Table, UObject? Object, in FOnDataTableChanged? OnDataTableChanged)
	{
		__AddOnDataTableChangedDelegate_FunctionParams* ptr = (__AddOnDataTableChangedDelegate_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AddOnDataTableChangedDelegate_NativeFunctionPtr, ptr);
		ptr->Table = Table?.NativePtr ?? IntPtr.Zero;
		ptr->Object = Object?.NativePtr ?? IntPtr.Zero;
		FScriptDelegate.NativeCopy((nint)(&ptr->OnDataTableChanged), OnDataTableChanged?.NativePtr ?? 0);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __AddOnDataTableChangedDelegate_NativeFunctionPtr, ptr);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__AddOnDataTableChangedDelegate_NativeFunctionPtr, ptr);
		return _Result;
	}

	static UKuroDataTableFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroPuertsWrapper.KuroDataTableFunctionLibrary");
	}

	protected UKuroDataTableFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
