#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroData.KuroDerivedDataTable")]
[UnrealStructLayout(488, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 488)]
public class UKuroDerivedDataTable : UDataTable, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroData.KuroDerivedDataTable";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ParentDataTable;

	internal static int __PropertyOffset_OverriddenFields;

	private TSet<string>? _OverriddenFields;

	internal static int __PropertyOffset_ChildOnlyRows;

	private TSet<FName>? _ChildOnlyRows;

	public unsafe UDataTable? ParentDataTable
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(NativePtr + __PropertyOffset_ParentDataTable));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ParentDataTable), value);
		}
	}

	public TSet<string> OverriddenFields
	{
		get
		{
			FastCheckIsValid();
			return _OverriddenFields ?? (_OverriddenFields = new TSet<string>(NativePtr + __PropertyOffset_OverriddenFields, this));
		}
		set
		{
			OverriddenFields.CopyAssign(value);
		}
	}

	public TSet<FName> ChildOnlyRows
	{
		get
		{
			FastCheckIsValid();
			return _ChildOnlyRows ?? (_ChildOnlyRows = new TSet<FName>(NativePtr + __PropertyOffset_ChildOnlyRows, this));
		}
		set
		{
			ChildOnlyRows.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroDerivedDataTable()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroDerivedDataTable(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnmarkFieldOverridden(FName RowName, FName PropertyName)
	{
		__UnmarkFieldOverridden_Internal(NativePtr, RowName, PropertyName);
	}

	public void RevertRowToParent(FName RowName)
	{
		__RevertRowToParent_Internal(NativePtr, RowName);
	}

	public void MarkRowFullyOverridden(FName RowName)
	{
		__MarkRowFullyOverridden_Internal(NativePtr, RowName);
	}

	public void MarkFieldOverridden(FName RowName, FName PropertyName)
	{
		__MarkFieldOverridden_Internal(NativePtr, RowName, PropertyName);
	}

	public bool IsFieldOverridden(FName RowName, FName PropertyName)
	{
		return __IsFieldOverridden_Internal(NativePtr, RowName, PropertyName);
	}

	public bool IsChildOnlyRow(FName RowName)
	{
		return __IsChildOnlyRow_Internal(NativePtr, RowName);
	}

	public bool HasAnyOverrideInRow(FName RowName)
	{
		return __HasAnyOverrideInRow_Internal(NativePtr, RowName);
	}

	public TArray<FName> GetAllResolvedRowNames()
	{
		return new TArray<FName>(__GetAllResolvedRowNames_Internal(NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnmarkFieldOverridden_Internal(nint @this, FName RowName, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RevertRowToParent_Internal(nint @this, FName RowName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MarkRowFullyOverridden_Internal(nint @this, FName RowName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MarkFieldOverridden_Internal(nint @this, FName RowName, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFieldOverridden_Internal(nint @this, FName RowName, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsChildOnlyRow_Internal(nint @this, FName RowName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasAnyOverrideInRow_Internal(nint @this, FName RowName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAllResolvedRowNames_Internal(nint @this);

	static UKuroDerivedDataTable()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroData.KuroDerivedDataTable");
	}

	protected UKuroDerivedDataTable(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
