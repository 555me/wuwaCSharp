#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Material")]
[UnrealStructLayout(4344, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4344)]
public class UMaterial : UMaterialInterface, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Material";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PhysMaterial;

	internal static int __PropertyOffset_PhysicalMaterialMap;

	private TFixedArray<UPhysicalMaterial>? _PhysicalMaterialMap;

	internal static int __PropertyOffset_MaterialReceiveDecal;

	internal static byte __PropertyMask_MaterialReceiveDecal;

	internal static int __PropertyOffset_bCastDynamicShadowAsMasked;

	internal static byte __PropertyMask_bCastDynamicShadowAsMasked;

	internal static int __PropertyOffset_OpacityMaskClipValue;

	internal static int __PropertyOffset_bEnableSeparateTranslucency;

	internal static byte __PropertyMask_bEnableSeparateTranslucency;

	internal static int __PropertyOffset_bEnableResponsiveAA;

	internal static byte __PropertyMask_bEnableResponsiveAA;

	internal static int __PropertyOffset_bScreenSpaceReflections;

	internal static byte __PropertyMask_bScreenSpaceReflections;

	internal static int __PropertyOffset_bContactShadows;

	internal static byte __PropertyMask_bContactShadows;

	internal static int __PropertyOffset_bTranslucencyReceiveLightFunctionShadow;

	internal static byte __PropertyMask_bTranslucencyReceiveLightFunctionShadow;

	internal static int __PropertyOffset_TwoSided;

	internal static byte __PropertyMask_TwoSided;

	internal static int __PropertyOffset_KuroWater;

	internal static byte __PropertyMask_KuroWater;

	internal static int __PropertyOffset_BackFace;

	internal static byte __PropertyMask_BackFace;

	internal static int __PropertyOffset_bSceneDissolveEnable;

	internal static byte __PropertyMask_bSceneDissolveEnable;

	internal static int __PropertyOffset_bSceneColorClearEnable;

	internal static byte __PropertyMask_bSceneColorClearEnable;

	internal static int __PropertyOffset_bIgnoreSceneDesaturation;

	internal static byte __PropertyMask_bIgnoreSceneDesaturation;

	internal static int __PropertyOffset_RenderQueue;

	internal static int __PropertyOffset_bDisableShadowCacheForSPDO;

	internal static byte __PropertyMask_bDisableShadowCacheForSPDO;

	internal static int __PropertyOffset_bSinglelayerWaterWriteDepth;

	internal static byte __PropertyMask_bSinglelayerWaterWriteDepth;

	internal static int __PropertyOffset_bSingleLayerWaterMobileDesaturation;

	internal static byte __PropertyMask_bSingleLayerWaterMobileDesaturation;

	internal static int __PropertyOffset_bDrawRTWithRGBA;

	internal static byte __PropertyMask_bDrawRTWithRGBA;

	internal static int __PropertyOffset_bRenderInCustomCapturePass;

	internal static byte __PropertyMask_bRenderInCustomCapturePass;

	internal static int __PropertyOffset_bRenderInGodRayPass;

	internal static byte __PropertyMask_bRenderInGodRayPass;

	internal static int __PropertyOffset_bMaskedRenderInPreDepth;

	internal static byte __PropertyMask_bMaskedRenderInPreDepth;

	internal static int __PropertyOffset_bMaskedRenderInPreDepth_PC;

	internal static byte __PropertyMask_bMaskedRenderInPreDepth_PC;

	internal static int __PropertyOffset_bSupportMobileHighQuality;

	internal static byte __PropertyMask_bSupportMobileHighQuality;

	internal static int __PropertyOffset_bCustomAlphaTest;

	internal static byte __PropertyMask_bCustomAlphaTest;

	internal static int __PropertyOffset_bEnableBattle;

	internal static byte __PropertyMask_bEnableBattle;

	internal static int __PropertyOffset_bEnableBattleMask;

	internal static byte __PropertyMask_bEnableBattleMask;

	internal static int __PropertyOffset_bIsCharacterHairMat;

	internal static byte __PropertyMask_bIsCharacterHairMat;

	internal static int __PropertyOffset_bIsCharacterHETMat;

	internal static byte __PropertyMask_bIsCharacterHETMat;

	internal static int __PropertyOffset_bHETMatOnlyUsedPlayer;

	internal static int __PropertyOffset_bIsUsedWithWriteStencil;

	internal static int __PropertyOffset_bRenderToonFFT;

	internal static byte __PropertyMask_bRenderToonFFT;

	internal static int __PropertyOffset_bRenderTranslucentOpacity;

	internal static byte __PropertyMask_bRenderTranslucentOpacity;

	internal static int __PropertyOffset_bForceSceneTranslucentOpacity;

	internal static byte __PropertyMask_bForceSceneTranslucentOpacity;

	internal static int __PropertyOffset_bForceFightTranslucentOpacity;

	internal static byte __PropertyMask_bForceFightTranslucentOpacity;

	internal static int __PropertyOffset_ExtendedHETDistance;

	internal static int __PropertyOffset_bUseMobileDistortion;

	internal static byte __PropertyMask_bUseMobileDistortion;

	internal static int __PropertyOffset_bLGUIMaterial;

	internal static byte __PropertyMask_bLGUIMaterial;

	internal static int __PropertyOffset_bLGUIMaterialDrawBeforeUpScale;

	internal static byte __PropertyMask_bLGUIMaterialDrawBeforeUpScale;

	internal static int __PropertyOffset_bLGUISkipDepth;

	internal static byte __PropertyMask_bLGUISkipDepth;

	internal static int __PropertyOffset_bTranslucencyUse3xPCF;

	internal static byte __PropertyMask_bTranslucencyUse3xPCF;

	internal static int __PropertyOffset_bTranslucencyIBLUseCustomdataRoughness;

	internal static byte __PropertyMask_bTranslucencyIBLUseCustomdataRoughness;

	internal static int __PropertyOffset_bTranslucencyReceiveShadowMobile;

	internal static byte __PropertyMask_bTranslucencyReceiveShadowMobile;

	internal static int __PropertyOffset_bVolumeDirectionalLightTint;

	internal static byte __PropertyMask_bVolumeDirectionalLightTint;

	internal static int __PropertyOffset_DitheredLODTransition;

	internal static byte __PropertyMask_DitheredLODTransition;

	internal static int __PropertyOffset_DitherOpacityMask;

	internal static byte __PropertyMask_DitherOpacityMask;

	internal static int __PropertyOffset_bAllowNegativeEmissiveColor;

	internal static byte __PropertyMask_bAllowNegativeEmissiveColor;

	internal static int __PropertyOffset_bEnableMobileSeparateTranslucency;

	internal static byte __PropertyMask_bEnableMobileSeparateTranslucency;

	internal static int __PropertyOffset_bUseNormalDither;

	internal static byte __PropertyMask_bUseNormalDither;

	internal static int __PropertyOffset_NormalDitherScale;

	internal static int __PropertyOffset_WPORTCullDistScale;

	internal static int __PropertyOffset_NumCustomizedUVs;

	internal static int __PropertyOffset_TranslucencyDirectionalLightingIntensity;

	internal static int __PropertyOffset_TranslucentShadowDensityScale;

	internal static int __PropertyOffset_TranslucentSelfShadowDensityScale;

	internal static int __PropertyOffset_TranslucentSelfShadowSecondDensityScale;

	internal static int __PropertyOffset_TranslucentSelfShadowSecondOpacity;

	internal static int __PropertyOffset_TranslucentBackscatteringExponent;

	internal static int __PropertyOffset_TranslucentMultipleScatteringExtinction;

	internal static int __PropertyOffset_TranslucentShadowStartOffset;

	internal static int __PropertyOffset_bDisableDepthTest;

	internal static byte __PropertyMask_bDisableDepthTest;

	internal static int __PropertyOffset_bAllowOcclusionCullingWhenDepthTestDisabled;

	internal static byte __PropertyMask_bAllowOcclusionCullingWhenDepthTestDisabled;

	internal static int __PropertyOffset_bWriteOnlyAlpha;

	internal static byte __PropertyMask_bWriteOnlyAlpha;

	internal static int __PropertyOffset_bGenerateSphericalParticleNormals;

	internal static byte __PropertyMask_bGenerateSphericalParticleNormals;

	internal static int __PropertyOffset_bTangentSpaceNormal;

	internal static byte __PropertyMask_bTangentSpaceNormal;

	internal static int __PropertyOffset_bUseEmissiveForDynamicAreaLighting;

	internal static byte __PropertyMask_bUseEmissiveForDynamicAreaLighting;

	internal static int __PropertyOffset_bBlockGI;

	internal static byte __PropertyMask_bBlockGI;

	internal static int __PropertyOffset_bUsedAsSpecialEngineMaterial;

	internal static byte __PropertyMask_bUsedAsSpecialEngineMaterial;

	internal static int __PropertyOffset_bUsedWithSkeletalMesh;

	internal static byte __PropertyMask_bUsedWithSkeletalMesh;

	internal static int __PropertyOffset_bUsedWithBakedBoneMesh;

	internal static byte __PropertyMask_bUsedWithBakedBoneMesh;

	internal static int __PropertyOffset_bUsedWithExpandedTexcoordsSkeletalMesh;

	internal static byte __PropertyMask_bUsedWithExpandedTexcoordsSkeletalMesh;

	internal static int __PropertyOffset_bIsOnlyForSkeletalMesh;

	internal static byte __PropertyMask_bIsOnlyForSkeletalMesh;

	internal static int __PropertyOffset_bIsDisableWuYinQuLayer;

	internal static byte __PropertyMask_bIsDisableWuYinQuLayer;

	internal static int __PropertyOffset_bIsDisableWetLayer;

	internal static byte __PropertyMask_bIsDisableWetLayer;

	internal static int __PropertyOffset_bIsNoWaterForToon;

	internal static byte __PropertyMask_bIsNoWaterForToon;

	internal static int __PropertyOffset_bUsedWithShadowSVT;

	internal static byte __PropertyMask_bUsedWithShadowSVT;

	internal static int __PropertyOffset_bSingleLayerWaterRainDrop;

	internal static byte __PropertyMask_bSingleLayerWaterRainDrop;

	internal static int __PropertyOffset_bSingleLayerWaterSSRProxy;

	internal static byte __PropertyMask_bSingleLayerWaterSSRProxy;

	internal static int __PropertyOffset_bWriteDepthToGbuffer;

	internal static byte __PropertyMask_bWriteDepthToGbuffer;

	internal static int __PropertyOffset_bUseAnisotropy;

	internal static byte __PropertyMask_bUseAnisotropy;

	internal static int __PropertyOffset_bKuroSceneTranslucency;

	internal static byte __PropertyMask_bKuroSceneTranslucency;

	internal static int __PropertyOffset_bKuroTranslucencyWaterMasked;

	internal static byte __PropertyMask_bKuroTranslucencyWaterMasked;

	internal static int __PropertyOffset_bKuroVolumeCloud;

	internal static byte __PropertyMask_bKuroVolumeCloud;

	internal static int __PropertyOffset_bKuroDownsampleTranslucency;

	internal static byte __PropertyMask_bKuroDownsampleTranslucency;

	internal static int __PropertyOffset_bKuroTranslucencyWriteDepth;

	internal static byte __PropertyMask_bKuroTranslucencyWriteDepth;

	internal static int __PropertyOffset_bKuroFakeDecalStencil;

	internal static byte __PropertyMask_bKuroFakeDecalStencil;

	internal static int __PropertyOffset_bUsedWithOutline;

	internal static byte __PropertyMask_bUsedWithOutline;

	internal static int __PropertyOffset_bUsedWithStencilOnlyWrite;

	internal static byte __PropertyMask_bUsedWithStencilOnlyWrite;

	internal static int __PropertyOffset_bUsedWithFaceShadowMesh;

	internal static byte __PropertyMask_bUsedWithFaceShadowMesh;

	internal static int __PropertyOffset_bUsedWithEmpty;

	internal static byte __PropertyMask_bUsedWithEmpty;

	internal static int __PropertyOffset_bUsedForGenerate2DMap;

	internal static byte __PropertyMask_bUsedForGenerate2DMap;

	internal static int __PropertyOffset_Generate2DMapStencil;

	internal static int __PropertyOffset_bLandscapeMaterialWithHoles;

	internal static byte __PropertyMask_bLandscapeMaterialWithHoles;

	internal static int __PropertyOffset_bCompileRuntimeVirtualTextureVariant;

	internal static byte __PropertyMask_bCompileRuntimeVirtualTextureVariant;

	internal static int __PropertyOffset_bUsedWithKuroTrail;

	internal static byte __PropertyMask_bUsedWithKuroTrail;

	internal static int __PropertyOffset_bBakeImposter;

	internal static byte __PropertyMask_bBakeImposter;

	internal static int __PropertyOffset_bUsedWithHLODVertexCompression;

	internal static byte __PropertyMask_bUsedWithHLODVertexCompression;

	internal static int __PropertyOffset_bHasPreDepthPass;

	internal static byte __PropertyMask_bHasPreDepthPass;

	internal static int __PropertyOffset_bMobileNoPreDepthPass;

	internal static byte __PropertyMask_bMobileNoPreDepthPass;

	internal static int __PropertyOffset_bDrawPreDepthOnly;

	internal static byte __PropertyMask_bDrawPreDepthOnly;

	internal static int __PropertyOffset_bHasDataDistortionPass;

	internal static byte __PropertyMask_bHasDataDistortionPass;

	internal static int __PropertyOffset_bHasCustomWPOVariant;

	internal static byte __PropertyMask_bHasCustomWPOVariant;

	internal static int __PropertyOffset_DissolveInBurst;

	internal static byte __PropertyMask_DissolveInBurst;

	internal static int __PropertyOffset_WaterDissolveInBurst;

	internal static byte __PropertyMask_WaterDissolveInBurst;

	internal static int __PropertyOffset_ToonCustomStencilTestBit;

	internal static int __PropertyOffset_bEffectSpaceWrite;

	internal static byte __PropertyMask_bEffectSpaceWrite;

	internal static int __PropertyOffset_bEffectSpaceRead;

	internal static byte __PropertyMask_bEffectSpaceRead;

	internal static int __PropertyOffset_bXRayBodyStencil;

	internal static byte __PropertyMask_bXRayBodyStencil;

	internal static int __PropertyOffset_bRenderInKuroVolumetricLightColorMask;

	internal static byte __PropertyMask_bRenderInKuroVolumetricLightColorMask;

	internal static int __PropertyOffset_bKuroBlendWaterTranslucency;

	internal static byte __PropertyMask_bKuroBlendWaterTranslucency;

	internal static int __PropertyOffset_bSupportsUBInstancing;

	internal static byte __PropertyMask_bSupportsUBInstancing;

	internal static int __PropertyOffset_bSupportsDrawMaterialToRT;

	internal static byte __PropertyMask_bSupportsDrawMaterialToRT;

	internal static int __PropertyOffset_bUsedWithEditorCompositing;

	internal static byte __PropertyMask_bUsedWithEditorCompositing;

	internal static int __PropertyOffset_bUsedWithParticleSprites;

	internal static byte __PropertyMask_bUsedWithParticleSprites;

	internal static int __PropertyOffset_bUsedWithBeamTrails;

	internal static byte __PropertyMask_bUsedWithBeamTrails;

	internal static int __PropertyOffset_bUsedWithMeshParticles;

	internal static byte __PropertyMask_bUsedWithMeshParticles;

	internal static int __PropertyOffset_bUsedWithNiagaraSprites;

	internal static byte __PropertyMask_bUsedWithNiagaraSprites;

	internal static int __PropertyOffset_bUsedWithNiagaraRibbons;

	internal static byte __PropertyMask_bUsedWithNiagaraRibbons;

	internal static int __PropertyOffset_bUsedWithNiagaraMeshParticles;

	internal static byte __PropertyMask_bUsedWithNiagaraMeshParticles;

	internal static int __PropertyOffset_bUsedWithGeometryCache;

	internal static byte __PropertyMask_bUsedWithGeometryCache;

	internal static int __PropertyOffset_bUsedWithStaticLighting;

	internal static byte __PropertyMask_bUsedWithStaticLighting;

	internal static int __PropertyOffset_bUsedWithMorphTargets;

	internal static byte __PropertyMask_bUsedWithMorphTargets;

	internal static int __PropertyOffset_bUsedWithSplineMeshes;

	internal static byte __PropertyMask_bUsedWithSplineMeshes;

	internal static int __PropertyOffset_bUsedWithInstancedSplineMeshes;

	internal static byte __PropertyMask_bUsedWithInstancedSplineMeshes;

	internal static int __PropertyOffset_bUsedWithInstancedStaticMeshes;

	internal static byte __PropertyMask_bUsedWithInstancedStaticMeshes;

	internal static int __PropertyOffset_bUsedWithGeometryCollections;

	internal static byte __PropertyMask_bUsedWithGeometryCollections;

	internal static int __PropertyOffset_bUsesDistortion;

	internal static byte __PropertyMask_bUsesDistortion;

	internal static int __PropertyOffset_bUsedWithClothing;

	internal static byte __PropertyMask_bUsedWithClothing;

	internal static int __PropertyOffset_bUsedWithWater;

	internal static byte __PropertyMask_bUsedWithWater;

	internal static int __PropertyOffset_bEnableRiverFluxVF;

	internal static byte __PropertyMask_bEnableRiverFluxVF;

	internal static int __PropertyOffset_bUsedWithHairStrands;

	internal static byte __PropertyMask_bUsedWithHairStrands;

	internal static int __PropertyOffset_bUsedWithLidarPointCloud;

	internal static byte __PropertyMask_bUsedWithLidarPointCloud;

	internal static int __PropertyOffset_bUsedWithVirtualHeightfieldMesh;

	internal static byte __PropertyMask_bUsedWithVirtualHeightfieldMesh;

	internal static int __PropertyOffset_bRemoveLocalVertexFactory;

	internal static byte __PropertyMask_bRemoveLocalVertexFactory;

	internal static int __PropertyOffset_bUsedWithMarchingCubes;

	internal static byte __PropertyMask_bUsedWithMarchingCubes;

	internal static int __PropertyOffset_bUsedWithKuroCSInteractiveObject;

	internal static byte __PropertyMask_bUsedWithKuroCSInteractiveObject;

	internal static int __PropertyOffset_bUsedWithNanite;

	internal static byte __PropertyMask_bUsedWithNanite;

	internal static int __PropertyOffset_bUsedWithVolumetricCloud;

	internal static byte __PropertyMask_bUsedWithVolumetricCloud;

	internal static int __PropertyOffset_bUsedWithHeterogeneousVolumes;

	internal static byte __PropertyMask_bUsedWithHeterogeneousVolumes;

	internal static int __PropertyOffset_bUsedWithTransvoxel;

	internal static byte __PropertyMask_bUsedWithTransvoxel;

	internal static int __PropertyOffset_bUsedWithUI_DEPRECATED;

	internal static byte __PropertyMask_bUsedWithUI_DEPRECATED;

	internal static int __PropertyOffset_bAutomaticallySetUsageInEditor;

	internal static byte __PropertyMask_bAutomaticallySetUsageInEditor;

	internal static int __PropertyOffset_bFullyRough;

	internal static byte __PropertyMask_bFullyRough;

	internal static int __PropertyOffset_bUseFullPrecision;

	internal static byte __PropertyMask_bUseFullPrecision;

	internal static int __PropertyOffset_bUseFullPrecisionParams;

	internal static byte __PropertyMask_bUseFullPrecisionParams;

	internal static int __PropertyOffset_bUseHalfPrecisionVS;

	internal static byte __PropertyMask_bUseHalfPrecisionVS;

	internal static int __PropertyOffset_bUseLightmapDirectionality;

	internal static byte __PropertyMask_bUseLightmapDirectionality;

	internal static int __PropertyOffset_bUseAlphaToCoverage;

	internal static byte __PropertyMask_bUseAlphaToCoverage;

	internal static int __PropertyOffset_bForwardRenderUsePreintegratedGFForSimpleIBL;

	internal static byte __PropertyMask_bForwardRenderUsePreintegratedGFForSimpleIBL;

	internal static int __PropertyOffset_bUseHQForwardReflections;

	internal static byte __PropertyMask_bUseHQForwardReflections;

	internal static int __PropertyOffset_bUsePlanarForwardReflections;

	internal static byte __PropertyMask_bUsePlanarForwardReflections;

	internal static int __PropertyOffset_bNormalCurvatureToRoughness;

	internal static byte __PropertyMask_bNormalCurvatureToRoughness;

	internal static int __PropertyOffset_bEnableCrackFreeDisplacement;

	internal static byte __PropertyMask_bEnableCrackFreeDisplacement;

	internal static int __PropertyOffset_bEnableAdaptiveTessellation;

	internal static byte __PropertyMask_bEnableAdaptiveTessellation;

	internal static int __PropertyOffset_bDisableTessellationInShadowPass;

	internal static byte __PropertyMask_bDisableTessellationInShadowPass;

	internal static int __PropertyOffset_AllowTranslucentCustomDepthWrites;

	internal static byte __PropertyMask_AllowTranslucentCustomDepthWrites;

	internal static int __PropertyOffset_AllowMobileSceneCustomDepthWrites;

	internal static byte __PropertyMask_AllowMobileSceneCustomDepthWrites;

	internal static int __PropertyOffset_bAllowFrontLayerTranslucency;

	internal static byte __PropertyMask_bAllowFrontLayerTranslucency;

	internal static int __PropertyOffset_Wireframe;

	internal static byte __PropertyMask_Wireframe;

	internal static int __PropertyOffset_ShadingRate;

	internal static int __PropertyOffset_bDisableVRSImage;

	internal static int __PropertyOffset_bCanMaskedBeAssumedOpaque;

	internal static byte __PropertyMask_bCanMaskedBeAssumedOpaque;

	internal static int __PropertyOffset_bIsMasked_DEPRECATED;

	internal static byte __PropertyMask_bIsMasked_DEPRECATED;

	internal static int __PropertyOffset_bIsPreviewMaterial;

	internal static byte __PropertyMask_bIsPreviewMaterial;

	internal static int __PropertyOffset_bIsDebugMaterial;

	internal static byte __PropertyMask_bIsDebugMaterial;

	internal static int __PropertyOffset_bIsFunctionPreviewMaterial;

	internal static byte __PropertyMask_bIsFunctionPreviewMaterial;

	internal static int __PropertyOffset_bUseMaterialAttributes;

	internal static byte __PropertyMask_bUseMaterialAttributes;

	internal static int __PropertyOffset_bCastRayTracedShadows;

	internal static byte __PropertyMask_bCastRayTracedShadows;

	internal static int __PropertyOffset_bCastRasterShadowsInRaytracing;

	internal static byte __PropertyMask_bCastRasterShadowsInRaytracing;

	internal static int __PropertyOffset_bDisableCastDynamicShadows;

	internal static byte __PropertyMask_bDisableCastDynamicShadows;

	internal static int __PropertyOffset_bUseShadowPixelDepthOffset;

	internal static byte __PropertyMask_bUseShadowPixelDepthOffset;

	internal static int __PropertyOffset_bUseTranslucencyVertexFog;

	internal static byte __PropertyMask_bUseTranslucencyVertexFog;

	internal static int __PropertyOffset_bUseTranslucencyEffectVertexFog;

	internal static byte __PropertyMask_bUseTranslucencyEffectVertexFog;

	internal static int __PropertyOffset_bApplyCloudFogging;

	internal static byte __PropertyMask_bApplyCloudFogging;

	internal static int __PropertyOffset_bIsSky;

	internal static byte __PropertyMask_bIsSky;

	internal static int __PropertyOffset_bSupportRayTracing;

	internal static byte __PropertyMask_bSupportRayTracing;

	internal static int __PropertyOffset_bAutoSupportRayTracing;

	internal static byte __PropertyMask_bAutoSupportRayTracing;

	internal static int __PropertyOffset_DisableNPCOptimiAsRayTracing;

	internal static byte __PropertyMask_DisableNPCOptimiAsRayTracing;

	internal static int __PropertyOffset_bUseAsRaytracedSky;

	internal static byte __PropertyMask_bUseAsRaytracedSky;

	internal static int __PropertyOffset_bComputeFogPerPixel;

	internal static byte __PropertyMask_bComputeFogPerPixel;

	internal static int __PropertyOffset_bOutputTranslucentVelocity;

	internal static byte __PropertyMask_bOutputTranslucentVelocity;

	internal static int __PropertyOffset_bIsDisableOutputVelocity;

	internal static byte __PropertyMask_bIsDisableOutputVelocity;

	internal static int __PropertyOffset_bIsMobileOutputVelocity;

	internal static byte __PropertyMask_bIsMobileOutputVelocity;

	internal static int __PropertyOffset_bAllowDevelopmentShaderCompile;

	internal static byte __PropertyMask_bAllowDevelopmentShaderCompile;

	internal static int __PropertyOffset_bIsMaterialEditorStatsMaterial;

	internal static byte __PropertyMask_bIsMaterialEditorStatsMaterial;

	internal static int __PropertyOffset_BlendableOutputAlpha;

	internal static byte __PropertyMask_BlendableOutputAlpha;

	internal static int __PropertyOffset_bAdditiveBlendToSceneColor;

	internal static byte __PropertyMask_bAdditiveBlendToSceneColor;

	internal static int __PropertyOffset_bEnableStencilTest;

	internal static byte __PropertyMask_bEnableStencilTest;

	internal static int __PropertyOffset_StencilRefValue;

	internal static int __PropertyOffset_bEnableOfficialCustomStencilTest;

	internal static byte __PropertyMask_bEnableOfficialCustomStencilTest;

	internal static int __PropertyOffset_OfficialCustomStencilValue;

	internal static int __PropertyOffset_bInvertOfficialCustomStencilTest;

	internal static byte __PropertyMask_bInvertOfficialCustomStencilTest;

	internal static int __PropertyOffset_bOfficialCustomStencilOnlyBehind;

	internal static byte __PropertyMask_bOfficialCustomStencilOnlyBehind;

	internal static int __PropertyOffset_bWriteOfficialCustomStencilAfterOpaque;

	internal static byte __PropertyMask_bWriteOfficialCustomStencilAfterOpaque;

	internal static int __PropertyOffset_bEnableOfficialCustomStencilShadowControl;

	internal static byte __PropertyMask_bEnableOfficialCustomStencilShadowControl;

	internal static int __PropertyOffset_bEnableCustomStencilTest;

	internal static byte __PropertyMask_bEnableCustomStencilTest;

	internal static int __PropertyOffset_bEnableCustomStencilDepthTest;

	internal static byte __PropertyMask_bEnableCustomStencilDepthTest;

	internal static int __PropertyOffset_CustomStencilRefValue;

	internal static int __PropertyOffset_bEnableCustomStencilWrite;

	internal static byte __PropertyMask_bEnableCustomStencilWrite;

	internal static int __PropertyOffset_CustomStencilWriteValue;

	internal static int __PropertyOffset_bCustomStencilWriteOnly;

	internal static byte __PropertyMask_bCustomStencilWriteOnly;

	internal static int __PropertyOffset_bCustomStencilWriteOnlyEnableDepthWrite;

	internal static byte __PropertyMask_bCustomStencilWriteOnlyEnableDepthWrite;

	internal static int __PropertyOffset_bCustomStencilWriteDisableDepthTest;

	internal static byte __PropertyMask_bCustomStencilWriteDisableDepthTest;

	internal static int __PropertyOffset_bCustomStencilWriteRenderLast;

	internal static byte __PropertyMask_bCustomStencilWriteRenderLast;

	internal static int __PropertyOffset_bRenderOnDepthTestFail;

	internal static byte __PropertyMask_bRenderOnDepthTestFail;

	internal static int __PropertyOffset_bTranslucentDepthWrite;

	internal static byte __PropertyMask_bTranslucentDepthWrite;

	internal static int __PropertyOffset_bTranslucentPixelClip;

	internal static byte __PropertyMask_bTranslucentPixelClip;

	internal static int __PropertyOffset_BlendablePriority;

	internal static int __PropertyOffset_bIsBlendable;

	internal static byte __PropertyMask_bIsBlendable;

	internal static int __PropertyOffset_UsageFlagWarnings;

	internal static int __PropertyOffset_RefractionDepthBias;

	internal static int __PropertyOffset_StateId;

	internal static int __PropertyOffset_MaxDisplacement;

	public unsafe UPhysicalMaterial? PhysMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicalMaterial>((void**)(NativePtr + __PropertyOffset_PhysMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PhysMaterial), value);
		}
	}

	public TFixedArray<UPhysicalMaterial> PhysicalMaterialMap
	{
		get
		{
			FastCheckIsValid();
			return _PhysicalMaterialMap ?? (_PhysicalMaterialMap = new TFixedArray<UPhysicalMaterial>(NativePtr + __PropertyOffset_PhysicalMaterialMap, 8, this));
		}
		set
		{
			PhysicalMaterialMap.CopyAssign(value);
		}
	}

	public unsafe bool MaterialReceiveDecal
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_MaterialReceiveDecal) & __PropertyMask_MaterialReceiveDecal) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_MaterialReceiveDecal) = (byte)((*(byte*)(NativePtr + __PropertyOffset_MaterialReceiveDecal) & ~__PropertyMask_MaterialReceiveDecal) | (value ? __PropertyMask_MaterialReceiveDecal : 0));
		}
	}

	public unsafe bool bCastDynamicShadowAsMasked
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastDynamicShadowAsMasked) & __PropertyMask_bCastDynamicShadowAsMasked) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastDynamicShadowAsMasked) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastDynamicShadowAsMasked) & ~__PropertyMask_bCastDynamicShadowAsMasked) | (value ? __PropertyMask_bCastDynamicShadowAsMasked : 0));
		}
	}

	public unsafe float OpacityMaskClipValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OpacityMaskClipValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OpacityMaskClipValue) = value;
		}
	}

	public unsafe bool bEnableSeparateTranslucency
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableSeparateTranslucency) & __PropertyMask_bEnableSeparateTranslucency) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableSeparateTranslucency) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableSeparateTranslucency) & ~__PropertyMask_bEnableSeparateTranslucency) | (value ? __PropertyMask_bEnableSeparateTranslucency : 0));
		}
	}

	public unsafe bool bEnableResponsiveAA
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableResponsiveAA) & __PropertyMask_bEnableResponsiveAA) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableResponsiveAA) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableResponsiveAA) & ~__PropertyMask_bEnableResponsiveAA) | (value ? __PropertyMask_bEnableResponsiveAA : 0));
		}
	}

	public unsafe bool bScreenSpaceReflections
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bScreenSpaceReflections) & __PropertyMask_bScreenSpaceReflections) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bScreenSpaceReflections) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bScreenSpaceReflections) & ~__PropertyMask_bScreenSpaceReflections) | (value ? __PropertyMask_bScreenSpaceReflections : 0));
		}
	}

	public unsafe bool bContactShadows
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bContactShadows) & __PropertyMask_bContactShadows) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bContactShadows) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bContactShadows) & ~__PropertyMask_bContactShadows) | (value ? __PropertyMask_bContactShadows : 0));
		}
	}

	public unsafe bool bTranslucencyReceiveLightFunctionShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTranslucencyReceiveLightFunctionShadow) & __PropertyMask_bTranslucencyReceiveLightFunctionShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTranslucencyReceiveLightFunctionShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTranslucencyReceiveLightFunctionShadow) & ~__PropertyMask_bTranslucencyReceiveLightFunctionShadow) | (value ? __PropertyMask_bTranslucencyReceiveLightFunctionShadow : 0));
		}
	}

	public unsafe bool TwoSided
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_TwoSided) & __PropertyMask_TwoSided) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_TwoSided) = (byte)((*(byte*)(NativePtr + __PropertyOffset_TwoSided) & ~__PropertyMask_TwoSided) | (value ? __PropertyMask_TwoSided : 0));
		}
	}

	public unsafe bool KuroWater
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_KuroWater) & __PropertyMask_KuroWater) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_KuroWater) = (byte)((*(byte*)(NativePtr + __PropertyOffset_KuroWater) & ~__PropertyMask_KuroWater) | (value ? __PropertyMask_KuroWater : 0));
		}
	}

	public unsafe bool BackFace
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_BackFace) & __PropertyMask_BackFace) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_BackFace) = (byte)((*(byte*)(NativePtr + __PropertyOffset_BackFace) & ~__PropertyMask_BackFace) | (value ? __PropertyMask_BackFace : 0));
		}
	}

	public unsafe bool bSceneDissolveEnable
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSceneDissolveEnable) & __PropertyMask_bSceneDissolveEnable) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSceneDissolveEnable) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSceneDissolveEnable) & ~__PropertyMask_bSceneDissolveEnable) | (value ? __PropertyMask_bSceneDissolveEnable : 0));
		}
	}

	public unsafe bool bSceneColorClearEnable
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSceneColorClearEnable) & __PropertyMask_bSceneColorClearEnable) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSceneColorClearEnable) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSceneColorClearEnable) & ~__PropertyMask_bSceneColorClearEnable) | (value ? __PropertyMask_bSceneColorClearEnable : 0));
		}
	}

	public unsafe bool bIgnoreSceneDesaturation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreSceneDesaturation) & __PropertyMask_bIgnoreSceneDesaturation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreSceneDesaturation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreSceneDesaturation) & ~__PropertyMask_bIgnoreSceneDesaturation) | (value ? __PropertyMask_bIgnoreSceneDesaturation : 0));
		}
	}

	public unsafe ushort RenderQueue
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_RenderQueue);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_RenderQueue) = value;
		}
	}

	public unsafe bool bDisableShadowCacheForSPDO
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableShadowCacheForSPDO) & __PropertyMask_bDisableShadowCacheForSPDO) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableShadowCacheForSPDO) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableShadowCacheForSPDO) & ~__PropertyMask_bDisableShadowCacheForSPDO) | (value ? __PropertyMask_bDisableShadowCacheForSPDO : 0));
		}
	}

	public unsafe bool bSinglelayerWaterWriteDepth
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSinglelayerWaterWriteDepth) & __PropertyMask_bSinglelayerWaterWriteDepth) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSinglelayerWaterWriteDepth) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSinglelayerWaterWriteDepth) & ~__PropertyMask_bSinglelayerWaterWriteDepth) | (value ? __PropertyMask_bSinglelayerWaterWriteDepth : 0));
		}
	}

	public unsafe bool bSingleLayerWaterMobileDesaturation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSingleLayerWaterMobileDesaturation) & __PropertyMask_bSingleLayerWaterMobileDesaturation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSingleLayerWaterMobileDesaturation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSingleLayerWaterMobileDesaturation) & ~__PropertyMask_bSingleLayerWaterMobileDesaturation) | (value ? __PropertyMask_bSingleLayerWaterMobileDesaturation : 0));
		}
	}

	public unsafe bool bDrawRTWithRGBA
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawRTWithRGBA) & __PropertyMask_bDrawRTWithRGBA) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawRTWithRGBA) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawRTWithRGBA) & ~__PropertyMask_bDrawRTWithRGBA) | (value ? __PropertyMask_bDrawRTWithRGBA : 0));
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

	public unsafe bool bRenderInGodRayPass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderInGodRayPass) & __PropertyMask_bRenderInGodRayPass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderInGodRayPass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderInGodRayPass) & ~__PropertyMask_bRenderInGodRayPass) | (value ? __PropertyMask_bRenderInGodRayPass : 0));
		}
	}

	public unsafe bool bMaskedRenderInPreDepth
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMaskedRenderInPreDepth) & __PropertyMask_bMaskedRenderInPreDepth) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMaskedRenderInPreDepth) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMaskedRenderInPreDepth) & ~__PropertyMask_bMaskedRenderInPreDepth) | (value ? __PropertyMask_bMaskedRenderInPreDepth : 0));
		}
	}

	public unsafe bool bMaskedRenderInPreDepth_PC
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMaskedRenderInPreDepth_PC) & __PropertyMask_bMaskedRenderInPreDepth_PC) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMaskedRenderInPreDepth_PC) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMaskedRenderInPreDepth_PC) & ~__PropertyMask_bMaskedRenderInPreDepth_PC) | (value ? __PropertyMask_bMaskedRenderInPreDepth_PC : 0));
		}
	}

	public unsafe bool bSupportMobileHighQuality
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportMobileHighQuality) & __PropertyMask_bSupportMobileHighQuality) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportMobileHighQuality) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportMobileHighQuality) & ~__PropertyMask_bSupportMobileHighQuality) | (value ? __PropertyMask_bSupportMobileHighQuality : 0));
		}
	}

	public unsafe bool bCustomAlphaTest
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCustomAlphaTest) & __PropertyMask_bCustomAlphaTest) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCustomAlphaTest) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCustomAlphaTest) & ~__PropertyMask_bCustomAlphaTest) | (value ? __PropertyMask_bCustomAlphaTest : 0));
		}
	}

	public unsafe bool bEnableBattle
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableBattle) & __PropertyMask_bEnableBattle) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableBattle) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableBattle) & ~__PropertyMask_bEnableBattle) | (value ? __PropertyMask_bEnableBattle : 0));
		}
	}

	public unsafe bool bEnableBattleMask
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableBattleMask) & __PropertyMask_bEnableBattleMask) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableBattleMask) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableBattleMask) & ~__PropertyMask_bEnableBattleMask) | (value ? __PropertyMask_bEnableBattleMask : 0));
		}
	}

	public unsafe bool bIsCharacterHairMat
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsCharacterHairMat) & __PropertyMask_bIsCharacterHairMat) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsCharacterHairMat) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsCharacterHairMat) & ~__PropertyMask_bIsCharacterHairMat) | (value ? __PropertyMask_bIsCharacterHairMat : 0));
		}
	}

	public unsafe bool bIsCharacterHETMat
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsCharacterHETMat) & __PropertyMask_bIsCharacterHETMat) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsCharacterHETMat) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsCharacterHETMat) & ~__PropertyMask_bIsCharacterHETMat) | (value ? __PropertyMask_bIsCharacterHETMat : 0));
		}
	}

	public unsafe bool bHETMatOnlyUsedPlayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHETMatOnlyUsedPlayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHETMatOnlyUsedPlayer) = value;
		}
	}

	public unsafe bool bIsUsedWithWriteStencil
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsUsedWithWriteStencil);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsUsedWithWriteStencil) = value;
		}
	}

	public unsafe bool bRenderToonFFT
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderToonFFT) & __PropertyMask_bRenderToonFFT) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderToonFFT) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderToonFFT) & ~__PropertyMask_bRenderToonFFT) | (value ? __PropertyMask_bRenderToonFFT : 0));
		}
	}

	public unsafe bool bRenderTranslucentOpacity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderTranslucentOpacity) & __PropertyMask_bRenderTranslucentOpacity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderTranslucentOpacity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderTranslucentOpacity) & ~__PropertyMask_bRenderTranslucentOpacity) | (value ? __PropertyMask_bRenderTranslucentOpacity : 0));
		}
	}

	public unsafe bool bForceSceneTranslucentOpacity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceSceneTranslucentOpacity) & __PropertyMask_bForceSceneTranslucentOpacity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceSceneTranslucentOpacity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceSceneTranslucentOpacity) & ~__PropertyMask_bForceSceneTranslucentOpacity) | (value ? __PropertyMask_bForceSceneTranslucentOpacity : 0));
		}
	}

	public unsafe bool bForceFightTranslucentOpacity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceFightTranslucentOpacity) & __PropertyMask_bForceFightTranslucentOpacity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceFightTranslucentOpacity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceFightTranslucentOpacity) & ~__PropertyMask_bForceFightTranslucentOpacity) | (value ? __PropertyMask_bForceFightTranslucentOpacity : 0));
		}
	}

	public unsafe float ExtendedHETDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExtendedHETDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExtendedHETDistance) = value;
		}
	}

	public unsafe bool bUseMobileDistortion
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseMobileDistortion) & __PropertyMask_bUseMobileDistortion) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseMobileDistortion) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseMobileDistortion) & ~__PropertyMask_bUseMobileDistortion) | (value ? __PropertyMask_bUseMobileDistortion : 0));
		}
	}

	public unsafe bool bLGUIMaterial
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLGUIMaterial) & __PropertyMask_bLGUIMaterial) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLGUIMaterial) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLGUIMaterial) & ~__PropertyMask_bLGUIMaterial) | (value ? __PropertyMask_bLGUIMaterial : 0));
		}
	}

	public unsafe bool bLGUIMaterialDrawBeforeUpScale
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLGUIMaterialDrawBeforeUpScale) & __PropertyMask_bLGUIMaterialDrawBeforeUpScale) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLGUIMaterialDrawBeforeUpScale) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLGUIMaterialDrawBeforeUpScale) & ~__PropertyMask_bLGUIMaterialDrawBeforeUpScale) | (value ? __PropertyMask_bLGUIMaterialDrawBeforeUpScale : 0));
		}
	}

	public unsafe bool bLGUISkipDepth
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLGUISkipDepth) & __PropertyMask_bLGUISkipDepth) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLGUISkipDepth) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLGUISkipDepth) & ~__PropertyMask_bLGUISkipDepth) | (value ? __PropertyMask_bLGUISkipDepth : 0));
		}
	}

	public unsafe bool bTranslucencyUse3xPCF
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTranslucencyUse3xPCF) & __PropertyMask_bTranslucencyUse3xPCF) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTranslucencyUse3xPCF) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTranslucencyUse3xPCF) & ~__PropertyMask_bTranslucencyUse3xPCF) | (value ? __PropertyMask_bTranslucencyUse3xPCF : 0));
		}
	}

	public unsafe bool bTranslucencyIBLUseCustomdataRoughness
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTranslucencyIBLUseCustomdataRoughness) & __PropertyMask_bTranslucencyIBLUseCustomdataRoughness) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTranslucencyIBLUseCustomdataRoughness) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTranslucencyIBLUseCustomdataRoughness) & ~__PropertyMask_bTranslucencyIBLUseCustomdataRoughness) | (value ? __PropertyMask_bTranslucencyIBLUseCustomdataRoughness : 0));
		}
	}

	public unsafe bool bTranslucencyReceiveShadowMobile
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTranslucencyReceiveShadowMobile) & __PropertyMask_bTranslucencyReceiveShadowMobile) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTranslucencyReceiveShadowMobile) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTranslucencyReceiveShadowMobile) & ~__PropertyMask_bTranslucencyReceiveShadowMobile) | (value ? __PropertyMask_bTranslucencyReceiveShadowMobile : 0));
		}
	}

	public unsafe bool bVolumeDirectionalLightTint
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bVolumeDirectionalLightTint) & __PropertyMask_bVolumeDirectionalLightTint) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bVolumeDirectionalLightTint) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bVolumeDirectionalLightTint) & ~__PropertyMask_bVolumeDirectionalLightTint) | (value ? __PropertyMask_bVolumeDirectionalLightTint : 0));
		}
	}

	public unsafe bool DitheredLODTransition
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_DitheredLODTransition) & __PropertyMask_DitheredLODTransition) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_DitheredLODTransition) = (byte)((*(byte*)(NativePtr + __PropertyOffset_DitheredLODTransition) & ~__PropertyMask_DitheredLODTransition) | (value ? __PropertyMask_DitheredLODTransition : 0));
		}
	}

	public unsafe bool DitherOpacityMask
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_DitherOpacityMask) & __PropertyMask_DitherOpacityMask) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_DitherOpacityMask) = (byte)((*(byte*)(NativePtr + __PropertyOffset_DitherOpacityMask) & ~__PropertyMask_DitherOpacityMask) | (value ? __PropertyMask_DitherOpacityMask : 0));
		}
	}

	public unsafe bool bAllowNegativeEmissiveColor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowNegativeEmissiveColor) & __PropertyMask_bAllowNegativeEmissiveColor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowNegativeEmissiveColor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowNegativeEmissiveColor) & ~__PropertyMask_bAllowNegativeEmissiveColor) | (value ? __PropertyMask_bAllowNegativeEmissiveColor : 0));
		}
	}

	public unsafe bool bEnableMobileSeparateTranslucency
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableMobileSeparateTranslucency) & __PropertyMask_bEnableMobileSeparateTranslucency) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableMobileSeparateTranslucency) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableMobileSeparateTranslucency) & ~__PropertyMask_bEnableMobileSeparateTranslucency) | (value ? __PropertyMask_bEnableMobileSeparateTranslucency : 0));
		}
	}

	public unsafe bool bUseNormalDither
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseNormalDither) & __PropertyMask_bUseNormalDither) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseNormalDither) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseNormalDither) & ~__PropertyMask_bUseNormalDither) | (value ? __PropertyMask_bUseNormalDither : 0));
		}
	}

	public unsafe float NormalDitherScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NormalDitherScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NormalDitherScale) = value;
		}
	}

	public unsafe float WPORTCullDistScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WPORTCullDistScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WPORTCullDistScale) = value;
		}
	}

	public unsafe int NumCustomizedUVs
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumCustomizedUVs);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumCustomizedUVs) = value;
		}
	}

	public unsafe float TranslucencyDirectionalLightingIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TranslucencyDirectionalLightingIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TranslucencyDirectionalLightingIntensity) = value;
		}
	}

	public unsafe float TranslucentShadowDensityScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TranslucentShadowDensityScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TranslucentShadowDensityScale) = value;
		}
	}

	public unsafe float TranslucentSelfShadowDensityScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TranslucentSelfShadowDensityScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TranslucentSelfShadowDensityScale) = value;
		}
	}

	public unsafe float TranslucentSelfShadowSecondDensityScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TranslucentSelfShadowSecondDensityScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TranslucentSelfShadowSecondDensityScale) = value;
		}
	}

	public unsafe float TranslucentSelfShadowSecondOpacity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TranslucentSelfShadowSecondOpacity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TranslucentSelfShadowSecondOpacity) = value;
		}
	}

	public unsafe float TranslucentBackscatteringExponent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TranslucentBackscatteringExponent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TranslucentBackscatteringExponent) = value;
		}
	}

	public unsafe FLinearColor TranslucentMultipleScatteringExtinction
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_TranslucentMultipleScatteringExtinction);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_TranslucentMultipleScatteringExtinction) = value;
		}
	}

	public unsafe float TranslucentShadowStartOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TranslucentShadowStartOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TranslucentShadowStartOffset) = value;
		}
	}

	public unsafe bool bDisableDepthTest
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableDepthTest) & __PropertyMask_bDisableDepthTest) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableDepthTest) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableDepthTest) & ~__PropertyMask_bDisableDepthTest) | (value ? __PropertyMask_bDisableDepthTest : 0));
		}
	}

	public unsafe bool bAllowOcclusionCullingWhenDepthTestDisabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowOcclusionCullingWhenDepthTestDisabled) & __PropertyMask_bAllowOcclusionCullingWhenDepthTestDisabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowOcclusionCullingWhenDepthTestDisabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowOcclusionCullingWhenDepthTestDisabled) & ~__PropertyMask_bAllowOcclusionCullingWhenDepthTestDisabled) | (value ? __PropertyMask_bAllowOcclusionCullingWhenDepthTestDisabled : 0));
		}
	}

	public unsafe bool bWriteOnlyAlpha
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWriteOnlyAlpha) & __PropertyMask_bWriteOnlyAlpha) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWriteOnlyAlpha) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWriteOnlyAlpha) & ~__PropertyMask_bWriteOnlyAlpha) | (value ? __PropertyMask_bWriteOnlyAlpha : 0));
		}
	}

	public unsafe bool bGenerateSphericalParticleNormals
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateSphericalParticleNormals) & __PropertyMask_bGenerateSphericalParticleNormals) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateSphericalParticleNormals) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateSphericalParticleNormals) & ~__PropertyMask_bGenerateSphericalParticleNormals) | (value ? __PropertyMask_bGenerateSphericalParticleNormals : 0));
		}
	}

	public unsafe bool bTangentSpaceNormal
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTangentSpaceNormal) & __PropertyMask_bTangentSpaceNormal) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTangentSpaceNormal) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTangentSpaceNormal) & ~__PropertyMask_bTangentSpaceNormal) | (value ? __PropertyMask_bTangentSpaceNormal : 0));
		}
	}

	public unsafe bool bUseEmissiveForDynamicAreaLighting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseEmissiveForDynamicAreaLighting) & __PropertyMask_bUseEmissiveForDynamicAreaLighting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseEmissiveForDynamicAreaLighting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseEmissiveForDynamicAreaLighting) & ~__PropertyMask_bUseEmissiveForDynamicAreaLighting) | (value ? __PropertyMask_bUseEmissiveForDynamicAreaLighting : 0));
		}
	}

	public unsafe bool bBlockGI
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBlockGI) & __PropertyMask_bBlockGI) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBlockGI) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBlockGI) & ~__PropertyMask_bBlockGI) | (value ? __PropertyMask_bBlockGI : 0));
		}
	}

	public unsafe bool bUsedAsSpecialEngineMaterial
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedAsSpecialEngineMaterial) & __PropertyMask_bUsedAsSpecialEngineMaterial) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedAsSpecialEngineMaterial) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedAsSpecialEngineMaterial) & ~__PropertyMask_bUsedAsSpecialEngineMaterial) | (value ? __PropertyMask_bUsedAsSpecialEngineMaterial : 0));
		}
	}

	public unsafe bool bUsedWithSkeletalMesh
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithSkeletalMesh) & __PropertyMask_bUsedWithSkeletalMesh) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithSkeletalMesh) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithSkeletalMesh) & ~__PropertyMask_bUsedWithSkeletalMesh) | (value ? __PropertyMask_bUsedWithSkeletalMesh : 0));
		}
	}

	public unsafe bool bUsedWithBakedBoneMesh
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithBakedBoneMesh) & __PropertyMask_bUsedWithBakedBoneMesh) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithBakedBoneMesh) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithBakedBoneMesh) & ~__PropertyMask_bUsedWithBakedBoneMesh) | (value ? __PropertyMask_bUsedWithBakedBoneMesh : 0));
		}
	}

	public unsafe bool bUsedWithExpandedTexcoordsSkeletalMesh
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithExpandedTexcoordsSkeletalMesh) & __PropertyMask_bUsedWithExpandedTexcoordsSkeletalMesh) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithExpandedTexcoordsSkeletalMesh) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithExpandedTexcoordsSkeletalMesh) & ~__PropertyMask_bUsedWithExpandedTexcoordsSkeletalMesh) | (value ? __PropertyMask_bUsedWithExpandedTexcoordsSkeletalMesh : 0));
		}
	}

	public unsafe bool bIsOnlyForSkeletalMesh
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsOnlyForSkeletalMesh) & __PropertyMask_bIsOnlyForSkeletalMesh) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsOnlyForSkeletalMesh) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsOnlyForSkeletalMesh) & ~__PropertyMask_bIsOnlyForSkeletalMesh) | (value ? __PropertyMask_bIsOnlyForSkeletalMesh : 0));
		}
	}

	public unsafe bool bIsDisableWuYinQuLayer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsDisableWuYinQuLayer) & __PropertyMask_bIsDisableWuYinQuLayer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsDisableWuYinQuLayer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsDisableWuYinQuLayer) & ~__PropertyMask_bIsDisableWuYinQuLayer) | (value ? __PropertyMask_bIsDisableWuYinQuLayer : 0));
		}
	}

	public unsafe bool bIsDisableWetLayer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsDisableWetLayer) & __PropertyMask_bIsDisableWetLayer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsDisableWetLayer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsDisableWetLayer) & ~__PropertyMask_bIsDisableWetLayer) | (value ? __PropertyMask_bIsDisableWetLayer : 0));
		}
	}

	public unsafe bool bIsNoWaterForToon
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsNoWaterForToon) & __PropertyMask_bIsNoWaterForToon) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsNoWaterForToon) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsNoWaterForToon) & ~__PropertyMask_bIsNoWaterForToon) | (value ? __PropertyMask_bIsNoWaterForToon : 0));
		}
	}

	public unsafe bool bUsedWithShadowSVT
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithShadowSVT) & __PropertyMask_bUsedWithShadowSVT) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithShadowSVT) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithShadowSVT) & ~__PropertyMask_bUsedWithShadowSVT) | (value ? __PropertyMask_bUsedWithShadowSVT : 0));
		}
	}

	public unsafe bool bSingleLayerWaterRainDrop
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSingleLayerWaterRainDrop) & __PropertyMask_bSingleLayerWaterRainDrop) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSingleLayerWaterRainDrop) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSingleLayerWaterRainDrop) & ~__PropertyMask_bSingleLayerWaterRainDrop) | (value ? __PropertyMask_bSingleLayerWaterRainDrop : 0));
		}
	}

	public unsafe bool bSingleLayerWaterSSRProxy
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSingleLayerWaterSSRProxy) & __PropertyMask_bSingleLayerWaterSSRProxy) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSingleLayerWaterSSRProxy) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSingleLayerWaterSSRProxy) & ~__PropertyMask_bSingleLayerWaterSSRProxy) | (value ? __PropertyMask_bSingleLayerWaterSSRProxy : 0));
		}
	}

	public unsafe bool bWriteDepthToGbuffer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWriteDepthToGbuffer) & __PropertyMask_bWriteDepthToGbuffer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWriteDepthToGbuffer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWriteDepthToGbuffer) & ~__PropertyMask_bWriteDepthToGbuffer) | (value ? __PropertyMask_bWriteDepthToGbuffer : 0));
		}
	}

	public unsafe bool bUseAnisotropy
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseAnisotropy) & __PropertyMask_bUseAnisotropy) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseAnisotropy) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseAnisotropy) & ~__PropertyMask_bUseAnisotropy) | (value ? __PropertyMask_bUseAnisotropy : 0));
		}
	}

	public unsafe bool bKuroSceneTranslucency
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroSceneTranslucency) & __PropertyMask_bKuroSceneTranslucency) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroSceneTranslucency) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroSceneTranslucency) & ~__PropertyMask_bKuroSceneTranslucency) | (value ? __PropertyMask_bKuroSceneTranslucency : 0));
		}
	}

	public unsafe bool bKuroTranslucencyWaterMasked
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroTranslucencyWaterMasked) & __PropertyMask_bKuroTranslucencyWaterMasked) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroTranslucencyWaterMasked) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroTranslucencyWaterMasked) & ~__PropertyMask_bKuroTranslucencyWaterMasked) | (value ? __PropertyMask_bKuroTranslucencyWaterMasked : 0));
		}
	}

	public unsafe bool bKuroVolumeCloud
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroVolumeCloud) & __PropertyMask_bKuroVolumeCloud) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroVolumeCloud) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroVolumeCloud) & ~__PropertyMask_bKuroVolumeCloud) | (value ? __PropertyMask_bKuroVolumeCloud : 0));
		}
	}

	public unsafe bool bKuroDownsampleTranslucency
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroDownsampleTranslucency) & __PropertyMask_bKuroDownsampleTranslucency) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroDownsampleTranslucency) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroDownsampleTranslucency) & ~__PropertyMask_bKuroDownsampleTranslucency) | (value ? __PropertyMask_bKuroDownsampleTranslucency : 0));
		}
	}

	public unsafe bool bKuroTranslucencyWriteDepth
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroTranslucencyWriteDepth) & __PropertyMask_bKuroTranslucencyWriteDepth) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroTranslucencyWriteDepth) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroTranslucencyWriteDepth) & ~__PropertyMask_bKuroTranslucencyWriteDepth) | (value ? __PropertyMask_bKuroTranslucencyWriteDepth : 0));
		}
	}

	public unsafe bool bKuroFakeDecalStencil
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroFakeDecalStencil) & __PropertyMask_bKuroFakeDecalStencil) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroFakeDecalStencil) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroFakeDecalStencil) & ~__PropertyMask_bKuroFakeDecalStencil) | (value ? __PropertyMask_bKuroFakeDecalStencil : 0));
		}
	}

	public unsafe bool bUsedWithOutline
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithOutline) & __PropertyMask_bUsedWithOutline) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithOutline) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithOutline) & ~__PropertyMask_bUsedWithOutline) | (value ? __PropertyMask_bUsedWithOutline : 0));
		}
	}

	public unsafe bool bUsedWithStencilOnlyWrite
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithStencilOnlyWrite) & __PropertyMask_bUsedWithStencilOnlyWrite) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithStencilOnlyWrite) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithStencilOnlyWrite) & ~__PropertyMask_bUsedWithStencilOnlyWrite) | (value ? __PropertyMask_bUsedWithStencilOnlyWrite : 0));
		}
	}

	public unsafe bool bUsedWithFaceShadowMesh
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithFaceShadowMesh) & __PropertyMask_bUsedWithFaceShadowMesh) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithFaceShadowMesh) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithFaceShadowMesh) & ~__PropertyMask_bUsedWithFaceShadowMesh) | (value ? __PropertyMask_bUsedWithFaceShadowMesh : 0));
		}
	}

	public unsafe bool bUsedWithEmpty
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithEmpty) & __PropertyMask_bUsedWithEmpty) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithEmpty) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithEmpty) & ~__PropertyMask_bUsedWithEmpty) | (value ? __PropertyMask_bUsedWithEmpty : 0));
		}
	}

	public unsafe bool bUsedForGenerate2DMap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedForGenerate2DMap) & __PropertyMask_bUsedForGenerate2DMap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedForGenerate2DMap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedForGenerate2DMap) & ~__PropertyMask_bUsedForGenerate2DMap) | (value ? __PropertyMask_bUsedForGenerate2DMap : 0));
		}
	}

	public unsafe byte Generate2DMapStencil
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_Generate2DMapStencil);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_Generate2DMapStencil) = value;
		}
	}

	public unsafe bool bLandscapeMaterialWithHoles
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLandscapeMaterialWithHoles) & __PropertyMask_bLandscapeMaterialWithHoles) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLandscapeMaterialWithHoles) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLandscapeMaterialWithHoles) & ~__PropertyMask_bLandscapeMaterialWithHoles) | (value ? __PropertyMask_bLandscapeMaterialWithHoles : 0));
		}
	}

	public unsafe bool bCompileRuntimeVirtualTextureVariant
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCompileRuntimeVirtualTextureVariant) & __PropertyMask_bCompileRuntimeVirtualTextureVariant) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCompileRuntimeVirtualTextureVariant) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCompileRuntimeVirtualTextureVariant) & ~__PropertyMask_bCompileRuntimeVirtualTextureVariant) | (value ? __PropertyMask_bCompileRuntimeVirtualTextureVariant : 0));
		}
	}

	public unsafe bool bUsedWithKuroTrail
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithKuroTrail) & __PropertyMask_bUsedWithKuroTrail) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithKuroTrail) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithKuroTrail) & ~__PropertyMask_bUsedWithKuroTrail) | (value ? __PropertyMask_bUsedWithKuroTrail : 0));
		}
	}

	public unsafe bool bBakeImposter
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBakeImposter) & __PropertyMask_bBakeImposter) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBakeImposter) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBakeImposter) & ~__PropertyMask_bBakeImposter) | (value ? __PropertyMask_bBakeImposter : 0));
		}
	}

	public unsafe bool bUsedWithHLODVertexCompression
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithHLODVertexCompression) & __PropertyMask_bUsedWithHLODVertexCompression) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithHLODVertexCompression) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithHLODVertexCompression) & ~__PropertyMask_bUsedWithHLODVertexCompression) | (value ? __PropertyMask_bUsedWithHLODVertexCompression : 0));
		}
	}

	public unsafe bool bHasPreDepthPass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasPreDepthPass) & __PropertyMask_bHasPreDepthPass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasPreDepthPass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasPreDepthPass) & ~__PropertyMask_bHasPreDepthPass) | (value ? __PropertyMask_bHasPreDepthPass : 0));
		}
	}

	public unsafe bool bMobileNoPreDepthPass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMobileNoPreDepthPass) & __PropertyMask_bMobileNoPreDepthPass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMobileNoPreDepthPass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMobileNoPreDepthPass) & ~__PropertyMask_bMobileNoPreDepthPass) | (value ? __PropertyMask_bMobileNoPreDepthPass : 0));
		}
	}

	public unsafe bool bDrawPreDepthOnly
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawPreDepthOnly) & __PropertyMask_bDrawPreDepthOnly) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawPreDepthOnly) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawPreDepthOnly) & ~__PropertyMask_bDrawPreDepthOnly) | (value ? __PropertyMask_bDrawPreDepthOnly : 0));
		}
	}

	public unsafe bool bHasDataDistortionPass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasDataDistortionPass) & __PropertyMask_bHasDataDistortionPass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasDataDistortionPass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasDataDistortionPass) & ~__PropertyMask_bHasDataDistortionPass) | (value ? __PropertyMask_bHasDataDistortionPass : 0));
		}
	}

	public unsafe bool bHasCustomWPOVariant
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasCustomWPOVariant) & __PropertyMask_bHasCustomWPOVariant) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasCustomWPOVariant) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasCustomWPOVariant) & ~__PropertyMask_bHasCustomWPOVariant) | (value ? __PropertyMask_bHasCustomWPOVariant : 0));
		}
	}

	public unsafe bool DissolveInBurst
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_DissolveInBurst) & __PropertyMask_DissolveInBurst) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_DissolveInBurst) = (byte)((*(byte*)(NativePtr + __PropertyOffset_DissolveInBurst) & ~__PropertyMask_DissolveInBurst) | (value ? __PropertyMask_DissolveInBurst : 0));
		}
	}

	public unsafe bool WaterDissolveInBurst
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_WaterDissolveInBurst) & __PropertyMask_WaterDissolveInBurst) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_WaterDissolveInBurst) = (byte)((*(byte*)(NativePtr + __PropertyOffset_WaterDissolveInBurst) & ~__PropertyMask_WaterDissolveInBurst) | (value ? __PropertyMask_WaterDissolveInBurst : 0));
		}
	}

	public unsafe byte ToonCustomStencilTestBit
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_ToonCustomStencilTestBit);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_ToonCustomStencilTestBit) = value;
		}
	}

	public unsafe bool bEffectSpaceWrite
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEffectSpaceWrite) & __PropertyMask_bEffectSpaceWrite) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEffectSpaceWrite) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEffectSpaceWrite) & ~__PropertyMask_bEffectSpaceWrite) | (value ? __PropertyMask_bEffectSpaceWrite : 0));
		}
	}

	public unsafe bool bEffectSpaceRead
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEffectSpaceRead) & __PropertyMask_bEffectSpaceRead) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEffectSpaceRead) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEffectSpaceRead) & ~__PropertyMask_bEffectSpaceRead) | (value ? __PropertyMask_bEffectSpaceRead : 0));
		}
	}

	public unsafe bool bXRayBodyStencil
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bXRayBodyStencil) & __PropertyMask_bXRayBodyStencil) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bXRayBodyStencil) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bXRayBodyStencil) & ~__PropertyMask_bXRayBodyStencil) | (value ? __PropertyMask_bXRayBodyStencil : 0));
		}
	}

	public unsafe bool bRenderInKuroVolumetricLightColorMask
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderInKuroVolumetricLightColorMask) & __PropertyMask_bRenderInKuroVolumetricLightColorMask) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderInKuroVolumetricLightColorMask) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderInKuroVolumetricLightColorMask) & ~__PropertyMask_bRenderInKuroVolumetricLightColorMask) | (value ? __PropertyMask_bRenderInKuroVolumetricLightColorMask : 0));
		}
	}

	public unsafe bool bKuroBlendWaterTranslucency
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroBlendWaterTranslucency) & __PropertyMask_bKuroBlendWaterTranslucency) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroBlendWaterTranslucency) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroBlendWaterTranslucency) & ~__PropertyMask_bKuroBlendWaterTranslucency) | (value ? __PropertyMask_bKuroBlendWaterTranslucency : 0));
		}
	}

	public unsafe bool bSupportsUBInstancing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportsUBInstancing) & __PropertyMask_bSupportsUBInstancing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportsUBInstancing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportsUBInstancing) & ~__PropertyMask_bSupportsUBInstancing) | (value ? __PropertyMask_bSupportsUBInstancing : 0));
		}
	}

	public unsafe bool bSupportsDrawMaterialToRT
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportsDrawMaterialToRT) & __PropertyMask_bSupportsDrawMaterialToRT) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportsDrawMaterialToRT) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportsDrawMaterialToRT) & ~__PropertyMask_bSupportsDrawMaterialToRT) | (value ? __PropertyMask_bSupportsDrawMaterialToRT : 0));
		}
	}

	public unsafe bool bUsedWithEditorCompositing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithEditorCompositing) & __PropertyMask_bUsedWithEditorCompositing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithEditorCompositing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithEditorCompositing) & ~__PropertyMask_bUsedWithEditorCompositing) | (value ? __PropertyMask_bUsedWithEditorCompositing : 0));
		}
	}

	public unsafe bool bUsedWithParticleSprites
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithParticleSprites) & __PropertyMask_bUsedWithParticleSprites) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithParticleSprites) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithParticleSprites) & ~__PropertyMask_bUsedWithParticleSprites) | (value ? __PropertyMask_bUsedWithParticleSprites : 0));
		}
	}

	public unsafe bool bUsedWithBeamTrails
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithBeamTrails) & __PropertyMask_bUsedWithBeamTrails) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithBeamTrails) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithBeamTrails) & ~__PropertyMask_bUsedWithBeamTrails) | (value ? __PropertyMask_bUsedWithBeamTrails : 0));
		}
	}

	public unsafe bool bUsedWithMeshParticles
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithMeshParticles) & __PropertyMask_bUsedWithMeshParticles) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithMeshParticles) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithMeshParticles) & ~__PropertyMask_bUsedWithMeshParticles) | (value ? __PropertyMask_bUsedWithMeshParticles : 0));
		}
	}

	public unsafe bool bUsedWithNiagaraSprites
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithNiagaraSprites) & __PropertyMask_bUsedWithNiagaraSprites) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithNiagaraSprites) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithNiagaraSprites) & ~__PropertyMask_bUsedWithNiagaraSprites) | (value ? __PropertyMask_bUsedWithNiagaraSprites : 0));
		}
	}

	public unsafe bool bUsedWithNiagaraRibbons
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithNiagaraRibbons) & __PropertyMask_bUsedWithNiagaraRibbons) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithNiagaraRibbons) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithNiagaraRibbons) & ~__PropertyMask_bUsedWithNiagaraRibbons) | (value ? __PropertyMask_bUsedWithNiagaraRibbons : 0));
		}
	}

	public unsafe bool bUsedWithNiagaraMeshParticles
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithNiagaraMeshParticles) & __PropertyMask_bUsedWithNiagaraMeshParticles) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithNiagaraMeshParticles) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithNiagaraMeshParticles) & ~__PropertyMask_bUsedWithNiagaraMeshParticles) | (value ? __PropertyMask_bUsedWithNiagaraMeshParticles : 0));
		}
	}

	public unsafe bool bUsedWithGeometryCache
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithGeometryCache) & __PropertyMask_bUsedWithGeometryCache) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithGeometryCache) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithGeometryCache) & ~__PropertyMask_bUsedWithGeometryCache) | (value ? __PropertyMask_bUsedWithGeometryCache : 0));
		}
	}

	public unsafe bool bUsedWithStaticLighting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithStaticLighting) & __PropertyMask_bUsedWithStaticLighting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithStaticLighting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithStaticLighting) & ~__PropertyMask_bUsedWithStaticLighting) | (value ? __PropertyMask_bUsedWithStaticLighting : 0));
		}
	}

	public unsafe bool bUsedWithMorphTargets
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithMorphTargets) & __PropertyMask_bUsedWithMorphTargets) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithMorphTargets) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithMorphTargets) & ~__PropertyMask_bUsedWithMorphTargets) | (value ? __PropertyMask_bUsedWithMorphTargets : 0));
		}
	}

	public unsafe bool bUsedWithSplineMeshes
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithSplineMeshes) & __PropertyMask_bUsedWithSplineMeshes) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithSplineMeshes) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithSplineMeshes) & ~__PropertyMask_bUsedWithSplineMeshes) | (value ? __PropertyMask_bUsedWithSplineMeshes : 0));
		}
	}

	public unsafe bool bUsedWithInstancedSplineMeshes
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithInstancedSplineMeshes) & __PropertyMask_bUsedWithInstancedSplineMeshes) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithInstancedSplineMeshes) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithInstancedSplineMeshes) & ~__PropertyMask_bUsedWithInstancedSplineMeshes) | (value ? __PropertyMask_bUsedWithInstancedSplineMeshes : 0));
		}
	}

	public unsafe bool bUsedWithInstancedStaticMeshes
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithInstancedStaticMeshes) & __PropertyMask_bUsedWithInstancedStaticMeshes) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithInstancedStaticMeshes) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithInstancedStaticMeshes) & ~__PropertyMask_bUsedWithInstancedStaticMeshes) | (value ? __PropertyMask_bUsedWithInstancedStaticMeshes : 0));
		}
	}

	public unsafe bool bUsedWithGeometryCollections
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithGeometryCollections) & __PropertyMask_bUsedWithGeometryCollections) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithGeometryCollections) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithGeometryCollections) & ~__PropertyMask_bUsedWithGeometryCollections) | (value ? __PropertyMask_bUsedWithGeometryCollections : 0));
		}
	}

	public unsafe bool bUsesDistortion
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsesDistortion) & __PropertyMask_bUsesDistortion) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsesDistortion) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsesDistortion) & ~__PropertyMask_bUsesDistortion) | (value ? __PropertyMask_bUsesDistortion : 0));
		}
	}

	public unsafe bool bUsedWithClothing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithClothing) & __PropertyMask_bUsedWithClothing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithClothing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithClothing) & ~__PropertyMask_bUsedWithClothing) | (value ? __PropertyMask_bUsedWithClothing : 0));
		}
	}

	public unsafe bool bUsedWithWater
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithWater) & __PropertyMask_bUsedWithWater) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithWater) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithWater) & ~__PropertyMask_bUsedWithWater) | (value ? __PropertyMask_bUsedWithWater : 0));
		}
	}

	public unsafe bool bEnableRiverFluxVF
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableRiverFluxVF) & __PropertyMask_bEnableRiverFluxVF) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableRiverFluxVF) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableRiverFluxVF) & ~__PropertyMask_bEnableRiverFluxVF) | (value ? __PropertyMask_bEnableRiverFluxVF : 0));
		}
	}

	public unsafe bool bUsedWithHairStrands
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithHairStrands) & __PropertyMask_bUsedWithHairStrands) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithHairStrands) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithHairStrands) & ~__PropertyMask_bUsedWithHairStrands) | (value ? __PropertyMask_bUsedWithHairStrands : 0));
		}
	}

	public unsafe bool bUsedWithLidarPointCloud
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithLidarPointCloud) & __PropertyMask_bUsedWithLidarPointCloud) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithLidarPointCloud) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithLidarPointCloud) & ~__PropertyMask_bUsedWithLidarPointCloud) | (value ? __PropertyMask_bUsedWithLidarPointCloud : 0));
		}
	}

	public unsafe bool bUsedWithVirtualHeightfieldMesh
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithVirtualHeightfieldMesh) & __PropertyMask_bUsedWithVirtualHeightfieldMesh) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithVirtualHeightfieldMesh) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithVirtualHeightfieldMesh) & ~__PropertyMask_bUsedWithVirtualHeightfieldMesh) | (value ? __PropertyMask_bUsedWithVirtualHeightfieldMesh : 0));
		}
	}

	public unsafe bool bRemoveLocalVertexFactory
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRemoveLocalVertexFactory) & __PropertyMask_bRemoveLocalVertexFactory) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRemoveLocalVertexFactory) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRemoveLocalVertexFactory) & ~__PropertyMask_bRemoveLocalVertexFactory) | (value ? __PropertyMask_bRemoveLocalVertexFactory : 0));
		}
	}

	public unsafe bool bUsedWithMarchingCubes
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithMarchingCubes) & __PropertyMask_bUsedWithMarchingCubes) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithMarchingCubes) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithMarchingCubes) & ~__PropertyMask_bUsedWithMarchingCubes) | (value ? __PropertyMask_bUsedWithMarchingCubes : 0));
		}
	}

	public unsafe bool bUsedWithKuroCSInteractiveObject
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithKuroCSInteractiveObject) & __PropertyMask_bUsedWithKuroCSInteractiveObject) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithKuroCSInteractiveObject) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithKuroCSInteractiveObject) & ~__PropertyMask_bUsedWithKuroCSInteractiveObject) | (value ? __PropertyMask_bUsedWithKuroCSInteractiveObject : 0));
		}
	}

	public unsafe bool bUsedWithNanite
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithNanite) & __PropertyMask_bUsedWithNanite) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithNanite) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithNanite) & ~__PropertyMask_bUsedWithNanite) | (value ? __PropertyMask_bUsedWithNanite : 0));
		}
	}

	public unsafe bool bUsedWithVolumetricCloud
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithVolumetricCloud) & __PropertyMask_bUsedWithVolumetricCloud) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithVolumetricCloud) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithVolumetricCloud) & ~__PropertyMask_bUsedWithVolumetricCloud) | (value ? __PropertyMask_bUsedWithVolumetricCloud : 0));
		}
	}

	public unsafe bool bUsedWithHeterogeneousVolumes
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithHeterogeneousVolumes) & __PropertyMask_bUsedWithHeterogeneousVolumes) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithHeterogeneousVolumes) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithHeterogeneousVolumes) & ~__PropertyMask_bUsedWithHeterogeneousVolumes) | (value ? __PropertyMask_bUsedWithHeterogeneousVolumes : 0));
		}
	}

	public unsafe bool bUsedWithTransvoxel
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithTransvoxel) & __PropertyMask_bUsedWithTransvoxel) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithTransvoxel) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithTransvoxel) & ~__PropertyMask_bUsedWithTransvoxel) | (value ? __PropertyMask_bUsedWithTransvoxel : 0));
		}
	}

	public unsafe bool bUsedWithUI_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedWithUI_DEPRECATED) & __PropertyMask_bUsedWithUI_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedWithUI_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedWithUI_DEPRECATED) & ~__PropertyMask_bUsedWithUI_DEPRECATED) | (value ? __PropertyMask_bUsedWithUI_DEPRECATED : 0));
		}
	}

	public unsafe bool bAutomaticallySetUsageInEditor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutomaticallySetUsageInEditor) & __PropertyMask_bAutomaticallySetUsageInEditor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutomaticallySetUsageInEditor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutomaticallySetUsageInEditor) & ~__PropertyMask_bAutomaticallySetUsageInEditor) | (value ? __PropertyMask_bAutomaticallySetUsageInEditor : 0));
		}
	}

	public unsafe bool bFullyRough
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFullyRough) & __PropertyMask_bFullyRough) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFullyRough) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFullyRough) & ~__PropertyMask_bFullyRough) | (value ? __PropertyMask_bFullyRough : 0));
		}
	}

	public unsafe bool bUseFullPrecision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseFullPrecision) & __PropertyMask_bUseFullPrecision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseFullPrecision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseFullPrecision) & ~__PropertyMask_bUseFullPrecision) | (value ? __PropertyMask_bUseFullPrecision : 0));
		}
	}

	public unsafe bool bUseFullPrecisionParams
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseFullPrecisionParams) & __PropertyMask_bUseFullPrecisionParams) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseFullPrecisionParams) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseFullPrecisionParams) & ~__PropertyMask_bUseFullPrecisionParams) | (value ? __PropertyMask_bUseFullPrecisionParams : 0));
		}
	}

	public unsafe bool bUseHalfPrecisionVS
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseHalfPrecisionVS) & __PropertyMask_bUseHalfPrecisionVS) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseHalfPrecisionVS) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseHalfPrecisionVS) & ~__PropertyMask_bUseHalfPrecisionVS) | (value ? __PropertyMask_bUseHalfPrecisionVS : 0));
		}
	}

	public unsafe bool bUseLightmapDirectionality
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseLightmapDirectionality) & __PropertyMask_bUseLightmapDirectionality) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseLightmapDirectionality) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseLightmapDirectionality) & ~__PropertyMask_bUseLightmapDirectionality) | (value ? __PropertyMask_bUseLightmapDirectionality : 0));
		}
	}

	public unsafe bool bUseAlphaToCoverage
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseAlphaToCoverage) & __PropertyMask_bUseAlphaToCoverage) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseAlphaToCoverage) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseAlphaToCoverage) & ~__PropertyMask_bUseAlphaToCoverage) | (value ? __PropertyMask_bUseAlphaToCoverage : 0));
		}
	}

	public unsafe bool bForwardRenderUsePreintegratedGFForSimpleIBL
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForwardRenderUsePreintegratedGFForSimpleIBL) & __PropertyMask_bForwardRenderUsePreintegratedGFForSimpleIBL) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForwardRenderUsePreintegratedGFForSimpleIBL) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForwardRenderUsePreintegratedGFForSimpleIBL) & ~__PropertyMask_bForwardRenderUsePreintegratedGFForSimpleIBL) | (value ? __PropertyMask_bForwardRenderUsePreintegratedGFForSimpleIBL : 0));
		}
	}

	public unsafe bool bUseHQForwardReflections
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseHQForwardReflections) & __PropertyMask_bUseHQForwardReflections) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseHQForwardReflections) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseHQForwardReflections) & ~__PropertyMask_bUseHQForwardReflections) | (value ? __PropertyMask_bUseHQForwardReflections : 0));
		}
	}

	public unsafe bool bUsePlanarForwardReflections
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsePlanarForwardReflections) & __PropertyMask_bUsePlanarForwardReflections) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsePlanarForwardReflections) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsePlanarForwardReflections) & ~__PropertyMask_bUsePlanarForwardReflections) | (value ? __PropertyMask_bUsePlanarForwardReflections : 0));
		}
	}

	public unsafe bool bNormalCurvatureToRoughness
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNormalCurvatureToRoughness) & __PropertyMask_bNormalCurvatureToRoughness) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNormalCurvatureToRoughness) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNormalCurvatureToRoughness) & ~__PropertyMask_bNormalCurvatureToRoughness) | (value ? __PropertyMask_bNormalCurvatureToRoughness : 0));
		}
	}

	public unsafe bool bEnableCrackFreeDisplacement
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableCrackFreeDisplacement) & __PropertyMask_bEnableCrackFreeDisplacement) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableCrackFreeDisplacement) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableCrackFreeDisplacement) & ~__PropertyMask_bEnableCrackFreeDisplacement) | (value ? __PropertyMask_bEnableCrackFreeDisplacement : 0));
		}
	}

	public unsafe bool bEnableAdaptiveTessellation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableAdaptiveTessellation) & __PropertyMask_bEnableAdaptiveTessellation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableAdaptiveTessellation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableAdaptiveTessellation) & ~__PropertyMask_bEnableAdaptiveTessellation) | (value ? __PropertyMask_bEnableAdaptiveTessellation : 0));
		}
	}

	public unsafe bool bDisableTessellationInShadowPass
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableTessellationInShadowPass) & __PropertyMask_bDisableTessellationInShadowPass) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableTessellationInShadowPass) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableTessellationInShadowPass) & ~__PropertyMask_bDisableTessellationInShadowPass) | (value ? __PropertyMask_bDisableTessellationInShadowPass : 0));
		}
	}

	public unsafe bool AllowTranslucentCustomDepthWrites
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_AllowTranslucentCustomDepthWrites) & __PropertyMask_AllowTranslucentCustomDepthWrites) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_AllowTranslucentCustomDepthWrites) = (byte)((*(byte*)(NativePtr + __PropertyOffset_AllowTranslucentCustomDepthWrites) & ~__PropertyMask_AllowTranslucentCustomDepthWrites) | (value ? __PropertyMask_AllowTranslucentCustomDepthWrites : 0));
		}
	}

	public unsafe bool AllowMobileSceneCustomDepthWrites
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_AllowMobileSceneCustomDepthWrites) & __PropertyMask_AllowMobileSceneCustomDepthWrites) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_AllowMobileSceneCustomDepthWrites) = (byte)((*(byte*)(NativePtr + __PropertyOffset_AllowMobileSceneCustomDepthWrites) & ~__PropertyMask_AllowMobileSceneCustomDepthWrites) | (value ? __PropertyMask_AllowMobileSceneCustomDepthWrites : 0));
		}
	}

	public unsafe bool bAllowFrontLayerTranslucency
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowFrontLayerTranslucency) & __PropertyMask_bAllowFrontLayerTranslucency) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowFrontLayerTranslucency) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowFrontLayerTranslucency) & ~__PropertyMask_bAllowFrontLayerTranslucency) | (value ? __PropertyMask_bAllowFrontLayerTranslucency : 0));
		}
	}

	public unsafe bool Wireframe
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_Wireframe) & __PropertyMask_Wireframe) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_Wireframe) = (byte)((*(byte*)(NativePtr + __PropertyOffset_Wireframe) & ~__PropertyMask_Wireframe) | (value ? __PropertyMask_Wireframe : 0));
		}
	}

	public unsafe TEnumAsByte<EMaterialShadingRate> ShadingRate
	{
		get
		{
			return *(TEnumAsByte<EMaterialShadingRate>*)(NativePtr + __PropertyOffset_ShadingRate);
		}
		set
		{
			*(TEnumAsByte<EMaterialShadingRate>*)(NativePtr + __PropertyOffset_ShadingRate) = value;
		}
	}

	public unsafe bool bDisableVRSImage
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDisableVRSImage);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDisableVRSImage) = value;
		}
	}

	public unsafe bool bCanMaskedBeAssumedOpaque
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanMaskedBeAssumedOpaque) & __PropertyMask_bCanMaskedBeAssumedOpaque) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanMaskedBeAssumedOpaque) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanMaskedBeAssumedOpaque) & ~__PropertyMask_bCanMaskedBeAssumedOpaque) | (value ? __PropertyMask_bCanMaskedBeAssumedOpaque : 0));
		}
	}

	public unsafe bool bIsMasked_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsMasked_DEPRECATED) & __PropertyMask_bIsMasked_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsMasked_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsMasked_DEPRECATED) & ~__PropertyMask_bIsMasked_DEPRECATED) | (value ? __PropertyMask_bIsMasked_DEPRECATED : 0));
		}
	}

	public unsafe bool bIsPreviewMaterial
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsPreviewMaterial) & __PropertyMask_bIsPreviewMaterial) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsPreviewMaterial) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsPreviewMaterial) & ~__PropertyMask_bIsPreviewMaterial) | (value ? __PropertyMask_bIsPreviewMaterial : 0));
		}
	}

	public unsafe bool bIsDebugMaterial
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsDebugMaterial) & __PropertyMask_bIsDebugMaterial) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsDebugMaterial) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsDebugMaterial) & ~__PropertyMask_bIsDebugMaterial) | (value ? __PropertyMask_bIsDebugMaterial : 0));
		}
	}

	public unsafe bool bIsFunctionPreviewMaterial
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsFunctionPreviewMaterial) & __PropertyMask_bIsFunctionPreviewMaterial) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsFunctionPreviewMaterial) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsFunctionPreviewMaterial) & ~__PropertyMask_bIsFunctionPreviewMaterial) | (value ? __PropertyMask_bIsFunctionPreviewMaterial : 0));
		}
	}

	public unsafe bool bUseMaterialAttributes
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseMaterialAttributes) & __PropertyMask_bUseMaterialAttributes) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseMaterialAttributes) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseMaterialAttributes) & ~__PropertyMask_bUseMaterialAttributes) | (value ? __PropertyMask_bUseMaterialAttributes : 0));
		}
	}

	public unsafe bool bCastRayTracedShadows
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastRayTracedShadows) & __PropertyMask_bCastRayTracedShadows) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastRayTracedShadows) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastRayTracedShadows) & ~__PropertyMask_bCastRayTracedShadows) | (value ? __PropertyMask_bCastRayTracedShadows : 0));
		}
	}

	public unsafe bool bCastRasterShadowsInRaytracing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastRasterShadowsInRaytracing) & __PropertyMask_bCastRasterShadowsInRaytracing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastRasterShadowsInRaytracing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastRasterShadowsInRaytracing) & ~__PropertyMask_bCastRasterShadowsInRaytracing) | (value ? __PropertyMask_bCastRasterShadowsInRaytracing : 0));
		}
	}

	public unsafe bool bDisableCastDynamicShadows
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableCastDynamicShadows) & __PropertyMask_bDisableCastDynamicShadows) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableCastDynamicShadows) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableCastDynamicShadows) & ~__PropertyMask_bDisableCastDynamicShadows) | (value ? __PropertyMask_bDisableCastDynamicShadows : 0));
		}
	}

	public unsafe bool bUseShadowPixelDepthOffset
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseShadowPixelDepthOffset) & __PropertyMask_bUseShadowPixelDepthOffset) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseShadowPixelDepthOffset) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseShadowPixelDepthOffset) & ~__PropertyMask_bUseShadowPixelDepthOffset) | (value ? __PropertyMask_bUseShadowPixelDepthOffset : 0));
		}
	}

	public unsafe bool bUseTranslucencyVertexFog
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseTranslucencyVertexFog) & __PropertyMask_bUseTranslucencyVertexFog) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseTranslucencyVertexFog) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseTranslucencyVertexFog) & ~__PropertyMask_bUseTranslucencyVertexFog) | (value ? __PropertyMask_bUseTranslucencyVertexFog : 0));
		}
	}

	public unsafe bool bUseTranslucencyEffectVertexFog
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseTranslucencyEffectVertexFog) & __PropertyMask_bUseTranslucencyEffectVertexFog) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseTranslucencyEffectVertexFog) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseTranslucencyEffectVertexFog) & ~__PropertyMask_bUseTranslucencyEffectVertexFog) | (value ? __PropertyMask_bUseTranslucencyEffectVertexFog : 0));
		}
	}

	public unsafe bool bApplyCloudFogging
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bApplyCloudFogging) & __PropertyMask_bApplyCloudFogging) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bApplyCloudFogging) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bApplyCloudFogging) & ~__PropertyMask_bApplyCloudFogging) | (value ? __PropertyMask_bApplyCloudFogging : 0));
		}
	}

	public unsafe bool bIsSky
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsSky) & __PropertyMask_bIsSky) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsSky) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsSky) & ~__PropertyMask_bIsSky) | (value ? __PropertyMask_bIsSky : 0));
		}
	}

	public unsafe bool bSupportRayTracing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportRayTracing) & __PropertyMask_bSupportRayTracing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportRayTracing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportRayTracing) & ~__PropertyMask_bSupportRayTracing) | (value ? __PropertyMask_bSupportRayTracing : 0));
		}
	}

	public unsafe bool bAutoSupportRayTracing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoSupportRayTracing) & __PropertyMask_bAutoSupportRayTracing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoSupportRayTracing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoSupportRayTracing) & ~__PropertyMask_bAutoSupportRayTracing) | (value ? __PropertyMask_bAutoSupportRayTracing : 0));
		}
	}

	public unsafe bool DisableNPCOptimiAsRayTracing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_DisableNPCOptimiAsRayTracing) & __PropertyMask_DisableNPCOptimiAsRayTracing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_DisableNPCOptimiAsRayTracing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_DisableNPCOptimiAsRayTracing) & ~__PropertyMask_DisableNPCOptimiAsRayTracing) | (value ? __PropertyMask_DisableNPCOptimiAsRayTracing : 0));
		}
	}

	public unsafe bool bUseAsRaytracedSky
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseAsRaytracedSky) & __PropertyMask_bUseAsRaytracedSky) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseAsRaytracedSky) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseAsRaytracedSky) & ~__PropertyMask_bUseAsRaytracedSky) | (value ? __PropertyMask_bUseAsRaytracedSky : 0));
		}
	}

	public unsafe bool bComputeFogPerPixel
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bComputeFogPerPixel) & __PropertyMask_bComputeFogPerPixel) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bComputeFogPerPixel) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bComputeFogPerPixel) & ~__PropertyMask_bComputeFogPerPixel) | (value ? __PropertyMask_bComputeFogPerPixel : 0));
		}
	}

	public unsafe bool bOutputTranslucentVelocity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOutputTranslucentVelocity) & __PropertyMask_bOutputTranslucentVelocity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOutputTranslucentVelocity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOutputTranslucentVelocity) & ~__PropertyMask_bOutputTranslucentVelocity) | (value ? __PropertyMask_bOutputTranslucentVelocity : 0));
		}
	}

	public unsafe bool bIsDisableOutputVelocity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsDisableOutputVelocity) & __PropertyMask_bIsDisableOutputVelocity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsDisableOutputVelocity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsDisableOutputVelocity) & ~__PropertyMask_bIsDisableOutputVelocity) | (value ? __PropertyMask_bIsDisableOutputVelocity : 0));
		}
	}

	public unsafe bool bIsMobileOutputVelocity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsMobileOutputVelocity) & __PropertyMask_bIsMobileOutputVelocity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsMobileOutputVelocity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsMobileOutputVelocity) & ~__PropertyMask_bIsMobileOutputVelocity) | (value ? __PropertyMask_bIsMobileOutputVelocity : 0));
		}
	}

	public unsafe bool bAllowDevelopmentShaderCompile
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowDevelopmentShaderCompile) & __PropertyMask_bAllowDevelopmentShaderCompile) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowDevelopmentShaderCompile) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowDevelopmentShaderCompile) & ~__PropertyMask_bAllowDevelopmentShaderCompile) | (value ? __PropertyMask_bAllowDevelopmentShaderCompile : 0));
		}
	}

	public unsafe bool bIsMaterialEditorStatsMaterial
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsMaterialEditorStatsMaterial) & __PropertyMask_bIsMaterialEditorStatsMaterial) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsMaterialEditorStatsMaterial) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsMaterialEditorStatsMaterial) & ~__PropertyMask_bIsMaterialEditorStatsMaterial) | (value ? __PropertyMask_bIsMaterialEditorStatsMaterial : 0));
		}
	}

	public unsafe bool BlendableOutputAlpha
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_BlendableOutputAlpha) & __PropertyMask_BlendableOutputAlpha) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_BlendableOutputAlpha) = (byte)((*(byte*)(NativePtr + __PropertyOffset_BlendableOutputAlpha) & ~__PropertyMask_BlendableOutputAlpha) | (value ? __PropertyMask_BlendableOutputAlpha : 0));
		}
	}

	public unsafe bool bAdditiveBlendToSceneColor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAdditiveBlendToSceneColor) & __PropertyMask_bAdditiveBlendToSceneColor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAdditiveBlendToSceneColor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAdditiveBlendToSceneColor) & ~__PropertyMask_bAdditiveBlendToSceneColor) | (value ? __PropertyMask_bAdditiveBlendToSceneColor : 0));
		}
	}

	public unsafe bool bEnableStencilTest
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableStencilTest) & __PropertyMask_bEnableStencilTest) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableStencilTest) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableStencilTest) & ~__PropertyMask_bEnableStencilTest) | (value ? __PropertyMask_bEnableStencilTest : 0));
		}
	}

	public unsafe byte StencilRefValue
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_StencilRefValue);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_StencilRefValue) = value;
		}
	}

	public unsafe bool bEnableOfficialCustomStencilTest
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableOfficialCustomStencilTest) & __PropertyMask_bEnableOfficialCustomStencilTest) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableOfficialCustomStencilTest) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableOfficialCustomStencilTest) & ~__PropertyMask_bEnableOfficialCustomStencilTest) | (value ? __PropertyMask_bEnableOfficialCustomStencilTest : 0));
		}
	}

	public unsafe byte OfficialCustomStencilValue
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_OfficialCustomStencilValue);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_OfficialCustomStencilValue) = value;
		}
	}

	public unsafe bool bInvertOfficialCustomStencilTest
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInvertOfficialCustomStencilTest) & __PropertyMask_bInvertOfficialCustomStencilTest) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInvertOfficialCustomStencilTest) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInvertOfficialCustomStencilTest) & ~__PropertyMask_bInvertOfficialCustomStencilTest) | (value ? __PropertyMask_bInvertOfficialCustomStencilTest : 0));
		}
	}

	public unsafe bool bOfficialCustomStencilOnlyBehind
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOfficialCustomStencilOnlyBehind) & __PropertyMask_bOfficialCustomStencilOnlyBehind) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOfficialCustomStencilOnlyBehind) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOfficialCustomStencilOnlyBehind) & ~__PropertyMask_bOfficialCustomStencilOnlyBehind) | (value ? __PropertyMask_bOfficialCustomStencilOnlyBehind : 0));
		}
	}

	public unsafe bool bWriteOfficialCustomStencilAfterOpaque
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWriteOfficialCustomStencilAfterOpaque) & __PropertyMask_bWriteOfficialCustomStencilAfterOpaque) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWriteOfficialCustomStencilAfterOpaque) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWriteOfficialCustomStencilAfterOpaque) & ~__PropertyMask_bWriteOfficialCustomStencilAfterOpaque) | (value ? __PropertyMask_bWriteOfficialCustomStencilAfterOpaque : 0));
		}
	}

	public unsafe bool bEnableOfficialCustomStencilShadowControl
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableOfficialCustomStencilShadowControl) & __PropertyMask_bEnableOfficialCustomStencilShadowControl) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableOfficialCustomStencilShadowControl) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableOfficialCustomStencilShadowControl) & ~__PropertyMask_bEnableOfficialCustomStencilShadowControl) | (value ? __PropertyMask_bEnableOfficialCustomStencilShadowControl : 0));
		}
	}

	public unsafe bool bEnableCustomStencilTest
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableCustomStencilTest) & __PropertyMask_bEnableCustomStencilTest) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableCustomStencilTest) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableCustomStencilTest) & ~__PropertyMask_bEnableCustomStencilTest) | (value ? __PropertyMask_bEnableCustomStencilTest : 0));
		}
	}

	public unsafe bool bEnableCustomStencilDepthTest
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableCustomStencilDepthTest) & __PropertyMask_bEnableCustomStencilDepthTest) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableCustomStencilDepthTest) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableCustomStencilDepthTest) & ~__PropertyMask_bEnableCustomStencilDepthTest) | (value ? __PropertyMask_bEnableCustomStencilDepthTest : 0));
		}
	}

	public unsafe byte CustomStencilRefValue
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_CustomStencilRefValue);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_CustomStencilRefValue) = value;
		}
	}

	public unsafe bool bEnableCustomStencilWrite
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableCustomStencilWrite) & __PropertyMask_bEnableCustomStencilWrite) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableCustomStencilWrite) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableCustomStencilWrite) & ~__PropertyMask_bEnableCustomStencilWrite) | (value ? __PropertyMask_bEnableCustomStencilWrite : 0));
		}
	}

	public unsafe byte CustomStencilWriteValue
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_CustomStencilWriteValue);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_CustomStencilWriteValue) = value;
		}
	}

	public unsafe bool bCustomStencilWriteOnly
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCustomStencilWriteOnly) & __PropertyMask_bCustomStencilWriteOnly) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCustomStencilWriteOnly) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCustomStencilWriteOnly) & ~__PropertyMask_bCustomStencilWriteOnly) | (value ? __PropertyMask_bCustomStencilWriteOnly : 0));
		}
	}

	public unsafe bool bCustomStencilWriteOnlyEnableDepthWrite
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCustomStencilWriteOnlyEnableDepthWrite) & __PropertyMask_bCustomStencilWriteOnlyEnableDepthWrite) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCustomStencilWriteOnlyEnableDepthWrite) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCustomStencilWriteOnlyEnableDepthWrite) & ~__PropertyMask_bCustomStencilWriteOnlyEnableDepthWrite) | (value ? __PropertyMask_bCustomStencilWriteOnlyEnableDepthWrite : 0));
		}
	}

	public unsafe bool bCustomStencilWriteDisableDepthTest
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCustomStencilWriteDisableDepthTest) & __PropertyMask_bCustomStencilWriteDisableDepthTest) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCustomStencilWriteDisableDepthTest) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCustomStencilWriteDisableDepthTest) & ~__PropertyMask_bCustomStencilWriteDisableDepthTest) | (value ? __PropertyMask_bCustomStencilWriteDisableDepthTest : 0));
		}
	}

	public unsafe bool bCustomStencilWriteRenderLast
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCustomStencilWriteRenderLast) & __PropertyMask_bCustomStencilWriteRenderLast) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCustomStencilWriteRenderLast) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCustomStencilWriteRenderLast) & ~__PropertyMask_bCustomStencilWriteRenderLast) | (value ? __PropertyMask_bCustomStencilWriteRenderLast : 0));
		}
	}

	public unsafe bool bRenderOnDepthTestFail
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderOnDepthTestFail) & __PropertyMask_bRenderOnDepthTestFail) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderOnDepthTestFail) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderOnDepthTestFail) & ~__PropertyMask_bRenderOnDepthTestFail) | (value ? __PropertyMask_bRenderOnDepthTestFail : 0));
		}
	}

	public unsafe bool bTranslucentDepthWrite
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTranslucentDepthWrite) & __PropertyMask_bTranslucentDepthWrite) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTranslucentDepthWrite) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTranslucentDepthWrite) & ~__PropertyMask_bTranslucentDepthWrite) | (value ? __PropertyMask_bTranslucentDepthWrite : 0));
		}
	}

	public unsafe bool bTranslucentPixelClip
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTranslucentPixelClip) & __PropertyMask_bTranslucentPixelClip) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTranslucentPixelClip) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTranslucentPixelClip) & ~__PropertyMask_bTranslucentPixelClip) | (value ? __PropertyMask_bTranslucentPixelClip : 0));
		}
	}

	public unsafe int BlendablePriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BlendablePriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BlendablePriority) = value;
		}
	}

	public unsafe bool bIsBlendable
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsBlendable) & __PropertyMask_bIsBlendable) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsBlendable) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsBlendable) & ~__PropertyMask_bIsBlendable) | (value ? __PropertyMask_bIsBlendable : 0));
		}
	}

	public unsafe ulong UsageFlagWarnings
	{
		get
		{
			return *(ulong*)(NativePtr + __PropertyOffset_UsageFlagWarnings);
		}
		set
		{
			*(ulong*)(NativePtr + __PropertyOffset_UsageFlagWarnings) = value;
		}
	}

	public unsafe float RefractionDepthBias
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RefractionDepthBias);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RefractionDepthBias) = value;
		}
	}

	public unsafe FGuid StateId
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_StateId);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_StateId) = value;
		}
	}

	public unsafe float MaxDisplacement
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDisplacement);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDisplacement) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMaterial()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMaterial(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UMaterial()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Material");
	}

	protected UMaterial(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
