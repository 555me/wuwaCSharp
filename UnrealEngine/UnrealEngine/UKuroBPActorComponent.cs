using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroBPActorComponent")]
[UnrealStructLayout(208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 208)]
public class UKuroBPActorComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroBPActorComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroBPActorComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBPActorComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroBPActorComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroBPActorComponent");
	}

	protected UKuroBPActorComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
