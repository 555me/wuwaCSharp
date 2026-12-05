using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PhysicsConstraintActor")]
[UnrealStructLayout(1072, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1072)]
public class APhysicsConstraintActor : ARigidBodyBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PhysicsConstraintActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ConstraintComp;

	internal static int __PropertyOffset_ConstraintActor1_DEPRECATED;

	internal static int __PropertyOffset_ConstraintActor2_DEPRECATED;

	internal static int __PropertyOffset_bDisableCollision_DEPRECATED;

	internal static byte __PropertyMask_bDisableCollision_DEPRECATED;

	public unsafe UPhysicsConstraintComponent? ConstraintComp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicsConstraintComponent>((void**)(NativePtr + __PropertyOffset_ConstraintComp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ConstraintComp), value);
		}
	}

	public unsafe AActor? ConstraintActor1_DEPRECATED
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_ConstraintActor1_DEPRECATED));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ConstraintActor1_DEPRECATED), value);
		}
	}

	public unsafe AActor? ConstraintActor2_DEPRECATED
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_ConstraintActor2_DEPRECATED));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ConstraintActor2_DEPRECATED), value);
		}
	}

	public unsafe bool bDisableCollision_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableCollision_DEPRECATED) & __PropertyMask_bDisableCollision_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableCollision_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableCollision_DEPRECATED) & ~__PropertyMask_bDisableCollision_DEPRECATED) | (value ? __PropertyMask_bDisableCollision_DEPRECATED : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public APhysicsConstraintActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public APhysicsConstraintActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static APhysicsConstraintActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PhysicsConstraintActor");
	}

	protected APhysicsConstraintActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
