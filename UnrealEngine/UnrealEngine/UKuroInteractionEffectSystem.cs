#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroInteractionEffect.KuroInteractionEffectSystem")]
[UnrealStructLayout(1936, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1936)]
public class UKuroInteractionEffectSystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroInteractionEffect.KuroInteractionEffectSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EnviInteractionCollections;

	private TMap<TWeakObjectPtr<UKuroEnviInteractionComponent>, FKuroEnviInteractionData>? _EnviInteractionCollections;

	internal static int __PropertyOffset_SPModelEICompCollections;

	private TMap<TWeakObjectPtr<UNiagaraComponent>, TWeakObjectPtr<UKuroEnviInteractionComponent>>? _SPModelEICompCollections;

	internal static int __PropertyOffset_NDIKuroRenderingCollections;

	private TMap<TWeakObjectPtr<UNiagaraComponent>, TWeakObjectPtr<UKuroEnviInteractionComponent>>? _NDIKuroRenderingCollections;

	internal static int __PropertyOffset_GrassCutReadBack;

	internal static int __PropertyOffset_IEMeshInteractionConfigTable;

	internal static int __PropertyOffset_WaterSimMPC;

	public TMap<TWeakObjectPtr<UKuroEnviInteractionComponent>, FKuroEnviInteractionData> EnviInteractionCollections
	{
		get
		{
			FastCheckIsValid();
			return _EnviInteractionCollections ?? (_EnviInteractionCollections = new TMap<TWeakObjectPtr<UKuroEnviInteractionComponent>, FKuroEnviInteractionData>(NativePtr + __PropertyOffset_EnviInteractionCollections, this));
		}
		set
		{
			EnviInteractionCollections.CopyAssign(value);
		}
	}

	public TMap<TWeakObjectPtr<UNiagaraComponent>, TWeakObjectPtr<UKuroEnviInteractionComponent>> SPModelEICompCollections
	{
		get
		{
			FastCheckIsValid();
			return _SPModelEICompCollections ?? (_SPModelEICompCollections = new TMap<TWeakObjectPtr<UNiagaraComponent>, TWeakObjectPtr<UKuroEnviInteractionComponent>>(NativePtr + __PropertyOffset_SPModelEICompCollections, this));
		}
		set
		{
			SPModelEICompCollections.CopyAssign(value);
		}
	}

	public TMap<TWeakObjectPtr<UNiagaraComponent>, TWeakObjectPtr<UKuroEnviInteractionComponent>> NDIKuroRenderingCollections
	{
		get
		{
			FastCheckIsValid();
			return _NDIKuroRenderingCollections ?? (_NDIKuroRenderingCollections = new TMap<TWeakObjectPtr<UNiagaraComponent>, TWeakObjectPtr<UKuroEnviInteractionComponent>>(NativePtr + __PropertyOffset_NDIKuroRenderingCollections, this));
		}
		set
		{
			NDIKuroRenderingCollections.CopyAssign(value);
		}
	}

	public unsafe float GrassCutReadBack
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GrassCutReadBack);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GrassCutReadBack) = value;
		}
	}

	public unsafe UDataTable? IEMeshInteractionConfigTable
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataTable>((void**)(NativePtr + __PropertyOffset_IEMeshInteractionConfigTable));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_IEMeshInteractionConfigTable), value);
		}
	}

	public unsafe UMaterialParameterCollection? WaterSimMPC
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(NativePtr + __PropertyOffset_WaterSimMPC));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WaterSimMPC), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroInteractionEffectSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroInteractionEffectSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetGlobalUINiagaraPause(bool bPause)
	{
		__SetGlobalUINiagaraPause_Internal(NativePtr, bPause);
	}

	public FKuroInteractionEffectTraceStaticMesh SearchInteractionStaticMeshConfig(UStaticMesh? StaticMesh)
	{
		return new FKuroInteractionEffectTraceStaticMesh(__SearchInteractionStaticMeshConfig_Internal(NativePtr, StaticMesh?.NativePtr ?? IntPtr.Zero), null);
	}

	public TArray<int> SearchInteractionFoliageArray(TArray<string>? FoliageTypeNames)
	{
		return new TArray<int>(__SearchInteractionFoliageArray_Internal(NativePtr, (FoliageTypeNames ?? new TArray<string>()).NativePtr), null);
	}

	public unsafe int SearchInteractionFoliage(string FoliageTypeName)
	{
		FString FoliageTypeName2 = FString.AllocTemp(FoliageTypeName);
		int result = __SearchInteractionFoliage_Internal(NativePtr, in FoliageTypeName2);
		FString.NativeDestruct(&FoliageTypeName2);
		return result;
	}

	public void RegisterSPModelCharacterEIComp(UNiagaraComponent? InNiagaraComp, UKuroEnviInteractionComponent? SourceEIComp)
	{
		__RegisterSPModelCharacterEIComp_Internal(NativePtr, InNiagaraComp?.NativePtr ?? IntPtr.Zero, SourceEIComp?.NativePtr ?? IntPtr.Zero);
	}

	public void RegisterNDIKuroRenderingEIComp(UNiagaraComponent? InNiagaraComp, UKuroEnviInteractionComponent? SourceEIComp)
	{
		__RegisterNDIKuroRenderingEIComp_Internal(NativePtr, InNiagaraComp?.NativePtr ?? IntPtr.Zero, SourceEIComp?.NativePtr ?? IntPtr.Zero);
	}

	public void RefreshInteractionVoxelBakeData()
	{
		__RefreshInteractionVoxelBakeData_Internal(NativePtr);
	}

	public static UKuroInteractionEffectSystem? GetKuroInteractionEffectSystem(UWorld? World)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroInteractionEffectSystem>(__GetKuroInteractionEffectSystem_Internal(World?.NativePtr ?? IntPtr.Zero));
	}

	public bool GetGlobalUINiagaraPause()
	{
		return __GetGlobalUINiagaraPause_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGlobalUINiagaraPause_Internal(nint @this, bool bPause);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SearchInteractionStaticMeshConfig_Internal(nint @this, nint StaticMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SearchInteractionFoliageArray_Internal(nint @this, nint FoliageTypeNames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __SearchInteractionFoliage_Internal(nint @this, in FString FoliageTypeName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterSPModelCharacterEIComp_Internal(nint @this, nint InNiagaraComp, nint SourceEIComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterNDIKuroRenderingEIComp_Internal(nint @this, nint InNiagaraComp, nint SourceEIComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshInteractionVoxelBakeData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetKuroInteractionEffectSystem_Internal(nint World);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetGlobalUINiagaraPause_Internal(nint @this);

	static UKuroInteractionEffectSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroInteractionEffect.KuroInteractionEffectSystem");
	}

	protected UKuroInteractionEffectSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
