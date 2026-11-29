using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BlueprintCore")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 88)]
public class UBlueprintCore : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BlueprintCore";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SkeletonGeneratedClass;

	internal static int __PropertyOffset_GeneratedClass;

	internal static int __PropertyOffset_bLegacyNeedToPurgeSkelRefs;

	internal static int __PropertyOffset_BlueprintGuid;

	public unsafe UClassStackOnlyPtr SkeletonGeneratedClass
	{
		get
		{
			return *(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_SkeletonGeneratedClass);
		}
		set
		{
			*(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_SkeletonGeneratedClass) = value;
		}
	}

	public unsafe UClassStackOnlyPtr GeneratedClass
	{
		get
		{
			return *(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_GeneratedClass);
		}
		set
		{
			*(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_GeneratedClass) = value;
		}
	}

	public unsafe bool bLegacyNeedToPurgeSkelRefs
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLegacyNeedToPurgeSkelRefs);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLegacyNeedToPurgeSkelRefs) = value;
		}
	}

	public unsafe FGuid BlueprintGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_BlueprintGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_BlueprintGuid) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBlueprintCore()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBlueprintCore(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UBlueprintCore()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BlueprintCore");
	}

	protected UBlueprintCore(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
