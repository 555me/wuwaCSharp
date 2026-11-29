using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/PhysicsCore.BodySetupCore")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UBodySetupCore : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/PhysicsCore.BodySetupCore";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BoneName;

	internal static int __PropertyOffset_bOnlyUseSimpleCollision;

	public unsafe FName BoneName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_BoneName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_BoneName) = value;
		}
	}

	public unsafe bool bOnlyUseSimpleCollision
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOnlyUseSimpleCollision);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOnlyUseSimpleCollision) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBodySetupCore()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBodySetupCore(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UBodySetupCore()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/PhysicsCore.BodySetupCore");
	}

	protected UBodySetupCore(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
