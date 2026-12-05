using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFauxPhysics.KuroFauxPhysicsFreeRotateComponent")]
[UnrealStructLayout(832, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 832)]
public class UKuroFauxPhysicsFreeRotateComponent : UKuroFauxPhysicsRotateComponentBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFauxPhysics.KuroFauxPhysicsFreeRotateComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ConstrainedAngularVelocityDegrees;

	public unsafe float ConstrainedAngularVelocityDegrees
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ConstrainedAngularVelocityDegrees);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ConstrainedAngularVelocityDegrees) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroFauxPhysicsFreeRotateComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroFauxPhysicsFreeRotateComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroFauxPhysicsFreeRotateComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFauxPhysics.KuroFauxPhysicsFreeRotateComponent");
	}

	protected UKuroFauxPhysicsFreeRotateComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
