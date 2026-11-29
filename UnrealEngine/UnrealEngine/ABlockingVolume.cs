using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BlockingVolume")]
[UnrealStructLayout(1104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1104)]
public class ABlockingVolume : AVolume, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BlockingVolume";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ABlockingVolume()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ABlockingVolume(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ABlockingVolume()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BlockingVolume");
	}

	protected ABlockingVolume(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
