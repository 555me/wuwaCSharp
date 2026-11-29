using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroFauxPhysics.KuroFauxPhysicsRotateComponentBase")]
[UnrealStructLayout(752, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 752)]
public abstract class UKuroFauxPhysicsRotateComponentBase : UKuroFauxPhysicsComponentBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroFauxPhysics.KuroFauxPhysicsRotateComponentBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Friction;

	internal static int __PropertyOffset_TorqueBounds;

	internal static int __PropertyOffset_ForceScalar;

	internal static int __PropertyOffset_SpringStrength;

	public unsafe float Friction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Friction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Friction) = value;
		}
	}

	public unsafe float TorqueBounds
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TorqueBounds);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TorqueBounds) = value;
		}
	}

	public unsafe float ForceScalar
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ForceScalar);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ForceScalar) = value;
		}
	}

	public unsafe float SpringStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpringStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpringStrength) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UKuroFauxPhysicsRotateComponentBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroFauxPhysics.KuroFauxPhysicsRotateComponentBase");
	}

	protected UKuroFauxPhysicsRotateComponentBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UKuroFauxPhysicsRotateComponentBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
