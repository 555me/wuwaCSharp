#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CompositeDataTable")]
[UnrealStructLayout(608, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 608)]
public class UCompositeDataTable : UDataTable, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CompositeDataTable";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ParentTables;

	private TArray<UDataTable>? _ParentTables;

	internal static int __PropertyOffset_OldParentTables;

	private TArray<UDataTable>? _OldParentTables;

	public TArray<UDataTable> ParentTables
	{
		get
		{
			FastCheckIsValid();
			return _ParentTables ?? (_ParentTables = new TArray<UDataTable>(NativePtr + __PropertyOffset_ParentTables, this));
		}
		set
		{
			ParentTables.CopyAssign(value);
		}
	}

	public TArray<UDataTable> OldParentTables
	{
		get
		{
			FastCheckIsValid();
			return _OldParentTables ?? (_OldParentTables = new TArray<UDataTable>(NativePtr + __PropertyOffset_OldParentTables, this));
		}
		set
		{
			OldParentTables.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCompositeDataTable()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCompositeDataTable(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UCompositeDataTable()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CompositeDataTable");
	}

	protected UCompositeDataTable(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
