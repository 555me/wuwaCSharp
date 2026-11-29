using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroCharWetControllerComponent")]
[UnrealStructLayout(472, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 472)]
public class UKuroCharWetControllerComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroCharWetControllerComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bWetStateTagActive;

	internal static int __PropertyOffset_WetNiagaraSystem;

	internal static int __PropertyOffset_NiagaraWaterDepthParamName;

	internal static int __PropertyOffset_NiagaraWetIntensityParamName;

	internal static int __PropertyOffset_CharacterHalfHeightParamName;

	internal static int __PropertyOffset_bRequireEditorTick;

	internal static int __PropertyOffset_bWetDebugMode;

	internal static int __PropertyOffset_bWet26Scalar;

	internal static int __PropertyOffset_bWet27Scalar;

	internal static int __PropertyOffset_MaterialControllerComponent;

	internal static int __PropertyOffset_CachedWetNiagaraComponent;

	public unsafe bool bWetStateTagActive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bWetStateTagActive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bWetStateTagActive) = value;
		}
	}

	public unsafe UNiagaraSystem? WetNiagaraSystem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(NativePtr + __PropertyOffset_WetNiagaraSystem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WetNiagaraSystem), value);
		}
	}

	public unsafe FName NiagaraWaterDepthParamName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_NiagaraWaterDepthParamName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_NiagaraWaterDepthParamName) = value;
		}
	}

	public unsafe FName NiagaraWetIntensityParamName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_NiagaraWetIntensityParamName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_NiagaraWetIntensityParamName) = value;
		}
	}

	public unsafe FName CharacterHalfHeightParamName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_CharacterHalfHeightParamName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_CharacterHalfHeightParamName) = value;
		}
	}

	public unsafe bool bRequireEditorTick
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRequireEditorTick);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRequireEditorTick) = value;
		}
	}

	public unsafe bool bWetDebugMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bWetDebugMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bWetDebugMode) = value;
		}
	}

	public unsafe float bWet26Scalar
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_bWet26Scalar);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_bWet26Scalar) = value;
		}
	}

	public unsafe float bWet27Scalar
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_bWet27Scalar);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_bWet27Scalar) = value;
		}
	}

	public unsafe UKuroMaterialControllerComponent? MaterialControllerComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroMaterialControllerComponent>((void**)(NativePtr + __PropertyOffset_MaterialControllerComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialControllerComponent), value);
		}
	}

	public unsafe UNiagaraComponent? CachedWetNiagaraComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(NativePtr + __PropertyOffset_CachedWetNiagaraComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CachedWetNiagaraComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCharWetControllerComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCharWetControllerComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateWetMaterials(float MPCValue)
	{
		__UpdateWetMaterials_Internal(NativePtr, MPCValue);
	}

	public void UpdateGlobalCharWetIntensity()
	{
		__UpdateGlobalCharWetIntensity_Internal(NativePtr);
	}

	public void SetWaterWetRatioOverride(float WaterRatio)
	{
		__SetWaterWetRatioOverride_Internal(NativePtr, WaterRatio);
	}

	public void SetCharWetRenderBlackRain(bool bActive)
	{
		__SetCharWetRenderBlackRain_Internal(NativePtr, bActive);
	}

	public void RemoveWetMaterials()
	{
		__RemoveWetMaterials_Internal(NativePtr);
	}

	public void ManualTick(float DeltaSeconds)
	{
		__ManualTick_Internal(NativePtr, DeltaSeconds);
	}

	public bool IsInWaterRange()
	{
		return __IsInWaterRange_Internal(NativePtr);
	}

	public bool IsInRainAtmosphere()
	{
		return __IsInRainAtmosphere_Internal(NativePtr);
	}

	public bool IsCharWetFootPrintActive()
	{
		return __IsCharWetFootPrintActive_Internal(NativePtr);
	}

	public void InitWetConfig()
	{
		__InitWetConfig_Internal(NativePtr);
	}

	public void InitFromOwner(AActor? InActor)
	{
		__InitFromOwner_Internal(NativePtr, InActor?.NativePtr ?? IntPtr.Zero);
	}

	public float GetWaterWetRatio()
	{
		return __GetWaterWetRatio_Internal(NativePtr);
	}

	public float GetWaterDepth()
	{
		return __GetWaterDepth_Internal(NativePtr);
	}

	public float GetPlayerCharacterLocationZ()
	{
		return __GetPlayerCharacterLocationZ_Internal(NativePtr);
	}

	public void DebugWetValue()
	{
		__DebugWetValue_Internal(NativePtr);
	}

	public void ClearWaterWetRatioOverride()
	{
		__ClearWaterWetRatioOverride_Internal(NativePtr);
	}

	public bool CheckInit()
	{
		return __CheckInit_Internal(NativePtr);
	}

	public void CaptureMatOriginals()
	{
		__CaptureMatOriginals_Internal(NativePtr);
	}

	public void CancelWetTagState()
	{
		__CancelWetTagState_Internal(NativePtr);
	}

	public void ApplyWetMorphTargets(float Value)
	{
		__ApplyWetMorphTargets_Internal(NativePtr, Value);
	}

	public void AddWetTagState()
	{
		__AddWetTagState_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateWetMaterials_Internal(nint @this, float MPCValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateGlobalCharWetIntensity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWaterWetRatioOverride_Internal(nint @this, float WaterRatio);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCharWetRenderBlackRain_Internal(nint @this, bool bActive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveWetMaterials_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ManualTick_Internal(nint @this, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsInWaterRange_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsInRainAtmosphere_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsCharWetFootPrintActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitWetConfig_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitFromOwner_Internal(nint @this, nint InActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetWaterWetRatio_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetWaterDepth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPlayerCharacterLocationZ_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugWetValue_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearWaterWetRatioOverride_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CheckInit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CaptureMatOriginals_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CancelWetTagState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyWetMorphTargets_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddWetTagState_Internal(nint @this);

	static UKuroCharWetControllerComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroCharWetControllerComponent");
	}

	protected UKuroCharWetControllerComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
