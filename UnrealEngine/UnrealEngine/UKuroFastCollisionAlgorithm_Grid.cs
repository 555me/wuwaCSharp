using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFastCollision.KuroFastCollisionAlgorithm_Grid")]
[UnrealStructLayout(696, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 696)]
public class UKuroFastCollisionAlgorithm_Grid : UKuroFastCollisionAlgorithm, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFastCollision.KuroFastCollisionAlgorithm_Grid";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroFastCollisionAlgorithm_Grid()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroFastCollisionAlgorithm_Grid(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroFastCollisionAlgorithm_Grid()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFastCollision.KuroFastCollisionAlgorithm_Grid");
	}

	protected UKuroFastCollisionAlgorithm_Grid(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
