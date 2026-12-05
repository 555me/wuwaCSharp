using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.DataTable")]
[UnrealStructLayout(320, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 320)]
public class UDataTable : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.DataTable";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RowStruct;

	internal static int __PropertyOffset_bStripFromClientBuilds;

	internal static byte __PropertyMask_bStripFromClientBuilds;

	internal static int __PropertyOffset_bIgnoreExtraFields;

	internal static byte __PropertyMask_bIgnoreExtraFields;

	internal static int __PropertyOffset_bIgnoreMissingFields;

	internal static byte __PropertyMask_bIgnoreMissingFields;

	internal static int __PropertyOffset_ImportKeyField;

	public unsafe UScriptStruct? RowStruct
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UScriptStruct>((void**)(NativePtr + __PropertyOffset_RowStruct));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RowStruct), value);
		}
	}

	public unsafe bool bStripFromClientBuilds
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStripFromClientBuilds) & __PropertyMask_bStripFromClientBuilds) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStripFromClientBuilds) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStripFromClientBuilds) & ~__PropertyMask_bStripFromClientBuilds) | (value ? __PropertyMask_bStripFromClientBuilds : 0));
		}
	}

	public unsafe bool bIgnoreExtraFields
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreExtraFields) & __PropertyMask_bIgnoreExtraFields) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreExtraFields) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreExtraFields) & ~__PropertyMask_bIgnoreExtraFields) | (value ? __PropertyMask_bIgnoreExtraFields : 0));
		}
	}

	public unsafe bool bIgnoreMissingFields
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreMissingFields) & __PropertyMask_bIgnoreMissingFields) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreMissingFields) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreMissingFields) & ~__PropertyMask_bIgnoreMissingFields) | (value ? __PropertyMask_bIgnoreMissingFields : 0));
		}
	}

	public unsafe string ImportKeyField
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ImportKeyField));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ImportKeyField), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDataTable()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDataTable(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UDataTable()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.DataTable");
	}

	protected UDataTable(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
