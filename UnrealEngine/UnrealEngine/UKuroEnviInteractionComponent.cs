#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroInteractionEffect.KuroEnviInteractionComponent")]
[UnrealStructLayout(672, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 672)]
public class UKuroEnviInteractionComponent : UActorComponent, IUnrealUObject, IUnrealObject, IKuroWaterDetectedInterface, IUnrealNativeInterface, IUnrealInterface
{
	internal static int __InterfaceOffset_IKuroWaterDetectedInterface;

	public new const string __ObjectPath = "/Script/KuroInteractionEffect.KuroEnviInteractionComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bCalEnviInteractionData;

	internal static int __PropertyOffset_RayFromOffset;

	internal static int __PropertyOffset_RayToOffset;

	internal static int __PropertyOffset_FrameCountToWaterTrace;

	internal static int __PropertyOffset_bUpdateWaterEID;

	internal static int __PropertyOffset_bUpdateRainOcclusion;

	internal static int __PropertyOffset_bFlyWaterEffectActive;

	internal static int __PropertyOffset_bUseSPModelCharacterData;

	internal static int __PropertyOffset_ModelConfigId;

	internal static int __PropertyOffset_ModelStateId;

	internal static int __PropertyOffset_LinkNiagaraModeId;

	internal static int __PropertyOffset_SPModelMPCMap;

	private TMap<int, UMaterialParameterCollection>? _SPModelMPCMap;

	internal static int __PropertyOffset_bUseSPModelShiftColor;

	internal static int __PropertyOffset_WaterVoxelSplashInNiagaraComponent;

	internal static int __PropertyOffset_RainOcclusionTraceElement;

	public unsafe bool bCalEnviInteractionData
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCalEnviInteractionData);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCalEnviInteractionData) = value;
		}
	}

	public unsafe FVector RayFromOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_RayFromOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_RayFromOffset) = value;
		}
	}

	public unsafe FVector RayToOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_RayToOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_RayToOffset) = value;
		}
	}

	public unsafe float FrameCountToWaterTrace
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FrameCountToWaterTrace);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FrameCountToWaterTrace) = value;
		}
	}

	public unsafe bool bUpdateWaterEID
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUpdateWaterEID);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUpdateWaterEID) = value;
		}
	}

	public unsafe bool bUpdateRainOcclusion
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUpdateRainOcclusion);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUpdateRainOcclusion) = value;
		}
	}

	public unsafe bool bFlyWaterEffectActive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFlyWaterEffectActive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFlyWaterEffectActive) = value;
		}
	}

	public unsafe bool bUseSPModelCharacterData
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseSPModelCharacterData);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseSPModelCharacterData) = value;
		}
	}

	public unsafe int ModelConfigId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ModelConfigId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ModelConfigId) = value;
		}
	}

	public unsafe int ModelStateId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ModelStateId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ModelStateId) = value;
		}
	}

	public unsafe int LinkNiagaraModeId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LinkNiagaraModeId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LinkNiagaraModeId) = value;
		}
	}

	public TMap<int, UMaterialParameterCollection> SPModelMPCMap
	{
		get
		{
			FastCheckIsValid();
			return _SPModelMPCMap ?? (_SPModelMPCMap = new TMap<int, UMaterialParameterCollection>(NativePtr + __PropertyOffset_SPModelMPCMap, this));
		}
		set
		{
			SPModelMPCMap.CopyAssign(value);
		}
	}

	public unsafe bool bUseSPModelShiftColor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseSPModelShiftColor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseSPModelShiftColor) = value;
		}
	}

	public unsafe UNiagaraComponent? WaterVoxelSplashInNiagaraComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(NativePtr + __PropertyOffset_WaterVoxelSplashInNiagaraComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_WaterVoxelSplashInNiagaraComponent), value);
		}
	}

	public unsafe UTraceSphereElement? RainOcclusionTraceElement
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTraceSphereElement>((void**)(NativePtr + __PropertyOffset_RainOcclusionTraceElement));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RainOcclusionTraceElement), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	int IKuroWaterDetectedInterface.InterfaceOffset()
	{
		return __InterfaceOffset_IKuroWaterDetectedInterface;
	}

	public UKuroEnviInteractionComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroEnviInteractionComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateRainOcclusion(bool Result, UTraceBaseElement? Element, double Frame, double Index)
	{
		__UpdateRainOcclusion_Internal(NativePtr, Result, Element?.NativePtr ?? IntPtr.Zero, Frame, Index);
	}

	public void UnBindInteractionVoxelOverlap()
	{
		__UnBindInteractionVoxelOverlap_Internal(NativePtr);
	}

	public void SetNiagaraCompShiftColor(UNiagaraComponent? NiagaraComponent)
	{
		__SetNiagaraCompShiftColor_Internal(NativePtr, NiagaraComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void SetFlyWaterEffectActive(bool bActive)
	{
		__SetFlyWaterEffectActive_Internal(NativePtr, bActive);
	}

	public void SetDecalCompShiftColor(UDecalComponent? DecalComponent)
	{
		__SetDecalCompShiftColor_Internal(NativePtr, DecalComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void RegisterComponentToSystem()
	{
		__RegisterComponentToSystem_Internal(NativePtr);
	}

	public bool IsOccludedInRain()
	{
		return __IsOccludedInRain_Internal(NativePtr);
	}

	public float GetRainWalkOcclusionParam()
	{
		return __GetRainWalkOcclusionParam_Internal(NativePtr);
	}

	public FKuroEnviInteractionData GetEnviInteractionData()
	{
		return new FKuroEnviInteractionData(__GetEnviInteractionData_Internal(NativePtr), null);
	}

	public void BindInteractionVoxelOverlap()
	{
		__BindInteractionVoxelOverlap_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateRainOcclusion_Internal(nint @this, bool Result, nint Element, double Frame, double Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnBindInteractionVoxelOverlap_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraCompShiftColor_Internal(nint @this, nint NiagaraComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFlyWaterEffectActive_Internal(nint @this, bool bActive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDecalCompShiftColor_Internal(nint @this, nint DecalComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterComponentToSystem_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsOccludedInRain_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRainWalkOcclusionParam_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEnviInteractionData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindInteractionVoxelOverlap_Internal(nint @this);

	static UKuroEnviInteractionComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroInteractionEffect.KuroEnviInteractionComponent");
	}

	protected UKuroEnviInteractionComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
