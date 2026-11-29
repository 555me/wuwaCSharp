using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroRenderingRuntimeBPPluginBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroRenderingRuntimeBPPluginBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroRenderingRuntimeBPPluginBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroRenderingRuntimeBPPluginBPLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroRenderingRuntimeBPPluginBPLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void WriteRenderTargetColorEditorOnly(UTextureRenderTarget2D? RT, in TArray<FLinearColor>? Colors)
	{
		__WriteRenderTargetColorEditorOnly_Internal(RT?.NativePtr ?? IntPtr.Zero, (Colors ?? new TArray<FLinearColor>()).NativePtr);
	}

	public unsafe static void WpPEnterCaveOrRoom(UObject? WorldContextObject, in FName EncloseDataLayer, in FName EncloseSubDataLayer)
	{
		fixed (FName* ptr = &EncloseDataLayer)
		{
			void* ptr2 = ptr;
			fixed (FName* ptr3 = &EncloseSubDataLayer)
			{
				void* ptr4 = ptr3;
				__WpPEnterCaveOrRoom_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in EncloseDataLayer, in EncloseSubDataLayer);
			}
		}
	}

	public unsafe static void WpLeaveCaveOrRoom(UObject? WorldContextObject, in FName EncloseDataLayer, in FName EncloseSubDataLayer)
	{
		fixed (FName* ptr = &EncloseDataLayer)
		{
			void* ptr2 = ptr;
			fixed (FName* ptr3 = &EncloseSubDataLayer)
			{
				void* ptr4 = ptr3;
				__WpLeaveCaveOrRoom_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in EncloseDataLayer, in EncloseSubDataLayer);
			}
		}
	}

	public static void WpCancelAdjustLoadRange(UObject? WorldContextObject)
	{
		__WpCancelAdjustLoadRange_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void WpBeginLeaveCaveOrRoom(UObject? WorldContextObject, in FName EncloseDataLayer, in FName EncloseSubDataLayer)
	{
		fixed (FName* ptr = &EncloseDataLayer)
		{
			void* ptr2 = ptr;
			fixed (FName* ptr3 = &EncloseSubDataLayer)
			{
				void* ptr4 = ptr3;
				__WpBeginLeaveCaveOrRoom_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in EncloseDataLayer, in EncloseSubDataLayer);
			}
		}
	}

	public unsafe static void WpBeginEnterCaveOrRoom(UObject? WorldContextObject, in FName EncloseDataLayer, in FName EncloseSubDataLayer)
	{
		fixed (FName* ptr = &EncloseDataLayer)
		{
			void* ptr2 = ptr;
			fixed (FName* ptr3 = &EncloseSubDataLayer)
			{
				void* ptr4 = ptr3;
				__WpBeginEnterCaveOrRoom_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in EncloseDataLayer, in EncloseSubDataLayer);
			}
		}
	}

	public unsafe static void WeaponInteractCollisionAnyHit(UObject? WorldContextObject, FVector HitPos, int WeaponTypeID, ref bool HitBool, ref bool ValidBool, ref FVector OutHitPoint, ref FVector OutPos, ref FVector OutPosPre, ref string DebugInfo)
	{
		FString DebugInfo2 = FString.AllocTemp(DebugInfo);
		fixed (bool* ptr = &HitBool)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &ValidBool)
			{
				void* ptr4 = ptr3;
				fixed (FVector* ptr5 = &OutHitPoint)
				{
					void* ptr6 = ptr5;
					fixed (FVector* ptr7 = &OutPos)
					{
						void* ptr8 = ptr7;
						fixed (FVector* ptr9 = &OutPosPre)
						{
							void* ptr10 = ptr9;
							__WeaponInteractCollisionAnyHit_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, HitPos, WeaponTypeID, ref HitBool, ref ValidBool, ref OutHitPoint, ref OutPos, ref OutPosPre, ref DebugInfo2);
							DebugInfo = FString.ToString(in DebugInfo2);
							FString.NativeDestruct(&DebugInfo2);
						}
					}
				}
			}
		}
	}

	public unsafe static void WeaponInteractCollision(UObject? WorldContextObject, FVector HitPos, int WeaponTypeID, UPrimitiveComponent? HitComponent, float SweepRadius, float SpeedThreshold, float ValidTimeWindow, bool bShowTrace, float TraceDebugLifeTime, ref bool HitBool, ref bool ValidBool, ref FVector OutHitPoint, ref FVector OutPos, ref FVector OutPosPre, ref string DebugInfo)
	{
		FString DebugInfo2 = FString.AllocTemp(DebugInfo);
		fixed (bool* ptr = &HitBool)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &ValidBool)
			{
				void* ptr4 = ptr3;
				fixed (FVector* ptr5 = &OutHitPoint)
				{
					void* ptr6 = ptr5;
					fixed (FVector* ptr7 = &OutPos)
					{
						void* ptr8 = ptr7;
						fixed (FVector* ptr9 = &OutPosPre)
						{
							void* ptr10 = ptr9;
							__WeaponInteractCollision_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, HitPos, WeaponTypeID, HitComponent?.NativePtr ?? IntPtr.Zero, SweepRadius, SpeedThreshold, ValidTimeWindow, bShowTrace, TraceDebugLifeTime, ref HitBool, ref ValidBool, ref OutHitPoint, ref OutPos, ref OutPosPre, ref DebugInfo2);
							DebugInfo = FString.ToString(in DebugInfo2);
							FString.NativeDestruct(&DebugInfo2);
						}
					}
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D VolumeSphereInWater(FVector Pos, float Radius, float WaterHeight);

	public static void UpdateUnderwaterPreviewRenderState(UObject? WorldContextObject, UMaterialInstanceDynamic? AbsorptionMID, UMaterialInstanceDynamic? ScatteringMID, UMaterialInstanceDynamic? PostProcessMID, bool bEnabled)
	{
		__UpdateUnderwaterPreviewRenderState_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, AbsorptionMID?.NativePtr ?? IntPtr.Zero, ScatteringMID?.NativePtr ?? IntPtr.Zero, PostProcessMID?.NativePtr ?? IntPtr.Zero, bEnabled);
	}

	public static void UpdateOrAddCurveFloatValue(UCurveFloat? Curve, float InTime, float InValue)
	{
		__UpdateOrAddCurveFloatValue_Internal(Curve?.NativePtr ?? IntPtr.Zero, InTime, InValue);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UpdateMountainRowLoopLocation(in FVectorDouble BaseLocation, double OriginY, double TileLength, double Speed, double DeltaSeconds, ref double InOutFlowDistance, ref FVectorDouble OutLocation, ref double OutDeltaY, ref double OutLoopRelY);

	public static void UpdateFoliageDataLayer(UObject? WorldContextObject, int InMobileLevel)
	{
		__UpdateFoliageDataLayer_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, InMobileLevel);
	}

	public static void UpdateEffectTransformLocation(bool ForceUpdate, USceneComponent? SceneComponent, in FKuroCurveVector? LocationCurve, float Time)
	{
		__UpdateEffectTransformLocation_Internal(ForceUpdate, SceneComponent?.NativePtr ?? IntPtr.Zero, (LocationCurve ?? new FKuroCurveVector()).NativePtr, Time);
	}

	public static void UpdateEffectTransform(bool ForceUpdate, USceneComponent? SceneComponent, in FKuroCurveVector? LocationCurve, in FKuroCurveVector? RotationCurve, in FKuroCurveVector? ScaleCurve, float Time)
	{
		__UpdateEffectTransform_Internal(ForceUpdate, SceneComponent?.NativePtr ?? IntPtr.Zero, (LocationCurve ?? new FKuroCurveVector()).NativePtr, (RotationCurve ?? new FKuroCurveVector()).NativePtr, (ScaleCurve ?? new FKuroCurveVector()).NativePtr, Time);
	}

	public static void UpdateBridgeParticleConstraint(ref TArray<FVector>? posArrL, ref TArray<FVector>? posArrR, float plankRestLength, in TArray<byte>? chainLinkMaskL, in TArray<byte>? chainLinkMaskR, int numIterations = 1)
	{
		__UpdateBridgeParticleConstraint_Internal((posArrL ?? new TArray<FVector>()).NativePtr, (posArrR ?? new TArray<FVector>()).NativePtr, plankRestLength, (chainLinkMaskL ?? new TArray<byte>()).NativePtr, (chainLinkMaskR ?? new TArray<byte>()).NativePtr, numIterations);
	}

	public static void UpdateBridgeFakeCollision(ref TArray<FVector>? posArrL, ref TArray<FVector>? posArrR, in FVector cylinderCenter, in FVector cylinderAxis, float cylinderRadius, in TArray<byte>? chainLinkMaskL, in TArray<byte>? chainLinkMaskR, int numIterations = 1, in FVector playerPos = default(FVector), float playerCollisionRadius = 0f, float playerPushStrength = 30f)
	{
		__UpdateBridgeFakeCollision_Internal((posArrL ?? new TArray<FVector>()).NativePtr, (posArrR ?? new TArray<FVector>()).NativePtr, in cylinderCenter, in cylinderAxis, cylinderRadius, (chainLinkMaskL ?? new TArray<byte>()).NativePtr, (chainLinkMaskR ?? new TArray<byte>()).NativePtr, numIterations, in playerPos, playerCollisionRadius, playerPushStrength);
	}

	public static void UpdataPlaneList_PBD_WithChainState(ref TArray<UStaticMeshComponent>? Components, ref TArray<FVector>? posArrL, ref TArray<FVector>? posArrR, in TArray<byte>? chainLinkMaskL, in TArray<byte>? chainLinkMaskR, FVector bridgeDir)
	{
		__UpdataPlaneList_PBD_WithChainState_Internal((Components ?? new TArray<UStaticMeshComponent>()).NativePtr, (posArrL ?? new TArray<FVector>()).NativePtr, (posArrR ?? new TArray<FVector>()).NativePtr, (chainLinkMaskL ?? new TArray<byte>()).NativePtr, (chainLinkMaskR ?? new TArray<byte>()).NativePtr, bridgeDir);
	}

	public static void UpdataPlaneList_PBD(ref TArray<UStaticMeshComponent>? Components, ref TArray<FVector>? posArr, ref TArray<FVector>? posArrR)
	{
		__UpdataPlaneList_PBD_Internal((Components ?? new TArray<UStaticMeshComponent>()).NativePtr, (posArr ?? new TArray<FVector>()).NativePtr, (posArrR ?? new TArray<FVector>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor UnpackVector2DToLinearColorRGB(in FVector2D Vector2D);

	public static void UnFreezeWorldLevelStreaming(UObject? WorldContextObject)
	{
		__UnFreezeWorldLevelStreaming_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static bool TriangulatePolygonEarClippingEditorOnly(in TArray<FVector>? PolygonVertices, ref TArray<int>? OutTriangleIndices)
	{
		return __TriangulatePolygonEarClippingEditorOnly_Internal((PolygonVertices ?? new TArray<FVector>()).NativePtr, (OutTriangleIndices ?? new TArray<int>()).NativePtr);
	}

	public static void SyncBridgeChainVelocityAfterPostSteps(ref TArray<FVector>? posArr, in TArray<FVector>? posFoeSnapshot, ref TArray<FVector>? volArr, bool isFirstFrame, float volDamping, float dt)
	{
		__SyncBridgeChainVelocityAfterPostSteps_Internal((posArr ?? new TArray<FVector>()).NativePtr, (posFoeSnapshot ?? new TArray<FVector>()).NativePtr, (volArr ?? new TArray<FVector>()).NativePtr, isFirstFrame, volDamping, dt);
	}

	public unsafe static bool SweptBladeTraceComponent(UObject? WorldContextObject, UPrimitiveComponent? TargetComponent, FVector PrevRootPoint, FVector CurrRootPoint, FVector PrevTipPoint, FVector CurrTipPoint, float SweepRadius, int MaxSampleCount, ref FHitResult? OutHit, ref int ActualSampleCount, bool bShowTrace = false, bool bTraceComplex = false, bool bUseWorldSweepByChannel = false, ETraceTypeQuery TraceChannel = ETraceTypeQuery.TraceTypeQuery1, FLinearColor? TraceColor = null, FLinearColor? TraceHitColor = null)
	{
		fixed (int* ptr = &ActualSampleCount)
		{
			void* ptr2 = ptr;
			return __SweptBladeTraceComponent_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TargetComponent?.NativePtr ?? IntPtr.Zero, PrevRootPoint, CurrRootPoint, PrevTipPoint, CurrTipPoint, SweepRadius, MaxSampleCount, (OutHit ?? new FHitResult()).NativePtr, ref ActualSampleCount, bShowTrace, bTraceComplex, bUseWorldSweepByChannel, TraceChannel, TraceColor ?? new FLinearColor
			{
				R = 1f,
				G = 0f,
				B = 0f,
				A = 1f
			}, TraceHitColor ?? new FLinearColor
			{
				R = 0f,
				G = 1f,
				B = 0f,
				A = 1f
			});
		}
	}

	public static void SuppressProceduralMeshLocalZAngularVelocity(UProceduralMeshComponent? ProceduralMeshComp)
	{
		__SuppressProceduralMeshLocalZAngularVelocity_Internal(ProceduralMeshComp?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool SupportVulkan();

	public static void StopSomeWeatherBeforeTeleport(UObject? WorldContextObject)
	{
		__StopSomeWeatherBeforeTeleport_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StopSceneColorShotBeforeTonemap(EKuroCaptureSceneColorType Type = EKuroCaptureSceneColorType.KCSCT_Default, float HoldSeconds = 2f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void StartSceneColorShotBeforeTonemap(EKuroCaptureSceneColorType Type = EKuroCaptureSceneColorType.KCSCT_Default);

	public unsafe static AActor? SpawnTransientActor(UObject? WorldContextObject, in FName Name, in FName FolderPath)
	{
		fixed (FName* ptr = &Name)
		{
			void* ptr2 = ptr;
			fixed (FName* ptr3 = &FolderPath)
			{
				void* ptr4 = ptr3;
				return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__SpawnTransientActor_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Name, in FolderPath));
			}
		}
	}

	public unsafe static AActor? SpawnActorFromClass(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, in FTransform SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined, AActor? Owner = null, APawn? Instigator = null, bool bTemporaryEditorActor = true)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__SpawnActorFromClass_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, in reference, CollisionHandlingOverride, Owner?.NativePtr ?? IntPtr.Zero, Instigator?.NativePtr ?? IntPtr.Zero, bTemporaryEditorActor));
	}

	public static void SortStringArray(in TArray<string>? InStringArray, ESearchCase SearchCase = ESearchCase.CaseSensitive, bool Descending = false)
	{
		__SortStringArray_Internal((InStringArray ?? new TArray<string>()).NativePtr, SearchCase, Descending);
	}

	public static void SortStaticMeshComponentsByName(ref TArray<UStaticMeshComponent>? Components, ref TArray<UStaticMeshComponent>? SortedComponents)
	{
		__SortStaticMeshComponentsByName_Internal((Components ?? new TArray<UStaticMeshComponent>()).NativePtr, (SortedComponents ?? new TArray<UStaticMeshComponent>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector solvenostretch(in FVector pos, in FVector linkPos, float targetLen, in FVector emiterOriginPos, bool isPinned);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector solve(in FVector pos, in FVector linkPos, float targetLen, in FVector emiterOriginPos, bool isPinned);

	public static void SetWorldPartitionStreamingEnable(UObject? WorldContextObject, bool bStreamingEnable)
	{
		__SetWorldPartitionStreamingEnable_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bStreamingEnable);
	}

	public static void SetWorldPartitionDataLayerState2(UObject? WorldContextObject, FName DataLayerName, EDataLayerState NewState)
	{
		__SetWorldPartitionDataLayerState2_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, DataLayerName, NewState);
	}

	public static void SetWorldPartitionDataLayerState(UObject? WorldContextObject, FName DataLayerName, bool IsActivate)
	{
		__SetWorldPartitionDataLayerState_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, DataLayerName, IsActivate);
	}

	public static void SetWorldOrigin(UObject? WorldContextObject, in FVectorDouble InNewOrigin)
	{
		__SetWorldOrigin_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in InNewOrigin);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetVulkanPromotion(bool promot);

	public unsafe static void SetVectorParameterValueRef(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName, ref FLinearColor RefLinearColor)
	{
		fixed (FLinearColor* ptr = &RefLinearColor)
		{
			void* ptr2 = ptr;
			__SetVectorParameterValueRef_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName, ref RefLinearColor);
		}
	}

	public static void SetupVolumeSize(AVolume? Volume, in FBox Bounds)
	{
		__SetupVolumeSize_Internal(Volume?.NativePtr ?? IntPtr.Zero, in Bounds);
	}

	public static void SetUnderwaterDATexture(UMaterialInstanceDynamic? MID, FName ParameterName, UTexture? Texture)
	{
		__SetUnderwaterDATexture_Internal(MID?.NativePtr ?? IntPtr.Zero, ParameterName, Texture?.NativePtr ?? IntPtr.Zero);
	}

	public static void SetTransformLocationInArray(ref TArray<FTransform>? TransformArray, int index, in FVector Location)
	{
		__SetTransformLocationInArray_Internal((TransformArray ?? new TArray<FTransform>()).NativePtr, index, in Location);
	}

	public static void SetSunLensflareEnabled(UObject? WorldContextObject, bool bEnabled)
	{
		__SetSunLensflareEnabled_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bEnabled);
	}

	public unsafe static void SetString(UObject? WorldContextObject, string Key, string Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		FString Value2 = FString.AllocTemp(Value);
		__SetString_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Key2, in Value2);
		FString.NativeDestruct(&Key2);
		FString.NativeDestruct(&Value2);
	}

	public static void SetSceneRenderingState(UObject? WorldContextObject, bool bSceneVisible)
	{
		__SetSceneRenderingState_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bSceneVisible);
	}

	public static void SetSceneKuroViewCenter(UObject? WorldContextObject, FVector Location)
	{
		__SetSceneKuroViewCenter_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Location);
	}

	public static void SetSceneKuroMainPlayerLocation(UObject? WorldContextObject, int PlayerIndex)
	{
		__SetSceneKuroMainPlayerLocation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, PlayerIndex);
	}

	public static bool SetSceneCaptureOffAxisProjection(USceneCaptureComponent2D? CaptureComponent, float Left, float Right, float Bottom, float Top, float NearPlane)
	{
		return __SetSceneCaptureOffAxisProjection_Internal(CaptureComponent?.NativePtr ?? IntPtr.Zero, Left, Right, Bottom, Top, NearPlane);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetRayTracingEnable(bool bEnable);

	public static void SetOtherCharacterFootWP(UObject? WorldContextObject, UMaterialParameterCollection? Collection, TArray<AActor>? OtherCharacter, FVector CharacterPos)
	{
		__SetOtherCharacterFootWP_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, (OtherCharacter ?? new TArray<AActor>()).NativePtr, CharacterPos);
	}

	public static void SetObjectFlags(UObject? Object, int flags)
	{
		__SetObjectFlags_Internal(Object?.NativePtr ?? IntPtr.Zero, flags);
	}

	public unsafe static void SetNiagaraSplineComponent(UNiagaraComponent? NiagaraSystem, string OverrideName, USplineComponent? SplineComponent)
	{
		FString OverrideName2 = FString.AllocTemp(OverrideName);
		__SetNiagaraSplineComponent_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, in OverrideName2, SplineComponent?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&OverrideName2);
	}

	public unsafe static void SetNiagaraSkeletalMeshComponentWithoutWarning(UNiagaraComponent? NiagaraSystem, string OverrideName, USkeletalMeshComponent? SkeletalMeshComponent)
	{
		FString OverrideName2 = FString.AllocTemp(OverrideName);
		__SetNiagaraSkeletalMeshComponentWithoutWarning_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, in OverrideName2, SkeletalMeshComponent?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&OverrideName2);
	}

	public unsafe static void SetNiagaraMultiSplineSource(UNiagaraComponent? NiagaraSystem, string OverrideName, AActor? SourceActor)
	{
		FString OverrideName2 = FString.AllocTemp(OverrideName);
		__SetNiagaraMultiSplineSource_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, in OverrideName2, SourceActor?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&OverrideName2);
	}

	public unsafe static void SetNiagaraMultiSplineComponents(UNiagaraComponent? NiagaraSystem, string OverrideName, in TArray<USplineComponent>? SplineComponents)
	{
		FString OverrideName2 = FString.AllocTemp(OverrideName);
		__SetNiagaraMultiSplineComponents_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, in OverrideName2, (SplineComponents ?? new TArray<USplineComponent>()).NativePtr);
		FString.NativeDestruct(&OverrideName2);
	}

	public static bool SetLevelEditorCameraLocation(UObject? WorldContextObject, FVector Position)
	{
		return __SetLevelEditorCameraLocation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Position);
	}

	public static void SetIsUsingInCaveOrIndoorShadow(UObject? WorldContextObject, bool IsUsing, float MobileCSMDistanceInCave, float MobileCSMDistanceOutCave)
	{
		__SetIsUsingInCaveOrIndoorShadow_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, IsUsing, MobileCSMDistanceInCave, MobileCSMDistanceOutCave);
	}

	public static void SetIntsDataToRenderTarget(UTextureRenderTarget2D? TextureRenderTarget, TArray<int>? WriteData)
	{
		__SetIntsDataToRenderTarget_Internal(TextureRenderTarget?.NativePtr ?? IntPtr.Zero, (WriteData ?? new TArray<int>()).NativePtr);
	}

	public unsafe static void SetInt(UObject? WorldContextObject, string Key, int Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		__SetInt_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Key2, Value);
		FString.NativeDestruct(&Key2);
	}

	public static bool SetGlobalGITime(UObject? WorldContextObject, float Time)
	{
		return __SetGlobalGITime_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Time);
	}

	public static void SetGITransientActorAttachment(UObject? WorldContextObject, FName IdName, bool bAttachToPlayer, bool bAttachToEditorCamera)
	{
		__SetGITransientActorAttachment_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, IdName, bAttachToPlayer, bAttachToEditorCamera);
	}

	public unsafe static void SetFloat(UObject? WorldContextObject, string Key, float Value)
	{
		FString Key2 = FString.AllocTemp(Key);
		__SetFloat_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Key2, Value);
		FString.NativeDestruct(&Key2);
	}

	public static void SetDisableEffectPostProcessVolume(UObject? WorldContextObject, bool bDisable, float ChangeSpeed)
	{
		__SetDisableEffectPostProcessVolume_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bDisable, ChangeSpeed);
	}

	public unsafe static void SetCVarInt32(string CVarKey, int Value)
	{
		FString CVarKey2 = FString.AllocTemp(CVarKey);
		__SetCVarInt32_Internal(in CVarKey2, Value);
		FString.NativeDestruct(&CVarKey2);
	}

	public unsafe static void SetCVarFloat(string CVarKey, float Value)
	{
		FString CVarKey2 = FString.AllocTemp(CVarKey);
		__SetCVarFloat_Internal(in CVarKey2, Value);
		FString.NativeDestruct(&CVarKey2);
	}

	public static void SetClusteredStuffVisible(UObject? WorldContextObject, bool Visible)
	{
		__SetClusteredStuffVisible_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Visible);
	}

	public static void SetCharacterInBattle(UObject? WorldContextObject, bool bInBattle)
	{
		__SetCharacterInBattle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bInBattle);
	}

	public static FVector SetCharacterFootWP(UObject? WorldContextObject, UMaterialParameterCollection? Collection, USceneComponent? CharacterMesh)
	{
		return __SetCharacterFootWP_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, CharacterMesh?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetAnisoLevel(int Level);

	public static void SetActorUISceneRendering(AActor? Actor, bool IsUISceneRendering)
	{
		__SetActorUISceneRendering_Internal(Actor?.NativePtr ?? IntPtr.Zero, IsUISceneRendering);
	}

	public static void Save(UObject? WorldContextObject)
	{
		__Save_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor RGB2HSP(FLinearColor rgb);

	public static void ResumeSomeWeatherAfterTeleport(UObject? WorldContextObject)
	{
		__ResumeSomeWeatherAfterTeleport_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static void ResizeRenderTarget2D(UTextureRenderTarget2D? TextureRenderTarget, int InSizeX, int InSizeY)
	{
		__ResizeRenderTarget2D_Internal(TextureRenderTarget?.NativePtr ?? IntPtr.Zero, InSizeX, InSizeY);
	}

	public static void RerunConstructionScripts(AActor? Actor)
	{
		__RerunConstructionScripts_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static void RemovePostprocessMaterial(UObject? WorldContextObject, int Handle)
	{
		__RemovePostprocessMaterial_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Handle);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ReleaseGetSceneDepthShotBefore();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ReleaseGetSceneColorShotBefore();

	public unsafe static bool ProjectWorldToScreenWithLevelEditorViewPortFloatRef(UObject? WorldContextObject, in FVector WorldPosition, ref float ResultX, ref float ResultY, ref float ResultZ, ref float ResultW)
	{
		fixed (float* ptr = &ResultX)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &ResultY)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &ResultZ)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &ResultW)
					{
						void* ptr8 = ptr7;
						return __ProjectWorldToScreenWithLevelEditorViewPortFloatRef_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in WorldPosition, ref ResultX, ref ResultY, ref ResultZ, ref ResultW);
					}
				}
			}
		}
	}

	public unsafe static bool ProjectWorldToScreenWithLevelEditorViewPort(UObject? WorldContextObject, in FVector worldPosition, ref FVector4 result)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = result;
		bool result2 = __ProjectWorldToScreenWithLevelEditorViewPort_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in worldPosition, ref reference);
		result = reference;
		return result2;
	}

	public static void PBDChainParallel_MY(ref TArray<FVector>? posArr, ref TArray<FVector>? volArr, ref TArray<FVector>? posArrFoe, float linkDis, in FVector emitterOriginPos, in FVector accel_ext, float collisionR, bool isFirstFrame, float volDamping, float dt, in FVector playerPos, bool doParallel = true)
	{
		__PBDChainParallel_MY_Internal((posArr ?? new TArray<FVector>()).NativePtr, (volArr ?? new TArray<FVector>()).NativePtr, (posArrFoe ?? new TArray<FVector>()).NativePtr, linkDis, in emitterOriginPos, in accel_ext, collisionR, isFirstFrame, volDamping, dt, in playerPos, doParallel);
	}

	public static void PBDChain_MY(ref TArray<FVector>? posArr, ref TArray<FVector>? volArr, ref TArray<FVector>? posArrFoe, float linkDis, in FVector emitterOriginPos, in FVector accel_ext, float collisionR, bool isFirstFrame, float volDamping, float dt, in FVector playerPos)
	{
		__PBDChain_MY_Internal((posArr ?? new TArray<FVector>()).NativePtr, (volArr ?? new TArray<FVector>()).NativePtr, (posArrFoe ?? new TArray<FVector>()).NativePtr, linkDis, in emitterOriginPos, in accel_ext, collisionR, isFirstFrame, volDamping, dt, in playerPos);
	}

	public static void PBDBridge_RealModelBroken(ref TArray<FVector>? posArr, ref TArray<FVector>? volArr, ref TArray<FVector>? posArrFoe, in TArray<float>? foeDisList, in TArray<float>? nxtDisList, float linkDisScale, in FVector startPinPos, in FVector endPinPos, in FVector accel_ext, float collisionR, bool isFirstFrame, float volDamping, float dt, in FVector playerPos, in FVector bridgeDir, float pushStrength, bool bBroken, int breakLeftIndex, ref TArray<byte>? outParticleChainLinkMask, int breakExtraTowardStart = 0, int breakExtraTowardEnd = 0, float brokenDetachedEndsGravityAsym = 1f, float groundPlaneWorldZ = 0f, FVector? brokenSimAccelExt = null, float brokenSimVolDamping = 0.99f)
	{
		__PBDBridge_RealModelBroken_Internal((posArr ?? new TArray<FVector>()).NativePtr, (volArr ?? new TArray<FVector>()).NativePtr, (posArrFoe ?? new TArray<FVector>()).NativePtr, (foeDisList ?? new TArray<float>()).NativePtr, (nxtDisList ?? new TArray<float>()).NativePtr, linkDisScale, in startPinPos, in endPinPos, in accel_ext, collisionR, isFirstFrame, volDamping, dt, in playerPos, in bridgeDir, pushStrength, bBroken, breakLeftIndex, (outParticleChainLinkMask ?? new TArray<byte>()).NativePtr, breakExtraTowardStart, breakExtraTowardEnd, brokenDetachedEndsGravityAsym, groundPlaneWorldZ, brokenSimAccelExt ?? new FVector(0f, 0f), brokenSimVolDamping);
	}

	public static void PBDBridge_RealModel(ref TArray<FVector>? posArr, ref TArray<FVector>? volArr, ref TArray<FVector>? posArrFoe, in TArray<float>? foeDisList, in TArray<float>? nxtDisList, float linkDisScale, in FVector startPinPos, in FVector endPinPos, in FVector accel_ext, float collisionR, bool isFirstFrame, float volDamping, float dt, in FVector playerPos, in FVector bridgeDir, float pushStrength)
	{
		__PBDBridge_RealModel_Internal((posArr ?? new TArray<FVector>()).NativePtr, (volArr ?? new TArray<FVector>()).NativePtr, (posArrFoe ?? new TArray<FVector>()).NativePtr, (foeDisList ?? new TArray<float>()).NativePtr, (nxtDisList ?? new TArray<float>()).NativePtr, linkDisScale, in startPinPos, in endPinPos, in accel_ext, collisionR, isFirstFrame, volDamping, dt, in playerPos, in bridgeDir, pushStrength);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D PackLinearColorRGBToVector2D(in FLinearColor Color);

	public static void MoveCurveFloatValueToOtherTime(UCurveFloat? Curve, float SrcTime, float TargetTime)
	{
		__MoveCurveFloatValueToOtherTime_Internal(Curve?.NativePtr ?? IntPtr.Zero, SrcTime, TargetTime);
	}

	public static void MessageNotify_EditorOnly(FText Message, FName? Tile = null)
	{
		__MessageNotify_EditorOnly_Internal(Message?.NativePtr ?? IntPtr.Zero, Tile ?? new FName("MessageNotify"));
	}

	public unsafe static bool MaterialHasParameter_EditorOnly(UMaterialInterface? MaterialInterface, string ParameterName)
	{
		FString ParameterName2 = FString.AllocTemp(ParameterName);
		bool result = __MaterialHasParameter_EditorOnly_Internal(MaterialInterface?.NativePtr ?? IntPtr.Zero, in ParameterName2);
		FString.NativeDestruct(&ParameterName2);
		return result;
	}

	public static void MarkWorldPostProcessPriorityDirty(UObject? WorldContextObject)
	{
		__MarkWorldPostProcessPriorityDirty_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static void LockProceduralMeshZRotation(UProceduralMeshComponent? ProceduralMeshComp, bool bLock = true)
	{
		__LockProceduralMeshZRotation_Internal(ProceduralMeshComp?.NativePtr ?? IntPtr.Zero, bLock);
	}

	public static void KuroMarkPackageDirty(UObject? Object)
	{
		__KuroMarkPackageDirty_Internal(Object?.NativePtr ?? IntPtr.Zero);
	}

	public static FVector2D KuroBuoyancyCalculation(UStaticMeshComponent? MeshComponent, in TArray<FVector4>? SphereList, float WaterHeight, FVector? BuoyancyMagnitude = null)
	{
		return __KuroBuoyancyCalculation_Internal(MeshComponent?.NativePtr ?? IntPtr.Zero, (SphereList ?? new TArray<FVector4>()).NativePtr, WaterHeight, BuoyancyMagnitude ?? new FVector(0f, 0f, 1f));
	}

	public static bool IsWpPlayerInCaveOrRoom(UObject? WorldContextObject)
	{
		return __IsWpPlayerInCaveOrRoom_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsWorldPartitionWorld(UObject? WorldContextObject)
	{
		return __IsWorldPartitionWorld_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsWorldPartitionDataLayerEnable(UObject? WorldContextObject, FName DataLayerName)
	{
		return __IsWorldPartitionDataLayerEnable_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, DataLayerName);
	}

	public static bool IsWorldOriginVisibilityRequestPending(UObject? WorldContextObject)
	{
		return __IsWorldOriginVisibilityRequestPending_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsWorldOriginFinish(UObject? WorldContextObject)
	{
		return __IsWorldOriginFinish_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsUsingParallaxCorrect();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsUsingNotSeparateCache();

	public static bool IsUseVirtualTexturing(AActor? Actor)
	{
		return __IsUseVirtualTexturing_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsSupportsMetalFx();

	public static bool IsStreamingSourceInSide(UObject? WorldContextObject, EStreamingSourcePriority StreamingSourcePriority, in FVector Origin, in FVector Extent)
	{
		return __IsStreamingSourceInSide_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, StreamingSourcePriority, in Origin, in Extent);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsSSDDevice();

	public static bool IsPostprocessMaterialActive(UObject? WorldContextObject, int Handle)
	{
		return __IsPostprocessMaterialActive_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Handle);
	}

	public static bool IsPositionInCaveOrRoom(UObject? WorldContextObject, in FVector InPoisition)
	{
		return __IsPositionInCaveOrRoom_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in InPoisition);
	}

	public static bool IsNiagaraComplete(UNiagaraComponent? NiagaraComponent)
	{
		return __IsNiagaraComplete_Internal(NiagaraComponent?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsEditorOnlyActor(AActor? Actor)
	{
		return __IsEditorOnlyActor_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsDistanceCull(UObject? WorldContextObject, UNiagaraEffectType? EffectType, in FVector Location)
	{
		return __IsDistanceCull_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, EffectType?.NativePtr ?? IntPtr.Zero, in Location);
	}

	public static bool IsCurrentPlatformPC(AActor? Actor)
	{
		return __IsCurrentPlatformPC_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor HSP2RGB(FLinearColor hsp);

	public unsafe static bool HasKey(UObject? WorldContextObject, string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		bool result = __HasKey_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Key2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public static void HasAnyObjectFlags(UObject? Object, int flags)
	{
		__HasAnyObjectFlags_Internal(Object?.NativePtr ?? IntPtr.Zero, flags);
	}

	public static void HasAllObjectFlags(UObject? Object, int flags)
	{
		__HasAllObjectFlags_Internal(Object?.NativePtr ?? IntPtr.Zero, flags);
	}

	public unsafe static void GetWpWorldBound(UObject? WorldContextObject, ref FVector BoundMin, ref FVector BoundMax)
	{
		fixed (FVector* ptr = &BoundMin)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &BoundMax)
			{
				void* ptr4 = ptr3;
				__GetWpWorldBound_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ref BoundMin, ref BoundMax);
			}
		}
	}

	public static BP_EWorldType GetWorldType(UObject? WorldContextObject)
	{
		return __GetWorldType_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static AWorldSettings? GetWorldSetting(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AWorldSettings>(__GetWorldSetting_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public static FVector GetWorldRebaseRelativePos(UObject? WorldContextObject, in FVector InCurPos)
	{
		return __GetWorldRebaseRelativePos_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in InCurPos);
	}

	public static FVector GetWorldRebaseAbsoluePos(UObject? WorldContextObject, in FVector InCurPos)
	{
		return __GetWorldRebaseAbsoluePos_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in InCurPos);
	}

	public static TArray<string> GetWorldPartitionAllDataLayerNames(UObject? WorldContextObject)
	{
		return new TArray<string>(__GetWorldPartitionAllDataLayerNames_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero), null);
	}

	public static KuroFeatureLevel GetWorldFeatureLevel(UObject? WorldContextObject)
	{
		return __GetWorldFeatureLevel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static UWorld? GetWorld(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWorld>(__GetWorld_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public unsafe static string GetWindowsVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetWindowsVersion_Internal());
	}

	public static UObject? GetWeatherDataRef(UObject? WorldContextObject, FName Identifier)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetWeatherDataRef_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Identifier));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetVoltage();

	public unsafe static void GetViewportSizeInLink(UObject? WorldContextObject, ref FVector2D ViewportSize)
	{
		fixed (FVector2D* ptr = &ViewportSize)
		{
			void* ptr2 = ptr;
			__GetViewportSizeInLink_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ref ViewportSize);
		}
	}

	public unsafe static void GetVectorParameterValueRefRGBA(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName, ref float RefLinearColorR, ref float RefLinearColorG, ref float RefLinearColorB, ref float RefLinearColorA)
	{
		fixed (float* ptr = &RefLinearColorR)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &RefLinearColorG)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &RefLinearColorB)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &RefLinearColorA)
					{
						void* ptr8 = ptr7;
						__GetVectorParameterValueRefRGBA_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName, ref RefLinearColorR, ref RefLinearColorG, ref RefLinearColorB, ref RefLinearColorA);
					}
				}
			}
		}
	}

	public unsafe static void GetVectorParameterValueRef(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName, ref FLinearColor RefLinearColor)
	{
		fixed (FLinearColor* ptr = &RefLinearColor)
		{
			void* ptr2 = ptr;
			__GetVectorParameterValueRef_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName, ref RefLinearColor);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetSwapBufferTime();

	public static TArray<int> GetSupportedRefreshRates()
	{
		return new TArray<int>(__GetSupportedRefreshRates_Internal(), null);
	}

	public static UWorldSubsystem? GetSubsystem(UObject? WorldContextObject, TSubclassOf<UWorldSubsystem> WorldSubsystemClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWorldSubsystem>(__GetSubsystem_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, WorldSubsystemClass._NativePtr));
	}

	public unsafe static string GetString(UObject? WorldContextObject, string Key, string DefaultValue)
	{
		FString Key2 = FString.AllocTemp(Key);
		FString DefaultValue2 = FString.AllocTemp(DefaultValue);
		string result = FString.ToStringAndDeleteNativePtr(__GetString_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Key2, in DefaultValue2));
		FString.NativeDestruct(&Key2);
		FString.NativeDestruct(&DefaultValue2);
		return result;
	}

	public unsafe static string GetSkeletalMaterialSlotName(USkeletalMesh? Skel, int MaterialIndex)
	{
		return FString.ToStringAndDeleteNativePtr(__GetSkeletalMaterialSlotName_Internal(Skel?.NativePtr ?? IntPtr.Zero, MaterialIndex));
	}

	public static UMaterialInterface? GetSkeletalMaterialInterface(USkeletalMesh? Skel, int MaterialIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__GetSkeletalMaterialInterface_Internal(Skel?.NativePtr ?? IntPtr.Zero, MaterialIndex));
	}

	public static int GetSkeletalMaterialCount(USkeletalMesh? Skel)
	{
		return __GetSkeletalMaterialCount_Internal(Skel?.NativePtr ?? IntPtr.Zero);
	}

	public static AActor? GetSceneInteractionLevelActor(ULevel? InLevel)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetSceneInteractionLevelActor_Internal(InLevel?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetSceneDepthShotNow();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetSceneColorShotNow();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetSceneColorShotBeforeTonemap(bool bRelease = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetSceneColorContainLGUIShotNow();

	public unsafe static string GetRHIVendorName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetRHIVendorName_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetRHIThreadTime();

	public unsafe static string GetRHIName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetRHIName_Internal());
	}

	public unsafe static string GetRHIDriverVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetRHIDriverVersion_Internal());
	}

	public unsafe static string GetRHIDriverDate()
	{
		return FString.ToStringAndDeleteNativePtr(__GetRHIDriverDate_Internal());
	}

	public unsafe static string GetRHIDeviceName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetRHIDeviceName_Internal());
	}

	public unsafe static string GetRHIAPIVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetRHIAPIVersion_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetRenderThreadTime();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern URayTracingSupport GetRayTracingSupportedType();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetRayTracingSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetRayTracingShadowsSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetRayTracingShadowsEnable();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetRayTracingReflectionsSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetRayTracingReflectionsEnable();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetRayTracingEnable();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetRandomPointInAnnulus2D(FVector2D InnerOuterRadius, int RandomSeed = 0);

	public static bool GetPostProcessGIDataNames(UObject? WorldContextObject, FVector WorldPosition, ref TArray<string>? OutDANames)
	{
		return __GetPostProcessGIDataNames_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, WorldPosition, (OutDANames ?? new TArray<string>()).NativePtr);
	}

	public static bool GetPostProcessGIDataDebugNames(UObject? WorldContextObject, ref TArray<FName>? OutDANames)
	{
		return __GetPostProcessGIDataDebugNames_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (OutDANames ?? new TArray<FName>()).NativePtr);
	}

	public unsafe static bool GetPlayerOrEditorCameraTransform(UObject? WorldContextObject, ref FTransform OutCameraTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = OutCameraTransform;
		bool result = __GetPlayerOrEditorCameraTransform_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ref reference);
		OutCameraTransform = reference;
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetPhysicalGBRam();

	public unsafe static void GetPcLightCullParameters(ULightComponent? LightComponent, ref float LightMinDistance, ref float LightMaxDistance, ref float LightMinFade, ref float LightMaxFade)
	{
		fixed (float* ptr = &LightMinDistance)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &LightMaxDistance)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &LightMinFade)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &LightMaxFade)
					{
						void* ptr8 = ptr7;
						__GetPcLightCullParameters_Internal(LightComponent?.NativePtr ?? IntPtr.Zero, ref LightMinDistance, ref LightMaxDistance, ref LightMinFade, ref LightMaxFade);
					}
				}
			}
		}
	}

	public static int GetOverlappingBoxCountForAllFoliageActors(UObject? WorldContextObject, UFoliageType? FoliageType, in FBox Box, int Max)
	{
		return __GetOverlappingBoxCountForAllFoliageActors_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, FoliageType?.NativePtr ?? IntPtr.Zero, in Box, Max);
	}

	public static int GetObjectMaskedFlags(UObject? Object, int Mask)
	{
		return __GetObjectMaskedFlags_Internal(Object?.NativePtr ?? IntPtr.Zero, Mask);
	}

	public static int GetObjectFilterStateID(UObject? Object, int ExtraID = 0)
	{
		return __GetObjectFilterStateID_Internal(Object?.NativePtr ?? IntPtr.Zero, ExtraID);
	}

	public unsafe static void GetNiagaraParticleCount(UNiagaraComponent? NiagaraComponent, ref int ActiveEmitters, ref int ActiveParticles)
	{
		fixed (int* ptr = &ActiveEmitters)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &ActiveParticles)
			{
				void* ptr4 = ptr3;
				__GetNiagaraParticleCount_Internal(NiagaraComponent?.NativePtr ?? IntPtr.Zero, ref ActiveEmitters, ref ActiveParticles);
			}
		}
	}

	public unsafe static string GetMobileDeviceModel()
	{
		return FString.ToStringAndDeleteNativePtr(__GetMobileDeviceModel_Internal());
	}

	public unsafe static string GetMobileDeviceMake()
	{
		return FString.ToStringAndDeleteNativePtr(__GetMobileDeviceMake_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetMaxFps();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetLumenReflectionsSupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetLumenReflectionsEnable();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetLumenGISupported();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetLumenGIEnable();

	public static bool GetLumenDiffuseGIFeatureEnabled(UObject? WorldContextObject)
	{
		return __GetLumenDiffuseGIFeatureEnabled_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool GetLevelEditorViewPortSize(UObject? WorldContextObject, ref FVector2D viewPortSize)
	{
		fixed (FVector2D* ptr = &viewPortSize)
		{
			void* ptr2 = ptr;
			return __GetLevelEditorViewPortSize_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ref viewPortSize);
		}
	}

	public unsafe static bool GetLevelEditorCameraLocationAndForward(UObject? WorldContextObject, ref FVector Position, ref FRotator Rotation)
	{
		fixed (FVector* ptr = &Position)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &Rotation)
			{
				void* ptr4 = ptr3;
				return __GetLevelEditorCameraLocationAndForward_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ref Position, ref Rotation);
			}
		}
	}

	public static TArray<AActor> GetLevelActors(ULevel? InLevel)
	{
		return new TArray<AActor>(__GetLevelActors_Internal(InLevel?.NativePtr ?? IntPtr.Zero), null);
	}

	public static ULevel? GetLevel(UWorld? World)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevel>(__GetLevel_Internal(World?.NativePtr ?? IntPtr.Zero));
	}

	public unsafe static int GetInt(UObject? WorldContextObject, string Key, int DefaultValue)
	{
		FString Key2 = FString.AllocTemp(Key);
		int result = __GetInt_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Key2, DefaultValue);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public static AActor? GetGlobalGIActor(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetGlobalGIActor_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public static UPhysicalMaterial? GetGlobalFootstepMaterial(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPhysicalMaterial>(__GetGlobalFootstepMaterial_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public static AActor? GetGITransientActor(UObject? WorldContextObject, FName IdName)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetGITransientActor_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, IdName));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetGameViewportSize();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetGameThreadTime();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetGameResolution();

	public unsafe static float GetFloat(UObject? WorldContextObject, string Key, float DefaultValue)
	{
		FString Key2 = FString.AllocTemp(Key);
		float result = __GetFloat_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Key2, DefaultValue);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public static UEngineSubsystem? GetEngineSubsystem(TSubclassOf<UEngineSubsystem> EngineSubsystem)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UEngineSubsystem>(__GetEngineSubsystem_Internal(EngineSubsystem._NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetDriverValid();

	public static bool GetDisableNPCOptAsRayTracing(UObject? WorldContextObject)
	{
		return __GetDisableNPCOptAsRayTracing_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static string GetDeviceProfileProfileName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDeviceProfileProfileName_Internal());
	}

	public unsafe static string GetDeviceProfileDeviceType()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDeviceProfileDeviceType_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetDeviceProfileDeviceScore();

	public unsafe static string GetDeviceProfileBaseProfileName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDeviceProfileBaseProfileName_Internal());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetDeviceHardwareLevel();

	public unsafe static string GetCVarString(string CVarKey)
	{
		FString CVarKey2 = FString.AllocTemp(CVarKey);
		string result = FString.ToStringAndDeleteNativePtr(__GetCVarString_Internal(in CVarKey2));
		FString.NativeDestruct(&CVarKey2);
		return result;
	}

	public unsafe static float GetCVarFloat(string CVarKey)
	{
		FString CVarKey2 = FString.AllocTemp(CVarKey);
		float result = __GetCVarFloat_Internal(in CVarKey2);
		FString.NativeDestruct(&CVarKey2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetCurrentNow();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetCpuUsage();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetCpuTemperature();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetCPUFrequency();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetCpuFreq(int core);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetCPUCoresIncludingHyperthreads();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetCPUCores();

	public unsafe static string GetCPUBrand()
	{
		return FString.ToStringAndDeleteNativePtr(__GetCPUBrand_Internal());
	}

	public static FTransform GetComponentToWorldNoWorldOffset(USceneComponent? Component)
	{
		return __GetComponentToWorldNoWorldOffset_Internal(Component?.NativePtr ?? IntPtr.Zero);
	}

	public static UPhysicalMaterial? GetComponentPhysicalMaterial(UPrimitiveComponent? Component)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPhysicalMaterial>(__GetComponentPhysicalMaterial_Internal(Component?.NativePtr ?? IntPtr.Zero));
	}

	public static FVector GetComponentLocationNoWorldOffset(USceneComponent? Component)
	{
		return __GetComponentLocationNoWorldOffset_Internal(Component?.NativePtr ?? IntPtr.Zero);
	}

	public static int GetCharacterSectionMaterialIndex(USkeletalMesh? SkeletalMesh, int SectionIndex)
	{
		return __GetCharacterSectionMaterialIndex_Internal(SkeletalMesh?.NativePtr ?? IntPtr.Zero, SectionIndex);
	}

	public static TArray<int> GetCharacterSectionInfo(USkeletalMesh? Mesh, int SectionIndex)
	{
		return new TArray<int>(__GetCharacterSectionInfo_Internal(Mesh?.NativePtr ?? IntPtr.Zero, SectionIndex), null);
	}

	public static int GetCharacterSectionCount(USkeletalMesh? Mesh)
	{
		return __GetCharacterSectionCount_Internal(Mesh?.NativePtr ?? IntPtr.Zero);
	}

	public static bool GetCharacterInBattle(UObject? WorldContextObject)
	{
		return __GetCharacterInBattle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static FQuat GetBoneDirection(USkeletalMeshComponent? SkeletalMeshComponent, FName BoneName)
	{
		return __GetBoneDirection_Internal(SkeletalMeshComponent?.NativePtr ?? IntPtr.Zero, BoneName);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int GetBatteryTemperature();

	public static TArray<FAssetData> GetAssetsByPath(FName PackagePath, bool bRecursive = false, bool bIncludeOnlyOnDiskAssets = false)
	{
		return new TArray<FAssetData>(__GetAssetsByPath_Internal(PackagePath, bRecursive, bIncludeOnlyOnDiskAssets), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetAndroidRawResolution();

	public unsafe static float GetAndAddCurveFloatSampleTask(UObject? WorldContextObject, long LastFrameHandle, in FKuroCurveFloat? Curve, float Time, float Default, ref long OutHandle)
	{
		fixed (long* ptr = &OutHandle)
		{
			void* ptr2 = ptr;
			return __GetAndAddCurveFloatSampleTask_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, LastFrameHandle, (Curve ?? new FKuroCurveFloat()).NativePtr, Time, Default, ref OutHandle);
		}
	}

	public unsafe static string GetAdapterUserDriverVersion()
	{
		return FString.ToStringAndDeleteNativePtr(__GetAdapterUserDriverVersion_Internal());
	}

	public static FTransform GetActorTransformNoWorldOffset(AActor? Actor)
	{
		return __GetActorTransformNoWorldOffset_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static void GetActorsInLevel(ULevel? InLevel, TSubclassOf<AActor> ActorClass, ref TArray<AActor>? OutActors)
	{
		__GetActorsInLevel_Internal(InLevel?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, (OutActors ?? new TArray<AActor>()).NativePtr);
	}

	public static AActor? GetActorOfClass(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetActorOfClass_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr));
	}

	public unsafe static void GetActorLocationRefXYZ(AActor? Actor, ref float X, ref float Y, ref float Z)
	{
		fixed (float* ptr = &X)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &Y)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &Z)
				{
					void* ptr6 = ptr5;
					__GetActorLocationRefXYZ_Internal(Actor?.NativePtr ?? IntPtr.Zero, ref X, ref Y, ref Z);
				}
			}
		}
	}

	public unsafe static void GetActorLocationRef(AActor? Actor, ref FVector RefLocation)
	{
		fixed (FVector* ptr = &RefLocation)
		{
			void* ptr2 = ptr;
			__GetActorLocationRef_Internal(Actor?.NativePtr ?? IntPtr.Zero, ref RefLocation);
		}
	}

	public static FVector GetActorLocationNoWorldOffset(AActor? Actor)
	{
		return __GetActorLocationNoWorldOffset_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void GetActorForwardVectorRefXYZ(AActor? Actor, ref float X, ref float Y, ref float Z)
	{
		fixed (float* ptr = &X)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &Y)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &Z)
				{
					void* ptr6 = ptr5;
					__GetActorForwardVectorRefXYZ_Internal(Actor?.NativePtr ?? IntPtr.Zero, ref X, ref Y, ref Z);
				}
			}
		}
	}

	public unsafe static void GetActorForwardVectorRef(AActor? Actor, ref FVector RefForwardVector)
	{
		fixed (FVector* ptr = &RefForwardVector)
		{
			void* ptr2 = ptr;
			__GetActorForwardVectorRef_Internal(Actor?.NativePtr ?? IntPtr.Zero, ref RefForwardVector);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double FS_PointToIndex_Local_Double(in FVector OriginLocal, in FVector PointLocal, int N);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int FS_PointToIndex_Local(in FVector OriginLocal, in FVector PointLocal, int N);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool FS_IsPointInTriangle_ZProjection(in FVector P, in FVector A, in FVector B, in FVector C, ref float OutDistance, float Epsilon = 1E-06f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool FS_IsPointInTriangle(in FVector2D P, in FVector2D A, in FVector2D B, in FVector2D C);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float FS_IndexToAngle(int Index, int N);

	public unsafe static bool FS_DetectPlayer_Two(double Index, int ParticleCount, in TArray<float>? Dis, in TArray<FVector>? Dirs, in FVector PlayerPos, in FVector WorldPos, in FRotator Rotator, ref float OutDistance)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			return __FS_DetectPlayer_Two_Internal(Index, ParticleCount, (Dis ?? new TArray<float>()).NativePtr, (Dirs ?? new TArray<FVector>()).NativePtr, in PlayerPos, in WorldPos, in Rotator, ref OutDistance);
		}
	}

	public unsafe static bool FS_DetectPlayer(int Index, int ParticleCount, in TArray<FVector>? EndPos, in FVector PlayerPos, in FVector WorldPos, ref float OutDistance)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			return __FS_DetectPlayer_Internal(Index, ParticleCount, (EndPos ?? new TArray<FVector>()).NativePtr, in PlayerPos, in WorldPos, ref OutDistance);
		}
	}

	public unsafe static FRotator FS_ComputeTilt_ByHeightH2(ref FVectorDouble LastFrameNormal, in FTransform PlaneTransform, float RayCastingDetectRange, in FVector PlayerPos, double MaxDegreeAngle, float MinActiveRadius, float MaxActiveRadius, double FollowSpeedRate, double ReturnSpeedRate, bool bPlayerColliding, bool bNeedReturnOrNot, bool bLinear)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = PlaneTransform;
		fixed (FVectorDouble* ptr = &LastFrameNormal)
		{
			void* ptr2 = ptr;
			return __FS_ComputeTilt_ByHeightH2_Internal(ref LastFrameNormal, in reference, RayCastingDetectRange, in PlayerPos, MaxDegreeAngle, MinActiveRadius, MaxActiveRadius, FollowSpeedRate, ReturnSpeedRate, bPlayerColliding, bNeedReturnOrNot, bLinear);
		}
	}

	public unsafe static FRotator FS_ComputeTilt_ByHeightH(in FTransform PlaneTransform, float Radius, in FVector PersonWorld, double H, double MaxDegreeAngle, double MinActiveRadius, double MaxActiveRadius, bool bPlayerColliding, double FollowSpeedDegPerSec, double ReturnSpeedDegPerSec, float DeltaSeconds, bool bNeedReturnOrNot)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = PlaneTransform;
		return __FS_ComputeTilt_ByHeightH_Internal(in *(FTransform*)num, Radius, in PersonWorld, H, MaxDegreeAngle, MinActiveRadius, MaxActiveRadius, bPlayerColliding, FollowSpeedDegPerSec, ReturnSpeedDegPerSec, DeltaSeconds, bNeedReturnOrNot);
	}

	public unsafe static void FS_CheckFrontObstacle2(float RayCastingDetectDis, UObject? WorldContextObject, ETraceTypeQuery TraceChannel, in FRotator Rotator, FVectorDouble WorldPosition, ref float OutDistance, ref TArray<FVector>? Dir, ref TArray<FVector>? EndPos, ref TArray<float>? Dis, ref TArray<FName>? ParamNames, UMaterialInstanceDynamic? MID, bool debugLine, int CountIndex, int BatchSize, int ParticleCount, ref int OutNewCountIndex, in TArray<AActor>? ActorsToIgnore)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &OutNewCountIndex)
			{
				void* ptr4 = ptr3;
				__FS_CheckFrontObstacle2_Internal(RayCastingDetectDis, WorldContextObject?.NativePtr ?? IntPtr.Zero, TraceChannel, in Rotator, WorldPosition, ref OutDistance, (Dir ?? new TArray<FVector>()).NativePtr, (EndPos ?? new TArray<FVector>()).NativePtr, (Dis ?? new TArray<float>()).NativePtr, (ParamNames ?? new TArray<FName>()).NativePtr, MID?.NativePtr ?? IntPtr.Zero, debugLine, CountIndex, BatchSize, ParticleCount, ref OutNewCountIndex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr);
			}
		}
	}

	public unsafe static void FS_CheckFrontObstacle(float RayCastingDetectDis, UObject? WorldContextObject, ETraceTypeQuery TraceChannel, in FRotator Rotator, FVectorDouble WorldPosition, ref float OutDistance, ref TArray<FVector>? Dir, ref TArray<FVector>? EndPos, ref TArray<FName>? ParamNames, UMaterialInstanceDynamic? MID, bool debugLine, int CountIndex)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			__FS_CheckFrontObstacle_Internal(RayCastingDetectDis, WorldContextObject?.NativePtr ?? IntPtr.Zero, TraceChannel, in Rotator, WorldPosition, ref OutDistance, (Dir ?? new TArray<FVector>()).NativePtr, (EndPos ?? new TArray<FVector>()).NativePtr, (ParamNames ?? new TArray<FName>()).NativePtr, MID?.NativePtr ?? IntPtr.Zero, debugLine, CountIndex);
		}
	}

	public static void FreezeWorldLevelStreaming(UObject? WorldContextObject)
	{
		__FreezeWorldLevelStreaming_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void FilterWeaponSweepPosition(UObject? WorldContextObject, FVector HitPos, int WeaponTypeID, ref bool ValidBool, int FilterStateID = 0, float ValidTimeWindow = 0.1f, float SpeedThreshold = 10f, float AlternatingPointTolerance = 1f, float ReverseDirectionDotThreshold = -0.85f)
	{
		fixed (bool* ptr = &ValidBool)
		{
			void* ptr2 = ptr;
			__FilterWeaponSweepPosition_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, HitPos, WeaponTypeID, ref ValidBool, FilterStateID, ValidTimeWindow, SpeedThreshold, AlternatingPointTolerance, ReverseDirectionDotThreshold);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool DoesDeviceSupportVariableRateShading();

	public static void DestroyGITransientActor(UObject? WorldContextObject, FName IdName)
	{
		__DestroyGITransientActor_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, IdName);
	}

	public unsafe static void DeleteKey(UObject? WorldContextObject, string Key)
	{
		FString Key2 = FString.AllocTemp(Key);
		__DeleteKey_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Key2);
		FString.NativeDestruct(&Key2);
	}

	public static void DeleteAll(UObject? WorldContextObject)
	{
		__DeleteAll_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static AActor? D_SpawnActorFromClass(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, in FTransformDouble SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined, AActor? Owner = null, APawn? Instigator = null, bool bTemporaryEditorActor = true)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__D_SpawnActorFromClass_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, in reference, CollisionHandlingOverride, Owner?.NativePtr ?? IntPtr.Zero, Instigator?.NativePtr ?? IntPtr.Zero, bTemporaryEditorActor));
	}

	public static AActor? CreateGITransientActor(UObject? WorldContextObject, FName IdName, bool bAttachToPlayer, bool bAttachToEditorCamera, FName EditorFolderPath)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__CreateGITransientActor_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, IdName, bAttachToPlayer, bAttachToEditorCamera, EditorFolderPath));
	}

	public unsafe static void ClipboardPaste_EditorOnly(ref string Dest)
	{
		FString Dest2 = FString.AllocTemp(Dest);
		__ClipboardPaste_EditorOnly_Internal(ref Dest2);
		Dest = FString.ToString(in Dest2);
		FString.NativeDestruct(&Dest2);
	}

	public unsafe static void ClipboardCopy_EditorOnly(string Str)
	{
		FString Str2 = FString.AllocTemp(Str);
		__ClipboardCopy_EditorOnly_Internal(in Str2);
		FString.NativeDestruct(&Str2);
	}

	public static void ClearObjectFlags(UObject? Object, int flags)
	{
		__ClearObjectFlags_Internal(Object?.NativePtr ?? IntPtr.Zero, flags);
	}

	public static void CatmullRomPointsFromLists(TArray<FVectorDouble>? PointList, ref TArray<FVector2D>? CurveList, float alpha, float tension, int Step)
	{
		__CatmullRomPointsFromLists_Internal((PointList ?? new TArray<FVectorDouble>()).NativePtr, (CurveList ?? new TArray<FVector2D>()).NativePtr, alpha, tension, Step);
	}

	public static void CatmullRomPoints(FVector2D P0, FVector2D P1, FVector2D P2, FVector2D P3, ref TArray<FVector2D>? CurveList, float alpha = 0.5f, float tension = 0f, int Step = 4)
	{
		__CatmullRomPoints_Internal(P0, P1, P2, P3, (CurveList ?? new TArray<FVector2D>()).NativePtr, alpha, tension, Step);
	}

	public unsafe static bool CaptureStatGPUTimingsToFile(FVector CapturePosition, string FileName, ref string OutFilePath, ref string OutFailureReason)
	{
		FString FileName2 = FString.AllocTemp(FileName);
		FString OutFilePath2 = FString.AllocTemp(OutFilePath);
		FString OutFailureReason2 = FString.AllocTemp(OutFailureReason);
		bool result = __CaptureStatGPUTimingsToFile_Internal(CapturePosition, in FileName2, ref OutFilePath2, ref OutFailureReason2);
		FString.NativeDestruct(&FileName2);
		OutFilePath = FString.ToString(in OutFilePath2);
		FString.NativeDestruct(&OutFilePath2);
		OutFailureReason = FString.ToString(in OutFailureReason2);
		FString.NativeDestruct(&OutFailureReason2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool CanCutBelowLastHit(bool bHasLastCut, FVector LastHitPoint, FVector CurrentHitPoint, FVector BambooUpVector, FVector PlaneNormal, ref FVector OutCorrectedPlanePosition, ref FVector OutCorrectedPlaneNormal, ref float OutMaxAllowedHeightAlongUp, float MinCutDistance = 0f, float MaxPlaneNormalAngleFromUpDegrees = 60f);

	public unsafe static bool BuildDreamReflectionCaptureMatrixRows(USceneCaptureComponent2D? CaptureComponent, UTextureRenderTarget2D? RenderTarget, ref FLinearColor OutWorldToCaptureClipRow0, ref FLinearColor OutWorldToCaptureClipRow1, ref FLinearColor OutWorldToCaptureClipRow2, ref FLinearColor OutWorldToCaptureClipRow3)
	{
		fixed (FLinearColor* ptr = &OutWorldToCaptureClipRow0)
		{
			void* ptr2 = ptr;
			fixed (FLinearColor* ptr3 = &OutWorldToCaptureClipRow1)
			{
				void* ptr4 = ptr3;
				fixed (FLinearColor* ptr5 = &OutWorldToCaptureClipRow2)
				{
					void* ptr6 = ptr5;
					fixed (FLinearColor* ptr7 = &OutWorldToCaptureClipRow3)
					{
						void* ptr8 = ptr7;
						return __BuildDreamReflectionCaptureMatrixRows_Internal(CaptureComponent?.NativePtr ?? IntPtr.Zero, RenderTarget?.NativePtr ?? IntPtr.Zero, ref OutWorldToCaptureClipRow0, ref OutWorldToCaptureClipRow1, ref OutWorldToCaptureClipRow2, ref OutWorldToCaptureClipRow3);
					}
				}
			}
		}
	}

	public static bool ApplyUnderwaterLookToMIDs(UObject? WorldContextObject, UMaterialInstanceDynamic? AbsorptionMID, UMaterialInstanceDynamic? ScatteringMID, UMaterialInstanceDynamic? PostProcessMID)
	{
		return __ApplyUnderwaterLookToMIDs_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, AbsorptionMID?.NativePtr ?? IntPtr.Zero, ScatteringMID?.NativePtr ?? IntPtr.Zero, PostProcessMID?.NativePtr ?? IntPtr.Zero);
	}

	public static bool ApplyDreamReflectionCaptureParameters(USceneCaptureComponent2D? CaptureComponent, UTextureRenderTarget2D? RenderTarget, UMaterialInstanceDynamic? MaterialInstance)
	{
		return __ApplyDreamReflectionCaptureParameters_Internal(CaptureComponent?.NativePtr ?? IntPtr.Zero, RenderTarget?.NativePtr ?? IntPtr.Zero, MaterialInstance?.NativePtr ?? IntPtr.Zero);
	}

	public static bool AddWeatherDataType(UObject? WorldContextObject, FName Identifier, UClassStackOnlyPtr ClassType)
	{
		return __AddWeatherDataType_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Identifier, ClassType._NativePtr);
	}

	public static int AddPostprocessMaterialWithSourceActor(AActor? SourceActor, UMaterialInterface? Material, float Priority, bool bIsUiPostprocess = false)
	{
		return __AddPostprocessMaterialWithSourceActor_Internal(SourceActor?.NativePtr ?? IntPtr.Zero, Material?.NativePtr ?? IntPtr.Zero, Priority, bIsUiPostprocess);
	}

	public static int AddPostprocessMaterial(UObject? WorldContextObject, UMaterialInterface? Material, float Priority, bool bIsUiPostprocess = false)
	{
		return __AddPostprocessMaterial_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Material?.NativePtr ?? IntPtr.Zero, Priority, bIsUiPostprocess);
	}

	public unsafe static UActorComponent? AddNamedComponent(AActor? Actor, TSubclassOf<UActorComponent> Class, FName Name, bool bManualAttachment, in FTransform Transform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = Transform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(__AddNamedComponent_Internal(Actor?.NativePtr ?? IntPtr.Zero, Class._NativePtr, Name, bManualAttachment, in reference));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WriteRenderTargetColorEditorOnly_Internal(nint RT, nint Colors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WpPEnterCaveOrRoom_Internal(nint WorldContextObject, in FName EncloseDataLayer, in FName EncloseSubDataLayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WpLeaveCaveOrRoom_Internal(nint WorldContextObject, in FName EncloseDataLayer, in FName EncloseSubDataLayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WpCancelAdjustLoadRange_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WpBeginLeaveCaveOrRoom_Internal(nint WorldContextObject, in FName EncloseDataLayer, in FName EncloseSubDataLayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WpBeginEnterCaveOrRoom_Internal(nint WorldContextObject, in FName EncloseDataLayer, in FName EncloseSubDataLayer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WeaponInteractCollisionAnyHit_Internal(nint WorldContextObject, FVector HitPos, int WeaponTypeID, ref bool HitBool, ref bool ValidBool, ref FVector OutHitPoint, ref FVector OutPos, ref FVector OutPosPre, ref FString DebugInfo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __WeaponInteractCollision_Internal(nint WorldContextObject, FVector HitPos, int WeaponTypeID, nint HitComponent, float SweepRadius, float SpeedThreshold, float ValidTimeWindow, bool bShowTrace, float TraceDebugLifeTime, ref bool HitBool, ref bool ValidBool, ref FVector OutHitPoint, ref FVector OutPos, ref FVector OutPosPre, ref FString DebugInfo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateUnderwaterPreviewRenderState_Internal(nint WorldContextObject, nint AbsorptionMID, nint ScatteringMID, nint PostProcessMID, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateOrAddCurveFloatValue_Internal(nint Curve, float InTime, float InValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateFoliageDataLayer_Internal(nint WorldContextObject, int InMobileLevel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateEffectTransformLocation_Internal(bool ForceUpdate, nint SceneComponent, nint LocationCurve, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateEffectTransform_Internal(bool ForceUpdate, nint SceneComponent, nint LocationCurve, nint RotationCurve, nint ScaleCurve, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateBridgeParticleConstraint_Internal(nint posArrL, nint posArrR, float plankRestLength, nint chainLinkMaskL, nint chainLinkMaskR, int numIterations);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateBridgeFakeCollision_Internal(nint posArrL, nint posArrR, in FVector cylinderCenter, in FVector cylinderAxis, float cylinderRadius, nint chainLinkMaskL, nint chainLinkMaskR, int numIterations, in FVector playerPos, float playerCollisionRadius, float playerPushStrength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdataPlaneList_PBD_WithChainState_Internal(nint Components, nint posArrL, nint posArrR, nint chainLinkMaskL, nint chainLinkMaskR, FVector bridgeDir);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdataPlaneList_PBD_Internal(nint Components, nint posArr, nint posArrR);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnFreezeWorldLevelStreaming_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TriangulatePolygonEarClippingEditorOnly_Internal(nint PolygonVertices, nint OutTriangleIndices);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SyncBridgeChainVelocityAfterPostSteps_Internal(nint posArr, nint posFoeSnapshot, nint volArr, bool isFirstFrame, float volDamping, float dt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SweptBladeTraceComponent_Internal(nint WorldContextObject, nint TargetComponent, FVector PrevRootPoint, FVector CurrRootPoint, FVector PrevTipPoint, FVector CurrTipPoint, float SweepRadius, int MaxSampleCount, nint OutHit, ref int ActualSampleCount, bool bShowTrace, bool bTraceComplex, bool bUseWorldSweepByChannel, TEnumAsByte<ETraceTypeQuery> TraceChannel, FLinearColor TraceColor, FLinearColor TraceHitColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SuppressProceduralMeshLocalZAngularVelocity_Internal(nint ProceduralMeshComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopSomeWeatherBeforeTeleport_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnTransientActor_Internal(nint WorldContextObject, in FName Name, in FName FolderPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnActorFromClass_Internal(nint WorldContextObject, nint ActorClass, in FTransform SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride, nint Owner, nint Instigator, bool bTemporaryEditorActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SortStringArray_Internal(nint InStringArray, TEnumAsByte<ESearchCase> SearchCase, bool Descending);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SortStaticMeshComponentsByName_Internal(nint Components, nint SortedComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldPartitionStreamingEnable_Internal(nint WorldContextObject, bool bStreamingEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldPartitionDataLayerState2_Internal(nint WorldContextObject, FName DataLayerName, EDataLayerState NewState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldPartitionDataLayerState_Internal(nint WorldContextObject, FName DataLayerName, bool IsActivate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldOrigin_Internal(nint WorldContextObject, in FVectorDouble InNewOrigin);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVectorParameterValueRef_Internal(nint WorldContextObject, nint Collection, FName ParameterName, ref FLinearColor RefLinearColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetupVolumeSize_Internal(nint Volume, in FBox Bounds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUnderwaterDATexture_Internal(nint MID, FName ParameterName, nint Texture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTransformLocationInArray_Internal(nint TransformArray, int index, in FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSunLensflareEnabled_Internal(nint WorldContextObject, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetString_Internal(nint WorldContextObject, in FString Key, in FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSceneRenderingState_Internal(nint WorldContextObject, bool bSceneVisible);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSceneKuroViewCenter_Internal(nint WorldContextObject, FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSceneKuroMainPlayerLocation_Internal(nint WorldContextObject, int PlayerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetSceneCaptureOffAxisProjection_Internal(nint CaptureComponent, float Left, float Right, float Bottom, float Top, float NearPlane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOtherCharacterFootWP_Internal(nint WorldContextObject, nint Collection, nint OtherCharacter, FVector CharacterPos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetObjectFlags_Internal(nint Object, int flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraSplineComponent_Internal(nint NiagaraSystem, in FString OverrideName, nint SplineComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraSkeletalMeshComponentWithoutWarning_Internal(nint NiagaraSystem, in FString OverrideName, nint SkeletalMeshComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraMultiSplineSource_Internal(nint NiagaraSystem, in FString OverrideName, nint SourceActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNiagaraMultiSplineComponents_Internal(nint NiagaraSystem, in FString OverrideName, nint SplineComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetLevelEditorCameraLocation_Internal(nint WorldContextObject, FVector Position);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsUsingInCaveOrIndoorShadow_Internal(nint WorldContextObject, bool IsUsing, float MobileCSMDistanceInCave, float MobileCSMDistanceOutCave);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIntsDataToRenderTarget_Internal(nint TextureRenderTarget, nint WriteData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInt_Internal(nint WorldContextObject, in FString Key, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetGlobalGITime_Internal(nint WorldContextObject, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGITransientActorAttachment_Internal(nint WorldContextObject, FName IdName, bool bAttachToPlayer, bool bAttachToEditorCamera);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFloat_Internal(nint WorldContextObject, in FString Key, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDisableEffectPostProcessVolume_Internal(nint WorldContextObject, bool bDisable, float ChangeSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCVarInt32_Internal(in FString CVarKey, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCVarFloat_Internal(in FString CVarKey, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetClusteredStuffVisible_Internal(nint WorldContextObject, bool Visible);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCharacterInBattle_Internal(nint WorldContextObject, bool bInBattle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __SetCharacterFootWP_Internal(nint WorldContextObject, nint Collection, nint CharacterMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActorUISceneRendering_Internal(nint Actor, bool IsUISceneRendering);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Save_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResumeSomeWeatherAfterTeleport_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResizeRenderTarget2D_Internal(nint TextureRenderTarget, int InSizeX, int InSizeY);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RerunConstructionScripts_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemovePostprocessMaterial_Internal(nint WorldContextObject, int Handle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ProjectWorldToScreenWithLevelEditorViewPortFloatRef_Internal(nint WorldContextObject, in FVector WorldPosition, ref float ResultX, ref float ResultY, ref float ResultZ, ref float ResultW);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ProjectWorldToScreenWithLevelEditorViewPort_Internal(nint WorldContextObject, in FVector worldPosition, ref FVector4 result);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PBDChainParallel_MY_Internal(nint posArr, nint volArr, nint posArrFoe, float linkDis, in FVector emitterOriginPos, in FVector accel_ext, float collisionR, bool isFirstFrame, float volDamping, float dt, in FVector playerPos, bool doParallel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PBDChain_MY_Internal(nint posArr, nint volArr, nint posArrFoe, float linkDis, in FVector emitterOriginPos, in FVector accel_ext, float collisionR, bool isFirstFrame, float volDamping, float dt, in FVector playerPos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PBDBridge_RealModelBroken_Internal(nint posArr, nint volArr, nint posArrFoe, nint foeDisList, nint nxtDisList, float linkDisScale, in FVector startPinPos, in FVector endPinPos, in FVector accel_ext, float collisionR, bool isFirstFrame, float volDamping, float dt, in FVector playerPos, in FVector bridgeDir, float pushStrength, bool bBroken, int breakLeftIndex, nint outParticleChainLinkMask, int breakExtraTowardStart, int breakExtraTowardEnd, float brokenDetachedEndsGravityAsym, float groundPlaneWorldZ, FVector brokenSimAccelExt, float brokenSimVolDamping);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PBDBridge_RealModel_Internal(nint posArr, nint volArr, nint posArrFoe, nint foeDisList, nint nxtDisList, float linkDisScale, in FVector startPinPos, in FVector endPinPos, in FVector accel_ext, float collisionR, bool isFirstFrame, float volDamping, float dt, in FVector playerPos, in FVector bridgeDir, float pushStrength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MoveCurveFloatValueToOtherTime_Internal(nint Curve, float SrcTime, float TargetTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MessageNotify_EditorOnly_Internal(nint Message, FName Tile);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __MaterialHasParameter_EditorOnly_Internal(nint MaterialInterface, in FString ParameterName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MarkWorldPostProcessPriorityDirty_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LockProceduralMeshZRotation_Internal(nint ProceduralMeshComp, bool bLock);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroMarkPackageDirty_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __KuroBuoyancyCalculation_Internal(nint MeshComponent, nint SphereList, float WaterHeight, FVector BuoyancyMagnitude);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsWpPlayerInCaveOrRoom_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsWorldPartitionWorld_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsWorldPartitionDataLayerEnable_Internal(nint WorldContextObject, FName DataLayerName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsWorldOriginVisibilityRequestPending_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsWorldOriginFinish_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsUseVirtualTexturing_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStreamingSourceInSide_Internal(nint WorldContextObject, EStreamingSourcePriority StreamingSourcePriority, in FVector Origin, in FVector Extent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPostprocessMaterialActive_Internal(nint WorldContextObject, int Handle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPositionInCaveOrRoom_Internal(nint WorldContextObject, in FVector InPoisition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsNiagaraComplete_Internal(nint NiagaraComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsEditorOnlyActor_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsDistanceCull_Internal(nint WorldContextObject, nint EffectType, in FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsCurrentPlatformPC_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasKey_Internal(nint WorldContextObject, in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HasAnyObjectFlags_Internal(nint Object, int flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HasAllObjectFlags_Internal(nint Object, int flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetWpWorldBound_Internal(nint WorldContextObject, ref FVector BoundMin, ref FVector BoundMax);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern BP_EWorldType __GetWorldType_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetWorldSetting_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetWorldRebaseRelativePos_Internal(nint WorldContextObject, in FVector InCurPos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetWorldRebaseAbsoluePos_Internal(nint WorldContextObject, in FVector InCurPos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetWorldPartitionAllDataLayerNames_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern KuroFeatureLevel __GetWorldFeatureLevel_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetWorld_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetWindowsVersion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetWeatherDataRef_Internal(nint WorldContextObject, FName Identifier);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetViewportSizeInLink_Internal(nint WorldContextObject, ref FVector2D ViewportSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetVectorParameterValueRefRGBA_Internal(nint WorldContextObject, nint Collection, FName ParameterName, ref float RefLinearColorR, ref float RefLinearColorG, ref float RefLinearColorB, ref float RefLinearColorA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetVectorParameterValueRef_Internal(nint WorldContextObject, nint Collection, FName ParameterName, ref FLinearColor RefLinearColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSupportedRefreshRates_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSubsystem_Internal(nint WorldContextObject, nint WorldSubsystemClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetString_Internal(nint WorldContextObject, in FString Key, in FString DefaultValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetSkeletalMaterialSlotName_Internal(nint Skel, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSkeletalMaterialInterface_Internal(nint Skel, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetSkeletalMaterialCount_Internal(nint Skel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSceneInteractionLevelActor_Internal(nint InLevel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetRHIVendorName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetRHIName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetRHIDriverVersion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetRHIDriverDate_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetRHIDeviceName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetRHIAPIVersion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetPostProcessGIDataNames_Internal(nint WorldContextObject, FVector WorldPosition, nint OutDANames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetPostProcessGIDataDebugNames_Internal(nint WorldContextObject, nint OutDANames);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetPlayerOrEditorCameraTransform_Internal(nint WorldContextObject, ref FTransform OutCameraTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetPcLightCullParameters_Internal(nint LightComponent, ref float LightMinDistance, ref float LightMaxDistance, ref float LightMinFade, ref float LightMaxFade);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetOverlappingBoxCountForAllFoliageActors_Internal(nint WorldContextObject, nint FoliageType, in FBox Box, int Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetObjectMaskedFlags_Internal(nint Object, int Mask);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetObjectFilterStateID_Internal(nint Object, int ExtraID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetNiagaraParticleCount_Internal(nint NiagaraComponent, ref int ActiveEmitters, ref int ActiveParticles);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetMobileDeviceModel_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetMobileDeviceMake_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetLumenDiffuseGIFeatureEnabled_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetLevelEditorViewPortSize_Internal(nint WorldContextObject, ref FVector2D viewPortSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetLevelEditorCameraLocationAndForward_Internal(nint WorldContextObject, ref FVector Position, ref FRotator Rotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLevelActors_Internal(nint InLevel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLevel_Internal(nint World);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetInt_Internal(nint WorldContextObject, in FString Key, int DefaultValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGlobalGIActor_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGlobalFootstepMaterial_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGITransientActor_Internal(nint WorldContextObject, FName IdName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFloat_Internal(nint WorldContextObject, in FString Key, float DefaultValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetEngineSubsystem_Internal(nint EngineSubsystem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetDisableNPCOptAsRayTracing_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDeviceProfileProfileName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDeviceProfileDeviceType_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDeviceProfileBaseProfileName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCVarString_Internal(in FString CVarKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCVarFloat_Internal(in FString CVarKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCPUBrand_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetComponentToWorldNoWorldOffset_Internal(nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetComponentPhysicalMaterial_Internal(nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetComponentLocationNoWorldOffset_Internal(nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetCharacterSectionMaterialIndex_Internal(nint SkeletalMesh, int SectionIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCharacterSectionInfo_Internal(nint Mesh, int SectionIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetCharacterSectionCount_Internal(nint Mesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetCharacterInBattle_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __GetBoneDirection_Internal(nint SkeletalMeshComponent, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAssetsByPath_Internal(FName PackagePath, bool bRecursive, bool bIncludeOnlyOnDiskAssets);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAndAddCurveFloatSampleTask_Internal(nint WorldContextObject, long LastFrameHandle, nint Curve, float Time, float Default, ref long OutHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetAdapterUserDriverVersion_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetActorTransformNoWorldOffset_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActorsInLevel_Internal(nint InLevel, nint ActorClass, nint OutActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActorOfClass_Internal(nint WorldContextObject, nint ActorClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActorLocationRefXYZ_Internal(nint Actor, ref float X, ref float Y, ref float Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActorLocationRef_Internal(nint Actor, ref FVector RefLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetActorLocationNoWorldOffset_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActorForwardVectorRefXYZ_Internal(nint Actor, ref float X, ref float Y, ref float Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActorForwardVectorRef_Internal(nint Actor, ref FVector RefForwardVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FS_DetectPlayer_Two_Internal(double Index, int ParticleCount, nint Dis, nint Dirs, in FVector PlayerPos, in FVector WorldPos, in FRotator Rotator, ref float OutDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FS_DetectPlayer_Internal(int Index, int ParticleCount, nint EndPos, in FVector PlayerPos, in FVector WorldPos, ref float OutDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __FS_ComputeTilt_ByHeightH2_Internal(ref FVectorDouble LastFrameNormal, in FTransform PlaneTransform, float RayCastingDetectRange, in FVector PlayerPos, double MaxDegreeAngle, float MinActiveRadius, float MaxActiveRadius, double FollowSpeedRate, double ReturnSpeedRate, bool bPlayerColliding, bool bNeedReturnOrNot, bool bLinear);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __FS_ComputeTilt_ByHeightH_Internal(in FTransform PlaneTransform, float Radius, in FVector PersonWorld, double H, double MaxDegreeAngle, double MinActiveRadius, double MaxActiveRadius, bool bPlayerColliding, double FollowSpeedDegPerSec, double ReturnSpeedDegPerSec, float DeltaSeconds, bool bNeedReturnOrNot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FS_CheckFrontObstacle2_Internal(float RayCastingDetectDis, nint WorldContextObject, TEnumAsByte<ETraceTypeQuery> TraceChannel, in FRotator Rotator, FVectorDouble WorldPosition, ref float OutDistance, nint Dir, nint EndPos, nint Dis, nint ParamNames, nint MID, bool debugLine, int CountIndex, int BatchSize, int ParticleCount, ref int OutNewCountIndex, nint ActorsToIgnore);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FS_CheckFrontObstacle_Internal(float RayCastingDetectDis, nint WorldContextObject, TEnumAsByte<ETraceTypeQuery> TraceChannel, in FRotator Rotator, FVectorDouble WorldPosition, ref float OutDistance, nint Dir, nint EndPos, nint ParamNames, nint MID, bool debugLine, int CountIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FreezeWorldLevelStreaming_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FilterWeaponSweepPosition_Internal(nint WorldContextObject, FVector HitPos, int WeaponTypeID, ref bool ValidBool, int FilterStateID, float ValidTimeWindow, float SpeedThreshold, float AlternatingPointTolerance, float ReverseDirectionDotThreshold);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyGITransientActor_Internal(nint WorldContextObject, FName IdName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeleteKey_Internal(nint WorldContextObject, in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeleteAll_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_SpawnActorFromClass_Internal(nint WorldContextObject, nint ActorClass, in FTransformDouble SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride, nint Owner, nint Instigator, bool bTemporaryEditorActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateGITransientActor_Internal(nint WorldContextObject, FName IdName, bool bAttachToPlayer, bool bAttachToEditorCamera, FName EditorFolderPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClipboardPaste_EditorOnly_Internal(ref FString Dest);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClipboardCopy_EditorOnly_Internal(in FString Str);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearObjectFlags_Internal(nint Object, int flags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CatmullRomPointsFromLists_Internal(nint PointList, nint CurveList, float alpha, float tension, int Step);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CatmullRomPoints_Internal(FVector2D P0, FVector2D P1, FVector2D P2, FVector2D P3, nint CurveList, float alpha, float tension, int Step);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CaptureStatGPUTimingsToFile_Internal(FVector CapturePosition, in FString FileName, ref FString OutFilePath, ref FString OutFailureReason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BuildDreamReflectionCaptureMatrixRows_Internal(nint CaptureComponent, nint RenderTarget, ref FLinearColor OutWorldToCaptureClipRow0, ref FLinearColor OutWorldToCaptureClipRow1, ref FLinearColor OutWorldToCaptureClipRow2, ref FLinearColor OutWorldToCaptureClipRow3);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ApplyUnderwaterLookToMIDs_Internal(nint WorldContextObject, nint AbsorptionMID, nint ScatteringMID, nint PostProcessMID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ApplyDreamReflectionCaptureParameters_Internal(nint CaptureComponent, nint RenderTarget, nint MaterialInstance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddWeatherDataType_Internal(nint WorldContextObject, FName Identifier, nint ClassType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddPostprocessMaterialWithSourceActor_Internal(nint SourceActor, nint Material, float Priority, bool bIsUiPostprocess);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddPostprocessMaterial_Internal(nint WorldContextObject, nint Material, float Priority, bool bIsUiPostprocess);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddNamedComponent_Internal(nint Actor, nint Class, FName Name, bool bManualAttachment, in FTransform Transform);

	static UKuroRenderingRuntimeBPPluginBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroRenderingRuntimeBPPluginBPLibrary");
	}

	protected UKuroRenderingRuntimeBPPluginBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
