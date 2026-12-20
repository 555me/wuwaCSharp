#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SkeletalMesh")]
[UnrealStructLayout(5056, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 5056)]
public class USkeletalMesh : UStreamableRenderAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SkeletalMesh";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Skeleton;

	internal static int __PropertyOffset_bEnableBoneFold;

	internal static int __PropertyOffset_UseKneeTransparency;

	internal static int __PropertyOffset_UseCustomBonePosition;

	internal static int __PropertyOffset_CustomBoneNamesIndices;

	private TMap<FName, int>? _CustomBoneNamesIndices;

	internal static int __PropertyOffset_HeadBoneName;

	internal static int __PropertyOffset_LODBoneFoldMapping;

	private TArray<int>? _LODBoneFoldMapping;

	internal static int __PropertyOffset_ImportedBounds;

	internal static int __PropertyOffset_ExtendedBounds;

	internal static int __PropertyOffset_ImportedBoundsScale;

	internal static int __PropertyOffset_PositiveBoundsExtension;

	internal static int __PropertyOffset_NegativeBoundsExtension;

	internal static int __PropertyOffset_bEnableBoneBounds;

	internal static int __PropertyOffset_BoneBoundsExtension;

	internal static int __PropertyOffset_bBoneBoundsApplyBounds;

	internal static int __PropertyOffset_bSkipCullVelocity;

	internal static int __PropertyOffset_bForceUseExpandedTexcoords;

	internal static int __PropertyOffset_NumSectionsBeforeCook;

	internal static int __PropertyOffset_NumSectionsAfterCooked;

	internal static int __PropertyOffset_Materials;

	private TArray<FSkeletalMaterial>? _Materials;

	internal static int __PropertyOffset_ScreenSizeCullRatio;

	internal static int __PropertyOffset_bUseKuroLODDistance;

	internal static int __PropertyOffset_SkelMirrorAxis;

	internal static int __PropertyOffset_SkelMirrorFlipAxis;

	internal static int __PropertyOffset_bUseFullPrecisionUVs_DEPRECATED;

	internal static byte __PropertyMask_bUseFullPrecisionUVs_DEPRECATED;

	internal static int __PropertyOffset_bUseHighPrecisionTangentBasis_DEPRECATED;

	internal static byte __PropertyMask_bUseHighPrecisionTangentBasis_DEPRECATED;

	internal static int __PropertyOffset_bHasBeenSimplified;

	internal static byte __PropertyMask_bHasBeenSimplified;

	internal static int __PropertyOffset_bHasVertexColors;

	internal static byte __PropertyMask_bHasVertexColors;

	internal static int __PropertyOffset_bEnablePerPolyCollision;

	internal static byte __PropertyMask_bEnablePerPolyCollision;

	internal static int __PropertyOffset_BodySetup;

	internal static int __PropertyOffset_PhysicsAsset;

	internal static int __PropertyOffset_ShadowPhysicsAsset;

	internal static int __PropertyOffset_KuroMorphTargetsAssetPath;

	private FSoftObjectPath? _KuroMorphTargetsAssetPath;

	internal static int __PropertyOffset_PostProcessAnimBlueprint;

	public unsafe USkeleton? Skeleton
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeleton>((void**)(NativePtr + __PropertyOffset_Skeleton));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Skeleton), value);
		}
	}

	public unsafe bool bEnableBoneFold
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableBoneFold);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableBoneFold) = value;
		}
	}

	public unsafe bool UseKneeTransparency
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseKneeTransparency);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseKneeTransparency) = value;
		}
	}

	public unsafe bool UseCustomBonePosition
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseCustomBonePosition);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseCustomBonePosition) = value;
		}
	}

	public TMap<FName, int> CustomBoneNamesIndices
	{
		get
		{
			FastCheckIsValid();
			return _CustomBoneNamesIndices ?? (_CustomBoneNamesIndices = new TMap<FName, int>(NativePtr + __PropertyOffset_CustomBoneNamesIndices, this));
		}
		set
		{
			CustomBoneNamesIndices.CopyAssign(value);
		}
	}

	public unsafe FName HeadBoneName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_HeadBoneName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_HeadBoneName) = value;
		}
	}

	public TArray<int> LODBoneFoldMapping
	{
		get
		{
			FastCheckIsValid();
			return _LODBoneFoldMapping ?? (_LODBoneFoldMapping = new TArray<int>(NativePtr + __PropertyOffset_LODBoneFoldMapping, this));
		}
		set
		{
			LODBoneFoldMapping.CopyAssign(value);
		}
	}

	public unsafe FBoxSphereBounds ImportedBounds
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_ImportedBounds);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_ImportedBounds) = value;
		}
	}

	public unsafe FBoxSphereBounds ExtendedBounds
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_ExtendedBounds);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_ExtendedBounds) = value;
		}
	}

	public unsafe float ImportedBoundsScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ImportedBoundsScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ImportedBoundsScale) = value;
		}
	}

	public unsafe FVector PositiveBoundsExtension
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PositiveBoundsExtension);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PositiveBoundsExtension) = value;
		}
	}

	public unsafe FVector NegativeBoundsExtension
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_NegativeBoundsExtension);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_NegativeBoundsExtension) = value;
		}
	}

	public unsafe bool bEnableBoneBounds
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableBoneBounds);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableBoneBounds) = value;
		}
	}

	public unsafe float BoneBoundsExtension
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BoneBoundsExtension);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BoneBoundsExtension) = value;
		}
	}

	public unsafe bool bBoneBoundsApplyBounds
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bBoneBoundsApplyBounds);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bBoneBoundsApplyBounds) = value;
		}
	}

	public unsafe bool bSkipCullVelocity
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSkipCullVelocity);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSkipCullVelocity) = value;
		}
	}

	public unsafe bool bForceUseExpandedTexcoords
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceUseExpandedTexcoords);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceUseExpandedTexcoords) = value;
		}
	}

	public unsafe int NumSectionsBeforeCook
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumSectionsBeforeCook);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumSectionsBeforeCook) = value;
		}
	}

	public unsafe int NumSectionsAfterCooked
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumSectionsAfterCooked);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumSectionsAfterCooked) = value;
		}
	}

	public TArray<FSkeletalMaterial> Materials
	{
		get
		{
			FastCheckIsValid();
			return _Materials ?? (_Materials = new TArray<FSkeletalMaterial>(NativePtr + __PropertyOffset_Materials, this));
		}
		set
		{
			Materials.CopyAssign(value);
		}
	}

	public unsafe float ScreenSizeCullRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ScreenSizeCullRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ScreenSizeCullRatio) = value;
		}
	}

	public unsafe bool bUseKuroLODDistance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseKuroLODDistance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseKuroLODDistance) = value;
		}
	}

	public unsafe TEnumAsByte<EAxis> SkelMirrorAxis
	{
		get
		{
			return *(TEnumAsByte<EAxis>*)(NativePtr + __PropertyOffset_SkelMirrorAxis);
		}
		set
		{
			*(TEnumAsByte<EAxis>*)(NativePtr + __PropertyOffset_SkelMirrorAxis) = value;
		}
	}

	public unsafe TEnumAsByte<EAxis> SkelMirrorFlipAxis
	{
		get
		{
			return *(TEnumAsByte<EAxis>*)(NativePtr + __PropertyOffset_SkelMirrorFlipAxis);
		}
		set
		{
			*(TEnumAsByte<EAxis>*)(NativePtr + __PropertyOffset_SkelMirrorFlipAxis) = value;
		}
	}

	public unsafe bool bUseFullPrecisionUVs_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseFullPrecisionUVs_DEPRECATED) & __PropertyMask_bUseFullPrecisionUVs_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseFullPrecisionUVs_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseFullPrecisionUVs_DEPRECATED) & ~__PropertyMask_bUseFullPrecisionUVs_DEPRECATED) | (value ? __PropertyMask_bUseFullPrecisionUVs_DEPRECATED : 0));
		}
	}

	public unsafe bool bUseHighPrecisionTangentBasis_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseHighPrecisionTangentBasis_DEPRECATED) & __PropertyMask_bUseHighPrecisionTangentBasis_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseHighPrecisionTangentBasis_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseHighPrecisionTangentBasis_DEPRECATED) & ~__PropertyMask_bUseHighPrecisionTangentBasis_DEPRECATED) | (value ? __PropertyMask_bUseHighPrecisionTangentBasis_DEPRECATED : 0));
		}
	}

	public unsafe bool bHasBeenSimplified
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasBeenSimplified) & __PropertyMask_bHasBeenSimplified) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasBeenSimplified) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasBeenSimplified) & ~__PropertyMask_bHasBeenSimplified) | (value ? __PropertyMask_bHasBeenSimplified : 0));
		}
	}

	public unsafe bool bHasVertexColors
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasVertexColors) & __PropertyMask_bHasVertexColors) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasVertexColors) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasVertexColors) & ~__PropertyMask_bHasVertexColors) | (value ? __PropertyMask_bHasVertexColors : 0));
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

	public unsafe UPhysicsAsset? PhysicsAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicsAsset>((void**)(NativePtr + __PropertyOffset_PhysicsAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PhysicsAsset), value);
		}
	}

	public unsafe UPhysicsAsset? ShadowPhysicsAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicsAsset>((void**)(NativePtr + __PropertyOffset_ShadowPhysicsAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ShadowPhysicsAsset), value);
		}
	}

	public FSoftObjectPath KuroMorphTargetsAssetPath
	{
		get
		{
			FastCheckIsValid();
			return _KuroMorphTargetsAssetPath ?? (_KuroMorphTargetsAssetPath = new FSoftObjectPath(NativePtr + __PropertyOffset_KuroMorphTargetsAssetPath, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), NativePtr + __PropertyOffset_KuroMorphTargetsAssetPath, value.NativePtr);
		}
	}

	public unsafe TSubclassOf<UAnimInstance> PostProcessAnimBlueprint
	{
		get
		{
			return *(TSubclassOf<UAnimInstance>*)(NativePtr + __PropertyOffset_PostProcessAnimBlueprint);
		}
		set
		{
			*(TSubclassOf<UAnimInstance>*)(NativePtr + __PropertyOffset_PostProcessAnimBlueprint) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USkeletalMesh()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USkeletalMesh(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateUVChannelData(bool bResetOverrides)
	{
		__UpdateUVChannelData_Internal(NativePtr, bResetOverrides);
	}

	public void SetPreviewMaterials(in TArray<UMaterialInterface>? InMaterials)
	{
		__SetPreviewMaterials_Internal(NativePtr, (InMaterials ?? new TArray<UMaterialInterface>()).NativePtr);
	}

	public void SetEnableBoneBounds(bool bEnable)
	{
		__SetEnableBoneBounds_Internal(NativePtr, bEnable);
	}

	public void SetDefaultAnimatingRig(TSoftObjectPtr<UObject> InAnimatingRig)
	{
		__SetDefaultAnimatingRig_Internal(NativePtr, (InAnimatingRig ?? new TSoftObjectPtr<UObject>()).NativePtr);
	}

	public void SetBoneBoundsApplyBounds(bool bApply)
	{
		__SetBoneBoundsApplyBounds_Internal(NativePtr, bApply);
	}

	public void RemoveLODInfo(int Index)
	{
		__RemoveLODInfo_Internal(NativePtr, Index);
	}

	public int NumSockets()
	{
		return __NumSockets_Internal(NativePtr);
	}

	public TArray<string> K2_GetAllMorphTargetNames()
	{
		return new TArray<string>(__K2_GetAllMorphTargetNames_Internal(NativePtr), null);
	}

	public bool IsSectionUsingCloth(int InSectionIndex, bool bCheckCorrespondingSections = true)
	{
		return __IsSectionUsingCloth_Internal(NativePtr, InSectionIndex, bCheckCorrespondingSections);
	}

	public bool IsEnableBoneBounds()
	{
		return __IsEnableBoneBounds_Internal(NativePtr);
	}

	public unsafe bool IsContainSocket(string InSocketName)
	{
		FString InSocketName2 = FString.AllocTemp(InSocketName);
		bool result = __IsContainSocket_Internal(NativePtr, in InSocketName2);
		FString.NativeDestruct(&InSocketName2);
		return result;
	}

	public bool IsBoneBoundsApplyBounds()
	{
		return __IsBoneBoundsApplyBounds_Internal(NativePtr);
	}

	public int GetRawBoneNum()
	{
		return __GetRawBoneNum_Internal(NativePtr);
	}

	public TArray<UMaterialInterface> GetPreviewMaterials()
	{
		return new TArray<UMaterialInterface>(__GetPreviewMaterials_Internal(NativePtr), null);
	}

	public int GetNumTexCoords()
	{
		return __GetNumTexCoords_Internal(NativePtr);
	}

	public int GetNumSectionsAtLODIndex(int LODIndex)
	{
		return __GetNumSectionsAtLODIndex_Internal(NativePtr, LODIndex);
	}

	public int GetNumSections()
	{
		return __GetNumSections_Internal(NativePtr);
	}

	public int GetLODNum()
	{
		return __GetLODNum_Internal(NativePtr);
	}

	public FBoxSphereBounds GetImportedBounds()
	{
		return __GetImportedBounds_Internal(NativePtr);
	}

	public TSoftObjectPtr<UObject> GetDefaultAnimatingRig()
	{
		return new TSoftObjectPtr<UObject>(__GetDefaultAnimatingRig_Internal(NativePtr), bWithMoveAssign: true);
	}

	public FBoxSphereBounds GetBounds()
	{
		return __GetBounds_Internal(NativePtr);
	}

	public float GetBoneBoundsExtension()
	{
		return __GetBoneBoundsExtension_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateUVChannelData_Internal(nint @this, bool bResetOverrides);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPreviewMaterials_Internal(nint @this, nint InMaterials);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableBoneBounds_Internal(nint @this, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDefaultAnimatingRig_Internal(nint @this, nint InAnimatingRig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBoneBoundsApplyBounds_Internal(nint @this, bool bApply);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveLODInfo_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __NumSockets_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __K2_GetAllMorphTargetNames_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSectionUsingCloth_Internal(nint @this, int InSectionIndex, bool bCheckCorrespondingSections);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsEnableBoneBounds_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsContainSocket_Internal(nint @this, in FString InSocketName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsBoneBoundsApplyBounds_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetRawBoneNum_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPreviewMaterials_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumTexCoords_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumSectionsAtLODIndex_Internal(nint @this, int LODIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumSections_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetLODNum_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds __GetImportedBounds_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDefaultAnimatingRig_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds __GetBounds_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetBoneBoundsExtension_Internal(nint @this);

	static USkeletalMesh()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SkeletalMesh");
	}

	protected USkeletalMesh(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
