#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.StaticMeshComponent")]
[UnrealStructLayout(2016, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2016)]
public class UStaticMeshComponent : UMeshComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.StaticMeshComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ForcedLodModel;

	internal static int __PropertyOffset_PreviousLODLevel;

	internal static int __PropertyOffset_MinLOD;

	internal static int __PropertyOffset_SubDivisionStepSize;

	internal static int __PropertyOffset_bOverrideScreenSizeCullRatio;

	internal static byte __PropertyMask_bOverrideScreenSizeCullRatio;

	internal static int __PropertyOffset_ScreenSizeCullRatioOverride;

	internal static int __PropertyOffset_StaticMesh;

	internal static int __PropertyOffset_CachedVertexBounds;

	internal static int __PropertyOffset_ExtraMaterialInfos;

	private TArray<FExtraMaterialInfo>? _ExtraMaterialInfos;

	internal static int __PropertyOffset_WireframeColorOverride;

	internal static int __PropertyOffset_bEvaluateWorldPositionOffset;

	internal static byte __PropertyMask_bEvaluateWorldPositionOffset;

	internal static int __PropertyOffset_bDisableOpacityMicromap;

	internal static byte __PropertyMask_bDisableOpacityMicromap;

	internal static int __PropertyOffset_bForceEnableOpacityMicromap;

	internal static byte __PropertyMask_bForceEnableOpacityMicromap;

	internal static int __PropertyOffset_bOverrideWireframeColor;

	internal static byte __PropertyMask_bOverrideWireframeColor;

	internal static int __PropertyOffset_bOverrideMinLOD;

	internal static byte __PropertyMask_bOverrideMinLOD;

	internal static int __PropertyOffset_bOverrideNavigationExport;

	internal static byte __PropertyMask_bOverrideNavigationExport;

	internal static int __PropertyOffset_bForceNavigationObstacle;

	internal static byte __PropertyMask_bForceNavigationObstacle;

	internal static int __PropertyOffset_bSealedWater;

	internal static byte __PropertyMask_bSealedWater;

	internal static int __PropertyOffset_bDisallowMeshPaintPerInstance;

	internal static byte __PropertyMask_bDisallowMeshPaintPerInstance;

	internal static int __PropertyOffset_bIgnoreInstanceForTextureStreaming;

	internal static byte __PropertyMask_bIgnoreInstanceForTextureStreaming;

	internal static int __PropertyOffset_bOverrideLightMapRes;

	internal static byte __PropertyMask_bOverrideLightMapRes;

	internal static int __PropertyOffset_bCastDistanceFieldIndirectShadow;

	internal static byte __PropertyMask_bCastDistanceFieldIndirectShadow;

	internal static int __PropertyOffset_bOverrideDistanceFieldSelfShadowBias;

	internal static byte __PropertyMask_bOverrideDistanceFieldSelfShadowBias;

	internal static int __PropertyOffset_bKuroDFISUseDirectionalLight;

	internal static byte __PropertyMask_bKuroDFISUseDirectionalLight;

	internal static int __PropertyOffset_KuroDistanceFieldIndirectShadowRotation;

	internal static int __PropertyOffset_KuroDistanceFieldIndirectShadowRotationAngle;

	internal static int __PropertyOffset_KuroDistanceFieldIndirectShadowSoftness;

	internal static int __PropertyOffset_bUseSubDivisions;

	internal static byte __PropertyMask_bUseSubDivisions;

	internal static int __PropertyOffset_bUseDefaultCollision;

	internal static byte __PropertyMask_bUseDefaultCollision;

	internal static int __PropertyOffset_bRuntimeDisableCollision;

	internal static byte __PropertyMask_bRuntimeDisableCollision;

	internal static int __PropertyOffset_bReverseCulling;

	internal static byte __PropertyMask_bReverseCulling;

	internal static int __PropertyOffset_OverriddenLightMapRes;

	internal static int __PropertyOffset_DistanceFieldIndirectShadowMinVisibility;

	internal static int __PropertyOffset_WPORTDistCullScale;

	internal static int __PropertyOffset_DistanceFieldSelfShadowBias;

	internal static int __PropertyOffset_StreamingDistanceMultiplier;

	public unsafe int ForcedLodModel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ForcedLodModel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ForcedLodModel) = value;
		}
	}

	public unsafe int PreviousLODLevel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PreviousLODLevel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PreviousLODLevel) = value;
		}
	}

	public unsafe int MinLOD
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MinLOD);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MinLOD) = value;
		}
	}

	public unsafe int SubDivisionStepSize
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SubDivisionStepSize);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SubDivisionStepSize) = value;
		}
	}

	public unsafe bool bOverrideScreenSizeCullRatio
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideScreenSizeCullRatio) & __PropertyMask_bOverrideScreenSizeCullRatio) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideScreenSizeCullRatio) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideScreenSizeCullRatio) & ~__PropertyMask_bOverrideScreenSizeCullRatio) | (value ? __PropertyMask_bOverrideScreenSizeCullRatio : 0));
		}
	}

	public unsafe float ScreenSizeCullRatioOverride
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenSizeCullRatioOverride);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenSizeCullRatioOverride) = value;
		}
	}

	public unsafe UStaticMesh? StaticMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(NativePtr + __PropertyOffset_StaticMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StaticMesh), value);
		}
	}

	public unsafe FBoxSphereBounds CachedVertexBounds
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_CachedVertexBounds);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_CachedVertexBounds) = value;
		}
	}

	public TArray<FExtraMaterialInfo> ExtraMaterialInfos
	{
		get
		{
			FastCheckIsValid();
			return _ExtraMaterialInfos ?? (_ExtraMaterialInfos = new TArray<FExtraMaterialInfo>(NativePtr + __PropertyOffset_ExtraMaterialInfos, this));
		}
		set
		{
			ExtraMaterialInfos.CopyAssign(value);
		}
	}

	public unsafe FColor WireframeColorOverride
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_WireframeColorOverride);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_WireframeColorOverride) = value;
		}
	}

	public unsafe bool bEvaluateWorldPositionOffset
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEvaluateWorldPositionOffset) & __PropertyMask_bEvaluateWorldPositionOffset) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEvaluateWorldPositionOffset) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEvaluateWorldPositionOffset) & ~__PropertyMask_bEvaluateWorldPositionOffset) | (value ? __PropertyMask_bEvaluateWorldPositionOffset : 0));
		}
	}

	public unsafe bool bDisableOpacityMicromap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableOpacityMicromap) & __PropertyMask_bDisableOpacityMicromap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableOpacityMicromap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableOpacityMicromap) & ~__PropertyMask_bDisableOpacityMicromap) | (value ? __PropertyMask_bDisableOpacityMicromap : 0));
		}
	}

	public unsafe bool bForceEnableOpacityMicromap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceEnableOpacityMicromap) & __PropertyMask_bForceEnableOpacityMicromap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceEnableOpacityMicromap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceEnableOpacityMicromap) & ~__PropertyMask_bForceEnableOpacityMicromap) | (value ? __PropertyMask_bForceEnableOpacityMicromap : 0));
		}
	}

	public unsafe bool bOverrideWireframeColor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideWireframeColor) & __PropertyMask_bOverrideWireframeColor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideWireframeColor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideWireframeColor) & ~__PropertyMask_bOverrideWireframeColor) | (value ? __PropertyMask_bOverrideWireframeColor : 0));
		}
	}

	public unsafe bool bOverrideMinLOD
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideMinLOD) & __PropertyMask_bOverrideMinLOD) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideMinLOD) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideMinLOD) & ~__PropertyMask_bOverrideMinLOD) | (value ? __PropertyMask_bOverrideMinLOD : 0));
		}
	}

	public unsafe bool bOverrideNavigationExport
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideNavigationExport) & __PropertyMask_bOverrideNavigationExport) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideNavigationExport) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideNavigationExport) & ~__PropertyMask_bOverrideNavigationExport) | (value ? __PropertyMask_bOverrideNavigationExport : 0));
		}
	}

	public unsafe bool bForceNavigationObstacle
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceNavigationObstacle) & __PropertyMask_bForceNavigationObstacle) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceNavigationObstacle) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceNavigationObstacle) & ~__PropertyMask_bForceNavigationObstacle) | (value ? __PropertyMask_bForceNavigationObstacle : 0));
		}
	}

	public unsafe bool bSealedWater
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSealedWater) & __PropertyMask_bSealedWater) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSealedWater) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSealedWater) & ~__PropertyMask_bSealedWater) | (value ? __PropertyMask_bSealedWater : 0));
		}
	}

	public unsafe bool bDisallowMeshPaintPerInstance
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisallowMeshPaintPerInstance) & __PropertyMask_bDisallowMeshPaintPerInstance) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisallowMeshPaintPerInstance) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisallowMeshPaintPerInstance) & ~__PropertyMask_bDisallowMeshPaintPerInstance) | (value ? __PropertyMask_bDisallowMeshPaintPerInstance : 0));
		}
	}

	public unsafe bool bIgnoreInstanceForTextureStreaming
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreInstanceForTextureStreaming) & __PropertyMask_bIgnoreInstanceForTextureStreaming) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreInstanceForTextureStreaming) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreInstanceForTextureStreaming) & ~__PropertyMask_bIgnoreInstanceForTextureStreaming) | (value ? __PropertyMask_bIgnoreInstanceForTextureStreaming : 0));
		}
	}

	public unsafe bool bOverrideLightMapRes
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideLightMapRes) & __PropertyMask_bOverrideLightMapRes) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideLightMapRes) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideLightMapRes) & ~__PropertyMask_bOverrideLightMapRes) | (value ? __PropertyMask_bOverrideLightMapRes : 0));
		}
	}

	public unsafe bool bCastDistanceFieldIndirectShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastDistanceFieldIndirectShadow) & __PropertyMask_bCastDistanceFieldIndirectShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastDistanceFieldIndirectShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastDistanceFieldIndirectShadow) & ~__PropertyMask_bCastDistanceFieldIndirectShadow) | (value ? __PropertyMask_bCastDistanceFieldIndirectShadow : 0));
		}
	}

	public unsafe bool bOverrideDistanceFieldSelfShadowBias
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideDistanceFieldSelfShadowBias) & __PropertyMask_bOverrideDistanceFieldSelfShadowBias) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideDistanceFieldSelfShadowBias) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideDistanceFieldSelfShadowBias) & ~__PropertyMask_bOverrideDistanceFieldSelfShadowBias) | (value ? __PropertyMask_bOverrideDistanceFieldSelfShadowBias : 0));
		}
	}

	public unsafe bool bKuroDFISUseDirectionalLight
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroDFISUseDirectionalLight) & __PropertyMask_bKuroDFISUseDirectionalLight) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroDFISUseDirectionalLight) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroDFISUseDirectionalLight) & ~__PropertyMask_bKuroDFISUseDirectionalLight) | (value ? __PropertyMask_bKuroDFISUseDirectionalLight : 0));
		}
	}

	public unsafe float KuroDistanceFieldIndirectShadowRotation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroDistanceFieldIndirectShadowRotation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroDistanceFieldIndirectShadowRotation) = value;
		}
	}

	public unsafe float KuroDistanceFieldIndirectShadowRotationAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroDistanceFieldIndirectShadowRotationAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroDistanceFieldIndirectShadowRotationAngle) = value;
		}
	}

	public unsafe float KuroDistanceFieldIndirectShadowSoftness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroDistanceFieldIndirectShadowSoftness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroDistanceFieldIndirectShadowSoftness) = value;
		}
	}

	public unsafe bool bUseSubDivisions
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseSubDivisions) & __PropertyMask_bUseSubDivisions) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseSubDivisions) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseSubDivisions) & ~__PropertyMask_bUseSubDivisions) | (value ? __PropertyMask_bUseSubDivisions : 0));
		}
	}

	public unsafe bool bUseDefaultCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseDefaultCollision) & __PropertyMask_bUseDefaultCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseDefaultCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseDefaultCollision) & ~__PropertyMask_bUseDefaultCollision) | (value ? __PropertyMask_bUseDefaultCollision : 0));
		}
	}

	public unsafe bool bRuntimeDisableCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRuntimeDisableCollision) & __PropertyMask_bRuntimeDisableCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRuntimeDisableCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRuntimeDisableCollision) & ~__PropertyMask_bRuntimeDisableCollision) | (value ? __PropertyMask_bRuntimeDisableCollision : 0));
		}
	}

	public unsafe bool bReverseCulling
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReverseCulling) & __PropertyMask_bReverseCulling) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReverseCulling) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReverseCulling) & ~__PropertyMask_bReverseCulling) | (value ? __PropertyMask_bReverseCulling : 0));
		}
	}

	public unsafe int OverriddenLightMapRes
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_OverriddenLightMapRes);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_OverriddenLightMapRes) = value;
		}
	}

	public unsafe float DistanceFieldIndirectShadowMinVisibility
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DistanceFieldIndirectShadowMinVisibility);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DistanceFieldIndirectShadowMinVisibility) = value;
		}
	}

	public unsafe float WPORTDistCullScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WPORTDistCullScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WPORTDistCullScale) = value;
		}
	}

	public unsafe float DistanceFieldSelfShadowBias
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DistanceFieldSelfShadowBias);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DistanceFieldSelfShadowBias) = value;
		}
	}

	public unsafe float StreamingDistanceMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StreamingDistanceMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StreamingDistanceMultiplier) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UStaticMeshComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UStaticMeshComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool SetStaticMesh(UStaticMesh? NewMesh)
	{
		return __SetStaticMesh_Internal(NativePtr, NewMesh?.NativePtr ?? IntPtr.Zero);
	}

	public void SetReverseCulling(bool ReverseCulling)
	{
		__SetReverseCulling_Internal(NativePtr, ReverseCulling);
	}

	public void SetForceVisibleInKuroRayTracing(bool NewValue)
	{
		__SetForceVisibleInKuroRayTracing_Internal(NativePtr, NewValue);
	}

	public void SetForceEnableOpacityMicromap(bool bForceEnable)
	{
		__SetForceEnableOpacityMicromap_Internal(NativePtr, bForceEnable);
	}

	public void SetForcedLodModel(int NewForcedLodModel)
	{
		__SetForcedLodModel_Internal(NativePtr, NewForcedLodModel);
	}

	public void SetEvaluateWorldPositionOffsetInRayTracing(bool NewValue)
	{
		__SetEvaluateWorldPositionOffsetInRayTracing_Internal(NativePtr, NewValue);
	}

	public void SetDistanceFieldSelfShadowBias(float NewValue)
	{
		__SetDistanceFieldSelfShadowBias_Internal(NativePtr, NewValue);
	}

	public void SetDistanceFieldIndirectShadowArgs(float Rotation, float RotationAngle, float Softness)
	{
		__SetDistanceFieldIndirectShadowArgs_Internal(NativePtr, Rotation, RotationAngle, Softness);
	}

	public void SetDisableOpacityMicromap(bool bDisable)
	{
		__SetDisableOpacityMicromap_Internal(NativePtr, bDisable);
	}

	public void OnRep_StaticMesh(UStaticMesh? OldStaticMesh)
	{
		__OnRep_StaticMesh_Internal(NativePtr, OldStaticMesh?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe void GetLocalBounds(ref FVector Min, ref FVector Max)
	{
		fixed (FVector* ptr = &Min)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &Max)
			{
				void* ptr4 = ptr3;
				__GetLocalBounds_Internal(NativePtr, ref Min, ref Max);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetStaticMesh_Internal(nint @this, nint NewMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetReverseCulling_Internal(nint @this, bool ReverseCulling);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceVisibleInKuroRayTracing_Internal(nint @this, bool NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceEnableOpacityMicromap_Internal(nint @this, bool bForceEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForcedLodModel_Internal(nint @this, int NewForcedLodModel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEvaluateWorldPositionOffsetInRayTracing_Internal(nint @this, bool NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDistanceFieldSelfShadowBias_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDistanceFieldIndirectShadowArgs_Internal(nint @this, float Rotation, float RotationAngle, float Softness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDisableOpacityMicromap_Internal(nint @this, bool bDisable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_StaticMesh_Internal(nint @this, nint OldStaticMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetLocalBounds_Internal(nint @this, ref FVector Min, ref FVector Max);

	static UStaticMeshComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.StaticMeshComponent");
	}

	protected UStaticMeshComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
