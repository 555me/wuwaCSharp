using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroEffectLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroEffectLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroEffectLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroEffectLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroEffectLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static FVector2D UpdateEffectModelPostProcessSpec(UEffectModelPostProcess? EffectModelPostProcess, UKuroPostProcessComponent? PostProcessComponent, bool bForceUpdate, float Time, APlayerController? Controller, ACharacter? Character, AActor? EffectActor, FVector2D LastScreenUV)
	{
		return __UpdateEffectModelPostProcessSpec_Internal(EffectModelPostProcess?.NativePtr ?? IntPtr.Zero, PostProcessComponent?.NativePtr ?? IntPtr.Zero, bForceUpdate, Time, Controller?.NativePtr ?? IntPtr.Zero, Character?.NativePtr ?? IntPtr.Zero, EffectActor?.NativePtr ?? IntPtr.Zero, LastScreenUV);
	}

	public static void UpdateEffectModelPostProcessMaterial(UEffectModelPostProcess? EffectModelPostProcess, UMaterialInstanceDynamic? DynMaterial, bool bForceUpdate, float Time)
	{
		__UpdateEffectModelPostProcessMaterial_Internal(EffectModelPostProcess?.NativePtr ?? IntPtr.Zero, DynMaterial?.NativePtr ?? IntPtr.Zero, bForceUpdate, Time);
	}

	public static void UpdateEffectModelNiagaraSpec(UEffectModelNiagara? EffectModelNiagara, UNiagaraComponent? NiagaraComponent, bool bForceUpdate, float Time, int ExtraState = -1)
	{
		__UpdateEffectModelNiagaraSpec_Internal(EffectModelNiagara?.NativePtr ?? IntPtr.Zero, NiagaraComponent?.NativePtr ?? IntPtr.Zero, bForceUpdate, Time, ExtraState);
	}

	public static void UpdateEffectModelLightSpec(UEffectModelLight? EffectModelLight, UPointLightComponent? LightComponent, bool bForceUpdate, float Time, float DefaultMaxLightRadius)
	{
		__UpdateEffectModelLightSpec_Internal(EffectModelLight?.NativePtr ?? IntPtr.Zero, LightComponent?.NativePtr ?? IntPtr.Zero, bForceUpdate, Time, DefaultMaxLightRadius);
	}

	public static void SetOnSystemPausedDelegate(in FOnSystemPausedDelegate? Delegate)
	{
		__SetOnSystemPausedDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public static void SetOnSystemFinishedDelegate(in FOnSystemFinishedDelegate? Delegate)
	{
		__SetOnSystemFinishedDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	public static void SetNiagaraSimulationMinDeltaTime(UNiagaraComponent? NiagaraComponent, float MinDeltaTime)
	{
		__SetNiagaraSimulationMinDeltaTime_Internal(NiagaraComponent?.NativePtr ?? IntPtr.Zero, MinDeltaTime);
	}

	public static bool SetNiagaraFrameDeltaTime(UNiagaraComponent? NiagaraComponent, float DeltaTime)
	{
		return __SetNiagaraFrameDeltaTime_Internal(NiagaraComponent?.NativePtr ?? IntPtr.Zero, DeltaTime);
	}

	public static void SetEffectActorSpawnInUIScene(AActor? Actor, bool Value, bool Immediately)
	{
		__SetEffectActorSpawnInUIScene_Internal(Actor?.NativePtr ?? IntPtr.Zero, Value, Immediately);
	}

	public static void RegisterOnSystemPaused(UNiagaraComponent? NiagaraComponent)
	{
		__RegisterOnSystemPaused_Internal(NiagaraComponent?.NativePtr ?? IntPtr.Zero);
	}

	public static void RegisterOnSystemFinished(UNiagaraComponent? NiagaraComponent)
	{
		__RegisterOnSystemFinished_Internal(NiagaraComponent?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsNiagaraComponentHasBound(UNiagaraComponent? NiagaraComponent, float Threshold = 0f)
	{
		return __IsNiagaraComponentHasBound_Internal(NiagaraComponent?.NativePtr ?? IntPtr.Zero, Threshold);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsEffectSystemInEditorNoPIE();

	public static void InitModelNiagaraSpec(UNiagaraComponent? NiagaraComponent, bool bUIScene, bool bReceivesDecals, int TranslucencySortPriority)
	{
		__InitModelNiagaraSpec_Internal(NiagaraComponent?.NativePtr ?? IntPtr.Zero, bUIScene, bReceivesDecals, TranslucencySortPriority);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetNpcDisappearDistance();

	public static EKuroNiagaraEffectRegularType GetNiagaraSystemEffectRegularType(UNiagaraSystem? NiagaraSystem)
	{
		return __GetNiagaraSystemEffectRegularType_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetNiagaraQualityLevel();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetNiagaraEffectRegularTypeScalabilitySettingsMaxDistance(EKuroNiagaraEffectRegularType EffectRegularType);

	public static USceneComponent? GetActorDefaultAttachComponent(AActor? Actor)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(__GetActorDefaultAttachComponent_Internal(Actor?.NativePtr ?? IntPtr.Zero));
	}

	public static bool EqualWorld(UWorld? World, UWorld? Other)
	{
		return __EqualWorld_Internal(World?.NativePtr ?? IntPtr.Zero, Other?.NativePtr ?? IntPtr.Zero);
	}

	public static void DeactivateImmediateNiagaraComponent(UNiagaraComponent? NiagaraComponent)
	{
		__DeactivateImmediateNiagaraComponent_Internal(NiagaraComponent?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static FBox CalcEffectModelBounds(in FTransform LocalToWorld, string EffectModelAssetPath)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = LocalToWorld;
		FString EffectModelAssetPath2 = FString.AllocTemp(EffectModelAssetPath);
		FBox result = __CalcEffectModelBounds_Internal(in *(FTransform*)num, in EffectModelAssetPath2);
		FString.NativeDestruct(&EffectModelAssetPath2);
		return result;
	}

	public unsafe static USceneComponent? AddSceneComponentWithTransform(AActor? Actor, UClassStackOnlyPtr Class, USceneComponent? Parent, bool bDeferredFinish, FTransform Transform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = Transform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(__AddSceneComponentWithTransform_Internal(Actor?.NativePtr ?? IntPtr.Zero, Class._NativePtr, Parent?.NativePtr ?? IntPtr.Zero, bDeferredFinish, in reference));
	}

	public static USceneComponent? AddSceneComponent(AActor? Actor, UClassStackOnlyPtr Class, USceneComponent? Parent, bool bDeferredFinish)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(__AddSceneComponent_Internal(Actor?.NativePtr ?? IntPtr.Zero, Class._NativePtr, Parent?.NativePtr ?? IntPtr.Zero, bDeferredFinish));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __UpdateEffectModelPostProcessSpec_Internal(nint EffectModelPostProcess, nint PostProcessComponent, bool bForceUpdate, float Time, nint Controller, nint Character, nint EffectActor, FVector2D LastScreenUV);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateEffectModelPostProcessMaterial_Internal(nint EffectModelPostProcess, nint DynMaterial, bool bForceUpdate, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateEffectModelNiagaraSpec_Internal(nint EffectModelNiagara, nint NiagaraComponent, bool bForceUpdate, float Time, int ExtraState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateEffectModelLightSpec_Internal(nint EffectModelLight, nint LightComponent, bool bForceUpdate, float Time, float DefaultMaxLightRadius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOnSystemPausedDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOnSystemFinishedDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraSimulationMinDeltaTime_Internal(nint NiagaraComponent, float MinDeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetNiagaraFrameDeltaTime_Internal(nint NiagaraComponent, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEffectActorSpawnInUIScene_Internal(nint Actor, bool Value, bool Immediately);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterOnSystemPaused_Internal(nint NiagaraComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterOnSystemFinished_Internal(nint NiagaraComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsNiagaraComponentHasBound_Internal(nint NiagaraComponent, float Threshold);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitModelNiagaraSpec_Internal(nint NiagaraComponent, bool bUIScene, bool bReceivesDecals, int TranslucencySortPriority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroNiagaraEffectRegularType __GetNiagaraSystemEffectRegularType_Internal(nint NiagaraSystem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActorDefaultAttachComponent_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualWorld_Internal(nint World, nint Other);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeactivateImmediateNiagaraComponent_Internal(nint NiagaraComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox __CalcEffectModelBounds_Internal(in FTransform LocalToWorld, in FString EffectModelAssetPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddSceneComponentWithTransform_Internal(nint Actor, nint Class, nint Parent, bool bDeferredFinish, in FTransform Transform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddSceneComponent_Internal(nint Actor, nint Class, nint Parent, bool bDeferredFinish);

	static UKuroEffectLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroEffectLibrary");
	}

	protected UKuroEffectLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
