using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFastCollision.KuroFastCollisionAlgorithm_PhysicalGrid")]
[UnrealStructLayout(880, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 880)]
public class UKuroFastCollisionAlgorithm_PhysicalGrid : UKuroFastCollisionAlgorithm_Grid, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFastCollision.KuroFastCollisionAlgorithm_PhysicalGrid";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroFastCollisionAlgorithm_PhysicalGrid()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroFastCollisionAlgorithm_PhysicalGrid(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroFastCollisionAlgorithm_PhysicalGrid()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFastCollision.KuroFastCollisionAlgorithm_PhysicalGrid");
	}

	protected UKuroFastCollisionAlgorithm_PhysicalGrid(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
