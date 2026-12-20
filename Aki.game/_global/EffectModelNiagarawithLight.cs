using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Effect/Data/EffectModelNiagarawithLight.EffectModelNiagarawithLight_C")]
public class EffectModelNiagarawithLight : UEffectModelNiagara, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Effect/Data/EffectModelNiagarawithLight.EffectModelNiagarawithLight_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_KuroEffectPointLightDAs;

	private TArray<UKuroEffectPointLightDA>? _KuroEffectPointLightDAs;

	private static int __PropertyOffset_KuroEffectDirectionLightDA;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TArray<UKuroEffectPointLightDA> KuroEffectPointLightDAs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _KuroEffectPointLightDAs ?? (_KuroEffectPointLightDAs = new TArray<UKuroEffectPointLightDA>(((UnrealObject)this).NativePtr + __PropertyOffset_KuroEffectPointLightDAs, (UnrealObject)(object)this));
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UKuroEffectDirectionLightDA? KuroEffectDirectionLightDA
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroEffectDirectionLightDA>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroEffectDirectionLightDA));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroEffectDirectionLightDA), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Effect/Data/EffectModelNiagarawithLight.EffectModelNiagarawithLight_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public EffectModelNiagarawithLight()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public EffectModelNiagarawithLight(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected EffectModelNiagarawithLight(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
