#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PrimitiveComponent")]
[UnrealStructLayout(1648, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1648)]
public abstract class UPrimitiveComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PrimitiveComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MinDrawDistance;

	internal static int __PropertyOffset_LDMaxDrawDistance;

	internal static int __PropertyOffset_bVolumeCullingActor;

	internal static byte __PropertyMask_bVolumeCullingActor;

	internal static int __PropertyOffset_FOVOverride;

	internal static int __PropertyOffset_bUseKuroOpacity;

	internal static byte __PropertyMask_bUseKuroOpacity;

	internal static int __PropertyOffset_KuroOpacity;

	internal static int __PropertyOffset_bUseMeshBlend;

	internal static byte __PropertyMask_bUseMeshBlend;

	internal static int __PropertyOffset_MeshBlendID;

	internal static int __PropertyOffset_CachedMaxDrawDistance;

	internal static int __PropertyOffset_DataDistortionCullRatio;

	internal static int __PropertyOffset_bUseMaxLODAsImposter;

	internal static byte __PropertyMask_bUseMaxLODAsImposter;

	internal static int __PropertyOffset_bIsKuroLandscape;

	internal static byte __PropertyMask_bIsKuroLandscape;

	internal static int __PropertyOffset_bBatchImpostersAsInstances;

	internal static byte __PropertyMask_bBatchImpostersAsInstances;

	internal static int __PropertyOffset_bNeverDistanceCull;

	internal static byte __PropertyMask_bNeverDistanceCull;

	internal static int __PropertyOffset_bAlwaysCreatePhysicsState;

	internal static byte __PropertyMask_bAlwaysCreatePhysicsState;

	internal static int __PropertyOffset_bKuroPassiveCollision;

	internal static byte __PropertyMask_bKuroPassiveCollision;

	internal static int __PropertyOffset_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap;

	internal static byte __PropertyMask_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap;

	internal static int __PropertyOffset_bGenerateOverlapEvents;

	internal static byte __PropertyMask_bGenerateOverlapEvents;

	internal static int __PropertyOffset_bAsyncOverlap;

	internal static byte __PropertyMask_bAsyncOverlap;

	internal static int __PropertyOffset_bKuroOverlapNotify;

	internal static byte __PropertyMask_bKuroOverlapNotify;

	internal static int __PropertyOffset_bReceivedAsyncOverlapResult;

	internal static byte __PropertyMask_bReceivedAsyncOverlapResult;

	internal static int __PropertyOffset_bMultiBodyOverlap;

	internal static byte __PropertyMask_bMultiBodyOverlap;

	internal static int __PropertyOffset_bTraceComplexOnMove;

	internal static byte __PropertyMask_bTraceComplexOnMove;

	internal static int __PropertyOffset_bReturnMaterialOnMove;

	internal static byte __PropertyMask_bReturnMaterialOnMove;

	internal static int __PropertyOffset_bUseViewOwnerDepthPriorityGroup;

	internal static byte __PropertyMask_bUseViewOwnerDepthPriorityGroup;

	internal static int __PropertyOffset_bAllowCullDistanceVolume;

	internal static byte __PropertyMask_bAllowCullDistanceVolume;

	internal static int __PropertyOffset_bHasMotionBlurVelocityMeshes;

	internal static byte __PropertyMask_bHasMotionBlurVelocityMeshes;

	internal static int __PropertyOffset_bVisibleInReflectionCaptures;

	internal static byte __PropertyMask_bVisibleInReflectionCaptures;

	internal static int __PropertyOffset_bVisibleInRealTimeSkyCaptures;

	internal static byte __PropertyMask_bVisibleInRealTimeSkyCaptures;

	internal static int __PropertyOffset_bVisibleInRayTracing;

	internal static byte __PropertyMask_bVisibleInRayTracing;

	internal static int __PropertyOffset_bForceVisibleInKuroRayTracing;

	internal static byte __PropertyMask_bForceVisibleInKuroRayTracing;

	internal static int __PropertyOffset_bRenderInMainPass;

	internal static byte __PropertyMask_bRenderInMainPass;

	internal static int __PropertyOffset_bRenderInDepthPass;

	internal static byte __PropertyMask_bRenderInDepthPass;

	internal static int __PropertyOffset_bForceOpaqueInPreZ_PC;

	internal static byte __PropertyMask_bForceOpaqueInPreZ_PC;

	internal static int __PropertyOffset_bRenderInCustomCapturePass;

	internal static byte __PropertyMask_bRenderInCustomCapturePass;

	internal static int __PropertyOffset_bRenderInDataDistortionPass;

	internal static byte __PropertyMask_bRenderInDataDistortionPass;

	internal static int __PropertyOffset_bOnlyVisibleInSceneCapture;

	internal static byte __PropertyMask_bOnlyVisibleInSceneCapture;

	internal static int __PropertyOffset_bUseCustomWPO;

	internal static byte __PropertyMask_bUseCustomWPO;

	internal static int __PropertyOffset_bEnablePlanarReflectionRenderOffset;

	internal static byte __PropertyMask_bEnablePlanarReflectionRenderOffset;

	internal static int __PropertyOffset_PlanarReflectionRenderOffsetWS;

	internal static int __PropertyOffset_CustomCullFlag;

	internal static int __PropertyOffset_bReceivesDecals;

	internal static byte __PropertyMask_bReceivesDecals;

	internal static int __PropertyOffset_bOwnerNoSee;

	internal static byte __PropertyMask_bOwnerNoSee;

	internal static int __PropertyOffset_bOnlyOwnerSee;

	internal static byte __PropertyMask_bOnlyOwnerSee;

	internal static int __PropertyOffset_bTreatAsBackgroundForOcclusion;

	internal static byte __PropertyMask_bTreatAsBackgroundForOcclusion;

	internal static int __PropertyOffset_bUseAsOccluder;

	internal static byte __PropertyMask_bUseAsOccluder;

	internal static int __PropertyOffset_bSelectable;

	internal static byte __PropertyMask_bSelectable;

	internal static int __PropertyOffset_bForceMipStreaming;

	internal static byte __PropertyMask_bForceMipStreaming;

	internal static int __PropertyOffset_bHasPerInstanceHitProxies;

	internal static byte __PropertyMask_bHasPerInstanceHitProxies;

	internal static int __PropertyOffset_CastShadow;

	internal static byte __PropertyMask_CastShadow;

	internal static int __PropertyOffset_ForceCastShadowInRayTracing;

	internal static byte __PropertyMask_ForceCastShadowInRayTracing;

	internal static int __PropertyOffset_CastRasterShadowInRayTracing;

	internal static byte __PropertyMask_CastRasterShadowInRayTracing;

	internal static int __PropertyOffset_MobileCastShadow;

	internal static byte __PropertyMask_MobileCastShadow;

	internal static int __PropertyOffset_IsSpecialForLocalLightShadow;

	internal static byte __PropertyMask_IsSpecialForLocalLightShadow;

	internal static int __PropertyOffset_IsUIScenePrimitive;

	internal static byte __PropertyMask_IsUIScenePrimitive;

	internal static int __PropertyOffset_IsHiddenInUiSceneState;

	internal static byte __PropertyMask_IsHiddenInUiSceneState;

	internal static int __PropertyOffset_bSceneDissolveActive;

	internal static byte __PropertyMask_bSceneDissolveActive;

	internal static int __PropertyOffset_bSceneColorClearActive;

	internal static byte __PropertyMask_bSceneColorClearActive;

	internal static int __PropertyOffset_bIsLGUIBeforeUpScale;

	internal static byte __PropertyMask_bIsLGUIBeforeUpScale;

	internal static int __PropertyOffset_bIsLGUIAfterBlur;

	internal static byte __PropertyMask_bIsLGUIAfterBlur;

	internal static int __PropertyOffset_bIsLGUIBeforeBloom;

	internal static byte __PropertyMask_bIsLGUIBeforeBloom;

	internal static int __PropertyOffset_bIsLGUIRenderAsMask;

	internal static byte __PropertyMask_bIsLGUIRenderAsMask;

	internal static int __PropertyOffset_bIsLGUIReadMask;

	internal static byte __PropertyMask_bIsLGUIReadMask;

	internal static int __PropertyOffset_bForbidCastToonShadow;

	internal static byte __PropertyMask_bForbidCastToonShadow;

	internal static int __PropertyOffset_bCastShadowWhenInCaveOrIndoor;

	internal static byte __PropertyMask_bCastShadowWhenInCaveOrIndoor;

	internal static int __PropertyOffset_bCastShadowInShadowCullVolume;

	internal static byte __PropertyMask_bCastShadowInShadowCullVolume;

	internal static int __PropertyOffset_bRenderKuroTrail;

	internal static byte __PropertyMask_bRenderKuroTrail;

	internal static int __PropertyOffset_bRenderHLOD;

	internal static byte __PropertyMask_bRenderHLOD;

	internal static int __PropertyOffset_bOverride_RenderInBurst;

	internal static byte __PropertyMask_bOverride_RenderInBurst;

	internal static int __PropertyOffset_bRenderInBurst;

	internal static byte __PropertyMask_bRenderInBurst;

	internal static int __PropertyOffset_bNoVelocity;

	internal static byte __PropertyMask_bNoVelocity;

	internal static int __PropertyOffset_bAffectDynamicIndirectLighting;

	internal static byte __PropertyMask_bAffectDynamicIndirectLighting;

	internal static int __PropertyOffset_bAffectDistanceFieldLighting;

	internal static byte __PropertyMask_bAffectDistanceFieldLighting;

	internal static int __PropertyOffset_bCastDynamicShadow;

	internal static byte __PropertyMask_bCastDynamicShadow;

	internal static int __PropertyOffset_bForceCastRaytracingShadow;

	internal static byte __PropertyMask_bForceCastRaytracingShadow;

	internal static int __PropertyOffset_bCastStaticShadow;

	internal static byte __PropertyMask_bCastStaticShadow;

	internal static int __PropertyOffset_bCastVolumetricTranslucentShadow;

	internal static byte __PropertyMask_bCastVolumetricTranslucentShadow;

	internal static int __PropertyOffset_bCastContactShadow;

	internal static byte __PropertyMask_bCastContactShadow;

	internal static int __PropertyOffset_bSelfShadowOnly;

	internal static byte __PropertyMask_bSelfShadowOnly;

	internal static int __PropertyOffset_bCastFarShadow;

	internal static byte __PropertyMask_bCastFarShadow;

	internal static int __PropertyOffset_bCastFarShadowOnMobile;

	internal static byte __PropertyMask_bCastFarShadowOnMobile;

	internal static int __PropertyOffset_bCastInsetShadow;

	internal static byte __PropertyMask_bCastInsetShadow;

	internal static int __PropertyOffset_bCastCinematicShadow;

	internal static byte __PropertyMask_bCastCinematicShadow;

	internal static int __PropertyOffset_bCastHiddenShadow;

	internal static byte __PropertyMask_bCastHiddenShadow;

	internal static int __PropertyOffset_bCastShadowAsTwoSided;

	internal static byte __PropertyMask_bCastShadowAsTwoSided;

	internal static int __PropertyOffset_bLightAsIfStatic_DEPRECATED;

	internal static byte __PropertyMask_bLightAsIfStatic_DEPRECATED;

	internal static int __PropertyOffset_bLightAttachmentsAsGroup;

	internal static byte __PropertyMask_bLightAttachmentsAsGroup;

	internal static int __PropertyOffset_bExcludeFromLightAttachmentGroup;

	internal static byte __PropertyMask_bExcludeFromLightAttachmentGroup;

	internal static int __PropertyOffset_bReceiveMobileCSMShadows;

	internal static byte __PropertyMask_bReceiveMobileCSMShadows;

	internal static int __PropertyOffset_bSingleSampleShadowFromStationaryLights;

	internal static byte __PropertyMask_bSingleSampleShadowFromStationaryLights;

	internal static int __PropertyOffset_bIgnoreRadialImpulse;

	internal static byte __PropertyMask_bIgnoreRadialImpulse;

	internal static int __PropertyOffset_bIgnoreRadialForce;

	internal static byte __PropertyMask_bIgnoreRadialForce;

	internal static int __PropertyOffset_bApplyImpulseOnDamage;

	internal static byte __PropertyMask_bApplyImpulseOnDamage;

	internal static int __PropertyOffset_bReplicatePhysicsToAutonomousProxy;

	internal static byte __PropertyMask_bReplicatePhysicsToAutonomousProxy;

	internal static int __PropertyOffset_bFillCollisionUnderneathForNavmesh;

	internal static byte __PropertyMask_bFillCollisionUnderneathForNavmesh;

	internal static int __PropertyOffset_AlwaysLoadOnClient;

	internal static byte __PropertyMask_AlwaysLoadOnClient;

	internal static int __PropertyOffset_AlwaysLoadOnServer;

	internal static byte __PropertyMask_AlwaysLoadOnServer;

	internal static int __PropertyOffset_bUseEditorCompositing;

	internal static byte __PropertyMask_bUseEditorCompositing;

	internal static int __PropertyOffset_bRenderCustomDepth;

	internal static byte __PropertyMask_bRenderCustomDepth;

	internal static int __PropertyOffset_bRenderMobileSceneCustomDepth;

	internal static byte __PropertyMask_bRenderMobileSceneCustomDepth;

	internal static int __PropertyOffset_bCanCharacterStandOn;

	internal static int __PropertyOffset_OnConveyBase;

	private FComponentConveyBaseMovementSignature? _OnConveyBase;

	internal static int __PropertyOffset_CanCharacterStepUpOn;

	internal static int __PropertyOffset_ToonCustomStencilValue;

	internal static int __PropertyOffset_CustomDepthStencilValue;

	internal static int __PropertyOffset_MobileSceneCustomDepthStencilValue;

	internal static int __PropertyOffset_ExposeToCinematicsCustomLightYaw;

	internal static int __PropertyOffset_ExposeToCinematicsCustomLightFactor;

	internal static int __PropertyOffset_TranslucencySortPriority;

	internal static int __PropertyOffset_VisibilityId;

	internal static int __PropertyOffset_VirtualTextureLodBias;

	internal static int __PropertyOffset_VirtualTextureCullMips;

	internal static int __PropertyOffset_VirtualTextureMinCoverage;

	internal static int __PropertyOffset_LpvBiasMultiplier;

	internal static int __PropertyOffset_BoundsScale;

	internal static int __PropertyOffset_bBindlessPrimitive;

	internal static int __PropertyOffset_MoveIgnoreActors;

	private TArray<AActor>? _MoveIgnoreActors;

	internal static int __PropertyOffset_MoveIgnoreComponents;

	private TArray<UPrimitiveComponent>? _MoveIgnoreComponents;

	internal static int __PropertyOffset_BodyInstance;

	private FBodyInstance? _BodyInstance;

	internal static int __PropertyOffset_OnComponentHit;

	private FComponentHitSignature? _OnComponentHit;

	internal static int __PropertyOffset_OnComponentBeginOverlap;

	private FComponentBeginOverlapSignature? _OnComponentBeginOverlap;

	internal static int __PropertyOffset_OnComponentBeginOverlapBlock;

	private FComponentBeginOverlapBlockSignature? _OnComponentBeginOverlapBlock;

	internal static int __PropertyOffset_OnComponentBeginOverlapNoGcAlloc;

	private FComponentBeginOverlapSignatureNoGcAlloc? _OnComponentBeginOverlapNoGcAlloc;

	internal static int __PropertyOffset_OnComponentEndOverlap;

	private FComponentEndOverlapSignature? _OnComponentEndOverlap;

	internal static int __PropertyOffset_OnComponentWake;

	private FComponentWakeSignature? _OnComponentWake;

	internal static int __PropertyOffset_OnComponentSleep;

	private FComponentSleepSignature? _OnComponentSleep;

	internal static int __PropertyOffset_OnBeginCursorOver;

	private FComponentBeginCursorOverSignature? _OnBeginCursorOver;

	internal static int __PropertyOffset_OnEndCursorOver;

	private FComponentEndCursorOverSignature? _OnEndCursorOver;

	internal static int __PropertyOffset_OnClicked;

	private FComponentOnClickedSignature? _OnClicked;

	internal static int __PropertyOffset_OnReleased;

	private FComponentOnReleasedSignature? _OnReleased;

	internal static int __PropertyOffset_OnInputTouchBegin;

	private FComponentOnInputTouchBeginSignature? _OnInputTouchBegin;

	internal static int __PropertyOffset_OnInputTouchEnd;

	private FComponentOnInputTouchEndSignature? _OnInputTouchEnd;

	internal static int __PropertyOffset_OnInputTouchEnter;

	private FComponentBeginTouchOverSignature? _OnInputTouchEnter;

	internal static int __PropertyOffset_OnInputTouchLeave;

	private FComponentEndTouchOverSignature? _OnInputTouchLeave;

	internal static int __PropertyOffset_LODParentPrimitive;

	public unsafe float MinDrawDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinDrawDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinDrawDistance) = value;
		}
	}

	public unsafe float LDMaxDrawDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LDMaxDrawDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LDMaxDrawDistance) = value;
		}
	}

	public unsafe bool bVolumeCullingActor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bVolumeCullingActor) & __PropertyMask_bVolumeCullingActor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bVolumeCullingActor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bVolumeCullingActor) & ~__PropertyMask_bVolumeCullingActor) | (value ? __PropertyMask_bVolumeCullingActor : 0));
		}
	}

	public unsafe float FOVOverride
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FOVOverride);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FOVOverride) = value;
		}
	}

	public unsafe bool bUseKuroOpacity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseKuroOpacity) & __PropertyMask_bUseKuroOpacity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseKuroOpacity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseKuroOpacity) & ~__PropertyMask_bUseKuroOpacity) | (value ? __PropertyMask_bUseKuroOpacity : 0));
		}
	}

	public unsafe float KuroOpacity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroOpacity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroOpacity) = value;
		}
	}

	public unsafe bool bUseMeshBlend
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseMeshBlend) & __PropertyMask_bUseMeshBlend) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseMeshBlend) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseMeshBlend) & ~__PropertyMask_bUseMeshBlend) | (value ? __PropertyMask_bUseMeshBlend : 0));
		}
	}

	public unsafe byte MeshBlendID
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_MeshBlendID);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_MeshBlendID) = value;
		}
	}

	public unsafe float CachedMaxDrawDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CachedMaxDrawDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CachedMaxDrawDistance) = value;
		}
	}

	public unsafe float DataDistortionCullRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DataDistortionCullRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DataDistortionCullRatio) = value;
		}
	}

	public unsafe bool bUseMaxLODAsImposter
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseMaxLODAsImposter) & __PropertyMask_bUseMaxLODAsImposter) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseMaxLODAsImposter) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseMaxLODAsImposter) & ~__PropertyMask_bUseMaxLODAsImposter) | (value ? __PropertyMask_bUseMaxLODAsImposter : 0));
		}
	}

	public unsafe bool bIsKuroLandscape
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsKuroLandscape) & __PropertyMask_bIsKuroLandscape) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsKuroLandscape) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsKuroLandscape) & ~__PropertyMask_bIsKuroLandscape) | (value ? __PropertyMask_bIsKuroLandscape : 0));
		}
	}

	public unsafe bool bBatchImpostersAsInstances
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBatchImpostersAsInstances) & __PropertyMask_bBatchImpostersAsInstances) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBatchImpostersAsInstances) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBatchImpostersAsInstances) & ~__PropertyMask_bBatchImpostersAsInstances) | (value ? __PropertyMask_bBatchImpostersAsInstances : 0));
		}
	}

	public unsafe bool bNeverDistanceCull
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNeverDistanceCull) & __PropertyMask_bNeverDistanceCull) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNeverDistanceCull) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNeverDistanceCull) & ~__PropertyMask_bNeverDistanceCull) | (value ? __PropertyMask_bNeverDistanceCull : 0));
		}
	}

	public unsafe bool bAlwaysCreatePhysicsState
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAlwaysCreatePhysicsState) & __PropertyMask_bAlwaysCreatePhysicsState) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAlwaysCreatePhysicsState) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAlwaysCreatePhysicsState) & ~__PropertyMask_bAlwaysCreatePhysicsState) | (value ? __PropertyMask_bAlwaysCreatePhysicsState : 0));
		}
	}

	public unsafe bool bKuroPassiveCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroPassiveCollision) & __PropertyMask_bKuroPassiveCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroPassiveCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroPassiveCollision) & ~__PropertyMask_bKuroPassiveCollision) | (value ? __PropertyMask_bKuroPassiveCollision : 0));
		}
	}

	public unsafe bool bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap) & __PropertyMask_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap) & ~__PropertyMask_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap) | (value ? __PropertyMask_bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap : 0));
		}
	}

	public unsafe bool bGenerateOverlapEvents
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateOverlapEvents) & __PropertyMask_bGenerateOverlapEvents) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateOverlapEvents) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateOverlapEvents) & ~__PropertyMask_bGenerateOverlapEvents) | (value ? __PropertyMask_bGenerateOverlapEvents : 0));
		}
	}

	public unsafe bool bAsyncOverlap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAsyncOverlap) & __PropertyMask_bAsyncOverlap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAsyncOverlap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAsyncOverlap) & ~__PropertyMask_bAsyncOverlap) | (value ? __PropertyMask_bAsyncOverlap : 0));
		}
	}

	public unsafe bool bKuroOverlapNotify
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroOverlapNotify) & __PropertyMask_bKuroOverlapNotify) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroOverlapNotify) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroOverlapNotify) & ~__PropertyMask_bKuroOverlapNotify) | (value ? __PropertyMask_bKuroOverlapNotify : 0));
		}
	}

	public unsafe bool bReceivedAsyncOverlapResult
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReceivedAsyncOverlapResult) & __PropertyMask_bReceivedAsyncOverlapResult) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReceivedAsyncOverlapResult) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReceivedAsyncOverlapResult) & ~__PropertyMask_bReceivedAsyncOverlapResult) | (value ? __PropertyMask_bReceivedAsyncOverlapResult : 0));
		}
	}

	public unsafe bool bMultiBodyOverlap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMultiBodyOverlap) & __PropertyMask_bMultiBodyOverlap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMultiBodyOverlap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMultiBodyOverlap) & ~__PropertyMask_bMultiBodyOverlap) | (value ? __PropertyMask_bMultiBodyOverlap : 0));
		}
	}

	public unsafe bool bTraceComplexOnMove
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTraceComplexOnMove) & __PropertyMask_bTraceComplexOnMove) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTraceComplexOnMove) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTraceComplexOnMove) & ~__PropertyMask_bTraceComplexOnMove) | (value ? __PropertyMask_bTraceComplexOnMove : 0));
		}
	}

	public unsafe bool bReturnMaterialOnMove
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReturnMaterialOnMove) & __PropertyMask_bReturnMaterialOnMove) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReturnMaterialOnMove) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReturnMaterialOnMove) & ~__PropertyMask_bReturnMaterialOnMove) | (value ? __PropertyMask_bReturnMaterialOnMove : 0));
		}
	}

	public unsafe bool bUseViewOwnerDepthPriorityGroup
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseViewOwnerDepthPriorityGroup) & __PropertyMask_bUseViewOwnerDepthPriorityGroup) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseViewOwnerDepthPriorityGroup) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseViewOwnerDepthPriorityGroup) & ~__PropertyMask_bUseViewOwnerDepthPriorityGroup) | (value ? __PropertyMask_bUseViewOwnerDepthPriorityGroup : 0));
		}
	}

	public unsafe bool bAllowCullDistanceVolume
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowCullDistanceVolume) & __PropertyMask_bAllowCullDistanceVolume) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowCullDistanceVolume) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowCullDistanceVolume) & ~__PropertyMask_bAllowCullDistanceVolume) | (value ? __PropertyMask_bAllowCullDistanceVolume : 0));
		}
	}

	public unsafe bool bHasMotionBlurVelocityMeshes
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasMotionBlurVelocityMeshes) & __PropertyMask_bHasMotionBlurVelocityMeshes) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasMotionBlurVelocityMeshes) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasMotionBlurVelocityMeshes) & ~__PropertyMask_bHasMotionBlurVelocityMeshes) | (value ? __PropertyMask_bHasMotionBlurVelocityMeshes : 0));
		}
	}

	public unsafe bool bVisibleInReflectionCaptures
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bVisibleInReflectionCaptures) & __PropertyMask_bVisibleInReflectionCaptures) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bVisibleInReflectionCaptures) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bVisibleInReflectionCaptures) & ~__PropertyMask_bVisibleInReflectionCaptures) | (value ? __PropertyMask_bVisibleInReflectionCaptures : 0));
		}
	}

	public unsafe bool bVisibleInRealTimeSkyCaptures
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bVisibleInRealTimeSkyCaptures) & __PropertyMask_bVisibleInRealTimeSkyCaptures) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bVisibleInRealTimeSkyCaptures) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bVisibleInRealTimeSkyCaptures) & ~__PropertyMask_bVisibleInRealTimeSkyCaptures) | (value ? __PropertyMask_bVisibleInRealTimeSkyCaptures : 0));
		}
	}

	public unsafe bool bVisibleInRayTracing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bVisibleInRayTracing) & __PropertyMask_bVisibleInRayTracing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bVisibleInRayTracing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bVisibleInRayTracing) & ~__PropertyMask_bVisibleInRayTracing) | (value ? __PropertyMask_bVisibleInRayTracing : 0));
		}
	}

	public unsafe bool bForceVisibleInKuroRayTracing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceVisibleInKuroRayTracing) & __PropertyMask_bForceVisibleInKuroRayTracing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceVisibleInKuroRayTracing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceVisibleInKuroRayTracing) & ~__PropertyMask_bForceVisibleInKuroRayTracing) | (value ? __PropertyMask_bForceVisibleInKuroRayTracing : 0));
		}
	}

	public unsafe bool bRenderInMainPass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderInMainPass) & __PropertyMask_bRenderInMainPass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderInMainPass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderInMainPass) & ~__PropertyMask_bRenderInMainPass) | (value ? __PropertyMask_bRenderInMainPass : 0));
		}
	}

	public unsafe bool bRenderInDepthPass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderInDepthPass) & __PropertyMask_bRenderInDepthPass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderInDepthPass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderInDepthPass) & ~__PropertyMask_bRenderInDepthPass) | (value ? __PropertyMask_bRenderInDepthPass : 0));
		}
	}

	public unsafe bool bForceOpaqueInPreZ_PC
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceOpaqueInPreZ_PC) & __PropertyMask_bForceOpaqueInPreZ_PC) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceOpaqueInPreZ_PC) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceOpaqueInPreZ_PC) & ~__PropertyMask_bForceOpaqueInPreZ_PC) | (value ? __PropertyMask_bForceOpaqueInPreZ_PC : 0));
		}
	}

	public unsafe bool bRenderInCustomCapturePass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderInCustomCapturePass) & __PropertyMask_bRenderInCustomCapturePass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderInCustomCapturePass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderInCustomCapturePass) & ~__PropertyMask_bRenderInCustomCapturePass) | (value ? __PropertyMask_bRenderInCustomCapturePass : 0));
		}
	}

	public unsafe bool bRenderInDataDistortionPass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderInDataDistortionPass) & __PropertyMask_bRenderInDataDistortionPass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderInDataDistortionPass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderInDataDistortionPass) & ~__PropertyMask_bRenderInDataDistortionPass) | (value ? __PropertyMask_bRenderInDataDistortionPass : 0));
		}
	}

	public unsafe bool bOnlyVisibleInSceneCapture
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOnlyVisibleInSceneCapture) & __PropertyMask_bOnlyVisibleInSceneCapture) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOnlyVisibleInSceneCapture) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOnlyVisibleInSceneCapture) & ~__PropertyMask_bOnlyVisibleInSceneCapture) | (value ? __PropertyMask_bOnlyVisibleInSceneCapture : 0));
		}
	}

	public unsafe bool bUseCustomWPO
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseCustomWPO) & __PropertyMask_bUseCustomWPO) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseCustomWPO) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseCustomWPO) & ~__PropertyMask_bUseCustomWPO) | (value ? __PropertyMask_bUseCustomWPO : 0));
		}
	}

	public unsafe bool bEnablePlanarReflectionRenderOffset
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnablePlanarReflectionRenderOffset) & __PropertyMask_bEnablePlanarReflectionRenderOffset) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnablePlanarReflectionRenderOffset) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnablePlanarReflectionRenderOffset) & ~__PropertyMask_bEnablePlanarReflectionRenderOffset) | (value ? __PropertyMask_bEnablePlanarReflectionRenderOffset : 0));
		}
	}

	public unsafe FVector PlanarReflectionRenderOffsetWS
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PlanarReflectionRenderOffsetWS);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PlanarReflectionRenderOffsetWS) = value;
		}
	}

	public unsafe byte CustomCullFlag
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_CustomCullFlag);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_CustomCullFlag) = value;
		}
	}

	public unsafe bool bReceivesDecals
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReceivesDecals) & __PropertyMask_bReceivesDecals) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReceivesDecals) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReceivesDecals) & ~__PropertyMask_bReceivesDecals) | (value ? __PropertyMask_bReceivesDecals : 0));
		}
	}

	public unsafe bool bOwnerNoSee
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOwnerNoSee) & __PropertyMask_bOwnerNoSee) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOwnerNoSee) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOwnerNoSee) & ~__PropertyMask_bOwnerNoSee) | (value ? __PropertyMask_bOwnerNoSee : 0));
		}
	}

	public unsafe bool bOnlyOwnerSee
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOnlyOwnerSee) & __PropertyMask_bOnlyOwnerSee) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOnlyOwnerSee) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOnlyOwnerSee) & ~__PropertyMask_bOnlyOwnerSee) | (value ? __PropertyMask_bOnlyOwnerSee : 0));
		}
	}

	public unsafe bool bTreatAsBackgroundForOcclusion
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTreatAsBackgroundForOcclusion) & __PropertyMask_bTreatAsBackgroundForOcclusion) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTreatAsBackgroundForOcclusion) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTreatAsBackgroundForOcclusion) & ~__PropertyMask_bTreatAsBackgroundForOcclusion) | (value ? __PropertyMask_bTreatAsBackgroundForOcclusion : 0));
		}
	}

	public unsafe bool bUseAsOccluder
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseAsOccluder) & __PropertyMask_bUseAsOccluder) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseAsOccluder) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseAsOccluder) & ~__PropertyMask_bUseAsOccluder) | (value ? __PropertyMask_bUseAsOccluder : 0));
		}
	}

	public unsafe bool bSelectable
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSelectable) & __PropertyMask_bSelectable) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSelectable) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSelectable) & ~__PropertyMask_bSelectable) | (value ? __PropertyMask_bSelectable : 0));
		}
	}

	public unsafe bool bForceMipStreaming
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceMipStreaming) & __PropertyMask_bForceMipStreaming) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceMipStreaming) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceMipStreaming) & ~__PropertyMask_bForceMipStreaming) | (value ? __PropertyMask_bForceMipStreaming : 0));
		}
	}

	public unsafe bool bHasPerInstanceHitProxies
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasPerInstanceHitProxies) & __PropertyMask_bHasPerInstanceHitProxies) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasPerInstanceHitProxies) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasPerInstanceHitProxies) & ~__PropertyMask_bHasPerInstanceHitProxies) | (value ? __PropertyMask_bHasPerInstanceHitProxies : 0));
		}
	}

	public unsafe bool CastShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_CastShadow) & __PropertyMask_CastShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_CastShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_CastShadow) & ~__PropertyMask_CastShadow) | (value ? __PropertyMask_CastShadow : 0));
		}
	}

	public unsafe bool ForceCastShadowInRayTracing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ForceCastShadowInRayTracing) & __PropertyMask_ForceCastShadowInRayTracing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ForceCastShadowInRayTracing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ForceCastShadowInRayTracing) & ~__PropertyMask_ForceCastShadowInRayTracing) | (value ? __PropertyMask_ForceCastShadowInRayTracing : 0));
		}
	}

	public unsafe bool CastRasterShadowInRayTracing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_CastRasterShadowInRayTracing) & __PropertyMask_CastRasterShadowInRayTracing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_CastRasterShadowInRayTracing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_CastRasterShadowInRayTracing) & ~__PropertyMask_CastRasterShadowInRayTracing) | (value ? __PropertyMask_CastRasterShadowInRayTracing : 0));
		}
	}

	public unsafe bool MobileCastShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_MobileCastShadow) & __PropertyMask_MobileCastShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_MobileCastShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_MobileCastShadow) & ~__PropertyMask_MobileCastShadow) | (value ? __PropertyMask_MobileCastShadow : 0));
		}
	}

	public unsafe bool IsSpecialForLocalLightShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_IsSpecialForLocalLightShadow) & __PropertyMask_IsSpecialForLocalLightShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_IsSpecialForLocalLightShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_IsSpecialForLocalLightShadow) & ~__PropertyMask_IsSpecialForLocalLightShadow) | (value ? __PropertyMask_IsSpecialForLocalLightShadow : 0));
		}
	}

	public unsafe bool IsUIScenePrimitive
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_IsUIScenePrimitive) & __PropertyMask_IsUIScenePrimitive) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_IsUIScenePrimitive) = (byte)((*(byte*)(NativePtr + __PropertyOffset_IsUIScenePrimitive) & ~__PropertyMask_IsUIScenePrimitive) | (value ? __PropertyMask_IsUIScenePrimitive : 0));
		}
	}

	public unsafe bool IsHiddenInUiSceneState
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_IsHiddenInUiSceneState) & __PropertyMask_IsHiddenInUiSceneState) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_IsHiddenInUiSceneState) = (byte)((*(byte*)(NativePtr + __PropertyOffset_IsHiddenInUiSceneState) & ~__PropertyMask_IsHiddenInUiSceneState) | (value ? __PropertyMask_IsHiddenInUiSceneState : 0));
		}
	}

	public unsafe bool bSceneDissolveActive
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSceneDissolveActive) & __PropertyMask_bSceneDissolveActive) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSceneDissolveActive) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSceneDissolveActive) & ~__PropertyMask_bSceneDissolveActive) | (value ? __PropertyMask_bSceneDissolveActive : 0));
		}
	}

	public unsafe bool bSceneColorClearActive
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSceneColorClearActive) & __PropertyMask_bSceneColorClearActive) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSceneColorClearActive) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSceneColorClearActive) & ~__PropertyMask_bSceneColorClearActive) | (value ? __PropertyMask_bSceneColorClearActive : 0));
		}
	}

	public unsafe bool bIsLGUIBeforeUpScale
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsLGUIBeforeUpScale) & __PropertyMask_bIsLGUIBeforeUpScale) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsLGUIBeforeUpScale) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsLGUIBeforeUpScale) & ~__PropertyMask_bIsLGUIBeforeUpScale) | (value ? __PropertyMask_bIsLGUIBeforeUpScale : 0));
		}
	}

	public unsafe bool bIsLGUIAfterBlur
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsLGUIAfterBlur) & __PropertyMask_bIsLGUIAfterBlur) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsLGUIAfterBlur) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsLGUIAfterBlur) & ~__PropertyMask_bIsLGUIAfterBlur) | (value ? __PropertyMask_bIsLGUIAfterBlur : 0));
		}
	}

	public unsafe bool bIsLGUIBeforeBloom
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsLGUIBeforeBloom) & __PropertyMask_bIsLGUIBeforeBloom) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsLGUIBeforeBloom) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsLGUIBeforeBloom) & ~__PropertyMask_bIsLGUIBeforeBloom) | (value ? __PropertyMask_bIsLGUIBeforeBloom : 0));
		}
	}

	public unsafe bool bIsLGUIRenderAsMask
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsLGUIRenderAsMask) & __PropertyMask_bIsLGUIRenderAsMask) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsLGUIRenderAsMask) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsLGUIRenderAsMask) & ~__PropertyMask_bIsLGUIRenderAsMask) | (value ? __PropertyMask_bIsLGUIRenderAsMask : 0));
		}
	}

	public unsafe bool bIsLGUIReadMask
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsLGUIReadMask) & __PropertyMask_bIsLGUIReadMask) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsLGUIReadMask) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsLGUIReadMask) & ~__PropertyMask_bIsLGUIReadMask) | (value ? __PropertyMask_bIsLGUIReadMask : 0));
		}
	}

	public unsafe bool bForbidCastToonShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForbidCastToonShadow) & __PropertyMask_bForbidCastToonShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForbidCastToonShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForbidCastToonShadow) & ~__PropertyMask_bForbidCastToonShadow) | (value ? __PropertyMask_bForbidCastToonShadow : 0));
		}
	}

	public unsafe bool bCastShadowWhenInCaveOrIndoor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastShadowWhenInCaveOrIndoor) & __PropertyMask_bCastShadowWhenInCaveOrIndoor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastShadowWhenInCaveOrIndoor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastShadowWhenInCaveOrIndoor) & ~__PropertyMask_bCastShadowWhenInCaveOrIndoor) | (value ? __PropertyMask_bCastShadowWhenInCaveOrIndoor : 0));
		}
	}

	public unsafe bool bCastShadowInShadowCullVolume
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastShadowInShadowCullVolume) & __PropertyMask_bCastShadowInShadowCullVolume) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastShadowInShadowCullVolume) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastShadowInShadowCullVolume) & ~__PropertyMask_bCastShadowInShadowCullVolume) | (value ? __PropertyMask_bCastShadowInShadowCullVolume : 0));
		}
	}

	public unsafe bool bRenderKuroTrail
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderKuroTrail) & __PropertyMask_bRenderKuroTrail) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderKuroTrail) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderKuroTrail) & ~__PropertyMask_bRenderKuroTrail) | (value ? __PropertyMask_bRenderKuroTrail : 0));
		}
	}

	public unsafe bool bRenderHLOD
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderHLOD) & __PropertyMask_bRenderHLOD) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderHLOD) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderHLOD) & ~__PropertyMask_bRenderHLOD) | (value ? __PropertyMask_bRenderHLOD : 0));
		}
	}

	public unsafe bool bOverride_RenderInBurst
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverride_RenderInBurst) & __PropertyMask_bOverride_RenderInBurst) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverride_RenderInBurst) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverride_RenderInBurst) & ~__PropertyMask_bOverride_RenderInBurst) | (value ? __PropertyMask_bOverride_RenderInBurst : 0));
		}
	}

	public unsafe bool bRenderInBurst
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderInBurst) & __PropertyMask_bRenderInBurst) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderInBurst) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderInBurst) & ~__PropertyMask_bRenderInBurst) | (value ? __PropertyMask_bRenderInBurst : 0));
		}
	}

	public unsafe bool bNoVelocity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNoVelocity) & __PropertyMask_bNoVelocity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNoVelocity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNoVelocity) & ~__PropertyMask_bNoVelocity) | (value ? __PropertyMask_bNoVelocity : 0));
		}
	}

	public unsafe bool bAffectDynamicIndirectLighting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAffectDynamicIndirectLighting) & __PropertyMask_bAffectDynamicIndirectLighting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAffectDynamicIndirectLighting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAffectDynamicIndirectLighting) & ~__PropertyMask_bAffectDynamicIndirectLighting) | (value ? __PropertyMask_bAffectDynamicIndirectLighting : 0));
		}
	}

	public unsafe bool bAffectDistanceFieldLighting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAffectDistanceFieldLighting) & __PropertyMask_bAffectDistanceFieldLighting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAffectDistanceFieldLighting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAffectDistanceFieldLighting) & ~__PropertyMask_bAffectDistanceFieldLighting) | (value ? __PropertyMask_bAffectDistanceFieldLighting : 0));
		}
	}

	public unsafe bool bCastDynamicShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastDynamicShadow) & __PropertyMask_bCastDynamicShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastDynamicShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastDynamicShadow) & ~__PropertyMask_bCastDynamicShadow) | (value ? __PropertyMask_bCastDynamicShadow : 0));
		}
	}

	public unsafe bool bForceCastRaytracingShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceCastRaytracingShadow) & __PropertyMask_bForceCastRaytracingShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceCastRaytracingShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceCastRaytracingShadow) & ~__PropertyMask_bForceCastRaytracingShadow) | (value ? __PropertyMask_bForceCastRaytracingShadow : 0));
		}
	}

	public unsafe bool bCastStaticShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastStaticShadow) & __PropertyMask_bCastStaticShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastStaticShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastStaticShadow) & ~__PropertyMask_bCastStaticShadow) | (value ? __PropertyMask_bCastStaticShadow : 0));
		}
	}

	public unsafe bool bCastVolumetricTranslucentShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastVolumetricTranslucentShadow) & __PropertyMask_bCastVolumetricTranslucentShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastVolumetricTranslucentShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastVolumetricTranslucentShadow) & ~__PropertyMask_bCastVolumetricTranslucentShadow) | (value ? __PropertyMask_bCastVolumetricTranslucentShadow : 0));
		}
	}

	public unsafe bool bCastContactShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastContactShadow) & __PropertyMask_bCastContactShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastContactShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastContactShadow) & ~__PropertyMask_bCastContactShadow) | (value ? __PropertyMask_bCastContactShadow : 0));
		}
	}

	public unsafe bool bSelfShadowOnly
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSelfShadowOnly) & __PropertyMask_bSelfShadowOnly) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSelfShadowOnly) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSelfShadowOnly) & ~__PropertyMask_bSelfShadowOnly) | (value ? __PropertyMask_bSelfShadowOnly : 0));
		}
	}

	public unsafe bool bCastFarShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastFarShadow) & __PropertyMask_bCastFarShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastFarShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastFarShadow) & ~__PropertyMask_bCastFarShadow) | (value ? __PropertyMask_bCastFarShadow : 0));
		}
	}

	public unsafe bool bCastFarShadowOnMobile
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastFarShadowOnMobile) & __PropertyMask_bCastFarShadowOnMobile) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastFarShadowOnMobile) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastFarShadowOnMobile) & ~__PropertyMask_bCastFarShadowOnMobile) | (value ? __PropertyMask_bCastFarShadowOnMobile : 0));
		}
	}

	public unsafe bool bCastInsetShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastInsetShadow) & __PropertyMask_bCastInsetShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastInsetShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastInsetShadow) & ~__PropertyMask_bCastInsetShadow) | (value ? __PropertyMask_bCastInsetShadow : 0));
		}
	}

	public unsafe bool bCastCinematicShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastCinematicShadow) & __PropertyMask_bCastCinematicShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastCinematicShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastCinematicShadow) & ~__PropertyMask_bCastCinematicShadow) | (value ? __PropertyMask_bCastCinematicShadow : 0));
		}
	}

	public unsafe bool bCastHiddenShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastHiddenShadow) & __PropertyMask_bCastHiddenShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastHiddenShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastHiddenShadow) & ~__PropertyMask_bCastHiddenShadow) | (value ? __PropertyMask_bCastHiddenShadow : 0));
		}
	}

	public unsafe bool bCastShadowAsTwoSided
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastShadowAsTwoSided) & __PropertyMask_bCastShadowAsTwoSided) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastShadowAsTwoSided) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastShadowAsTwoSided) & ~__PropertyMask_bCastShadowAsTwoSided) | (value ? __PropertyMask_bCastShadowAsTwoSided : 0));
		}
	}

	public unsafe bool bLightAsIfStatic_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLightAsIfStatic_DEPRECATED) & __PropertyMask_bLightAsIfStatic_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLightAsIfStatic_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLightAsIfStatic_DEPRECATED) & ~__PropertyMask_bLightAsIfStatic_DEPRECATED) | (value ? __PropertyMask_bLightAsIfStatic_DEPRECATED : 0));
		}
	}

	public unsafe bool bLightAttachmentsAsGroup
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLightAttachmentsAsGroup) & __PropertyMask_bLightAttachmentsAsGroup) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLightAttachmentsAsGroup) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLightAttachmentsAsGroup) & ~__PropertyMask_bLightAttachmentsAsGroup) | (value ? __PropertyMask_bLightAttachmentsAsGroup : 0));
		}
	}

	public unsafe bool bExcludeFromLightAttachmentGroup
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bExcludeFromLightAttachmentGroup) & __PropertyMask_bExcludeFromLightAttachmentGroup) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bExcludeFromLightAttachmentGroup) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bExcludeFromLightAttachmentGroup) & ~__PropertyMask_bExcludeFromLightAttachmentGroup) | (value ? __PropertyMask_bExcludeFromLightAttachmentGroup : 0));
		}
	}

	public unsafe bool bReceiveMobileCSMShadows
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReceiveMobileCSMShadows) & __PropertyMask_bReceiveMobileCSMShadows) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReceiveMobileCSMShadows) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReceiveMobileCSMShadows) & ~__PropertyMask_bReceiveMobileCSMShadows) | (value ? __PropertyMask_bReceiveMobileCSMShadows : 0));
		}
	}

	public unsafe bool bSingleSampleShadowFromStationaryLights
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSingleSampleShadowFromStationaryLights) & __PropertyMask_bSingleSampleShadowFromStationaryLights) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSingleSampleShadowFromStationaryLights) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSingleSampleShadowFromStationaryLights) & ~__PropertyMask_bSingleSampleShadowFromStationaryLights) | (value ? __PropertyMask_bSingleSampleShadowFromStationaryLights : 0));
		}
	}

	public unsafe bool bIgnoreRadialImpulse
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreRadialImpulse) & __PropertyMask_bIgnoreRadialImpulse) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreRadialImpulse) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreRadialImpulse) & ~__PropertyMask_bIgnoreRadialImpulse) | (value ? __PropertyMask_bIgnoreRadialImpulse : 0));
		}
	}

	public unsafe bool bIgnoreRadialForce
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreRadialForce) & __PropertyMask_bIgnoreRadialForce) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreRadialForce) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreRadialForce) & ~__PropertyMask_bIgnoreRadialForce) | (value ? __PropertyMask_bIgnoreRadialForce : 0));
		}
	}

	public unsafe bool bApplyImpulseOnDamage
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bApplyImpulseOnDamage) & __PropertyMask_bApplyImpulseOnDamage) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bApplyImpulseOnDamage) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bApplyImpulseOnDamage) & ~__PropertyMask_bApplyImpulseOnDamage) | (value ? __PropertyMask_bApplyImpulseOnDamage : 0));
		}
	}

	public unsafe bool bReplicatePhysicsToAutonomousProxy
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReplicatePhysicsToAutonomousProxy) & __PropertyMask_bReplicatePhysicsToAutonomousProxy) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReplicatePhysicsToAutonomousProxy) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReplicatePhysicsToAutonomousProxy) & ~__PropertyMask_bReplicatePhysicsToAutonomousProxy) | (value ? __PropertyMask_bReplicatePhysicsToAutonomousProxy : 0));
		}
	}

	public unsafe bool bFillCollisionUnderneathForNavmesh
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFillCollisionUnderneathForNavmesh) & __PropertyMask_bFillCollisionUnderneathForNavmesh) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFillCollisionUnderneathForNavmesh) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFillCollisionUnderneathForNavmesh) & ~__PropertyMask_bFillCollisionUnderneathForNavmesh) | (value ? __PropertyMask_bFillCollisionUnderneathForNavmesh : 0));
		}
	}

	public unsafe bool AlwaysLoadOnClient
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_AlwaysLoadOnClient) & __PropertyMask_AlwaysLoadOnClient) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_AlwaysLoadOnClient) = (byte)((*(byte*)(NativePtr + __PropertyOffset_AlwaysLoadOnClient) & ~__PropertyMask_AlwaysLoadOnClient) | (value ? __PropertyMask_AlwaysLoadOnClient : 0));
		}
	}

	public unsafe bool AlwaysLoadOnServer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_AlwaysLoadOnServer) & __PropertyMask_AlwaysLoadOnServer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_AlwaysLoadOnServer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_AlwaysLoadOnServer) & ~__PropertyMask_AlwaysLoadOnServer) | (value ? __PropertyMask_AlwaysLoadOnServer : 0));
		}
	}

	public unsafe bool bUseEditorCompositing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseEditorCompositing) & __PropertyMask_bUseEditorCompositing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseEditorCompositing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseEditorCompositing) & ~__PropertyMask_bUseEditorCompositing) | (value ? __PropertyMask_bUseEditorCompositing : 0));
		}
	}

	public unsafe bool bRenderCustomDepth
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderCustomDepth) & __PropertyMask_bRenderCustomDepth) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderCustomDepth) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderCustomDepth) & ~__PropertyMask_bRenderCustomDepth) | (value ? __PropertyMask_bRenderCustomDepth : 0));
		}
	}

	public unsafe bool bRenderMobileSceneCustomDepth
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderMobileSceneCustomDepth) & __PropertyMask_bRenderMobileSceneCustomDepth) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderMobileSceneCustomDepth) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderMobileSceneCustomDepth) & ~__PropertyMask_bRenderMobileSceneCustomDepth) | (value ? __PropertyMask_bRenderMobileSceneCustomDepth : 0));
		}
	}

	public unsafe bool bCanCharacterStandOn
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCanCharacterStandOn);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCanCharacterStandOn) = value;
		}
	}

	public FComponentConveyBaseMovementSignature OnConveyBase
	{
		get
		{
			FastCheckIsValid();
			return _OnConveyBase ?? (_OnConveyBase = new FComponentConveyBaseMovementSignature(NativePtr + __PropertyOffset_OnConveyBase, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnConveyBase, value?.NativePtr ?? 0);
		}
	}

	public unsafe TEnumAsByte<ECanBeCharacterBase> CanCharacterStepUpOn
	{
		get
		{
			return *(TEnumAsByte<ECanBeCharacterBase>*)(NativePtr + __PropertyOffset_CanCharacterStepUpOn);
		}
		set
		{
			*(TEnumAsByte<ECanBeCharacterBase>*)(NativePtr + __PropertyOffset_CanCharacterStepUpOn) = value;
		}
	}

	public unsafe int ToonCustomStencilValue
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ToonCustomStencilValue);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ToonCustomStencilValue) = value;
		}
	}

	public unsafe int CustomDepthStencilValue
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CustomDepthStencilValue);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CustomDepthStencilValue) = value;
		}
	}

	public unsafe int MobileSceneCustomDepthStencilValue
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MobileSceneCustomDepthStencilValue);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MobileSceneCustomDepthStencilValue) = value;
		}
	}

	public unsafe float ExposeToCinematicsCustomLightYaw
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExposeToCinematicsCustomLightYaw);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExposeToCinematicsCustomLightYaw) = value;
		}
	}

	public unsafe float ExposeToCinematicsCustomLightFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExposeToCinematicsCustomLightFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExposeToCinematicsCustomLightFactor) = value;
		}
	}

	public unsafe int TranslucencySortPriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TranslucencySortPriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TranslucencySortPriority) = value;
		}
	}

	public unsafe int VisibilityId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_VisibilityId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_VisibilityId) = value;
		}
	}

	public unsafe sbyte VirtualTextureLodBias
	{
		get
		{
			return *(sbyte*)(NativePtr + __PropertyOffset_VirtualTextureLodBias);
		}
		set
		{
			*(sbyte*)(NativePtr + __PropertyOffset_VirtualTextureLodBias) = value;
		}
	}

	public unsafe sbyte VirtualTextureCullMips
	{
		get
		{
			return *(sbyte*)(NativePtr + __PropertyOffset_VirtualTextureCullMips);
		}
		set
		{
			*(sbyte*)(NativePtr + __PropertyOffset_VirtualTextureCullMips) = value;
		}
	}

	public unsafe sbyte VirtualTextureMinCoverage
	{
		get
		{
			return *(sbyte*)(NativePtr + __PropertyOffset_VirtualTextureMinCoverage);
		}
		set
		{
			*(sbyte*)(NativePtr + __PropertyOffset_VirtualTextureMinCoverage) = value;
		}
	}

	public unsafe float LpvBiasMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LpvBiasMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LpvBiasMultiplier) = value;
		}
	}

	public unsafe float BoundsScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BoundsScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BoundsScale) = value;
		}
	}

	public unsafe bool bBindlessPrimitive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bBindlessPrimitive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bBindlessPrimitive) = value;
		}
	}

	public TArray<AActor> MoveIgnoreActors
	{
		get
		{
			FastCheckIsValid();
			return _MoveIgnoreActors ?? (_MoveIgnoreActors = new TArray<AActor>(NativePtr + __PropertyOffset_MoveIgnoreActors, this));
		}
		set
		{
			MoveIgnoreActors.CopyAssign(value);
		}
	}

	public TArray<UPrimitiveComponent> MoveIgnoreComponents
	{
		get
		{
			FastCheckIsValid();
			return _MoveIgnoreComponents ?? (_MoveIgnoreComponents = new TArray<UPrimitiveComponent>(NativePtr + __PropertyOffset_MoveIgnoreComponents, this));
		}
		set
		{
			MoveIgnoreComponents.CopyAssign(value);
		}
	}

	public FBodyInstance BodyInstance
	{
		get
		{
			FastCheckIsValid();
			return _BodyInstance ?? (_BodyInstance = new FBodyInstance(NativePtr + __PropertyOffset_BodyInstance, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FBodyInstance.StaticStruct(), NativePtr + __PropertyOffset_BodyInstance, value.NativePtr);
		}
	}

	public FComponentHitSignature OnComponentHit
	{
		get
		{
			FastCheckIsValid();
			return _OnComponentHit ?? (_OnComponentHit = new FComponentHitSignature(NativePtr + __PropertyOffset_OnComponentHit, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnComponentHit, value?.NativePtr ?? 0);
		}
	}

	public FComponentBeginOverlapSignature OnComponentBeginOverlap
	{
		get
		{
			FastCheckIsValid();
			return _OnComponentBeginOverlap ?? (_OnComponentBeginOverlap = new FComponentBeginOverlapSignature(NativePtr + __PropertyOffset_OnComponentBeginOverlap, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnComponentBeginOverlap, value?.NativePtr ?? 0);
		}
	}

	public FComponentBeginOverlapBlockSignature OnComponentBeginOverlapBlock
	{
		get
		{
			FastCheckIsValid();
			return _OnComponentBeginOverlapBlock ?? (_OnComponentBeginOverlapBlock = new FComponentBeginOverlapBlockSignature(NativePtr + __PropertyOffset_OnComponentBeginOverlapBlock, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnComponentBeginOverlapBlock, value?.NativePtr ?? 0);
		}
	}

	public FComponentBeginOverlapSignatureNoGcAlloc OnComponentBeginOverlapNoGcAlloc
	{
		get
		{
			FastCheckIsValid();
			return _OnComponentBeginOverlapNoGcAlloc ?? (_OnComponentBeginOverlapNoGcAlloc = new FComponentBeginOverlapSignatureNoGcAlloc(NativePtr + __PropertyOffset_OnComponentBeginOverlapNoGcAlloc, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnComponentBeginOverlapNoGcAlloc, value?.NativePtr ?? 0);
		}
	}

	public FComponentEndOverlapSignature OnComponentEndOverlap
	{
		get
		{
			FastCheckIsValid();
			return _OnComponentEndOverlap ?? (_OnComponentEndOverlap = new FComponentEndOverlapSignature(NativePtr + __PropertyOffset_OnComponentEndOverlap, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnComponentEndOverlap, value?.NativePtr ?? 0);
		}
	}

	public FComponentWakeSignature OnComponentWake
	{
		get
		{
			FastCheckIsValid();
			return _OnComponentWake ?? (_OnComponentWake = new FComponentWakeSignature(NativePtr + __PropertyOffset_OnComponentWake, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnComponentWake, value?.NativePtr ?? 0);
		}
	}

	public FComponentSleepSignature OnComponentSleep
	{
		get
		{
			FastCheckIsValid();
			return _OnComponentSleep ?? (_OnComponentSleep = new FComponentSleepSignature(NativePtr + __PropertyOffset_OnComponentSleep, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnComponentSleep, value?.NativePtr ?? 0);
		}
	}

	public FComponentBeginCursorOverSignature OnBeginCursorOver
	{
		get
		{
			FastCheckIsValid();
			return _OnBeginCursorOver ?? (_OnBeginCursorOver = new FComponentBeginCursorOverSignature(NativePtr + __PropertyOffset_OnBeginCursorOver, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnBeginCursorOver, value?.NativePtr ?? 0);
		}
	}

	public FComponentEndCursorOverSignature OnEndCursorOver
	{
		get
		{
			FastCheckIsValid();
			return _OnEndCursorOver ?? (_OnEndCursorOver = new FComponentEndCursorOverSignature(NativePtr + __PropertyOffset_OnEndCursorOver, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnEndCursorOver, value?.NativePtr ?? 0);
		}
	}

	public FComponentOnClickedSignature OnClicked
	{
		get
		{
			FastCheckIsValid();
			return _OnClicked ?? (_OnClicked = new FComponentOnClickedSignature(NativePtr + __PropertyOffset_OnClicked, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnClicked, value?.NativePtr ?? 0);
		}
	}

	public FComponentOnReleasedSignature OnReleased
	{
		get
		{
			FastCheckIsValid();
			return _OnReleased ?? (_OnReleased = new FComponentOnReleasedSignature(NativePtr + __PropertyOffset_OnReleased, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnReleased, value?.NativePtr ?? 0);
		}
	}

	public FComponentOnInputTouchBeginSignature OnInputTouchBegin
	{
		get
		{
			FastCheckIsValid();
			return _OnInputTouchBegin ?? (_OnInputTouchBegin = new FComponentOnInputTouchBeginSignature(NativePtr + __PropertyOffset_OnInputTouchBegin, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnInputTouchBegin, value?.NativePtr ?? 0);
		}
	}

	public FComponentOnInputTouchEndSignature OnInputTouchEnd
	{
		get
		{
			FastCheckIsValid();
			return _OnInputTouchEnd ?? (_OnInputTouchEnd = new FComponentOnInputTouchEndSignature(NativePtr + __PropertyOffset_OnInputTouchEnd, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnInputTouchEnd, value?.NativePtr ?? 0);
		}
	}

	public FComponentBeginTouchOverSignature OnInputTouchEnter
	{
		get
		{
			FastCheckIsValid();
			return _OnInputTouchEnter ?? (_OnInputTouchEnter = new FComponentBeginTouchOverSignature(NativePtr + __PropertyOffset_OnInputTouchEnter, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnInputTouchEnter, value?.NativePtr ?? 0);
		}
	}

	public FComponentEndTouchOverSignature OnInputTouchLeave
	{
		get
		{
			FastCheckIsValid();
			return _OnInputTouchLeave ?? (_OnInputTouchLeave = new FComponentEndTouchOverSignature(NativePtr + __PropertyOffset_OnInputTouchLeave, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnInputTouchLeave, value?.NativePtr ?? 0);
		}
	}

	public unsafe UPrimitiveComponent? LODParentPrimitive
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrimitiveComponent>((void**)(NativePtr + __PropertyOffset_LODParentPrimitive));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LODParentPrimitive), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public bool WasRecentlyRendered(float Tolerance = 0.2f)
	{
		return __WasRecentlyRendered_Internal(NativePtr, Tolerance);
	}

	public void WakeRigidBody(FName BoneName = default(FName))
	{
		__WakeRigidBody_Internal(NativePtr, BoneName);
	}

	public void WakeAllRigidBodies()
	{
		__WakeAllRigidBodies_Internal(NativePtr);
	}

	public void SetVolumeCullingActorFlag(bool NewValue)
	{
		__SetVolumeCullingActorFlag_Internal(NativePtr, NewValue);
	}

	public void SetUseOutlineStencilTestSectionMask(bool UseSectionMask, TArray<int>? SectionMasks)
	{
		__SetUseOutlineStencilTestSectionMask_Internal(NativePtr, UseSectionMask, (SectionMasks ?? new TArray<int>()).NativePtr);
	}

	public void SetUseOutlineStencilTest(bool bValue)
	{
		__SetUseOutlineStencilTest_Internal(NativePtr, bValue);
	}

	public void SetUseMeshBlend(bool bValue)
	{
		__SetUseMeshBlend_Internal(NativePtr, bValue);
	}

	public void SetUseKuroOpacity(bool bValue)
	{
		__SetUseKuroOpacity_Internal(NativePtr, bValue);
	}

	public void SetUseEnableBattleSectionMask(bool UseSectionMask, TArray<int>? SectionMasks)
	{
		__SetUseEnableBattleSectionMask_Internal(NativePtr, UseSectionMask, (SectionMasks ?? new TArray<int>()).NativePtr);
	}

	public void SetUseEnableBattleMaskSectionMask(bool UseSectionMask, TArray<int>? SectionMasks)
	{
		__SetUseEnableBattleMaskSectionMask_Internal(NativePtr, UseSectionMask, (SectionMasks ?? new TArray<int>()).NativePtr);
	}

	public void SetUseEnableBattleMask(bool bValue)
	{
		__SetUseEnableBattleMask_Internal(NativePtr, bValue);
	}

	public void SetUseEnableBattle(bool bValue)
	{
		__SetUseEnableBattle_Internal(NativePtr, bValue);
	}

	public void SetUseCustomWPO(bool bValue)
	{
		__SetUseCustomWPO_Internal(NativePtr, bValue);
	}

	public void SetUseCustomAlphaTestSectionMask(bool UseSectionMask, TArray<int>? SectionMasks)
	{
		__SetUseCustomAlphaTestSectionMask_Internal(NativePtr, UseSectionMask, (SectionMasks ?? new TArray<int>()).NativePtr);
	}

	public void SetUseCustomAlphaTest(bool bValue)
	{
		__SetUseCustomAlphaTest_Internal(NativePtr, bValue);
	}

	public void SetUseCCD(bool InUseCCD, FName BoneName = default(FName))
	{
		__SetUseCCD_Internal(NativePtr, InUseCCD, BoneName);
	}

	public void SetTranslucentSortPriority(int NewTranslucentSortPriority)
	{
		__SetTranslucentSortPriority_Internal(NativePtr, NewTranslucentSortPriority);
	}

	public void SetToonLightingChannels(bool bChannel0, bool bChannel1, bool bChannel2)
	{
		__SetToonLightingChannels_Internal(NativePtr, bChannel0, bChannel1, bChannel2);
	}

	public void SetToonCustomStencilValue(int Value)
	{
		__SetToonCustomStencilValue_Internal(NativePtr, Value);
	}

	public void SetSingleSampleShadowFromStationaryLights(bool bNewSingleSampleShadowFromStationaryLights)
	{
		__SetSingleSampleShadowFromStationaryLights_Internal(NativePtr, bNewSingleSampleShadowFromStationaryLights);
	}

	public void SetSimulatePhysics(bool bSimulate)
	{
		__SetSimulatePhysics_Internal(NativePtr, bSimulate);
	}

	public void SetSceneDissolveActive(bool bNewActive)
	{
		__SetSceneDissolveActive_Internal(NativePtr, bNewActive);
	}

	public void SetSceneColorClearActive(bool bNewActive)
	{
		__SetSceneColorClearActive_Internal(NativePtr, bNewActive);
	}

	public void SetRenderMobileSceneCustomDepth(bool bValue)
	{
		__SetRenderMobileSceneCustomDepth_Internal(NativePtr, bValue);
	}

	public void SetRenderKuroTrail(bool bValue)
	{
		__SetRenderKuroTrail_Internal(NativePtr, bValue);
	}

	public void SetRenderInMainPass(bool bValue)
	{
		__SetRenderInMainPass_Internal(NativePtr, bValue);
	}

	public void SetRenderInDataDistortionPass(bool bValue)
	{
		__SetRenderInDataDistortionPass_Internal(NativePtr, bValue);
	}

	public void SetRenderInBurst(bool bInRenderInBurst)
	{
		__SetRenderInBurst_Internal(NativePtr, bInRenderInBurst);
	}

	public void SetRenderCustomDepth(bool bValue)
	{
		__SetRenderCustomDepth_Internal(NativePtr, bValue);
	}

	public void SetReceivesDecals(bool bNewReceivesDecals)
	{
		__SetReceivesDecals_Internal(NativePtr, bNewReceivesDecals);
	}

	public void SetPlanarReflectionRenderOffset(bool bEnable, FVector InOffsetWS)
	{
		__SetPlanarReflectionRenderOffset_Internal(NativePtr, bEnable, InOffsetWS);
	}

	public void SetPhysMaterialOverride(UPhysicalMaterial? NewPhysMaterial)
	{
		__SetPhysMaterialOverride_Internal(NativePtr, NewPhysMaterial?.NativePtr ?? IntPtr.Zero);
	}

	public void SetPhysicsMaxAngularVelocityInRadians(float NewMaxAngVel, bool bAddToCurrent = false, FName BoneName = default(FName))
	{
		__SetPhysicsMaxAngularVelocityInRadians_Internal(NativePtr, NewMaxAngVel, bAddToCurrent, BoneName);
	}

	public void SetPhysicsMaxAngularVelocityInDegrees(float NewMaxAngVel, bool bAddToCurrent = false, FName BoneName = default(FName))
	{
		__SetPhysicsMaxAngularVelocityInDegrees_Internal(NativePtr, NewMaxAngVel, bAddToCurrent, BoneName);
	}

	public void SetPhysicsMaxAngularVelocity(float NewMaxAngVel, bool bAddToCurrent = false, FName BoneName = default(FName))
	{
		__SetPhysicsMaxAngularVelocity_Internal(NativePtr, NewMaxAngVel, bAddToCurrent, BoneName);
	}

	public void SetPhysicsLinearVelocity(FVector NewVel, bool bAddToCurrent = false, FName BoneName = default(FName))
	{
		__SetPhysicsLinearVelocity_Internal(NativePtr, NewVel, bAddToCurrent, BoneName);
	}

	public void SetPhysicsAngularVelocityInRadians(FVector NewAngVel, bool bAddToCurrent = false, FName BoneName = default(FName))
	{
		__SetPhysicsAngularVelocityInRadians_Internal(NativePtr, NewAngVel, bAddToCurrent, BoneName);
	}

	public void SetPhysicsAngularVelocityInDegrees(FVector NewAngVel, bool bAddToCurrent = false, FName BoneName = default(FName))
	{
		__SetPhysicsAngularVelocityInDegrees_Internal(NativePtr, NewAngVel, bAddToCurrent, BoneName);
	}

	public void SetPhysicsAngularVelocity(FVector NewAngVel, bool bAddToCurrent = false, FName BoneName = default(FName))
	{
		__SetPhysicsAngularVelocity_Internal(NativePtr, NewAngVel, bAddToCurrent, BoneName);
	}

	public void SetOwnerNoSee(bool bNewOwnerNoSee)
	{
		__SetOwnerNoSee_Internal(NativePtr, bNewOwnerNoSee);
	}

	public void SetOnlyVisibleInSceneCapture(bool bValue)
	{
		__SetOnlyVisibleInSceneCapture_Internal(NativePtr, bValue);
	}

	public void SetOnlyOwnerSee(bool bNewOnlyOwnerSee)
	{
		__SetOnlyOwnerSee_Internal(NativePtr, bNewOnlyOwnerSee);
	}

	public void SetNoVelocity(bool bInNoVelocity)
	{
		__SetNoVelocity_Internal(NativePtr, bInNoVelocity);
	}

	public void SetNotifyRigidBodyCollision(bool bNewNotifyRigidBodyCollision)
	{
		__SetNotifyRigidBodyCollision_Internal(NativePtr, bNewNotifyRigidBodyCollision);
	}

	public void SetMobileSceneCustomDepthStencilValue(int Value)
	{
		__SetMobileSceneCustomDepthStencilValue_Internal(NativePtr, Value);
	}

	public void SetMeshShadingRate(EMaterialShadingRate InMeshShadingRate)
	{
		__SetMeshShadingRate_Internal(NativePtr, InMeshShadingRate);
	}

	public void SetMeshBlendID(byte Value)
	{
		__SetMeshBlendID_Internal(NativePtr, Value);
	}

	public void SetMaterialByName(FName MaterialSlotName, UMaterialInterface? Material)
	{
		__SetMaterialByName_Internal(NativePtr, MaterialSlotName, Material?.NativePtr ?? IntPtr.Zero);
	}

	public void SetMaterial(int ElementIndex, UMaterialInterface? Material)
	{
		__SetMaterial_Internal(NativePtr, ElementIndex, Material?.NativePtr ?? IntPtr.Zero);
	}

	public void SetMassScale(FName BoneName = default(FName), float InMassScale = 1f)
	{
		__SetMassScale_Internal(NativePtr, BoneName, InMassScale);
	}

	public void SetMassOverrideInKg(FName BoneName = default(FName), float MassInKg = 1f, bool bOverrideMass = true)
	{
		__SetMassOverrideInKg_Internal(NativePtr, BoneName, MassInKg, bOverrideMass);
	}

	public void SetLinearDamping(float InDamping)
	{
		__SetLinearDamping_Internal(NativePtr, InDamping);
	}

	public void SetLightingChannels(bool bChannel0, bool bChannel1, bool bChannel2)
	{
		__SetLightingChannels_Internal(NativePtr, bChannel0, bChannel1, bChannel2);
	}

	public void SetLightAttachmentsAsGroup(bool bInLightAttachmentsAsGroup)
	{
		__SetLightAttachmentsAsGroup_Internal(NativePtr, bInLightAttachmentsAsGroup);
	}

	public void SetLGUISortPriority(int NewTranslucentSortPriority)
	{
		__SetLGUISortPriority_Internal(NativePtr, NewTranslucentSortPriority);
	}

	public void SetLGUIRenderAsMask(bool IsRenderAsMask)
	{
		__SetLGUIRenderAsMask_Internal(NativePtr, IsRenderAsMask);
	}

	public void SetLGUIReadMask(bool IsLGUIReadMask)
	{
		__SetLGUIReadMask_Internal(NativePtr, IsLGUIReadMask);
	}

	public void SetLGUIOverlay(bool IsLGUIOverlayIn)
	{
		__SetLGUIOverlay_Internal(NativePtr, IsLGUIOverlayIn);
	}

	public void SetLGUIBeforeUpScale(bool IsLGUIBeforeUpScale)
	{
		__SetLGUIBeforeUpScale_Internal(NativePtr, IsLGUIBeforeUpScale);
	}

	public void SetLGUIBeforeBloom(bool IsLGUIAfterBlur)
	{
		__SetLGUIBeforeBloom_Internal(NativePtr, IsLGUIAfterBlur);
	}

	public void SetLGUIAfterPP(bool IsLGUIAfterPPIn)
	{
		__SetLGUIAfterPP_Internal(NativePtr, IsLGUIAfterPPIn);
	}

	public void SetLGUIAfterBlur(bool IsLGUIAfterBlur)
	{
		__SetLGUIAfterBlur_Internal(NativePtr, IsLGUIAfterBlur);
	}

	public void SetLGUI(bool IsLGUIIn)
	{
		__SetLGUI_Internal(NativePtr, IsLGUIIn);
	}

	public void SetKuroOpacity(float Value)
	{
		__SetKuroOpacity_Internal(NativePtr, Value);
	}

	public void SetIsUIScenePrimitive(bool bValue)
	{
		__SetIsUIScenePrimitive_Internal(NativePtr, bValue);
	}

	public void SetIsSpecialForLocalLightShadow(bool IsSpecial)
	{
		__SetIsSpecialForLocalLightShadow_Internal(NativePtr, IsSpecial);
	}

	public void SetIsKuroLandscape(bool InIsKuroLandscape)
	{
		__SetIsKuroLandscape_Internal(NativePtr, InIsKuroLandscape);
	}

	public void SetIsHiddenInUiSceneState(bool bValue)
	{
		__SetIsHiddenInUiSceneState_Internal(NativePtr, bValue);
	}

	public void SetIsCastShadowWhenInCaveOrIndoor(bool IsCastShadowWhenInCaveOrIndoor)
	{
		__SetIsCastShadowWhenInCaveOrIndoor_Internal(NativePtr, IsCastShadowWhenInCaveOrIndoor);
	}

	public void SetGenerateOverlapEvents(bool bInGenerateOverlapEvents)
	{
		__SetGenerateOverlapEvents_Internal(NativePtr, bInGenerateOverlapEvents);
	}

	public void SetFOVOverride(float NewFOV)
	{
		__SetFOVOverride_Internal(NativePtr, NewFOV);
	}

	public void SetForceCastShadowInRayTracing(bool NewForceCastShadowInRayTracing)
	{
		__SetForceCastShadowInRayTracing_Internal(NativePtr, NewForceCastShadowInRayTracing);
	}

	public void SetExcludeFromLightAttachmentGroup(bool bInExcludeFromLightAttachmentGroup)
	{
		__SetExcludeFromLightAttachmentGroup_Internal(NativePtr, bInExcludeFromLightAttachmentGroup);
	}

	public void SetEnableGravity(bool bGravityEnabled)
	{
		__SetEnableGravity_Internal(NativePtr, bGravityEnabled);
	}

	public unsafe void SetDefaultCustomPrimitiveDataVector4(int DataIndex, FVector4 Value)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = Value;
		__SetDefaultCustomPrimitiveDataVector4_Internal(NativePtr, DataIndex, in reference);
	}

	public void SetDefaultCustomPrimitiveDataVector3(int DataIndex, FVector Value)
	{
		__SetDefaultCustomPrimitiveDataVector3_Internal(NativePtr, DataIndex, Value);
	}

	public void SetDefaultCustomPrimitiveDataVector2(int DataIndex, FVector2D Value)
	{
		__SetDefaultCustomPrimitiveDataVector2_Internal(NativePtr, DataIndex, Value);
	}

	public void SetDefaultCustomPrimitiveDataFloat(int DataIndex, float Value)
	{
		__SetDefaultCustomPrimitiveDataFloat_Internal(NativePtr, DataIndex, Value);
	}

	public void SetDataDistortionCullRatio(float Value)
	{
		__SetDataDistortionCullRatio_Internal(NativePtr, Value);
	}

	public unsafe void SetCustomPrimitiveDataVector4(int DataIndex, FVector4 Value)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = Value;
		__SetCustomPrimitiveDataVector4_Internal(NativePtr, DataIndex, in reference);
	}

	public void SetCustomPrimitiveDataVector3(int DataIndex, FVector Value)
	{
		__SetCustomPrimitiveDataVector3_Internal(NativePtr, DataIndex, Value);
	}

	public void SetCustomPrimitiveDataVector2(int DataIndex, FVector2D Value)
	{
		__SetCustomPrimitiveDataVector2_Internal(NativePtr, DataIndex, Value);
	}

	public void SetCustomPrimitiveDataFloat(int DataIndex, float Value)
	{
		__SetCustomPrimitiveDataFloat_Internal(NativePtr, DataIndex, Value);
	}

	public void SetCustomDepthStencilValue(int Value)
	{
		__SetCustomDepthStencilValue_Internal(NativePtr, Value);
	}

	public void SetCustomCullFlag(byte NewFlag)
	{
		__SetCustomCullFlag_Internal(NativePtr, NewFlag);
	}

	public void SetCullDistance(float NewCullDistance)
	{
		__SetCullDistance_Internal(NativePtr, NewCullDistance);
	}

	public void SetConstraintMode(EDOFMode ConstraintMode)
	{
		__SetConstraintMode_Internal(NativePtr, ConstraintMode);
	}

	public void SetCollisionResponseToChannels(in FCollisionResponseContainer? NewReponses)
	{
		__SetCollisionResponseToChannels_Internal(NativePtr, (NewReponses ?? new FCollisionResponseContainer()).NativePtr);
	}

	public void SetCollisionResponseToChannel(ECollisionChannel Channel, ECollisionResponse NewResponse)
	{
		__SetCollisionResponseToChannel_Internal(NativePtr, Channel, NewResponse);
	}

	public void SetCollisionResponseToAllChannels(ECollisionResponse NewResponse)
	{
		__SetCollisionResponseToAllChannels_Internal(NativePtr, NewResponse);
	}

	public void SetCollisionProfileName(FName InCollisionProfileName, bool bUpdateOverlaps = true)
	{
		__SetCollisionProfileName_Internal(NativePtr, InCollisionProfileName, bUpdateOverlaps);
	}

	public void SetCollisionObjectType(ECollisionChannel Channel)
	{
		__SetCollisionObjectType_Internal(NativePtr, Channel);
	}

	public void SetCollisionEnabled(ECollisionEnabled NewType)
	{
		__SetCollisionEnabled_Internal(NativePtr, NewType);
	}

	public void SetCenterOfMass(FVector CenterOfMassOffset, FName BoneName = default(FName))
	{
		__SetCenterOfMass_Internal(NativePtr, CenterOfMassOffset, BoneName);
	}

	public void SetCastShadowInShadowCullVolume(bool bNewCastShadowInShadowCullVolume)
	{
		__SetCastShadowInShadowCullVolume_Internal(NativePtr, bNewCastShadowInShadowCullVolume);
	}

	public void SetCastShadow(bool NewCastShadow)
	{
		__SetCastShadow_Internal(NativePtr, NewCastShadow);
	}

	public void SetCastInsetShadow(bool bInCastInsetShadow)
	{
		__SetCastInsetShadow_Internal(NativePtr, bInCastInsetShadow);
	}

	public void SetCastFarShadowOnMobile(bool NewValue)
	{
		__SetCastFarShadowOnMobile_Internal(NativePtr, NewValue);
	}

	public void SetCastFarShadow(bool NewValue)
	{
		__SetCastFarShadow_Internal(NativePtr, NewValue);
	}

	public void SetBoundsScale(float NewBoundsScale = 1f)
	{
		__SetBoundsScale_Internal(NativePtr, NewBoundsScale);
	}

	public void SetAngularDamping(float InDamping)
	{
		__SetAngularDamping_Internal(NativePtr, InDamping);
	}

	public void SetAllUseCCD(bool InUseCCD)
	{
		__SetAllUseCCD_Internal(NativePtr, InUseCCD);
	}

	public void SetAllPhysicsLinearVelocity(FVector NewVel, bool bAddToCurrent = false)
	{
		__SetAllPhysicsLinearVelocity_Internal(NativePtr, NewVel, bAddToCurrent);
	}

	public void SetAllPhysicsAngularVelocityInRadians(in FVector NewAngVel, bool bAddToCurrent = false)
	{
		__SetAllPhysicsAngularVelocityInRadians_Internal(NativePtr, in NewAngVel, bAddToCurrent);
	}

	public void SetAllPhysicsAngularVelocityInDegrees(in FVector NewAngVel, bool bAddToCurrent = false)
	{
		__SetAllPhysicsAngularVelocityInDegrees_Internal(NativePtr, in NewAngVel, bAddToCurrent);
	}

	public void SetAllMassScale(float InMassScale = 1f)
	{
		__SetAllMassScale_Internal(NativePtr, InMassScale);
	}

	public FVector ScaleByMomentOfInertia(FVector InputVector, FName BoneName = default(FName))
	{
		return __ScaleByMomentOfInertia_Internal(NativePtr, InputVector, BoneName);
	}

	public void ResetCustomPrimitiveData()
	{
		__ResetCustomPrimitiveData_Internal(NativePtr);
	}

	public void PutRigidBodyToSleep(FName BoneName = default(FName))
	{
		__PutRigidBodyToSleep_Internal(NativePtr, BoneName);
	}

	public void KuroSetPassiveCollision(bool bPassiveCollision, bool bUpdateOverlaps = true)
	{
		__KuroSetPassiveCollision_Internal(NativePtr, bPassiveCollision, bUpdateOverlaps);
	}

	public void KuroRemovePassiveProxyChannel(ECollisionChannel CollisionChannel)
	{
		__KuroRemovePassiveProxyChannel_Internal(NativePtr, CollisionChannel);
	}

	public void KuroAddPassiveProxyChannel(ECollisionChannel CollisionChannel)
	{
		__KuroAddPassiveProxyChannel_Internal(NativePtr, CollisionChannel);
	}

	public unsafe bool K2_SphereTraceComponent(FVector TraceStart, FVector TraceEnd, float SphereRadius, bool bTraceComplex, bool bShowTrace, bool bPersistentShowTrace, ref FVector HitLocation, ref FVector HitNormal, ref FName BoneName, ref FHitResult? OutHit)
	{
		fixed (FVector* ptr = &HitLocation)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &HitNormal)
			{
				void* ptr4 = ptr3;
				fixed (FName* ptr5 = &BoneName)
				{
					void* ptr6 = ptr5;
					return __K2_SphereTraceComponent_Internal(NativePtr, TraceStart, TraceEnd, SphereRadius, bTraceComplex, bShowTrace, bPersistentShowTrace, ref HitLocation, ref HitNormal, ref BoneName, (OutHit ?? new FHitResult()).NativePtr);
				}
			}
		}
	}

	public unsafe bool K2_SphereOverlapComponent(FVector InSphereCentre, float InSphereRadius, bool bTraceComplex, bool bShowTrace, bool bPersistentShowTrace, ref FVector HitLocation, ref FVector HitNormal, ref FName BoneName, ref FHitResult? OutHit)
	{
		fixed (FVector* ptr = &HitLocation)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &HitNormal)
			{
				void* ptr4 = ptr3;
				fixed (FName* ptr5 = &BoneName)
				{
					void* ptr6 = ptr5;
					return __K2_SphereOverlapComponent_Internal(NativePtr, InSphereCentre, InSphereRadius, bTraceComplex, bShowTrace, bPersistentShowTrace, ref HitLocation, ref HitNormal, ref BoneName, (OutHit ?? new FHitResult()).NativePtr);
				}
			}
		}
	}

	public unsafe bool K2_LineTraceComponent(FVector TraceStart, FVector TraceEnd, bool bTraceComplex, bool bShowTrace, bool bPersistentShowTrace, ref FVector HitLocation, ref FVector HitNormal, ref FName BoneName, ref FHitResult? OutHit)
	{
		fixed (FVector* ptr = &HitLocation)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &HitNormal)
			{
				void* ptr4 = ptr3;
				fixed (FName* ptr5 = &BoneName)
				{
					void* ptr6 = ptr5;
					return __K2_LineTraceComponent_Internal(NativePtr, TraceStart, TraceEnd, bTraceComplex, bShowTrace, bPersistentShowTrace, ref HitLocation, ref HitNormal, ref BoneName, (OutHit ?? new FHitResult()).NativePtr);
				}
			}
		}
	}

	public bool K2_IsQueryCollisionEnabled()
	{
		return __K2_IsQueryCollisionEnabled_Internal(NativePtr);
	}

	public bool K2_IsPhysicsCollisionEnabled()
	{
		return __K2_IsPhysicsCollisionEnabled_Internal(NativePtr);
	}

	public bool K2_IsCollisionEnabled()
	{
		return __K2_IsCollisionEnabled_Internal(NativePtr);
	}

	public unsafe bool K2_BoxOverlapComponent(FVector InBoxCentre, FBox InBox, bool bTraceComplex, bool bShowTrace, bool bPersistentShowTrace, ref FVector HitLocation, ref FVector HitNormal, ref FName BoneName, ref FHitResult? OutHit)
	{
		fixed (FVector* ptr = &HitLocation)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &HitNormal)
			{
				void* ptr4 = ptr3;
				fixed (FName* ptr5 = &BoneName)
				{
					void* ptr6 = ptr5;
					return __K2_BoxOverlapComponent_Internal(NativePtr, InBoxCentre, InBox, bTraceComplex, bShowTrace, bPersistentShowTrace, ref HitLocation, ref HitNormal, ref BoneName, (OutHit ?? new FHitResult()).NativePtr);
				}
			}
		}
	}

	public bool IsRenderKuroTrail()
	{
		return __IsRenderKuroTrail_Internal(NativePtr);
	}

	public bool IsOverlappingComponent(UPrimitiveComponent? OtherComp)
	{
		return __IsOverlappingComponent_Internal(NativePtr, OtherComp?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsOverlappingActor(AActor? Other)
	{
		return __IsOverlappingActor_Internal(NativePtr, Other?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsGravityEnabled()
	{
		return __IsGravityEnabled_Internal(NativePtr);
	}

	public bool IsAnyRigidBodyAwake()
	{
		return __IsAnyRigidBodyAwake_Internal(NativePtr);
	}

	public void IgnoreComponentWhenMoving(UPrimitiveComponent? Component, bool bShouldIgnore)
	{
		__IgnoreComponentWhenMoving_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero, bShouldIgnore);
	}

	public void IgnoreActorWhenMoving(AActor? Actor, bool bShouldIgnore)
	{
		__IgnoreActorWhenMoving_Internal(NativePtr, Actor?.NativePtr ?? IntPtr.Zero, bShouldIgnore);
	}

	public bool GetVolumeCullingActorFlag()
	{
		return __GetVolumeCullingActorFlag_Internal(NativePtr);
	}

	public bool GetSceneColorClearActive()
	{
		return __GetSceneColorClearActive_Internal(NativePtr);
	}

	public FVector GetPhysicsLinearVelocityAtPoint(FVector Point, FName BoneName = default(FName))
	{
		return __GetPhysicsLinearVelocityAtPoint_Internal(NativePtr, Point, BoneName);
	}

	public FVector GetPhysicsLinearVelocity(FName BoneName = default(FName))
	{
		return __GetPhysicsLinearVelocity_Internal(NativePtr, BoneName);
	}

	public FVector GetPhysicsAngularVelocityInRadians(FName BoneName = default(FName))
	{
		return __GetPhysicsAngularVelocityInRadians_Internal(NativePtr, BoneName);
	}

	public FVector GetPhysicsAngularVelocityInDegrees(FName BoneName = default(FName))
	{
		return __GetPhysicsAngularVelocityInDegrees_Internal(NativePtr, BoneName);
	}

	public FVector GetPhysicsAngularVelocity(FName BoneName = default(FName))
	{
		return __GetPhysicsAngularVelocity_Internal(NativePtr, BoneName);
	}

	public void GetOverlappingComponents(ref TArray<UPrimitiveComponent>? OutOverlappingComponents)
	{
		__GetOverlappingComponents_Internal(NativePtr, (OutOverlappingComponents ?? new TArray<UPrimitiveComponent>()).NativePtr);
	}

	public void GetOverlappingActors(ref TArray<AActor>? OverlappingActors, TSubclassOf<AActor> ClassFilter = default(TSubclassOf<AActor>))
	{
		__GetOverlappingActors_Internal(NativePtr, (OverlappingActors ?? new TArray<AActor>()).NativePtr, ClassFilter._NativePtr);
	}

	public int GetNumMaterials()
	{
		return __GetNumMaterials_Internal(NativePtr);
	}

	public unsafe UMaterialInterface? GetMaterialFromCollisionFaceIndex(int FaceIndex, ref int SectionIndex)
	{
		fixed (int* ptr = &SectionIndex)
		{
			void* ptr2 = ptr;
			return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__GetMaterialFromCollisionFaceIndex_Internal(NativePtr, FaceIndex, ref SectionIndex));
		}
	}

	public UMaterialInterface? GetMaterial(int ElementIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__GetMaterial_Internal(NativePtr, ElementIndex));
	}

	public float GetMassScale(FName BoneName = default(FName))
	{
		return __GetMassScale_Internal(NativePtr, BoneName);
	}

	public float GetMass()
	{
		return __GetMass_Internal(NativePtr);
	}

	public float GetLinearDamping()
	{
		return __GetLinearDamping_Internal(NativePtr);
	}

	public FVector GetInertiaTensor(FName BoneName = default(FName))
	{
		return __GetInertiaTensor_Internal(NativePtr, BoneName);
	}

	public bool GetGenerateOverlapEvents()
	{
		return __GetGenerateOverlapEvents_Internal(NativePtr);
	}

	public float GetCustomPrimitiveDataByIndex(int index)
	{
		return __GetCustomPrimitiveDataByIndex_Internal(NativePtr, index);
	}

	public TEnumAsByte<ECollisionResponse> GetCollisionResponseToChannel(ECollisionChannel Channel)
	{
		return __GetCollisionResponseToChannel_Internal(NativePtr, Channel);
	}

	public FName GetCollisionProfileName()
	{
		return __GetCollisionProfileName_Internal(NativePtr);
	}

	public TEnumAsByte<ECollisionChannel> GetCollisionObjectType()
	{
		return __GetCollisionObjectType_Internal(NativePtr);
	}

	public TEnumAsByte<ECollisionEnabled> GetCollisionEnabled()
	{
		return __GetCollisionEnabled_Internal(NativePtr);
	}

	public unsafe float GetClosestPointOnCollision(in FVector Point, ref FVector OutPointOnBody, FName BoneName = default(FName))
	{
		fixed (FVector* ptr = &OutPointOnBody)
		{
			void* ptr2 = ptr;
			return __GetClosestPointOnCollision_Internal(NativePtr, in Point, ref OutPointOnBody, BoneName);
		}
	}

	public FVector GetCenterOfMass(FName BoneName = default(FName))
	{
		return __GetCenterOfMass_Internal(NativePtr, BoneName);
	}

	public float GetAngularDamping()
	{
		return __GetAngularDamping_Internal(NativePtr);
	}

	public unsafe bool D_K2_LineTraceComponent(FVectorDouble TraceStart, FVectorDouble TraceEnd, bool bTraceComplex, bool bShowTrace, bool bPersistentShowTrace, ref FVectorDouble HitLocation, ref FVector HitNormal, ref FName BoneName, ref FHitResult? OutHit)
	{
		fixed (FVectorDouble* ptr = &HitLocation)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &HitNormal)
			{
				void* ptr4 = ptr3;
				fixed (FName* ptr5 = &BoneName)
				{
					void* ptr6 = ptr5;
					return __D_K2_LineTraceComponent_Internal(NativePtr, TraceStart, TraceEnd, bTraceComplex, bShowTrace, bPersistentShowTrace, ref HitLocation, ref HitNormal, ref BoneName, (OutHit ?? new FHitResult()).NativePtr);
				}
			}
		}
	}

	public UMaterialInstanceDynamic? CreateDynamicMaterialInstance(int ElementIndex, UMaterialInterface? SourceMaterial = null, FName OptionalName = default(FName))
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(__CreateDynamicMaterialInstance_Internal(NativePtr, ElementIndex, SourceMaterial?.NativePtr ?? IntPtr.Zero, OptionalName));
	}

	public UMaterialInstanceDynamic? CreateAndSetMaterialInstanceDynamicFromMaterial(int ElementIndex, UMaterialInterface? Parent)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(__CreateAndSetMaterialInstanceDynamicFromMaterial_Internal(NativePtr, ElementIndex, Parent?.NativePtr ?? IntPtr.Zero));
	}

	public UMaterialInstanceDynamic? CreateAndSetMaterialInstanceDynamic(int ElementIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(__CreateAndSetMaterialInstanceDynamic_Internal(NativePtr, ElementIndex));
	}

	public TArray<UPrimitiveComponent> CopyArrayOfMoveIgnoreComponents()
	{
		return new TArray<UPrimitiveComponent>(__CopyArrayOfMoveIgnoreComponents_Internal(NativePtr), null);
	}

	public TArray<AActor> CopyArrayOfMoveIgnoreActors()
	{
		return new TArray<AActor>(__CopyArrayOfMoveIgnoreActors_Internal(NativePtr), null);
	}

	public void ClearMoveIgnoreComponents()
	{
		__ClearMoveIgnoreComponents_Internal(NativePtr);
	}

	public void ClearMoveIgnoreActors()
	{
		__ClearMoveIgnoreActors_Internal(NativePtr);
	}

	public bool CanCharacterStepUp(APawn? Pawn)
	{
		return __CanCharacterStepUp_Internal(NativePtr, Pawn?.NativePtr ?? IntPtr.Zero);
	}

	public void AddTorqueInRadians(FVector Torque, FName BoneName = default(FName), bool bAccelChange = false)
	{
		__AddTorqueInRadians_Internal(NativePtr, Torque, BoneName, bAccelChange);
	}

	public void AddTorqueInDegrees(FVector Torque, FName BoneName = default(FName), bool bAccelChange = false)
	{
		__AddTorqueInDegrees_Internal(NativePtr, Torque, BoneName, bAccelChange);
	}

	public void AddTorque(FVector Torque, FName BoneName = default(FName), bool bAccelChange = false)
	{
		__AddTorque_Internal(NativePtr, Torque, BoneName, bAccelChange);
	}

	public void AddImpulseAtLocation(FVector Impulse, FVector Location, FName BoneName = default(FName))
	{
		__AddImpulseAtLocation_Internal(NativePtr, Impulse, Location, BoneName);
	}

	public void AddImpulse(FVector Impulse, FName BoneName = default(FName), bool bVelChange = false)
	{
		__AddImpulse_Internal(NativePtr, Impulse, BoneName, bVelChange);
	}

	public void AddForceAtLocationLocal(FVector Force, FVector Location, FName BoneName = default(FName))
	{
		__AddForceAtLocationLocal_Internal(NativePtr, Force, Location, BoneName);
	}

	public void AddForceAtLocation(FVector Force, FVector Location, FName BoneName = default(FName))
	{
		__AddForceAtLocation_Internal(NativePtr, Force, Location, BoneName);
	}

	public void AddForce(FVector Force, FName BoneName = default(FName), bool bAccelChange = false)
	{
		__AddForce_Internal(NativePtr, Force, BoneName, bAccelChange);
	}

	public void AddAngularImpulseInRadians(FVector Impulse, FName BoneName = default(FName), bool bVelChange = false)
	{
		__AddAngularImpulseInRadians_Internal(NativePtr, Impulse, BoneName, bVelChange);
	}

	public void AddAngularImpulseInDegrees(FVector Impulse, FName BoneName = default(FName), bool bVelChange = false)
	{
		__AddAngularImpulseInDegrees_Internal(NativePtr, Impulse, BoneName, bVelChange);
	}

	public void AddAngularImpulse(FVector Impulse, FName BoneName = default(FName), bool bVelChange = false)
	{
		__AddAngularImpulse_Internal(NativePtr, Impulse, BoneName, bVelChange);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __WasRecentlyRendered_Internal(nint @this, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WakeRigidBody_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WakeAllRigidBodies_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVolumeCullingActorFlag_Internal(nint @this, bool NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseOutlineStencilTestSectionMask_Internal(nint @this, bool UseSectionMask, nint SectionMasks);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseOutlineStencilTest_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseMeshBlend_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseKuroOpacity_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseEnableBattleSectionMask_Internal(nint @this, bool UseSectionMask, nint SectionMasks);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseEnableBattleMaskSectionMask_Internal(nint @this, bool UseSectionMask, nint SectionMasks);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseEnableBattleMask_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseEnableBattle_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseCustomWPO_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseCustomAlphaTestSectionMask_Internal(nint @this, bool UseSectionMask, nint SectionMasks);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseCustomAlphaTest_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseCCD_Internal(nint @this, bool InUseCCD, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTranslucentSortPriority_Internal(nint @this, int NewTranslucentSortPriority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonLightingChannels_Internal(nint @this, bool bChannel0, bool bChannel1, bool bChannel2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToonCustomStencilValue_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSingleSampleShadowFromStationaryLights_Internal(nint @this, bool bNewSingleSampleShadowFromStationaryLights);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSimulatePhysics_Internal(nint @this, bool bSimulate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSceneDissolveActive_Internal(nint @this, bool bNewActive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSceneColorClearActive_Internal(nint @this, bool bNewActive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderMobileSceneCustomDepth_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderKuroTrail_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderInMainPass_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderInDataDistortionPass_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderInBurst_Internal(nint @this, bool bInRenderInBurst);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderCustomDepth_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetReceivesDecals_Internal(nint @this, bool bNewReceivesDecals);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlanarReflectionRenderOffset_Internal(nint @this, bool bEnable, FVector InOffsetWS);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPhysMaterialOverride_Internal(nint @this, nint NewPhysMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPhysicsMaxAngularVelocityInRadians_Internal(nint @this, float NewMaxAngVel, bool bAddToCurrent, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPhysicsMaxAngularVelocityInDegrees_Internal(nint @this, float NewMaxAngVel, bool bAddToCurrent, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPhysicsMaxAngularVelocity_Internal(nint @this, float NewMaxAngVel, bool bAddToCurrent, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPhysicsLinearVelocity_Internal(nint @this, FVector NewVel, bool bAddToCurrent, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPhysicsAngularVelocityInRadians_Internal(nint @this, FVector NewAngVel, bool bAddToCurrent, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPhysicsAngularVelocityInDegrees_Internal(nint @this, FVector NewAngVel, bool bAddToCurrent, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPhysicsAngularVelocity_Internal(nint @this, FVector NewAngVel, bool bAddToCurrent, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOwnerNoSee_Internal(nint @this, bool bNewOwnerNoSee);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOnlyVisibleInSceneCapture_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOnlyOwnerSee_Internal(nint @this, bool bNewOnlyOwnerSee);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNoVelocity_Internal(nint @this, bool bInNoVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNotifyRigidBodyCollision_Internal(nint @this, bool bNewNotifyRigidBodyCollision);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMobileSceneCustomDepthStencilValue_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMeshShadingRate_Internal(nint @this, TEnumAsByte<EMaterialShadingRate> InMeshShadingRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMeshBlendID_Internal(nint @this, byte Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaterialByName_Internal(nint @this, FName MaterialSlotName, nint Material);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaterial_Internal(nint @this, int ElementIndex, nint Material);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMassScale_Internal(nint @this, FName BoneName, float InMassScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMassOverrideInKg_Internal(nint @this, FName BoneName, float MassInKg, bool bOverrideMass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLinearDamping_Internal(nint @this, float InDamping);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightingChannels_Internal(nint @this, bool bChannel0, bool bChannel1, bool bChannel2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightAttachmentsAsGroup_Internal(nint @this, bool bInLightAttachmentsAsGroup);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLGUISortPriority_Internal(nint @this, int NewTranslucentSortPriority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLGUIRenderAsMask_Internal(nint @this, bool IsRenderAsMask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLGUIReadMask_Internal(nint @this, bool IsLGUIReadMask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLGUIOverlay_Internal(nint @this, bool IsLGUIOverlayIn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLGUIBeforeUpScale_Internal(nint @this, bool IsLGUIBeforeUpScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLGUIBeforeBloom_Internal(nint @this, bool IsLGUIAfterBlur);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLGUIAfterPP_Internal(nint @this, bool IsLGUIAfterPPIn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLGUIAfterBlur_Internal(nint @this, bool IsLGUIAfterBlur);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLGUI_Internal(nint @this, bool IsLGUIIn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroOpacity_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsUIScenePrimitive_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsSpecialForLocalLightShadow_Internal(nint @this, bool IsSpecial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsKuroLandscape_Internal(nint @this, bool InIsKuroLandscape);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsHiddenInUiSceneState_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsCastShadowWhenInCaveOrIndoor_Internal(nint @this, bool IsCastShadowWhenInCaveOrIndoor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGenerateOverlapEvents_Internal(nint @this, bool bInGenerateOverlapEvents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFOVOverride_Internal(nint @this, float NewFOV);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceCastShadowInRayTracing_Internal(nint @this, bool NewForceCastShadowInRayTracing);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetExcludeFromLightAttachmentGroup_Internal(nint @this, bool bInExcludeFromLightAttachmentGroup);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableGravity_Internal(nint @this, bool bGravityEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDefaultCustomPrimitiveDataVector4_Internal(nint @this, int DataIndex, in FVector4 Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDefaultCustomPrimitiveDataVector3_Internal(nint @this, int DataIndex, FVector Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDefaultCustomPrimitiveDataVector2_Internal(nint @this, int DataIndex, FVector2D Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDefaultCustomPrimitiveDataFloat_Internal(nint @this, int DataIndex, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDataDistortionCullRatio_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomPrimitiveDataVector4_Internal(nint @this, int DataIndex, in FVector4 Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomPrimitiveDataVector3_Internal(nint @this, int DataIndex, FVector Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomPrimitiveDataVector2_Internal(nint @this, int DataIndex, FVector2D Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomPrimitiveDataFloat_Internal(nint @this, int DataIndex, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomDepthStencilValue_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomCullFlag_Internal(nint @this, byte NewFlag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCullDistance_Internal(nint @this, float NewCullDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetConstraintMode_Internal(nint @this, TEnumAsByte<EDOFMode> ConstraintMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCollisionResponseToChannels_Internal(nint @this, nint NewReponses);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCollisionResponseToChannel_Internal(nint @this, TEnumAsByte<ECollisionChannel> Channel, TEnumAsByte<ECollisionResponse> NewResponse);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCollisionResponseToAllChannels_Internal(nint @this, TEnumAsByte<ECollisionResponse> NewResponse);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCollisionProfileName_Internal(nint @this, FName InCollisionProfileName, bool bUpdateOverlaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCollisionObjectType_Internal(nint @this, TEnumAsByte<ECollisionChannel> Channel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCollisionEnabled_Internal(nint @this, TEnumAsByte<ECollisionEnabled> NewType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCenterOfMass_Internal(nint @this, FVector CenterOfMassOffset, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastShadowInShadowCullVolume_Internal(nint @this, bool bNewCastShadowInShadowCullVolume);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastShadow_Internal(nint @this, bool NewCastShadow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastInsetShadow_Internal(nint @this, bool bInCastInsetShadow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastFarShadowOnMobile_Internal(nint @this, bool NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastFarShadow_Internal(nint @this, bool NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoundsScale_Internal(nint @this, float NewBoundsScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularDamping_Internal(nint @this, float InDamping);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllUseCCD_Internal(nint @this, bool InUseCCD);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllPhysicsLinearVelocity_Internal(nint @this, FVector NewVel, bool bAddToCurrent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllPhysicsAngularVelocityInRadians_Internal(nint @this, in FVector NewAngVel, bool bAddToCurrent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllPhysicsAngularVelocityInDegrees_Internal(nint @this, in FVector NewAngVel, bool bAddToCurrent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllMassScale_Internal(nint @this, float InMassScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __ScaleByMomentOfInertia_Internal(nint @this, FVector InputVector, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetCustomPrimitiveData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PutRigidBodyToSleep_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroSetPassiveCollision_Internal(nint @this, bool bPassiveCollision, bool bUpdateOverlaps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroRemovePassiveProxyChannel_Internal(nint @this, TEnumAsByte<ECollisionChannel> CollisionChannel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroAddPassiveProxyChannel_Internal(nint @this, TEnumAsByte<ECollisionChannel> CollisionChannel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_SphereTraceComponent_Internal(nint @this, FVector TraceStart, FVector TraceEnd, float SphereRadius, bool bTraceComplex, bool bShowTrace, bool bPersistentShowTrace, ref FVector HitLocation, ref FVector HitNormal, ref FName BoneName, nint OutHit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_SphereOverlapComponent_Internal(nint @this, FVector InSphereCentre, float InSphereRadius, bool bTraceComplex, bool bShowTrace, bool bPersistentShowTrace, ref FVector HitLocation, ref FVector HitNormal, ref FName BoneName, nint OutHit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_LineTraceComponent_Internal(nint @this, FVector TraceStart, FVector TraceEnd, bool bTraceComplex, bool bShowTrace, bool bPersistentShowTrace, ref FVector HitLocation, ref FVector HitNormal, ref FName BoneName, nint OutHit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_IsQueryCollisionEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_IsPhysicsCollisionEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_IsCollisionEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_BoxOverlapComponent_Internal(nint @this, FVector InBoxCentre, FBox InBox, bool bTraceComplex, bool bShowTrace, bool bPersistentShowTrace, ref FVector HitLocation, ref FVector HitNormal, ref FName BoneName, nint OutHit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRenderKuroTrail_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsOverlappingComponent_Internal(nint @this, nint OtherComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsOverlappingActor_Internal(nint @this, nint Other);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsGravityEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAnyRigidBodyAwake_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __IgnoreComponentWhenMoving_Internal(nint @this, nint Component, bool bShouldIgnore);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __IgnoreActorWhenMoving_Internal(nint @this, nint Actor, bool bShouldIgnore);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetVolumeCullingActorFlag_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetSceneColorClearActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetPhysicsLinearVelocityAtPoint_Internal(nint @this, FVector Point, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetPhysicsLinearVelocity_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetPhysicsAngularVelocityInRadians_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetPhysicsAngularVelocityInDegrees_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetPhysicsAngularVelocity_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetOverlappingComponents_Internal(nint @this, nint OutOverlappingComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetOverlappingActors_Internal(nint @this, nint OverlappingActors, nint ClassFilter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumMaterials_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMaterialFromCollisionFaceIndex_Internal(nint @this, int FaceIndex, ref int SectionIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMaterial_Internal(nint @this, int ElementIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMassScale_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMass_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetLinearDamping_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetInertiaTensor_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetGenerateOverlapEvents_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCustomPrimitiveDataByIndex_Internal(nint @this, int index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ECollisionResponse> __GetCollisionResponseToChannel_Internal(nint @this, TEnumAsByte<ECollisionChannel> Channel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetCollisionProfileName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ECollisionChannel> __GetCollisionObjectType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ECollisionEnabled> __GetCollisionEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetClosestPointOnCollision_Internal(nint @this, in FVector Point, ref FVector OutPointOnBody, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetCenterOfMass_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAngularDamping_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_K2_LineTraceComponent_Internal(nint @this, FVectorDouble TraceStart, FVectorDouble TraceEnd, bool bTraceComplex, bool bShowTrace, bool bPersistentShowTrace, ref FVectorDouble HitLocation, ref FVector HitNormal, ref FName BoneName, nint OutHit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateDynamicMaterialInstance_Internal(nint @this, int ElementIndex, nint SourceMaterial, FName OptionalName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateAndSetMaterialInstanceDynamicFromMaterial_Internal(nint @this, int ElementIndex, nint Parent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateAndSetMaterialInstanceDynamic_Internal(nint @this, int ElementIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CopyArrayOfMoveIgnoreComponents_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CopyArrayOfMoveIgnoreActors_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearMoveIgnoreComponents_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearMoveIgnoreActors_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanCharacterStepUp_Internal(nint @this, nint Pawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTorqueInRadians_Internal(nint @this, FVector Torque, FName BoneName, bool bAccelChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTorqueInDegrees_Internal(nint @this, FVector Torque, FName BoneName, bool bAccelChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTorque_Internal(nint @this, FVector Torque, FName BoneName, bool bAccelChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddImpulseAtLocation_Internal(nint @this, FVector Impulse, FVector Location, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddImpulse_Internal(nint @this, FVector Impulse, FName BoneName, bool bVelChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddForceAtLocationLocal_Internal(nint @this, FVector Force, FVector Location, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddForceAtLocation_Internal(nint @this, FVector Force, FVector Location, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddForce_Internal(nint @this, FVector Force, FName BoneName, bool bAccelChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddAngularImpulseInRadians_Internal(nint @this, FVector Impulse, FName BoneName, bool bVelChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddAngularImpulseInDegrees_Internal(nint @this, FVector Impulse, FName BoneName, bool bVelChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddAngularImpulse_Internal(nint @this, FVector Impulse, FName BoneName, bool bVelChange);

	static UPrimitiveComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PrimitiveComponent");
	}

	protected UPrimitiveComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UPrimitiveComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
