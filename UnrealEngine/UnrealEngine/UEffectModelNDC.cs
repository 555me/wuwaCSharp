using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelNDC")]
[UnrealStructLayout(176, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 176)]
public class UEffectModelNDC : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelNDC";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NiagaraDataChannel;

	internal static int __PropertyOffset_Scale;

	internal static int __PropertyOffset_IgnoreActorScale;

	public unsafe UNiagaraDataChannelAsset? NiagaraDataChannel
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraDataChannelAsset>((void**)(NativePtr + __PropertyOffset_NiagaraDataChannel));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NiagaraDataChannel), value);
		}
	}

	public unsafe FVector Scale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Scale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Scale) = value;
		}
	}

	public unsafe bool IgnoreActorScale
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IgnoreActorScale);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IgnoreActorScale) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelNDC()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelNDC(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelNDC()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelNDC");
	}

	protected UEffectModelNDC(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
