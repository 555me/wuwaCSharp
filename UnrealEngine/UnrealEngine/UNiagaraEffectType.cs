using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraEffectType")]
[UnrealStructLayout(296, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 296)]
public class UNiagaraEffectType : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Niagara.NiagaraEffectType";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNiagaraEffectType()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNiagaraEffectType(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UNiagaraEffectType()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Niagara.NiagaraEffectType");
	}

	protected UNiagaraEffectType(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
