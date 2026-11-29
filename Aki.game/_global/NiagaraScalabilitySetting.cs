using System;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Scalability;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Render/Effect/Data/NiagaraScalabilitySetting.NiagaraScalabilitySetting_C")]
public class NiagaraScalabilitySetting : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Render/Effect/Data/NiagaraScalabilitySetting.NiagaraScalabilitySetting_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_NiagaraEffectTypes;

	private TMap<ENiagaraScalabilityType, UNiagaraEffectType>? _NiagaraEffectTypes;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TMap<ENiagaraScalabilityType, UNiagaraEffectType> NiagaraEffectTypes
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NiagaraEffectTypes ?? (_NiagaraEffectTypes = new TMap<ENiagaraScalabilityType, UNiagaraEffectType>(((UnrealObject)this).NativePtr + __PropertyOffset_NiagaraEffectTypes, (UnrealObject)(object)this));
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Render/Effect/Data/NiagaraScalabilitySetting.NiagaraScalabilitySetting_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public NiagaraScalabilitySetting()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public NiagaraScalabilitySetting(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected NiagaraScalabilitySetting(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
