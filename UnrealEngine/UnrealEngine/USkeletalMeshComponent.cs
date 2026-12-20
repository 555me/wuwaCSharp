#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SkeletalMeshComponent")]
[UnrealStructLayout(6176, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 6176)]
public class USkeletalMeshComponent : USkinnedMeshComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SkeletalMeshComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AnimBlueprintGeneratedClass;

	internal static int __PropertyOffset_AnimClass;

	internal static int __PropertyOffset_AnimScriptInstance;

	internal static int __PropertyOffset_PostProcessAnimInstance;

	internal static int __PropertyOffset_KuroPostProcessAnimBlueprint;

	internal static int __PropertyOffset_PredictionAnimInstance;

	internal static int __PropertyOffset_AnimationData;

	private FSingleAnimationPlayData? _AnimationData;

	internal static int __PropertyOffset_bKuroForceShears;

	internal static int __PropertyOffset_RootBoneTranslation;

	internal static int __PropertyOffset_LineCheckBoundsScale;

	internal static int __PropertyOffset_bRenderInKuroXRayPass;

	internal static byte __PropertyMask_bRenderInKuroXRayPass;

	internal static int __PropertyOffset_KuroXRayColor;

	internal static int __PropertyOffset_KuroXRayMaterial;

	internal static int __PropertyOffset_KuroXRayOutlineMaterial;

	internal static int __PropertyOffset_KuroXRayDistance;

	internal static int __PropertyOffset_KuroXRayOutlineWidth;

	internal static int __PropertyOffset_bKuroXRayPenetrateCharacters;

	internal static byte __PropertyMask_bKuroXRayPenetrateCharacters;

	internal static int __PropertyOffset_bKuroXRayPenetrateCharactersFromDA;

	internal static byte __PropertyMask_bKuroXRayPenetrateCharactersFromDA;

	internal static int __PropertyOffset_bKuroXRayPenetrateCharactersFromDAValid;

	internal static byte __PropertyMask_bKuroXRayPenetrateCharactersFromDAValid;

	internal static int __PropertyOffset_KuroMaterialControllerUpdateGroupMode;

	internal static int __PropertyOffset_KuroMaterialControllerCustomUpdateGroup;

	internal static int __PropertyOffset_bDisableWaterForToon;

	internal static byte __PropertyMask_bDisableWaterForToon;

	internal static int __PropertyOffset_bOverrideSkeletalMeshScreenSizeCullRatio;

	internal static byte __PropertyMask_bOverrideSkeletalMeshScreenSizeCullRatio;

	internal static int __PropertyOffset_SkeletalMeshScreenSizeCullRatio;

	internal static int __PropertyOffset_KuroAnimInstanceLod;

	internal static int __PropertyOffset_KuroLodMask;

	internal static int __PropertyOffset_KuroClothWind;

	internal static int __PropertyOffset_KuroClothCapsuleHalfHeightOffset;

	internal static int __PropertyOffset_KuroClothCapsuleRadiusOffset;

	internal static int __PropertyOffset_bKuroSkipAnimNotifies;

	internal static byte __PropertyMask_bKuroSkipAnimNotifies;

	internal static int __PropertyOffset_LinkedInstances;

	private TArray<UAnimInstance>? _LinkedInstances;

	internal static int __PropertyOffset_CachedBoneSpaceTransforms;

	private TArray<FTransform>? _CachedBoneSpaceTransforms;

	internal static int __PropertyOffset_CachedComponentSpaceTransforms;

	private TArray<FTransform>? _CachedComponentSpaceTransforms;

	internal static int __PropertyOffset_BoneSpaceShears;

	private TArray<FVector>? _BoneSpaceShears;

	internal static int __PropertyOffset_CachedBoneSpaceShears;

	private TArray<FVector>? _CachedBoneSpaceShears;

	internal static int __PropertyOffset_CachedComponentSpaceShears;

	private TArray<FVector>? _CachedComponentSpaceShears;

	internal static int __PropertyOffset_GlobalAnimRateScale;

	internal static int __PropertyOffset_AnimationMode;

	internal static int __PropertyOffset_bDisablePostProcessBlueprint;

	internal static byte __PropertyMask_bDisablePostProcessBlueprint;

	internal static int __PropertyOffset_bUpdateOverlapsOnAnimationFinalize;

	internal static byte __PropertyMask_bUpdateOverlapsOnAnimationFinalize;

	internal static int __PropertyOffset_bHasValidBodies;

	internal static byte __PropertyMask_bHasValidBodies;

	internal static int __PropertyOffset_bBlendPhysics;

	internal static byte __PropertyMask_bBlendPhysics;

	internal static int __PropertyOffset_bEnablePhysicsOnDedicatedServer;

	internal static byte __PropertyMask_bEnablePhysicsOnDedicatedServer;

	internal static int __PropertyOffset_bUpdateJointsFromAnimation;

	internal static byte __PropertyMask_bUpdateJointsFromAnimation;

	internal static int __PropertyOffset_bDisableClothSimulation;

	internal static byte __PropertyMask_bDisableClothSimulation;

	internal static int __PropertyOffset_bDisableRigidBodyAnimNode;

	internal static byte __PropertyMask_bDisableRigidBodyAnimNode;

	internal static int __PropertyOffset_bAllowAnimCurveEvaluation;

	internal static byte __PropertyMask_bAllowAnimCurveEvaluation;

	internal static int __PropertyOffset_bDisableAnimCurves_DEPRECATED;

	internal static byte __PropertyMask_bDisableAnimCurves_DEPRECATED;

	internal static int __PropertyOffset_bCollideWithEnvironment;

	internal static byte __PropertyMask_bCollideWithEnvironment;

	internal static int __PropertyOffset_bCollideWithAttachedChildren;

	internal static byte __PropertyMask_bCollideWithAttachedChildren;

	internal static int __PropertyOffset_bKuroStaticClothCollideWithEnvironment;

	internal static byte __PropertyMask_bKuroStaticClothCollideWithEnvironment;

	internal static int __PropertyOffset_bKuroSkeletalBodySetupsClothingSimulation;

	internal static byte __PropertyMask_bKuroSkeletalBodySetupsClothingSimulation;

	internal static int __PropertyOffset_bKuroSkeletalBodySetupsVelocityRadiusScale;

	internal static int __PropertyOffset_bKuroClothUseOriginTangentToLocal;

	internal static byte __PropertyMask_bKuroClothUseOriginTangentToLocal;

	internal static int __PropertyOffset_bKuroBoundStopClothingSimulation;

	internal static byte __PropertyMask_bKuroBoundStopClothingSimulation;

	internal static int __PropertyOffset_bLocalSpaceSimulation;

	internal static byte __PropertyMask_bLocalSpaceSimulation;

	internal static int __PropertyOffset_bResetAfterTeleport;

	internal static byte __PropertyMask_bResetAfterTeleport;

	internal static int __PropertyOffset_bDeferKinematicBoneUpdate;

	internal static byte __PropertyMask_bDeferKinematicBoneUpdate;

	internal static int __PropertyOffset_bNoSkeletonUpdate;

	internal static byte __PropertyMask_bNoSkeletonUpdate;

	internal static int __PropertyOffset_bEnableShearAnim;

	internal static byte __PropertyMask_bEnableShearAnim;

	internal static int __PropertyOffset_bEnableAnimTexture;

	internal static byte __PropertyMask_bEnableAnimTexture;

	internal static int __PropertyOffset_bPauseAnims;

	internal static byte __PropertyMask_bPauseAnims;

	internal static int __PropertyOffset_bUseRefPoseOnInitAnim;

	internal static byte __PropertyMask_bUseRefPoseOnInitAnim;

	internal static int __PropertyOffset_bEnablePerPolyCollision;

	internal static byte __PropertyMask_bEnablePerPolyCollision;

	internal static int __PropertyOffset_bForceRefpose;

	internal static byte __PropertyMask_bForceRefpose;

	internal static int __PropertyOffset_bOnlyAllowAutonomousTickPose;

	internal static byte __PropertyMask_bOnlyAllowAutonomousTickPose;

	internal static int __PropertyOffset_bIsAutonomousTickPose;

	internal static byte __PropertyMask_bIsAutonomousTickPose;

	internal static int __PropertyOffset_bOldForceRefPose;

	internal static byte __PropertyMask_bOldForceRefPose;

	internal static int __PropertyOffset_bShowPrePhysBones;

	internal static byte __PropertyMask_bShowPrePhysBones;

	internal static int __PropertyOffset_bRequiredBonesUpToDate;

	internal static byte __PropertyMask_bRequiredBonesUpToDate;

	internal static int __PropertyOffset_bAnimTreeInitialised;

	internal static byte __PropertyMask_bAnimTreeInitialised;

	internal static int __PropertyOffset_bIncludeComponentLocationIntoBounds;

	internal static byte __PropertyMask_bIncludeComponentLocationIntoBounds;

	internal static int __PropertyOffset_bEnableLineCheckWithBounds;

	internal static byte __PropertyMask_bEnableLineCheckWithBounds;

	internal static int __PropertyOffset_bUseBendingElements_DEPRECATED;

	internal static byte __PropertyMask_bUseBendingElements_DEPRECATED;

	internal static int __PropertyOffset_bUseTetrahedralConstraints_DEPRECATED;

	internal static byte __PropertyMask_bUseTetrahedralConstraints_DEPRECATED;

	internal static int __PropertyOffset_bUseThinShellVolumeConstraints_DEPRECATED;

	internal static byte __PropertyMask_bUseThinShellVolumeConstraints_DEPRECATED;

	internal static int __PropertyOffset_bUseSelfCollisions_DEPRECATED;

	internal static byte __PropertyMask_bUseSelfCollisions_DEPRECATED;

	internal static int __PropertyOffset_bUseContinuousCollisionDetection_DEPRECATED;

	internal static byte __PropertyMask_bUseContinuousCollisionDetection_DEPRECATED;

	internal static int __PropertyOffset_bPropagateCurvesToSlaves;

	internal static byte __PropertyMask_bPropagateCurvesToSlaves;

	internal static int __PropertyOffset_bSkipKinematicUpdateWhenInterpolating;

	internal static byte __PropertyMask_bSkipKinematicUpdateWhenInterpolating;

	internal static int __PropertyOffset_bSkipBoundsUpdateWhenInterpolating;

	internal static byte __PropertyMask_bSkipBoundsUpdateWhenInterpolating;

	internal static int __PropertyOffset_bMaybeShearingPose;

	internal static byte __PropertyMask_bMaybeShearingPose;

	internal static int __PropertyOffset_bNeedsQueuedAnimEventsDispatched;

	internal static byte __PropertyMask_bNeedsQueuedAnimEventsDispatched;

	internal static int __PropertyOffset_CachedAnimCurveUidVersion;

	internal static int __PropertyOffset_UniformMass_DEPRECATED;

	internal static int __PropertyOffset_TotalMass_DEPRECATED;

	internal static int __PropertyOffset_Density_DEPRECATED;

	internal static int __PropertyOffset_MinPerParticleMass_DEPRECATED;

	internal static int __PropertyOffset_ClothBlendWeight;

	internal static int __PropertyOffset_EdgeStiffness_DEPRECATED;

	internal static int __PropertyOffset_BendingStiffness_DEPRECATED;

	internal static int __PropertyOffset_AreaStiffness_DEPRECATED;

	internal static int __PropertyOffset_VolumeStiffness_DEPRECATED;

	internal static int __PropertyOffset_StrainLimitingStiffness_DEPRECATED;

	internal static int __PropertyOffset_ShapeTargetStiffness_DEPRECATED;

	internal static int __PropertyOffset_bWaitForParallelClothTask;

	internal static int __PropertyOffset_bUseRegionalSlaveBoneBounds;

	internal static int __PropertyOffset_bUseCustomSlaveBoneBounds;

	internal static int __PropertyOffset_CustomSlaveBoneBoundsConcernedBones;

	private TArray<FName>? _CustomSlaveBoneBoundsConcernedBones;

	internal static int __PropertyOffset_CustomSlaveBoneBoundsExtension;

	internal static int __PropertyOffset_DisallowedAnimCurves;

	private TArray<FName>? _DisallowedAnimCurves;

	internal static int __PropertyOffset_BodySetup;

	internal static int __PropertyOffset_OnConstraintBroken;

	private FConstraintBrokenSignature? _OnConstraintBroken;

	internal static int __PropertyOffset_TeleportDistanceThreshold;

	internal static int __PropertyOffset_TeleportRotationThreshold;

	internal static int __PropertyOffset_LastPoseTickFrame;

	internal static int __PropertyOffset_OnAnimInitialized;

	private FOnAnimInitialized? _OnAnimInitialized;

	internal static int __PropertyOffset_EndGetHeadBondPos;

	internal static byte __PropertyMask_EndGetHeadBondPos;

	internal static int __PropertyOffset_bRunPostUpdateTick;

	internal static int __PropertyOffset_PrerequisiteComp;

	internal static int __PropertyOffset_bBanMontage;

	internal static int __PropertyOffset_bUseDelayComplete;

	internal static byte __PropertyMask_bUseDelayComplete;

	internal static int __PropertyOffset_bUpdateChildTransInDelayComplete;

	internal static int __PropertyOffset_bUseKuroParallel;

	internal static byte __PropertyMask_bUseKuroParallel;

	internal static int __PropertyOffset_bConsumeAllRootMotion;

	internal static byte __PropertyMask_bConsumeAllRootMotion;

	internal static int __PropertyOffset_bCacheFirstAnimInstance;

	internal static byte __PropertyMask_bCacheFirstAnimInstance;

	internal static int __PropertyOffset_bUseAnimInstanceCachePool;

	internal static byte __PropertyMask_bUseAnimInstanceCachePool;

	internal static int __PropertyOffset_WeakenKawaiiFollow;

	internal static int __PropertyOffset_bUseParallelSkelCtrlNodeEval;

	internal static byte __PropertyMask_bUseParallelSkelCtrlNodeEval;

	internal static int __PropertyOffset_bEnableKuroClothSimulation;

	internal static int __PropertyOffset_bRootMotionDebug;

	public unsafe UClassStackOnlyPtr AnimBlueprintGeneratedClass
	{
		get
		{
			return *(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_AnimBlueprintGeneratedClass);
		}
		set
		{
			*(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_AnimBlueprintGeneratedClass) = value;
		}
	}

	public unsafe TSubclassOf<UAnimInstance> AnimClass
	{
		get
		{
			return *(TSubclassOf<UAnimInstance>*)(NativePtr + __PropertyOffset_AnimClass);
		}
		set
		{
			*(TSubclassOf<UAnimInstance>*)(NativePtr + __PropertyOffset_AnimClass) = value;
		}
	}

	public unsafe UAnimInstance? AnimScriptInstance
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimInstance>((void**)(NativePtr + __PropertyOffset_AnimScriptInstance));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AnimScriptInstance), value);
		}
	}

	public unsafe UAnimInstance? PostProcessAnimInstance
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimInstance>((void**)(NativePtr + __PropertyOffset_PostProcessAnimInstance));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PostProcessAnimInstance), value);
		}
	}

	public unsafe TSubclassOf<UAnimInstance> KuroPostProcessAnimBlueprint
	{
		get
		{
			return *(TSubclassOf<UAnimInstance>*)(NativePtr + __PropertyOffset_KuroPostProcessAnimBlueprint);
		}
		set
		{
			*(TSubclassOf<UAnimInstance>*)(NativePtr + __PropertyOffset_KuroPostProcessAnimBlueprint) = value;
		}
	}

	public unsafe UAnimInstance? PredictionAnimInstance
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimInstance>((void**)(NativePtr + __PropertyOffset_PredictionAnimInstance));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PredictionAnimInstance), value);
		}
	}

	public FSingleAnimationPlayData AnimationData
	{
		get
		{
			FastCheckIsValid();
			return _AnimationData ?? (_AnimationData = new FSingleAnimationPlayData(NativePtr + __PropertyOffset_AnimationData, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSingleAnimationPlayData.StaticStruct(), NativePtr + __PropertyOffset_AnimationData, value.NativePtr);
		}
	}

	public unsafe bool bKuroForceShears
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroForceShears);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroForceShears) = value;
		}
	}

	public unsafe FVector RootBoneTranslation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_RootBoneTranslation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_RootBoneTranslation) = value;
		}
	}

	public unsafe FVector LineCheckBoundsScale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LineCheckBoundsScale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LineCheckBoundsScale) = value;
		}
	}

	public unsafe bool bRenderInKuroXRayPass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderInKuroXRayPass) & __PropertyMask_bRenderInKuroXRayPass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderInKuroXRayPass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderInKuroXRayPass) & ~__PropertyMask_bRenderInKuroXRayPass) | (value ? __PropertyMask_bRenderInKuroXRayPass : 0));
		}
	}

	public unsafe FLinearColor KuroXRayColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_KuroXRayColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_KuroXRayColor) = value;
		}
	}

	public unsafe UMaterialInterface? KuroXRayMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_KuroXRayMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroXRayMaterial), value);
		}
	}

	public unsafe UMaterialInterface? KuroXRayOutlineMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_KuroXRayOutlineMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroXRayOutlineMaterial), value);
		}
	}

	public unsafe float KuroXRayDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroXRayDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroXRayDistance) = value;
		}
	}

	public unsafe float KuroXRayOutlineWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroXRayOutlineWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroXRayOutlineWidth) = value;
		}
	}

	public unsafe bool bKuroXRayPenetrateCharacters
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroXRayPenetrateCharacters) & __PropertyMask_bKuroXRayPenetrateCharacters) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroXRayPenetrateCharacters) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroXRayPenetrateCharacters) & ~__PropertyMask_bKuroXRayPenetrateCharacters) | (value ? __PropertyMask_bKuroXRayPenetrateCharacters : 0));
		}
	}

	public unsafe bool bKuroXRayPenetrateCharactersFromDA
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroXRayPenetrateCharactersFromDA) & __PropertyMask_bKuroXRayPenetrateCharactersFromDA) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroXRayPenetrateCharactersFromDA) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroXRayPenetrateCharactersFromDA) & ~__PropertyMask_bKuroXRayPenetrateCharactersFromDA) | (value ? __PropertyMask_bKuroXRayPenetrateCharactersFromDA : 0));
		}
	}

	public unsafe bool bKuroXRayPenetrateCharactersFromDAValid
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroXRayPenetrateCharactersFromDAValid) & __PropertyMask_bKuroXRayPenetrateCharactersFromDAValid) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroXRayPenetrateCharactersFromDAValid) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroXRayPenetrateCharactersFromDAValid) & ~__PropertyMask_bKuroXRayPenetrateCharactersFromDAValid) | (value ? __PropertyMask_bKuroXRayPenetrateCharactersFromDAValid : 0));
		}
	}

	public unsafe EKuroMaterialControllerUpdateGroupMode KuroMaterialControllerUpdateGroupMode
	{
		get
		{
			return *(EKuroMaterialControllerUpdateGroupMode*)(NativePtr + __PropertyOffset_KuroMaterialControllerUpdateGroupMode);
		}
		set
		{
			*(EKuroMaterialControllerUpdateGroupMode*)(NativePtr + __PropertyOffset_KuroMaterialControllerUpdateGroupMode) = value;
		}
	}

	public unsafe FName KuroMaterialControllerCustomUpdateGroup
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_KuroMaterialControllerCustomUpdateGroup);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_KuroMaterialControllerCustomUpdateGroup) = value;
		}
	}

	public unsafe bool bDisableWaterForToon
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableWaterForToon) & __PropertyMask_bDisableWaterForToon) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableWaterForToon) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableWaterForToon) & ~__PropertyMask_bDisableWaterForToon) | (value ? __PropertyMask_bDisableWaterForToon : 0));
		}
	}

	public unsafe bool bOverrideSkeletalMeshScreenSizeCullRatio
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideSkeletalMeshScreenSizeCullRatio) & __PropertyMask_bOverrideSkeletalMeshScreenSizeCullRatio) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideSkeletalMeshScreenSizeCullRatio) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideSkeletalMeshScreenSizeCullRatio) & ~__PropertyMask_bOverrideSkeletalMeshScreenSizeCullRatio) | (value ? __PropertyMask_bOverrideSkeletalMeshScreenSizeCullRatio : 0));
		}
	}

	public unsafe float SkeletalMeshScreenSizeCullRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SkeletalMeshScreenSizeCullRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SkeletalMeshScreenSizeCullRatio) = value;
		}
	}

	public unsafe int KuroAnimInstanceLod
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_KuroAnimInstanceLod);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_KuroAnimInstanceLod) = value;
		}
	}

	public unsafe int KuroLodMask
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_KuroLodMask);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_KuroLodMask) = value;
		}
	}

	public unsafe FVector KuroClothWind
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_KuroClothWind);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_KuroClothWind) = value;
		}
	}

	public unsafe float KuroClothCapsuleHalfHeightOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroClothCapsuleHalfHeightOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroClothCapsuleHalfHeightOffset) = value;
		}
	}

	public unsafe float KuroClothCapsuleRadiusOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroClothCapsuleRadiusOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroClothCapsuleRadiusOffset) = value;
		}
	}

	public unsafe bool bKuroSkipAnimNotifies
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroSkipAnimNotifies) & __PropertyMask_bKuroSkipAnimNotifies) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroSkipAnimNotifies) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroSkipAnimNotifies) & ~__PropertyMask_bKuroSkipAnimNotifies) | (value ? __PropertyMask_bKuroSkipAnimNotifies : 0));
		}
	}

	public TArray<UAnimInstance> LinkedInstances
	{
		get
		{
			FastCheckIsValid();
			return _LinkedInstances ?? (_LinkedInstances = new TArray<UAnimInstance>(NativePtr + __PropertyOffset_LinkedInstances, this));
		}
		set
		{
			LinkedInstances.CopyAssign(value);
		}
	}

	public TArray<FTransform> CachedBoneSpaceTransforms
	{
		get
		{
			FastCheckIsValid();
			return _CachedBoneSpaceTransforms ?? (_CachedBoneSpaceTransforms = new TArray<FTransform>(NativePtr + __PropertyOffset_CachedBoneSpaceTransforms, this));
		}
		set
		{
			CachedBoneSpaceTransforms.CopyAssign(value);
		}
	}

	public TArray<FTransform> CachedComponentSpaceTransforms
	{
		get
		{
			FastCheckIsValid();
			return _CachedComponentSpaceTransforms ?? (_CachedComponentSpaceTransforms = new TArray<FTransform>(NativePtr + __PropertyOffset_CachedComponentSpaceTransforms, this));
		}
		set
		{
			CachedComponentSpaceTransforms.CopyAssign(value);
		}
	}

	public TArray<FVector> BoneSpaceShears
	{
		get
		{
			FastCheckIsValid();
			return _BoneSpaceShears ?? (_BoneSpaceShears = new TArray<FVector>(NativePtr + __PropertyOffset_BoneSpaceShears, this));
		}
		set
		{
			BoneSpaceShears.CopyAssign(value);
		}
	}

	public TArray<FVector> CachedBoneSpaceShears
	{
		get
		{
			FastCheckIsValid();
			return _CachedBoneSpaceShears ?? (_CachedBoneSpaceShears = new TArray<FVector>(NativePtr + __PropertyOffset_CachedBoneSpaceShears, this));
		}
		set
		{
			CachedBoneSpaceShears.CopyAssign(value);
		}
	}

	public TArray<FVector> CachedComponentSpaceShears
	{
		get
		{
			FastCheckIsValid();
			return _CachedComponentSpaceShears ?? (_CachedComponentSpaceShears = new TArray<FVector>(NativePtr + __PropertyOffset_CachedComponentSpaceShears, this));
		}
		set
		{
			CachedComponentSpaceShears.CopyAssign(value);
		}
	}

	public unsafe float GlobalAnimRateScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GlobalAnimRateScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GlobalAnimRateScale) = value;
		}
	}

	public unsafe TEnumAsByte<EAnimationMode> AnimationMode
	{
		get
		{
			return *(TEnumAsByte<EAnimationMode>*)(NativePtr + __PropertyOffset_AnimationMode);
		}
		set
		{
			*(TEnumAsByte<EAnimationMode>*)(NativePtr + __PropertyOffset_AnimationMode) = value;
		}
	}

	public unsafe bool bDisablePostProcessBlueprint
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisablePostProcessBlueprint) & __PropertyMask_bDisablePostProcessBlueprint) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisablePostProcessBlueprint) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisablePostProcessBlueprint) & ~__PropertyMask_bDisablePostProcessBlueprint) | (value ? __PropertyMask_bDisablePostProcessBlueprint : 0));
		}
	}

	public unsafe bool bUpdateOverlapsOnAnimationFinalize
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUpdateOverlapsOnAnimationFinalize) & __PropertyMask_bUpdateOverlapsOnAnimationFinalize) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUpdateOverlapsOnAnimationFinalize) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUpdateOverlapsOnAnimationFinalize) & ~__PropertyMask_bUpdateOverlapsOnAnimationFinalize) | (value ? __PropertyMask_bUpdateOverlapsOnAnimationFinalize : 0));
		}
	}

	public unsafe bool bHasValidBodies
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasValidBodies) & __PropertyMask_bHasValidBodies) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasValidBodies) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasValidBodies) & ~__PropertyMask_bHasValidBodies) | (value ? __PropertyMask_bHasValidBodies : 0));
		}
	}

	public unsafe bool bBlendPhysics
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBlendPhysics) & __PropertyMask_bBlendPhysics) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBlendPhysics) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBlendPhysics) & ~__PropertyMask_bBlendPhysics) | (value ? __PropertyMask_bBlendPhysics : 0));
		}
	}

	public unsafe bool bEnablePhysicsOnDedicatedServer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnablePhysicsOnDedicatedServer) & __PropertyMask_bEnablePhysicsOnDedicatedServer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnablePhysicsOnDedicatedServer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnablePhysicsOnDedicatedServer) & ~__PropertyMask_bEnablePhysicsOnDedicatedServer) | (value ? __PropertyMask_bEnablePhysicsOnDedicatedServer : 0));
		}
	}

	public unsafe bool bUpdateJointsFromAnimation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUpdateJointsFromAnimation) & __PropertyMask_bUpdateJointsFromAnimation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUpdateJointsFromAnimation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUpdateJointsFromAnimation) & ~__PropertyMask_bUpdateJointsFromAnimation) | (value ? __PropertyMask_bUpdateJointsFromAnimation : 0));
		}
	}

	public unsafe bool bDisableClothSimulation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableClothSimulation) & __PropertyMask_bDisableClothSimulation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableClothSimulation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableClothSimulation) & ~__PropertyMask_bDisableClothSimulation) | (value ? __PropertyMask_bDisableClothSimulation : 0));
		}
	}

	public unsafe bool bDisableRigidBodyAnimNode
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableRigidBodyAnimNode) & __PropertyMask_bDisableRigidBodyAnimNode) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableRigidBodyAnimNode) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableRigidBodyAnimNode) & ~__PropertyMask_bDisableRigidBodyAnimNode) | (value ? __PropertyMask_bDisableRigidBodyAnimNode : 0));
		}
	}

	public unsafe bool bAllowAnimCurveEvaluation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowAnimCurveEvaluation) & __PropertyMask_bAllowAnimCurveEvaluation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowAnimCurveEvaluation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowAnimCurveEvaluation) & ~__PropertyMask_bAllowAnimCurveEvaluation) | (value ? __PropertyMask_bAllowAnimCurveEvaluation : 0));
		}
	}

	public unsafe bool bDisableAnimCurves_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableAnimCurves_DEPRECATED) & __PropertyMask_bDisableAnimCurves_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableAnimCurves_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableAnimCurves_DEPRECATED) & ~__PropertyMask_bDisableAnimCurves_DEPRECATED) | (value ? __PropertyMask_bDisableAnimCurves_DEPRECATED : 0));
		}
	}

	public unsafe bool bCollideWithEnvironment
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCollideWithEnvironment) & __PropertyMask_bCollideWithEnvironment) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCollideWithEnvironment) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCollideWithEnvironment) & ~__PropertyMask_bCollideWithEnvironment) | (value ? __PropertyMask_bCollideWithEnvironment : 0));
		}
	}

	public unsafe bool bCollideWithAttachedChildren
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCollideWithAttachedChildren) & __PropertyMask_bCollideWithAttachedChildren) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCollideWithAttachedChildren) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCollideWithAttachedChildren) & ~__PropertyMask_bCollideWithAttachedChildren) | (value ? __PropertyMask_bCollideWithAttachedChildren : 0));
		}
	}

	public unsafe bool bKuroStaticClothCollideWithEnvironment
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroStaticClothCollideWithEnvironment) & __PropertyMask_bKuroStaticClothCollideWithEnvironment) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroStaticClothCollideWithEnvironment) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroStaticClothCollideWithEnvironment) & ~__PropertyMask_bKuroStaticClothCollideWithEnvironment) | (value ? __PropertyMask_bKuroStaticClothCollideWithEnvironment : 0));
		}
	}

	public unsafe bool bKuroSkeletalBodySetupsClothingSimulation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroSkeletalBodySetupsClothingSimulation) & __PropertyMask_bKuroSkeletalBodySetupsClothingSimulation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroSkeletalBodySetupsClothingSimulation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroSkeletalBodySetupsClothingSimulation) & ~__PropertyMask_bKuroSkeletalBodySetupsClothingSimulation) | (value ? __PropertyMask_bKuroSkeletalBodySetupsClothingSimulation : 0));
		}
	}

	public unsafe float bKuroSkeletalBodySetupsVelocityRadiusScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_bKuroSkeletalBodySetupsVelocityRadiusScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_bKuroSkeletalBodySetupsVelocityRadiusScale) = value;
		}
	}

	public unsafe bool bKuroClothUseOriginTangentToLocal
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroClothUseOriginTangentToLocal) & __PropertyMask_bKuroClothUseOriginTangentToLocal) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroClothUseOriginTangentToLocal) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroClothUseOriginTangentToLocal) & ~__PropertyMask_bKuroClothUseOriginTangentToLocal) | (value ? __PropertyMask_bKuroClothUseOriginTangentToLocal : 0));
		}
	}

	public unsafe bool bKuroBoundStopClothingSimulation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroBoundStopClothingSimulation) & __PropertyMask_bKuroBoundStopClothingSimulation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroBoundStopClothingSimulation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroBoundStopClothingSimulation) & ~__PropertyMask_bKuroBoundStopClothingSimulation) | (value ? __PropertyMask_bKuroBoundStopClothingSimulation : 0));
		}
	}

	public unsafe bool bLocalSpaceSimulation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLocalSpaceSimulation) & __PropertyMask_bLocalSpaceSimulation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLocalSpaceSimulation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLocalSpaceSimulation) & ~__PropertyMask_bLocalSpaceSimulation) | (value ? __PropertyMask_bLocalSpaceSimulation : 0));
		}
	}

	public unsafe bool bResetAfterTeleport
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bResetAfterTeleport) & __PropertyMask_bResetAfterTeleport) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bResetAfterTeleport) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bResetAfterTeleport) & ~__PropertyMask_bResetAfterTeleport) | (value ? __PropertyMask_bResetAfterTeleport : 0));
		}
	}

	public unsafe bool bDeferKinematicBoneUpdate
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDeferKinematicBoneUpdate) & __PropertyMask_bDeferKinematicBoneUpdate) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDeferKinematicBoneUpdate) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDeferKinematicBoneUpdate) & ~__PropertyMask_bDeferKinematicBoneUpdate) | (value ? __PropertyMask_bDeferKinematicBoneUpdate : 0));
		}
	}

	public unsafe bool bNoSkeletonUpdate
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNoSkeletonUpdate) & __PropertyMask_bNoSkeletonUpdate) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNoSkeletonUpdate) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNoSkeletonUpdate) & ~__PropertyMask_bNoSkeletonUpdate) | (value ? __PropertyMask_bNoSkeletonUpdate : 0));
		}
	}

	public unsafe bool bEnableShearAnim
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableShearAnim) & __PropertyMask_bEnableShearAnim) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableShearAnim) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableShearAnim) & ~__PropertyMask_bEnableShearAnim) | (value ? __PropertyMask_bEnableShearAnim : 0));
		}
	}

	public unsafe bool bEnableAnimTexture
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableAnimTexture) & __PropertyMask_bEnableAnimTexture) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableAnimTexture) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableAnimTexture) & ~__PropertyMask_bEnableAnimTexture) | (value ? __PropertyMask_bEnableAnimTexture : 0));
		}
	}

	public unsafe bool bPauseAnims
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPauseAnims) & __PropertyMask_bPauseAnims) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPauseAnims) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPauseAnims) & ~__PropertyMask_bPauseAnims) | (value ? __PropertyMask_bPauseAnims : 0));
		}
	}

	public unsafe bool bUseRefPoseOnInitAnim
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseRefPoseOnInitAnim) & __PropertyMask_bUseRefPoseOnInitAnim) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseRefPoseOnInitAnim) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseRefPoseOnInitAnim) & ~__PropertyMask_bUseRefPoseOnInitAnim) | (value ? __PropertyMask_bUseRefPoseOnInitAnim : 0));
		}
	}

	public unsafe bool bEnablePerPolyCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnablePerPolyCollision) & __PropertyMask_bEnablePerPolyCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnablePerPolyCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnablePerPolyCollision) & ~__PropertyMask_bEnablePerPolyCollision) | (value ? __PropertyMask_bEnablePerPolyCollision : 0));
		}
	}

	public unsafe bool bForceRefpose
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceRefpose) & __PropertyMask_bForceRefpose) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceRefpose) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceRefpose) & ~__PropertyMask_bForceRefpose) | (value ? __PropertyMask_bForceRefpose : 0));
		}
	}

	public unsafe bool bOnlyAllowAutonomousTickPose
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOnlyAllowAutonomousTickPose) & __PropertyMask_bOnlyAllowAutonomousTickPose) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOnlyAllowAutonomousTickPose) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOnlyAllowAutonomousTickPose) & ~__PropertyMask_bOnlyAllowAutonomousTickPose) | (value ? __PropertyMask_bOnlyAllowAutonomousTickPose : 0));
		}
	}

	public unsafe bool bIsAutonomousTickPose
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsAutonomousTickPose) & __PropertyMask_bIsAutonomousTickPose) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsAutonomousTickPose) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsAutonomousTickPose) & ~__PropertyMask_bIsAutonomousTickPose) | (value ? __PropertyMask_bIsAutonomousTickPose : 0));
		}
	}

	public unsafe bool bOldForceRefPose
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOldForceRefPose) & __PropertyMask_bOldForceRefPose) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOldForceRefPose) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOldForceRefPose) & ~__PropertyMask_bOldForceRefPose) | (value ? __PropertyMask_bOldForceRefPose : 0));
		}
	}

	public unsafe bool bShowPrePhysBones
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShowPrePhysBones) & __PropertyMask_bShowPrePhysBones) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShowPrePhysBones) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShowPrePhysBones) & ~__PropertyMask_bShowPrePhysBones) | (value ? __PropertyMask_bShowPrePhysBones : 0));
		}
	}

	public unsafe bool bRequiredBonesUpToDate
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRequiredBonesUpToDate) & __PropertyMask_bRequiredBonesUpToDate) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRequiredBonesUpToDate) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRequiredBonesUpToDate) & ~__PropertyMask_bRequiredBonesUpToDate) | (value ? __PropertyMask_bRequiredBonesUpToDate : 0));
		}
	}

	public unsafe bool bAnimTreeInitialised
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAnimTreeInitialised) & __PropertyMask_bAnimTreeInitialised) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAnimTreeInitialised) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAnimTreeInitialised) & ~__PropertyMask_bAnimTreeInitialised) | (value ? __PropertyMask_bAnimTreeInitialised : 0));
		}
	}

	public unsafe bool bIncludeComponentLocationIntoBounds
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIncludeComponentLocationIntoBounds) & __PropertyMask_bIncludeComponentLocationIntoBounds) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIncludeComponentLocationIntoBounds) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIncludeComponentLocationIntoBounds) & ~__PropertyMask_bIncludeComponentLocationIntoBounds) | (value ? __PropertyMask_bIncludeComponentLocationIntoBounds : 0));
		}
	}

	public unsafe bool bEnableLineCheckWithBounds
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableLineCheckWithBounds) & __PropertyMask_bEnableLineCheckWithBounds) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableLineCheckWithBounds) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableLineCheckWithBounds) & ~__PropertyMask_bEnableLineCheckWithBounds) | (value ? __PropertyMask_bEnableLineCheckWithBounds : 0));
		}
	}

	public unsafe bool bUseBendingElements_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseBendingElements_DEPRECATED) & __PropertyMask_bUseBendingElements_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseBendingElements_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseBendingElements_DEPRECATED) & ~__PropertyMask_bUseBendingElements_DEPRECATED) | (value ? __PropertyMask_bUseBendingElements_DEPRECATED : 0));
		}
	}

	public unsafe bool bUseTetrahedralConstraints_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseTetrahedralConstraints_DEPRECATED) & __PropertyMask_bUseTetrahedralConstraints_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseTetrahedralConstraints_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseTetrahedralConstraints_DEPRECATED) & ~__PropertyMask_bUseTetrahedralConstraints_DEPRECATED) | (value ? __PropertyMask_bUseTetrahedralConstraints_DEPRECATED : 0));
		}
	}

	public unsafe bool bUseThinShellVolumeConstraints_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseThinShellVolumeConstraints_DEPRECATED) & __PropertyMask_bUseThinShellVolumeConstraints_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseThinShellVolumeConstraints_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseThinShellVolumeConstraints_DEPRECATED) & ~__PropertyMask_bUseThinShellVolumeConstraints_DEPRECATED) | (value ? __PropertyMask_bUseThinShellVolumeConstraints_DEPRECATED : 0));
		}
	}

	public unsafe bool bUseSelfCollisions_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseSelfCollisions_DEPRECATED) & __PropertyMask_bUseSelfCollisions_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseSelfCollisions_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseSelfCollisions_DEPRECATED) & ~__PropertyMask_bUseSelfCollisions_DEPRECATED) | (value ? __PropertyMask_bUseSelfCollisions_DEPRECATED : 0));
		}
	}

	public unsafe bool bUseContinuousCollisionDetection_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseContinuousCollisionDetection_DEPRECATED) & __PropertyMask_bUseContinuousCollisionDetection_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseContinuousCollisionDetection_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseContinuousCollisionDetection_DEPRECATED) & ~__PropertyMask_bUseContinuousCollisionDetection_DEPRECATED) | (value ? __PropertyMask_bUseContinuousCollisionDetection_DEPRECATED : 0));
		}
	}

	public unsafe bool bPropagateCurvesToSlaves
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPropagateCurvesToSlaves) & __PropertyMask_bPropagateCurvesToSlaves) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPropagateCurvesToSlaves) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPropagateCurvesToSlaves) & ~__PropertyMask_bPropagateCurvesToSlaves) | (value ? __PropertyMask_bPropagateCurvesToSlaves : 0));
		}
	}

	public unsafe bool bSkipKinematicUpdateWhenInterpolating
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSkipKinematicUpdateWhenInterpolating) & __PropertyMask_bSkipKinematicUpdateWhenInterpolating) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSkipKinematicUpdateWhenInterpolating) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSkipKinematicUpdateWhenInterpolating) & ~__PropertyMask_bSkipKinematicUpdateWhenInterpolating) | (value ? __PropertyMask_bSkipKinematicUpdateWhenInterpolating : 0));
		}
	}

	public unsafe bool bSkipBoundsUpdateWhenInterpolating
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSkipBoundsUpdateWhenInterpolating) & __PropertyMask_bSkipBoundsUpdateWhenInterpolating) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSkipBoundsUpdateWhenInterpolating) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSkipBoundsUpdateWhenInterpolating) & ~__PropertyMask_bSkipBoundsUpdateWhenInterpolating) | (value ? __PropertyMask_bSkipBoundsUpdateWhenInterpolating : 0));
		}
	}

	public unsafe bool bMaybeShearingPose
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMaybeShearingPose) & __PropertyMask_bMaybeShearingPose) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMaybeShearingPose) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMaybeShearingPose) & ~__PropertyMask_bMaybeShearingPose) | (value ? __PropertyMask_bMaybeShearingPose : 0));
		}
	}

	public unsafe bool bNeedsQueuedAnimEventsDispatched
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNeedsQueuedAnimEventsDispatched) & __PropertyMask_bNeedsQueuedAnimEventsDispatched) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNeedsQueuedAnimEventsDispatched) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNeedsQueuedAnimEventsDispatched) & ~__PropertyMask_bNeedsQueuedAnimEventsDispatched) | (value ? __PropertyMask_bNeedsQueuedAnimEventsDispatched : 0));
		}
	}

	public unsafe ushort CachedAnimCurveUidVersion
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_CachedAnimCurveUidVersion);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_CachedAnimCurveUidVersion) = value;
		}
	}

	public unsafe float UniformMass_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_UniformMass_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_UniformMass_DEPRECATED) = value;
		}
	}

	public unsafe float TotalMass_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TotalMass_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TotalMass_DEPRECATED) = value;
		}
	}

	public unsafe float Density_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Density_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Density_DEPRECATED) = value;
		}
	}

	public unsafe float MinPerParticleMass_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinPerParticleMass_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinPerParticleMass_DEPRECATED) = value;
		}
	}

	public unsafe float ClothBlendWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ClothBlendWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ClothBlendWeight) = value;
		}
	}

	public unsafe float EdgeStiffness_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EdgeStiffness_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EdgeStiffness_DEPRECATED) = value;
		}
	}

	public unsafe float BendingStiffness_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BendingStiffness_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BendingStiffness_DEPRECATED) = value;
		}
	}

	public unsafe float AreaStiffness_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AreaStiffness_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AreaStiffness_DEPRECATED) = value;
		}
	}

	public unsafe float VolumeStiffness_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VolumeStiffness_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VolumeStiffness_DEPRECATED) = value;
		}
	}

	public unsafe float StrainLimitingStiffness_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StrainLimitingStiffness_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StrainLimitingStiffness_DEPRECATED) = value;
		}
	}

	public unsafe float ShapeTargetStiffness_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShapeTargetStiffness_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShapeTargetStiffness_DEPRECATED) = value;
		}
	}

	public unsafe bool bWaitForParallelClothTask
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bWaitForParallelClothTask);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bWaitForParallelClothTask) = value;
		}
	}

	public unsafe bool bUseRegionalSlaveBoneBounds
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseRegionalSlaveBoneBounds);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseRegionalSlaveBoneBounds) = value;
		}
	}

	public unsafe bool bUseCustomSlaveBoneBounds
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseCustomSlaveBoneBounds);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseCustomSlaveBoneBounds) = value;
		}
	}

	public TArray<FName> CustomSlaveBoneBoundsConcernedBones
	{
		get
		{
			FastCheckIsValid();
			return _CustomSlaveBoneBoundsConcernedBones ?? (_CustomSlaveBoneBoundsConcernedBones = new TArray<FName>(NativePtr + __PropertyOffset_CustomSlaveBoneBoundsConcernedBones, this));
		}
		set
		{
			CustomSlaveBoneBoundsConcernedBones.CopyAssign(value);
		}
	}

	public unsafe float CustomSlaveBoneBoundsExtension
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CustomSlaveBoneBoundsExtension);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CustomSlaveBoneBoundsExtension) = value;
		}
	}

	public TArray<FName> DisallowedAnimCurves
	{
		get
		{
			FastCheckIsValid();
			return _DisallowedAnimCurves ?? (_DisallowedAnimCurves = new TArray<FName>(NativePtr + __PropertyOffset_DisallowedAnimCurves, this));
		}
		set
		{
			DisallowedAnimCurves.CopyAssign(value);
		}
	}

	public unsafe UBodySetup? BodySetup
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBodySetup>((void**)(NativePtr + __PropertyOffset_BodySetup));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BodySetup), value);
		}
	}

	public FConstraintBrokenSignature OnConstraintBroken
	{
		get
		{
			FastCheckIsValid();
			return _OnConstraintBroken ?? (_OnConstraintBroken = new FConstraintBrokenSignature(NativePtr + __PropertyOffset_OnConstraintBroken, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnConstraintBroken, value?.NativePtr ?? 0);
		}
	}

	public unsafe float TeleportDistanceThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TeleportDistanceThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TeleportDistanceThreshold) = value;
		}
	}

	public unsafe float TeleportRotationThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TeleportRotationThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TeleportRotationThreshold) = value;
		}
	}

	public unsafe uint LastPoseTickFrame
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_LastPoseTickFrame);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_LastPoseTickFrame) = value;
		}
	}

	public FOnAnimInitialized OnAnimInitialized
	{
		get
		{
			FastCheckIsValid();
			return _OnAnimInitialized ?? (_OnAnimInitialized = new FOnAnimInitialized(NativePtr + __PropertyOffset_OnAnimInitialized, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnAnimInitialized, value?.NativePtr ?? 0);
		}
	}

	public unsafe bool EndGetHeadBondPos
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_EndGetHeadBondPos) & __PropertyMask_EndGetHeadBondPos) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_EndGetHeadBondPos) = (byte)((*(byte*)(NativePtr + __PropertyOffset_EndGetHeadBondPos) & ~__PropertyMask_EndGetHeadBondPos) | (value ? __PropertyMask_EndGetHeadBondPos : 0));
		}
	}

	public unsafe bool bRunPostUpdateTick
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRunPostUpdateTick);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRunPostUpdateTick) = value;
		}
	}

	public unsafe USkeletalMeshComponent? PrerequisiteComp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_PrerequisiteComp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PrerequisiteComp), value);
		}
	}

	public unsafe bool bBanMontage
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bBanMontage);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bBanMontage) = value;
		}
	}

	public unsafe bool bUseDelayComplete
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseDelayComplete) & __PropertyMask_bUseDelayComplete) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseDelayComplete) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseDelayComplete) & ~__PropertyMask_bUseDelayComplete) | (value ? __PropertyMask_bUseDelayComplete : 0));
		}
	}

	public unsafe bool bUpdateChildTransInDelayComplete
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUpdateChildTransInDelayComplete);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUpdateChildTransInDelayComplete) = value;
		}
	}

	public unsafe bool bUseKuroParallel
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseKuroParallel) & __PropertyMask_bUseKuroParallel) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseKuroParallel) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseKuroParallel) & ~__PropertyMask_bUseKuroParallel) | (value ? __PropertyMask_bUseKuroParallel : 0));
		}
	}

	public unsafe bool bConsumeAllRootMotion
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bConsumeAllRootMotion) & __PropertyMask_bConsumeAllRootMotion) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bConsumeAllRootMotion) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bConsumeAllRootMotion) & ~__PropertyMask_bConsumeAllRootMotion) | (value ? __PropertyMask_bConsumeAllRootMotion : 0));
		}
	}

	public unsafe bool bCacheFirstAnimInstance
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCacheFirstAnimInstance) & __PropertyMask_bCacheFirstAnimInstance) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCacheFirstAnimInstance) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCacheFirstAnimInstance) & ~__PropertyMask_bCacheFirstAnimInstance) | (value ? __PropertyMask_bCacheFirstAnimInstance : 0));
		}
	}

	public unsafe bool bUseAnimInstanceCachePool
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseAnimInstanceCachePool) & __PropertyMask_bUseAnimInstanceCachePool) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseAnimInstanceCachePool) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseAnimInstanceCachePool) & ~__PropertyMask_bUseAnimInstanceCachePool) | (value ? __PropertyMask_bUseAnimInstanceCachePool : 0));
		}
	}

	public unsafe float WeakenKawaiiFollow
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WeakenKawaiiFollow);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WeakenKawaiiFollow) = value;
		}
	}

	public unsafe bool bUseParallelSkelCtrlNodeEval
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseParallelSkelCtrlNodeEval) & __PropertyMask_bUseParallelSkelCtrlNodeEval) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseParallelSkelCtrlNodeEval) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseParallelSkelCtrlNodeEval) & ~__PropertyMask_bUseParallelSkelCtrlNodeEval) | (value ? __PropertyMask_bUseParallelSkelCtrlNodeEval : 0));
		}
	}

	public unsafe bool bEnableKuroClothSimulation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableKuroClothSimulation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableKuroClothSimulation) = value;
		}
	}

	public unsafe bool bRootMotionDebug
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRootMotionDebug);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRootMotionDebug) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USkeletalMeshComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USkeletalMeshComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateLODStatus_Outside()
	{
		__UpdateLODStatus_Outside_Internal(NativePtr);
	}

	public void UnlockKuroEvaluation()
	{
		__UnlockKuroEvaluation_Internal(NativePtr);
	}

	public void UnlinkAnimClassLayers(TSubclassOf<UAnimInstance> InClass)
	{
		__UnlinkAnimClassLayers_Internal(NativePtr, InClass._NativePtr);
	}

	public void UnbindClothFromMasterPoseComponent(bool bRestoreSimulationSpace = true)
	{
		__UnbindClothFromMasterPoseComponent_Internal(NativePtr, bRestoreSimulationSpace);
	}

	public void ToggleDisablePostProcessBlueprint()
	{
		__ToggleDisablePostProcessBlueprint_Internal(NativePtr);
	}

	public void TickSoftAssetLoading()
	{
		__TickSoftAssetLoading_Internal(NativePtr);
	}

	public void TestGetBoneSpaceTransforms()
	{
		__TestGetBoneSpaceTransforms_Internal(NativePtr);
	}

	public void TermBodiesBelow(FName ParentBoneName)
	{
		__TermBodiesBelow_Internal(NativePtr, ParentBoneName);
	}

	public void SuspendClothingSimulation()
	{
		__SuspendClothingSimulation_Internal(NativePtr);
	}

	public void Stop()
	{
		__Stop_Internal(NativePtr);
	}

	public void SetUseProxyDataBuffer(bool Use)
	{
		__SetUseProxyDataBuffer_Internal(NativePtr, Use);
	}

	public void SetUpdateClothInEditor(bool NewUpdateState)
	{
		__SetUpdateClothInEditor_Internal(NativePtr, NewUpdateState);
	}

	public void SetUpdateAnimationInEditor(bool NewUpdateState)
	{
		__SetUpdateAnimationInEditor_Internal(NativePtr, NewUpdateState);
	}

	public void SetTeleportRotationThreshold(float Threshold)
	{
		__SetTeleportRotationThreshold_Internal(NativePtr, Threshold);
	}

	public void SetTeleportDistanceThreshold(float Threshold)
	{
		__SetTeleportDistanceThreshold_Internal(NativePtr, Threshold);
	}

	public void SetSkeletalMeshScreenSizeCullRatio(float Value)
	{
		__SetSkeletalMeshScreenSizeCullRatio_Internal(NativePtr, Value);
	}

	public void SetRenderInKuroXRayPass(bool bValue)
	{
		__SetRenderInKuroXRayPass_Internal(NativePtr, bValue);
	}

	public void SetPosition(float InPos, bool bFireNotifies = true)
	{
		__SetPosition_Internal(NativePtr, InPos, bFireNotifies);
	}

	public void SetPlayRate(float Rate)
	{
		__SetPlayRate_Internal(NativePtr, Rate);
	}

	public void SetPhysicsBlendWeight(float PhysicsBlendWeight)
	{
		__SetPhysicsBlendWeight_Internal(NativePtr, PhysicsBlendWeight);
	}

	public void SetNotifyRigidBodyCollisionBelow(bool bNewNotifyRigidBodyCollision, FName BoneName = default(FName), bool bIncludeSelf = true)
	{
		__SetNotifyRigidBodyCollisionBelow_Internal(NativePtr, bNewNotifyRigidBodyCollision, BoneName, bIncludeSelf);
	}

	public void SetMorphTarget(FName MorphTargetName, float Value, bool bRemoveZeroWeight = true)
	{
		__SetMorphTarget_Internal(NativePtr, MorphTargetName, Value, bRemoveZeroWeight);
	}

	public void SetKuroXRayPenetrateCharacters(bool bValue)
	{
		__SetKuroXRayPenetrateCharacters_Internal(NativePtr, bValue);
	}

	public void SetKuroXRayOutlineWidth(float InWidth)
	{
		__SetKuroXRayOutlineWidth_Internal(NativePtr, InWidth);
	}

	public void SetKuroXRayOutlineMaterial(UMaterialInterface? InMaterial)
	{
		__SetKuroXRayOutlineMaterial_Internal(NativePtr, InMaterial?.NativePtr ?? IntPtr.Zero);
	}

	public void SetKuroXRayMaterial(UMaterialInterface? InMaterial)
	{
		__SetKuroXRayMaterial_Internal(NativePtr, InMaterial?.NativePtr ?? IntPtr.Zero);
	}

	public void SetKuroXRayDistance(float InDistance)
	{
		__SetKuroXRayDistance_Internal(NativePtr, InDistance);
	}

	public void SetKuroXRayColor(FLinearColor InKuroXRayColor)
	{
		__SetKuroXRayColor_Internal(NativePtr, InKuroXRayColor);
	}

	public void SetKuroSkipAnimNotifies(bool bInSkip)
	{
		__SetKuroSkipAnimNotifies_Internal(NativePtr, bInSkip);
	}

	public void SetForceDisableBoneBounds(bool InForceDisableBoneBounds = true)
	{
		__SetForceDisableBoneBounds_Internal(NativePtr, InForceDisableBoneBounds);
	}

	public void SetEnablePhysicsBlending(bool bNewBlendPhysics)
	{
		__SetEnablePhysicsBlending_Internal(NativePtr, bNewBlendPhysics);
	}

	public void SetEnableOverrideSkeletalMeshScreenSizeCullRatio(bool bValue)
	{
		__SetEnableOverrideSkeletalMeshScreenSizeCullRatio_Internal(NativePtr, bValue);
	}

	public void SetEnableGravityOnAllBodiesBelow(bool bEnableGravity, FName BoneName, bool bIncludeSelf = true)
	{
		__SetEnableGravityOnAllBodiesBelow_Internal(NativePtr, bEnableGravity, BoneName, bIncludeSelf);
	}

	public void SetEnableBodyGravity(bool bEnableGravity, FName BoneName)
	{
		__SetEnableBodyGravity_Internal(NativePtr, bEnableGravity, BoneName);
	}

	public unsafe void SetDynamicMaterialScalarParameterValue(int InMatIndex, in FName InParamName, float InValue)
	{
		fixed (FName* ptr = &InParamName)
		{
			void* ptr2 = ptr;
			__SetDynamicMaterialScalarParameterValue_Internal(NativePtr, InMatIndex, in InParamName, InValue);
		}
	}

	public void SetDisableWaterForToon(bool bValue)
	{
		__SetDisableWaterForToon_Internal(NativePtr, bValue);
	}

	public void SetDisablePostProcessBlueprint(bool bInDisablePostProcess)
	{
		__SetDisablePostProcessBlueprint_Internal(NativePtr, bInDisablePostProcess);
	}

	public void SetDisableAnimCurves(bool bInDisableAnimCurves)
	{
		__SetDisableAnimCurves_Internal(NativePtr, bInDisableAnimCurves);
	}

	public void SetDelayCompleteParallelEvaluation()
	{
		__SetDelayCompleteParallelEvaluation_Internal(NativePtr);
	}

	public void SetConstraintProfileForAll(FName ProfileName, bool bDefaultIfNotFound = false)
	{
		__SetConstraintProfileForAll_Internal(NativePtr, ProfileName, bDefaultIfNotFound);
	}

	public void SetConstraintProfile(FName JointName, FName ProfileName, bool bDefaultIfNotFound = false)
	{
		__SetConstraintProfile_Internal(NativePtr, JointName, ProfileName, bDefaultIfNotFound);
	}

	public void SetClothMaxDistanceScale(float Scale)
	{
		__SetClothMaxDistanceScale_Internal(NativePtr, Scale);
	}

	public void SetBodyNotifyRigidBodyCollision(bool bNewNotifyRigidBodyCollision, FName BoneName = default(FName))
	{
		__SetBodyNotifyRigidBodyCollision_Internal(NativePtr, bNewNotifyRigidBodyCollision, BoneName);
	}

	public void SetAnimClass(UClassStackOnlyPtr NewClass)
	{
		__SetAnimClass_Internal(NativePtr, NewClass._NativePtr);
	}

	public void SetAnimationRibbonAsset(UAnimationAsset? NewRibbonAsset)
	{
		__SetAnimationRibbonAsset_Internal(NativePtr, NewRibbonAsset?.NativePtr ?? IntPtr.Zero);
	}

	public void SetAnimationMode(EAnimationMode InAnimationMode)
	{
		__SetAnimationMode_Internal(NativePtr, InAnimationMode);
	}

	public void SetAnimation(UAnimationAsset? NewAnimToPlay)
	{
		__SetAnimation_Internal(NativePtr, NewAnimToPlay?.NativePtr ?? IntPtr.Zero);
	}

	public void SetAngularLimits(FName InBoneName, float Swing1LimitAngle, float TwistLimitAngle, float Swing2LimitAngle)
	{
		__SetAngularLimits_Internal(NativePtr, InBoneName, Swing1LimitAngle, TwistLimitAngle, Swing2LimitAngle);
	}

	public void SetAllowRigidBodyAnimNode(bool bInAllow, bool bReinitAnim = true)
	{
		__SetAllowRigidBodyAnimNode_Internal(NativePtr, bInAllow, bReinitAnim);
	}

	public void SetAllowedAnimCurvesEvaluation(in TArray<FName>? List, bool bAllow)
	{
		__SetAllowedAnimCurvesEvaluation_Internal(NativePtr, (List ?? new TArray<FName>()).NativePtr, bAllow);
	}

	public void SetAllowAnimCurveEvaluation(bool bInAllow)
	{
		__SetAllowAnimCurveEvaluation_Internal(NativePtr, bInAllow);
	}

	public void SetAllMotorsAngularVelocityDrive(bool bEnableSwingDrive, bool bEnableTwistDrive, bool bSkipCustomPhysicsType = false)
	{
		__SetAllMotorsAngularVelocityDrive_Internal(NativePtr, bEnableSwingDrive, bEnableTwistDrive, bSkipCustomPhysicsType);
	}

	public void SetAllMotorsAngularPositionDrive(bool bEnableSwingDrive, bool bEnableTwistDrive, bool bSkipCustomPhysicsType = false)
	{
		__SetAllMotorsAngularPositionDrive_Internal(NativePtr, bEnableSwingDrive, bEnableTwistDrive, bSkipCustomPhysicsType);
	}

	public void SetAllMotorsAngularDriveParams(float InSpring, float InDamping, float InForceLimit, bool bSkipCustomPhysicsType = false)
	{
		__SetAllMotorsAngularDriveParams_Internal(NativePtr, InSpring, InDamping, InForceLimit, bSkipCustomPhysicsType);
	}

	public void SetAllBodiesSimulatePhysics(bool bNewSimulate)
	{
		__SetAllBodiesSimulatePhysics_Internal(NativePtr, bNewSimulate);
	}

	public void SetAllBodiesPhysicsBlendWeight(float PhysicsBlendWeight, bool bSkipCustomPhysicsType = false)
	{
		__SetAllBodiesPhysicsBlendWeight_Internal(NativePtr, PhysicsBlendWeight, bSkipCustomPhysicsType);
	}

	public unsafe void SetAllBodiesBelowSimulatePhysics(in FName InBoneName, bool bNewSimulate, bool bIncludeSelf = true)
	{
		fixed (FName* ptr = &InBoneName)
		{
			void* ptr2 = ptr;
			__SetAllBodiesBelowSimulatePhysics_Internal(NativePtr, in InBoneName, bNewSimulate, bIncludeSelf);
		}
	}

	public unsafe void SetAllBodiesBelowPhysicsBlendWeight(in FName InBoneName, float PhysicsBlendWeight, bool bSkipCustomPhysicsType = false, bool bIncludeSelf = true)
	{
		fixed (FName* ptr = &InBoneName)
		{
			void* ptr2 = ptr;
			__SetAllBodiesBelowPhysicsBlendWeight_Internal(NativePtr, in InBoneName, PhysicsBlendWeight, bSkipCustomPhysicsType, bIncludeSelf);
		}
	}

	public void ResumeClothingSimulation()
	{
		__ResumeClothingSimulation_Internal(NativePtr);
	}

	public void ResetEvaluationDebugStatistics()
	{
		__ResetEvaluationDebugStatistics_Internal(NativePtr);
	}

	public void ResetClothTeleportMode()
	{
		__ResetClothTeleportMode_Internal(NativePtr);
	}

	public void ResetAllowedAnimCurveEvaluation()
	{
		__ResetAllowedAnimCurveEvaluation_Internal(NativePtr);
	}

	public void ResetAllBodiesSimulatePhysics()
	{
		__ResetAllBodiesSimulatePhysics_Internal(NativePtr);
	}

	public void RegisterKuroCharPostUpdateTickFun(bool bRegister)
	{
		__RegisterKuroCharPostUpdateTickFun_Internal(NativePtr, bRegister);
	}

	public void RecreateKuroCloth()
	{
		__RecreateKuroCloth_Internal(NativePtr);
	}

	public void PlayAnimation(UAnimationAsset? NewAnimToPlay, bool bLooping)
	{
		__PlayAnimation_Internal(NativePtr, NewAnimToPlay?.NativePtr ?? IntPtr.Zero, bLooping);
	}

	public void Play(bool bLooping)
	{
		__Play_Internal(NativePtr, bLooping);
	}

	public void OverrideAnimationData(UAnimationAsset? InAnimToPlay, bool bIsLooping = true, bool bIsPlaying = true, float Position = 0f, float PlayRate = 1f)
	{
		__OverrideAnimationData_Internal(NativePtr, InAnimToPlay?.NativePtr ?? IntPtr.Zero, bIsLooping, bIsPlaying, Position, PlayRate);
	}

	public bool NeedsKuroBoneVisibilityUpdate(FName BoneName, bool bHidden)
	{
		return __NeedsKuroBoneVisibilityUpdate_Internal(NativePtr, BoneName, bHidden);
	}

	public void LinkAnimGraphByTag(FName InTag, TSubclassOf<UAnimInstance> InClass)
	{
		__LinkAnimGraphByTag_Internal(NativePtr, InTag, InClass._NativePtr);
	}

	public void LinkAnimClassLayers(TSubclassOf<UAnimInstance> InClass)
	{
		__LinkAnimClassLayers_Internal(NativePtr, InClass._NativePtr);
	}

	public void Kuro_UpdateRootMotionParams()
	{
		__Kuro_UpdateRootMotionParams_Internal(NativePtr);
	}

	public unsafe bool K2_GetClosestPointOnPhysicsAsset(in FVector WorldPosition, ref FVector ClosestWorldPosition, ref FVector Normal, ref FName BoneName, ref float Distance)
	{
		fixed (FVector* ptr = &ClosestWorldPosition)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &Normal)
			{
				void* ptr4 = ptr3;
				fixed (FName* ptr5 = &BoneName)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &Distance)
					{
						void* ptr8 = ptr7;
						return __K2_GetClosestPointOnPhysicsAsset_Internal(NativePtr, in WorldPosition, ref ClosestWorldPosition, ref Normal, ref BoneName, ref Distance);
					}
				}
			}
		}
	}

	public bool IsPlaying()
	{
		return __IsPlaying_Internal(NativePtr);
	}

	public bool IsClothingSimulationSuspended()
	{
		return __IsClothingSimulationSuspended_Internal(NativePtr);
	}

	public bool IsBodyGravityEnabled(FName BoneName)
	{
		return __IsBodyGravityEnabled_Internal(NativePtr, BoneName);
	}

	public bool HasValidAnimationInstance()
	{
		return __HasValidAnimationInstance_Internal(NativePtr);
	}

	public float GetTeleportRotationThreshold()
	{
		return __GetTeleportRotationThreshold_Internal(NativePtr);
	}

	public float GetTeleportDistanceThreshold()
	{
		return __GetTeleportDistanceThreshold_Internal(NativePtr);
	}

	public float GetSkeletalMeshScreenSizeCullRatio()
	{
		return __GetSkeletalMeshScreenSizeCullRatio_Internal(NativePtr);
	}

	public FVector GetSkeletalCenterOfMass()
	{
		return __GetSkeletalCenterOfMass_Internal(NativePtr);
	}

	public bool GetRenderInKuroXRayPass()
	{
		return __GetRenderInKuroXRayPass_Internal(NativePtr);
	}

	public FVectorDouble GetRefBoneWorldPosition(FName BoneName)
	{
		return __GetRefBoneWorldPosition_Internal(NativePtr, BoneName);
	}

	public FVectorDouble GetRefBoneComponentPosition(FName BoneName)
	{
		return __GetRefBoneComponentPosition_Internal(NativePtr, BoneName);
	}

	public UAnimInstance? GetPostProcessInstance()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(__GetPostProcessInstance_Internal(NativePtr));
	}

	public float GetPosition()
	{
		return __GetPosition_Internal(NativePtr);
	}

	public float GetPlayRate()
	{
		return __GetPlayRate_Internal(NativePtr);
	}

	public TArray<string> GetMorphTargetNames()
	{
		return new TArray<string>(__GetMorphTargetNames_Internal(NativePtr), null);
	}

	public float GetMorphTarget(FName MorphTargetName)
	{
		return __GetMorphTarget_Internal(NativePtr, MorphTargetName);
	}

	public UAnimInstance? GetLinkedAnimLayerInstanceByGroup(FName InGroup)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(__GetLinkedAnimLayerInstanceByGroup_Internal(NativePtr, InGroup));
	}

	public UAnimInstance? GetLinkedAnimLayerInstanceByClass(TSubclassOf<UAnimInstance> InClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(__GetLinkedAnimLayerInstanceByClass_Internal(NativePtr, InClass._NativePtr));
	}

	public void GetLinkedAnimGraphInstancesByTag(FName InTag, ref TArray<UAnimInstance>? OutLinkedInstances)
	{
		__GetLinkedAnimGraphInstancesByTag_Internal(NativePtr, InTag, (OutLinkedInstances ?? new TArray<UAnimInstance>()).NativePtr);
	}

	public UAnimInstance? GetLinkedAnimGraphInstanceByTag(FName InTag)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(__GetLinkedAnimGraphInstanceByTag_Internal(NativePtr, InTag));
	}

	public bool GetKuroXRayPenetrateCharacters()
	{
		return __GetKuroXRayPenetrateCharacters_Internal(NativePtr);
	}

	public float GetKuroXRayOutlineWidth()
	{
		return __GetKuroXRayOutlineWidth_Internal(NativePtr);
	}

	public UMaterialInterface? GetKuroXRayOutlineMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__GetKuroXRayOutlineMaterial_Internal(NativePtr));
	}

	public UMaterialInterface? GetKuroXRayMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__GetKuroXRayMaterial_Internal(NativePtr));
	}

	public float GetKuroXRayDistance()
	{
		return __GetKuroXRayDistance_Internal(NativePtr);
	}

	public FVector4 GetKuroXRayColor()
	{
		return __GetKuroXRayColor_Internal(NativePtr);
	}

	public bool GetKuroSkipAnimNotifies()
	{
		return __GetKuroSkipAnimNotifies_Internal(NativePtr);
	}

	public bool GetEnableOverrideSkeletalMeshScreenSizeCullRatio()
	{
		return __GetEnableOverrideSkeletalMeshScreenSizeCullRatio_Internal(NativePtr);
	}

	public bool GetDisablePostProcessBlueprint()
	{
		return __GetDisablePostProcessBlueprint_Internal(NativePtr);
	}

	public bool GetDisableAnimCurves()
	{
		return __GetDisableAnimCurves_Internal(NativePtr);
	}

	public unsafe void GetCurrentJointAngles(FName InBoneName, ref float Swing1Angle, ref float TwistAngle, ref float Swing2Angle)
	{
		fixed (float* ptr = &Swing1Angle)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &TwistAngle)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &Swing2Angle)
				{
					void* ptr6 = ptr5;
					__GetCurrentJointAngles_Internal(NativePtr, InBoneName, ref Swing1Angle, ref TwistAngle, ref Swing2Angle);
				}
			}
		}
	}

	public float GetClothMaxDistanceScale()
	{
		return __GetClothMaxDistanceScale_Internal(NativePtr);
	}

	public float GetBoneMass(FName BoneName = default(FName), bool bScaleMass = true)
	{
		return __GetBoneMass_Internal(NativePtr, BoneName, bScaleMass);
	}

	public byte GetAnimInstanceUpdateState()
	{
		return __GetAnimInstanceUpdateState_Internal(NativePtr);
	}

	public UAnimInstance? GetAnimInstance()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(__GetAnimInstance_Internal(NativePtr));
	}

	public UClassStackOnlyPtr GetAnimClass()
	{
		return __GetAnimClass_Internal(NativePtr);
	}

	public TEnumAsByte<EAnimationMode> GetAnimationMode()
	{
		return __GetAnimationMode_Internal(NativePtr);
	}

	public bool GetAllowRigidBodyAnimNode()
	{
		return __GetAllowRigidBodyAnimNode_Internal(NativePtr);
	}

	public bool GetAllowedAnimCurveEvaluate()
	{
		return __GetAllowedAnimCurveEvaluate_Internal(NativePtr);
	}

	public void ForceUpdateAnimation(float DeltaTime, bool bNeedsValidRootMotion)
	{
		__ForceUpdateAnimation_Internal(NativePtr, DeltaTime, bNeedsValidRootMotion);
	}

	public void ForceClothNextUpdateTeleportAndReset()
	{
		__ForceClothNextUpdateTeleportAndReset_Internal(NativePtr);
	}

	public void ForceClothNextUpdateTeleport()
	{
		__ForceClothNextUpdateTeleport_Internal(NativePtr);
	}

	public FName FindConstraintBoneName(int ConstraintIndex)
	{
		return __FindConstraintBoneName_Internal(NativePtr, ConstraintIndex);
	}

	public void EnableTickGetHeadBonePos(bool Enable)
	{
		__EnableTickGetHeadBonePos_Internal(NativePtr, Enable);
	}

	public bool DisableWaterForToon()
	{
		return __DisableWaterForToon_Internal(NativePtr);
	}

	public void DestroyKuroClothSimulation()
	{
		__DestroyKuroClothSimulation_Internal(NativePtr);
	}

	public void DealCompleteParallelEvaluation()
	{
		__DealCompleteParallelEvaluation_Internal(NativePtr);
	}

	public void CreateKuroClothSimulation()
	{
		__CreateKuroClothSimulation_Internal(NativePtr);
	}

	public void ClearMorphTargets()
	{
		__ClearMorphTargets_Internal(NativePtr);
	}

	public void BreakConstraint(FVector Impulse, FVector HitLocation, FName InBoneName)
	{
		__BreakConstraint_Internal(NativePtr, Impulse, HitLocation, InBoneName);
	}

	public void BindClothToMasterPoseComponent()
	{
		__BindClothToMasterPoseComponent_Internal(NativePtr);
	}

	public bool AnimPoseTickedThisFrame()
	{
		return __AnimPoseTickedThisFrame_Internal(NativePtr);
	}

	public void AllowAnimCurveEvaluation(FName NameOfCurve, bool bAllow)
	{
		__AllowAnimCurveEvaluation_Internal(NativePtr, NameOfCurve, bAllow);
	}

	public void AddImpulseToAllBodiesBelow(FVector Impulse, FName BoneName = default(FName), bool bVelChange = false, bool bIncludeSelf = true)
	{
		__AddImpulseToAllBodiesBelow_Internal(NativePtr, Impulse, BoneName, bVelChange, bIncludeSelf);
	}

	public void AddForceToAllBodiesBelow(FVector Force, FName BoneName = default(FName), bool bAccelChange = false, bool bIncludeSelf = true)
	{
		__AddForceToAllBodiesBelow_Internal(NativePtr, Force, BoneName, bAccelChange, bIncludeSelf);
	}

	public unsafe void AccumulateAllBodiesBelowPhysicsBlendWeight(in FName InBoneName, float AddPhysicsBlendWeight, bool bSkipCustomPhysicsType = false)
	{
		fixed (FName* ptr = &InBoneName)
		{
			void* ptr2 = ptr;
			__AccumulateAllBodiesBelowPhysicsBlendWeight_Internal(NativePtr, in InBoneName, AddPhysicsBlendWeight, bSkipCustomPhysicsType);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateLODStatus_Outside_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnlockKuroEvaluation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnlinkAnimClassLayers_Internal(nint @this, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnbindClothFromMasterPoseComponent_Internal(nint @this, bool bRestoreSimulationSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleDisablePostProcessBlueprint_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TickSoftAssetLoading_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TestGetBoneSpaceTransforms_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TermBodiesBelow_Internal(nint @this, FName ParentBoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SuspendClothingSimulation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Stop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseProxyDataBuffer_Internal(nint @this, bool Use);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUpdateClothInEditor_Internal(nint @this, bool NewUpdateState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUpdateAnimationInEditor_Internal(nint @this, bool NewUpdateState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTeleportRotationThreshold_Internal(nint @this, float Threshold);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTeleportDistanceThreshold_Internal(nint @this, float Threshold);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSkeletalMeshScreenSizeCullRatio_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderInKuroXRayPass_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPosition_Internal(nint @this, float InPos, bool bFireNotifies);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlayRate_Internal(nint @this, float Rate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPhysicsBlendWeight_Internal(nint @this, float PhysicsBlendWeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNotifyRigidBodyCollisionBelow_Internal(nint @this, bool bNewNotifyRigidBodyCollision, FName BoneName, bool bIncludeSelf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMorphTarget_Internal(nint @this, FName MorphTargetName, float Value, bool bRemoveZeroWeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroXRayPenetrateCharacters_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroXRayOutlineWidth_Internal(nint @this, float InWidth);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroXRayOutlineMaterial_Internal(nint @this, nint InMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroXRayMaterial_Internal(nint @this, nint InMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroXRayDistance_Internal(nint @this, float InDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroXRayColor_Internal(nint @this, FLinearColor InKuroXRayColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroSkipAnimNotifies_Internal(nint @this, bool bInSkip);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceDisableBoneBounds_Internal(nint @this, bool InForceDisableBoneBounds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnablePhysicsBlending_Internal(nint @this, bool bNewBlendPhysics);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableOverrideSkeletalMeshScreenSizeCullRatio_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableGravityOnAllBodiesBelow_Internal(nint @this, bool bEnableGravity, FName BoneName, bool bIncludeSelf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableBodyGravity_Internal(nint @this, bool bEnableGravity, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDynamicMaterialScalarParameterValue_Internal(nint @this, int InMatIndex, in FName InParamName, float InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDisableWaterForToon_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDisablePostProcessBlueprint_Internal(nint @this, bool bInDisablePostProcess);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDisableAnimCurves_Internal(nint @this, bool bInDisableAnimCurves);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDelayCompleteParallelEvaluation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetConstraintProfileForAll_Internal(nint @this, FName ProfileName, bool bDefaultIfNotFound);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetConstraintProfile_Internal(nint @this, FName JointName, FName ProfileName, bool bDefaultIfNotFound);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetClothMaxDistanceScale_Internal(nint @this, float Scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBodyNotifyRigidBodyCollision_Internal(nint @this, bool bNewNotifyRigidBodyCollision, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimClass_Internal(nint @this, nint NewClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimationRibbonAsset_Internal(nint @this, nint NewRibbonAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimationMode_Internal(nint @this, TEnumAsByte<EAnimationMode> InAnimationMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimation_Internal(nint @this, nint NewAnimToPlay);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAngularLimits_Internal(nint @this, FName InBoneName, float Swing1LimitAngle, float TwistLimitAngle, float Swing2LimitAngle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllowRigidBodyAnimNode_Internal(nint @this, bool bInAllow, bool bReinitAnim);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllowedAnimCurvesEvaluation_Internal(nint @this, nint List, bool bAllow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllowAnimCurveEvaluation_Internal(nint @this, bool bInAllow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllMotorsAngularVelocityDrive_Internal(nint @this, bool bEnableSwingDrive, bool bEnableTwistDrive, bool bSkipCustomPhysicsType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllMotorsAngularPositionDrive_Internal(nint @this, bool bEnableSwingDrive, bool bEnableTwistDrive, bool bSkipCustomPhysicsType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllMotorsAngularDriveParams_Internal(nint @this, float InSpring, float InDamping, float InForceLimit, bool bSkipCustomPhysicsType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllBodiesSimulatePhysics_Internal(nint @this, bool bNewSimulate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllBodiesPhysicsBlendWeight_Internal(nint @this, float PhysicsBlendWeight, bool bSkipCustomPhysicsType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllBodiesBelowSimulatePhysics_Internal(nint @this, in FName InBoneName, bool bNewSimulate, bool bIncludeSelf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllBodiesBelowPhysicsBlendWeight_Internal(nint @this, in FName InBoneName, float PhysicsBlendWeight, bool bSkipCustomPhysicsType, bool bIncludeSelf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResumeClothingSimulation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetEvaluationDebugStatistics_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetClothTeleportMode_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetAllowedAnimCurveEvaluation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetAllBodiesSimulatePhysics_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterKuroCharPostUpdateTickFun_Internal(nint @this, bool bRegister);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RecreateKuroCloth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayAnimation_Internal(nint @this, nint NewAnimToPlay, bool bLooping);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Play_Internal(nint @this, bool bLooping);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OverrideAnimationData_Internal(nint @this, nint InAnimToPlay, bool bIsLooping, bool bIsPlaying, float Position, float PlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NeedsKuroBoneVisibilityUpdate_Internal(nint @this, FName BoneName, bool bHidden);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LinkAnimGraphByTag_Internal(nint @this, FName InTag, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LinkAnimClassLayers_Internal(nint @this, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Kuro_UpdateRootMotionParams_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_GetClosestPointOnPhysicsAsset_Internal(nint @this, in FVector WorldPosition, ref FVector ClosestWorldPosition, ref FVector Normal, ref FName BoneName, ref float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlaying_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsClothingSimulationSuspended_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsBodyGravityEnabled_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasValidAnimationInstance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTeleportRotationThreshold_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTeleportDistanceThreshold_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSkeletalMeshScreenSizeCullRatio_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetSkeletalCenterOfMass_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRenderInKuroXRayPass_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __GetRefBoneWorldPosition_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __GetRefBoneComponentPosition_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPostProcessInstance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPlayRate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMorphTargetNames_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMorphTarget_Internal(nint @this, FName MorphTargetName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLinkedAnimLayerInstanceByGroup_Internal(nint @this, FName InGroup);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLinkedAnimLayerInstanceByClass_Internal(nint @this, nint InClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetLinkedAnimGraphInstancesByTag_Internal(nint @this, FName InTag, nint OutLinkedInstances);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLinkedAnimGraphInstanceByTag_Internal(nint @this, FName InTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetKuroXRayPenetrateCharacters_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetKuroXRayOutlineWidth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetKuroXRayOutlineMaterial_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetKuroXRayMaterial_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetKuroXRayDistance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __GetKuroXRayColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetKuroSkipAnimNotifies_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetEnableOverrideSkeletalMeshScreenSizeCullRatio_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetDisablePostProcessBlueprint_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetDisableAnimCurves_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetCurrentJointAngles_Internal(nint @this, FName InBoneName, ref float Swing1Angle, ref float TwistAngle, ref float Swing2Angle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetClothMaxDistanceScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetBoneMass_Internal(nint @this, FName BoneName, bool bScaleMass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern byte __GetAnimInstanceUpdateState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAnimInstance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAnimClass_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<EAnimationMode> __GetAnimationMode_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAllowRigidBodyAnimNode_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAllowedAnimCurveEvaluate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceUpdateAnimation_Internal(nint @this, float DeltaTime, bool bNeedsValidRootMotion);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceClothNextUpdateTeleportAndReset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceClothNextUpdateTeleport_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __FindConstraintBoneName_Internal(nint @this, int ConstraintIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableTickGetHeadBonePos_Internal(nint @this, bool Enable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DisableWaterForToon_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyKuroClothSimulation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DealCompleteParallelEvaluation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CreateKuroClothSimulation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearMorphTargets_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakConstraint_Internal(nint @this, FVector Impulse, FVector HitLocation, FName InBoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindClothToMasterPoseComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AnimPoseTickedThisFrame_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AllowAnimCurveEvaluation_Internal(nint @this, FName NameOfCurve, bool bAllow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddImpulseToAllBodiesBelow_Internal(nint @this, FVector Impulse, FName BoneName, bool bVelChange, bool bIncludeSelf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddForceToAllBodiesBelow_Internal(nint @this, FVector Force, FName BoneName, bool bAccelChange, bool bIncludeSelf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AccumulateAllBodiesBelowPhysicsBlendWeight_Internal(nint @this, in FName InBoneName, float AddPhysicsBlendWeight, bool bSkipCustomPhysicsType);

	static USkeletalMeshComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SkeletalMeshComponent");
	}

	protected USkeletalMeshComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
