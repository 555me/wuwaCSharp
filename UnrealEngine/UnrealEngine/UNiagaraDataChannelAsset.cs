using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraDataChannelAsset")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UNiagaraDataChannelAsset : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Niagara.NiagaraDataChannelAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNiagaraDataChannelAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNiagaraDataChannelAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UNiagaraDataChannelAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Niagara.NiagaraDataChannelAsset");
	}

	protected UNiagaraDataChannelAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
