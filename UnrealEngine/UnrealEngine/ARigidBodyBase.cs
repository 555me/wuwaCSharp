using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.RigidBodyBase")]
[UnrealStructLayout(1040, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1040)]
public abstract class ARigidBodyBase : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.RigidBodyBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static ARigidBodyBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.RigidBodyBase");
	}

	protected ARigidBodyBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ARigidBodyBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
