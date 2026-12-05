using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayAbilities.AttributeSet")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public class UAttributeSet : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/GameplayAbilities.AttributeSet";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAttributeSet()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAttributeSet(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAttributeSet()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/GameplayAbilities.AttributeSet");
	}

	protected UAttributeSet(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
