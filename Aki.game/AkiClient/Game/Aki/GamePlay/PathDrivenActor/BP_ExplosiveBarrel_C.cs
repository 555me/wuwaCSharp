using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.PathDrivenActor;

[UnrealObjectPath("/Game/Aki/GamePlay/PathDrivenActor/BP_ExplosiveBarrel.BP_ExplosiveBarrel_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_ExplosiveBarrel_C : AKuroGameBudgetBlueprintActor, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/PathDrivenActor/BP_ExplosiveBarrel.BP_ExplosiveBarrel_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NS_Fx_Sl2_3_5_MZ_Baozhatong_Trail;

	internal static int __PropertyOffset_StaticMesh;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_BarrelRadius;

	internal static int __PropertyOffset_AudioEvent;

	internal static int __PropertyOffset_ExplodeEffectAsset;

	public unsafe UNiagaraComponent? NS_Fx_Sl2_3_5_MZ_Baozhatong_Trail
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_Sl2_3_5_MZ_Baozhatong_Trail));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_Sl2_3_5_MZ_Baozhatong_Trail), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? StaticMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float BarrelRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BarrelRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BarrelRadius) = value;
		}
	}

	public unsafe string AudioEvent
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioEvent));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AudioEvent), value);
		}
	}

	public TSoftObjectPtr<UEffectModelBase> ExplodeEffectAsset
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_ExplodeEffectAsset, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ExplodeEffectAsset, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/PathDrivenActor/BP_ExplosiveBarrel.BP_ExplosiveBarrel_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_ExplosiveBarrel_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_ExplosiveBarrel_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_ExplosiveBarrel_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
