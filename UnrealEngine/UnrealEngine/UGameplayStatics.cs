using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.GameplayStatics")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UGameplayStatics : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.GameplayStatics";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UGameplayStatics()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UGameplayStatics(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void UpdatePostProcessVolumeDepthFile(UObject? WorldContextObject, string TagName, float focalDepth = 212.8f, float focalOffset = 57.8f, float maxDepth = 65000f, float blurRadias = 2f, float edgeBias = 0f, float farTransition = 0f, float nearTransition = 0f)
	{
		FString TagName2 = FString.AllocTemp(TagName);
		__UpdatePostProcessVolumeDepthFile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in TagName2, focalDepth, focalOffset, maxDepth, blurRadias, edgeBias, farTransition, nearTransition);
		FString.NativeDestruct(&TagName2);
	}

	public unsafe static bool SuggestProjectileVelocity_CustomArc(UObject? WorldContextObject, ref FVector OutLaunchVelocity, FVector StartPos, FVector EndPos, float OverrideGravityZ = 0f, float ArcParam = 0.5f)
	{
		fixed (FVector* ptr = &OutLaunchVelocity)
		{
			void* ptr2 = ptr;
			return __SuggestProjectileVelocity_CustomArc_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ref OutLaunchVelocity, StartPos, EndPos, OverrideGravityZ, ArcParam);
		}
	}

	public static UObject? SpawnObject(UClassStackOnlyPtr ObjectClass, UObject? Outer)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__SpawnObject_Internal(ObjectClass._NativePtr, Outer?.NativePtr ?? IntPtr.Zero));
	}

	public static UForceFeedbackComponent? SpawnForceFeedbackAttached(UForceFeedbackEffect? ForceFeedbackEffect, USceneComponent? AttachToComponent, FName AttachPointName = default(FName), FVector Location = default(FVector), FRotator Rotation = default(FRotator), EAttachLocation LocationType = EAttachLocation.KeepRelativeOffset, bool bStopWhenAttachedToDestroyed = false, bool bLooping = false, float IntensityMultiplier = 1f, float StartTime = 0f, UForceFeedbackAttenuation? AttenuationSettings = null, bool bAutoDestroy = true)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UForceFeedbackComponent>(__SpawnForceFeedbackAttached_Internal(ForceFeedbackEffect?.NativePtr ?? IntPtr.Zero, AttachToComponent?.NativePtr ?? IntPtr.Zero, AttachPointName, Location, Rotation, LocationType, bStopWhenAttachedToDestroyed, bLooping, IntensityMultiplier, StartTime, AttenuationSettings?.NativePtr ?? IntPtr.Zero, bAutoDestroy));
	}

	public static UForceFeedbackComponent? SpawnForceFeedbackAtLocation(UObject? WorldContextObject, UForceFeedbackEffect? ForceFeedbackEffect, FVector Location, FRotator Rotation = default(FRotator), bool bLooping = false, float IntensityMultiplier = 1f, float StartTime = 0f, UForceFeedbackAttenuation? AttenuationSettings = null, bool bAutoDestroy = true)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UForceFeedbackComponent>(__SpawnForceFeedbackAtLocation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ForceFeedbackEffect?.NativePtr ?? IntPtr.Zero, Location, Rotation, bLooping, IntensityMultiplier, StartTime, AttenuationSettings?.NativePtr ?? IntPtr.Zero, bAutoDestroy));
	}

	public static UDecalComponent? SpawnDecalAttached(UMaterialInterface? DecalMaterial, FVector DecalSize, USceneComponent? AttachToComponent, FName AttachPointName = default(FName), FVector Location = default(FVector), FRotator Rotation = default(FRotator), EAttachLocation LocationType = EAttachLocation.KeepRelativeOffset, float LifeSpan = 0f)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UDecalComponent>(__SpawnDecalAttached_Internal(DecalMaterial?.NativePtr ?? IntPtr.Zero, DecalSize, AttachToComponent?.NativePtr ?? IntPtr.Zero, AttachPointName, Location, Rotation, LocationType, LifeSpan));
	}

	public static UDecalComponent? SpawnDecalAtLocation(UObject? WorldContextObject, UMaterialInterface? DecalMaterial, FVector DecalSize, FVector Location, FRotator? Rotation = null, float LifeSpan = 0f)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UDecalComponent>(__SpawnDecalAtLocation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, DecalMaterial?.NativePtr ?? IntPtr.Zero, DecalSize, Location, Rotation ?? new FRotator(90f, 0f, 0f), LifeSpan));
	}

	public unsafe static AActor? SpawnActorFromClassInLevel(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, in FTransform SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__SpawnActorFromClassInLevel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, in reference, CollisionHandlingOverride));
	}

	public static void SetWorldOriginLocation(UObject? WorldContextObject, FIntVector NewLocation)
	{
		__SetWorldOriginLocation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, NewLocation);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetSubtitlesEnabled(bool bEnabled);

	public static void SetPlayerControllerID(APlayerController? Player, int ControllerId)
	{
		__SetPlayerControllerID_Internal(Player?.NativePtr ?? IntPtr.Zero, ControllerId);
	}

	public static void SetMaxAudioChannelsScaled(UObject? WorldContextObject, float MaxChannelCountScale)
	{
		__SetMaxAudioChannelsScaled_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, MaxChannelCountScale);
	}

	public static void SetGlobalTimeDilation(UObject? WorldContextObject, float TimeDilation)
	{
		__SetGlobalTimeDilation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TimeDilation);
	}

	public static void SetGlobalPitchModulation(UObject? WorldContextObject, float PitchModulation, float TimeSec)
	{
		__SetGlobalPitchModulation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, PitchModulation, TimeSec);
	}

	public static void SetGlobalListenerFocusParameters(UObject? WorldContextObject, float FocusAzimuthScale = 1f, float NonFocusAzimuthScale = 1f, float FocusDistanceScale = 1f, float NonFocusDistanceScale = 1f, float FocusVolumeScale = 1f, float NonFocusVolumeScale = 1f, float FocusPriorityScale = 1f, float NonFocusPriorityScale = 1f)
	{
		__SetGlobalListenerFocusParameters_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, FocusAzimuthScale, NonFocusAzimuthScale, FocusDistanceScale, NonFocusDistanceScale, FocusVolumeScale, NonFocusVolumeScale, FocusPriorityScale, NonFocusPriorityScale);
	}

	public static bool SetGamePaused(UObject? WorldContextObject, bool bPaused)
	{
		return __SetGamePaused_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bPaused);
	}

	public static void SetForceDisableSplitscreen(UObject? WorldContextObject, bool bDisable)
	{
		__SetForceDisableSplitscreen_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bDisable);
	}

	public static void SetEnableWorldRendering(UObject? WorldContextObject, bool bEnable)
	{
		__SetEnableWorldRendering_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bEnable);
	}

	public static void RemovePlayer(APlayerController? Player, bool bDestroyPawn)
	{
		__RemovePlayer_Internal(Player?.NativePtr ?? IntPtr.Zero, bDestroyPawn);
	}

	public static FVector RebaseZeroOriginOntoLocal(UObject? WorldContextObject, FVector WorldLocation)
	{
		return __RebaseZeroOriginOntoLocal_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, WorldLocation);
	}

	public static FVector RebaseLocalOriginOntoZero(UObject? WorldContextObject, FVector WorldLocation)
	{
		return __RebaseLocalOriginOntoZero_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, WorldLocation);
	}

	public unsafe static bool ProjectWorldToScreen(APlayerController? Player, in FVector WorldPosition, ref FVector2D ScreenPosition, bool bPlayerViewportRelative = false)
	{
		fixed (FVector2D* ptr = &ScreenPosition)
		{
			void* ptr2 = ptr;
			return __ProjectWorldToScreen_Internal(Player?.NativePtr ?? IntPtr.Zero, in WorldPosition, ref ScreenPosition, bPlayerViewportRelative);
		}
	}

	public static void PlayWorldCameraShakeWithModifier(UObject? WorldContextObject, TSubclassOf<UCameraShakeBase> Shake, FVector Epicenter, float InnerRadius, float OuterRadius, float Falloff = 1f, bool bOrientShakeTowardsEpicenter = false, float ShakeModifier = 1f, float TimeDilation = 1f)
	{
		__PlayWorldCameraShakeWithModifier_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Shake._NativePtr, Epicenter, InnerRadius, OuterRadius, Falloff, bOrientShakeTowardsEpicenter, ShakeModifier, TimeDilation);
	}

	public static void PlayWorldCameraShake(UObject? WorldContextObject, TSubclassOf<UCameraShakeBase> Shake, FVector Epicenter, float InnerRadius, float OuterRadius, float Falloff = 1f, bool bOrientShakeTowardsEpicenter = false)
	{
		__PlayWorldCameraShake_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Shake._NativePtr, Epicenter, InnerRadius, OuterRadius, Falloff, bOrientShakeTowardsEpicenter);
	}

	public unsafe static string ParseOption(string Options, string Key)
	{
		FString Options2 = FString.AllocTemp(Options);
		FString Key2 = FString.AllocTemp(Key);
		string result = FString.ToStringAndDeleteNativePtr(__ParseOption_Internal(in Options2, in Key2));
		FString.NativeDestruct(&Options2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public unsafe static void OpenLevelBySoftObjectPtr(UObject? WorldContextObject, TSoftObjectPtr<UWorld> Level, bool bAbsolute = true, string Options = "")
	{
		FString Options2 = FString.AllocTemp(Options);
		__OpenLevelBySoftObjectPtr_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (Level ?? new TSoftObjectPtr<UWorld>()).NativePtr, bAbsolute, in Options2);
		FString.NativeDestruct(&Options2);
	}

	public unsafe static void OpenLevel(UObject? WorldContextObject, FName LevelName, bool bAbsolute = true, string Options = "")
	{
		FString Options2 = FString.AllocTemp(Options);
		__OpenLevel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, LevelName, bAbsolute, in Options2);
		FString.NativeDestruct(&Options2);
	}

	public static FHitResult MakeHitResult(bool bBlockingHit, bool bInitialOverlap, float Time, float Distance, FVector Location, FVector ImpactPoint, FVector Normal, FVector ImpactNormal, UPhysicalMaterial? PhysMat, AActor? HitActor, UPrimitiveComponent? HitComponent, FName HitBoneName, int HitItem, int FaceIndex, FVector TraceStart, FVector TraceEnd)
	{
		return new FHitResult(__MakeHitResult_Internal(bBlockingHit, bInitialOverlap, Time, Distance, Location, ImpactPoint, Normal, ImpactNormal, PhysMat?.NativePtr ?? IntPtr.Zero, HitActor?.NativePtr ?? IntPtr.Zero, HitComponent?.NativePtr ?? IntPtr.Zero, HitBoneName, HitItem, FaceIndex, TraceStart, TraceEnd), null);
	}

	public unsafe static bool KuroFindCollisionUV(in FHitResult? Hit, int UVChannel, ref FVector2D UV)
	{
		fixed (FVector2D* ptr = &UV)
		{
			void* ptr2 = ptr;
			return __KuroFindCollisionUV_Internal((Hit ?? new FHitResult()).NativePtr, UVChannel, ref UV);
		}
	}

	public static bool IsSplitscreenForceDisabled(UObject? WorldContextObject)
	{
		return __IsSplitscreenForceDisabled_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsGamePaused(UObject? WorldContextObject)
	{
		return __IsGamePaused_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool HasOption(string Options, string InKey)
	{
		FString Options2 = FString.AllocTemp(Options);
		FString InKey2 = FString.AllocTemp(InKey);
		bool result = __HasOption_Internal(in Options2, in InKey2);
		FString.NativeDestruct(&Options2);
		FString.NativeDestruct(&InKey2);
		return result;
	}

	public unsafe static bool HasLaunchOption(string OptionToCheck)
	{
		FString OptionToCheck2 = FString.AllocTemp(OptionToCheck);
		bool result = __HasLaunchOption_Internal(in OptionToCheck2);
		FString.NativeDestruct(&OptionToCheck2);
		return result;
	}

	public static int GrassOverlappingSphereCount(UObject? WorldContextObject, UStaticMesh? StaticMesh, FVector CenterPosition, float Radius)
	{
		return __GrassOverlappingSphereCount_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, StaticMesh?.NativePtr ?? IntPtr.Zero, CenterPosition, Radius);
	}

	public static FIntVector GetWorldOriginLocation(UObject? WorldContextObject)
	{
		return __GetWorldOriginLocation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static float GetWorldDeltaSeconds(UObject? WorldContextObject)
	{
		return __GetWorldDeltaSeconds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool GetWorldCameraTransform(UWorld? InWorld, ref FTransform OutCameraTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = OutCameraTransform;
		bool result = __GetWorldCameraTransform_Internal(InWorld?.NativePtr ?? IntPtr.Zero, ref reference);
		OutCameraTransform = reference;
		return result;
	}

	public unsafe static bool GetWorldCameraLocation(UWorld? InWorld, ref FVector OutCameraLocation)
	{
		fixed (FVector* ptr = &OutCameraLocation)
		{
			void* ptr2 = ptr;
			return __GetWorldCameraLocation_Internal(InWorld?.NativePtr ?? IntPtr.Zero, ref OutCameraLocation);
		}
	}

	public static float GetUnpausedTimeSeconds(UObject? WorldContextObject)
	{
		return __GetUnpausedTimeSeconds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static float GetTimeSeconds(UObject? WorldContextObject)
	{
		return __GetTimeSeconds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static TEnumAsByte<EPhysicalSurface> GetSurfaceType(in FHitResult? Hit)
	{
		return __GetSurfaceType_Internal((Hit ?? new FHitResult()).NativePtr);
	}

	public static ULevelStreaming? GetStreamingLevel(UObject? WorldContextObject, FName PackageName)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelStreaming>(__GetStreamingLevel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, PackageName));
	}

	public static float GetRealTimeSeconds(UObject? WorldContextObject)
	{
		return __GetRealTimeSeconds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static APawn? GetPlayerPawn(UObject? WorldContextObject, int PlayerIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__GetPlayerPawn_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, PlayerIndex));
	}

	public static int GetPlayerControllerID(APlayerController? Player)
	{
		return __GetPlayerControllerID_Internal(Player?.NativePtr ?? IntPtr.Zero);
	}

	public static APlayerController? GetPlayerControllerFromID(UObject? WorldContextObject, int ControllerID)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APlayerController>(__GetPlayerControllerFromID_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ControllerID));
	}

	public static APlayerController? GetPlayerController(UObject? WorldContextObject, int PlayerIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APlayerController>(__GetPlayerController_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, PlayerIndex));
	}

	public static ACharacter? GetPlayerCharacter(UObject? WorldContextObject, int PlayerIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(__GetPlayerCharacter_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, PlayerIndex));
	}

	public static APlayerCameraManager? GetPlayerCameraManager(UObject? WorldContextObject, int PlayerIndex)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APlayerCameraManager>(__GetPlayerCameraManager_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, PlayerIndex));
	}

	public unsafe static string GetPlatformName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetPlatformName_Internal());
	}

	public static UClassStackOnlyPtr GetObjectClass(UObject? Object)
	{
		return __GetObjectClass_Internal(Object?.NativePtr ?? IntPtr.Zero);
	}

	public static int GetMaxAudioChannelCount(UObject? WorldContextObject)
	{
		return __GetMaxAudioChannelCount_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void GetKeyValue(string Pair, ref string Key, ref string Value)
	{
		FString Pair2 = FString.AllocTemp(Pair);
		FString Key2 = FString.AllocTemp(Key);
		FString Value2 = FString.AllocTemp(Value);
		__GetKeyValue_Internal(in Pair2, ref Key2, ref Value2);
		FString.NativeDestruct(&Pair2);
		Key = FString.ToString(in Key2);
		FString.NativeDestruct(&Key2);
		Value = FString.ToString(in Value2);
		FString.NativeDestruct(&Value2);
	}

	public unsafe static int GetIntOption(string Options, string Key, int DefaultValue)
	{
		FString Options2 = FString.AllocTemp(Options);
		FString Key2 = FString.AllocTemp(Key);
		int result = __GetIntOption_Internal(in Options2, in Key2, DefaultValue);
		FString.NativeDestruct(&Options2);
		FString.NativeDestruct(&Key2);
		return result;
	}

	public static float GetGlobalTimeDilation(UObject? WorldContextObject)
	{
		return __GetGlobalTimeDilation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static float GetGamePlayTimeSeconds(UObject? WorldContextObject)
	{
		return __GetGamePlayTimeSeconds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static AGameModeBase? GetGameMode(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AGameModeBase>(__GetGameMode_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public static UGameInstance? GetGameInstance(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UGameInstance>(__GetGameInstance_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public static bool GetEnableWorldRendering(UObject? WorldContextObject)
	{
		return __GetEnableWorldRendering_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static string GetCurrentLevelName(UObject? WorldContextObject, bool bRemovePrefixString = true)
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurrentLevelName_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bRemovePrefixString));
	}

	public unsafe static bool GetClosestListenerLocation(UObject? WorldContextObject, in FVector Location, float MaximumRange, bool bAllowAttenuationOverride, ref FVector ListenerPosition)
	{
		fixed (FVector* ptr = &ListenerPosition)
		{
			void* ptr2 = ptr;
			return __GetClosestListenerLocation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Location, MaximumRange, bAllowAttenuationOverride, ref ListenerPosition);
		}
	}

	public static float GetAudioTimeSeconds(UObject? WorldContextObject)
	{
		return __GetAudioTimeSeconds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static void GetAllActorsWithTag(UObject? WorldContextObject, FName Tag, ref TArray<AActor>? OutActors)
	{
		__GetAllActorsWithTag_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Tag, (OutActors ?? new TArray<AActor>()).NativePtr);
	}

	public static void GetAllActorsWithInterface(UObject? WorldContextObject, UClassStackOnlyPtr Interface, ref TArray<AActor>? OutActors)
	{
		__GetAllActorsWithInterface_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Interface._NativePtr, (OutActors ?? new TArray<AActor>()).NativePtr);
	}

	public static void GetAllActorsOfClassWithTag(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, FName Tag, ref TArray<AActor>? OutActors)
	{
		__GetAllActorsOfClassWithTag_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, Tag, (OutActors ?? new TArray<AActor>()).NativePtr);
	}

	public static void GetAllActorsOfClass(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, ref TArray<AActor>? OutActors)
	{
		__GetAllActorsOfClass_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, (OutActors ?? new TArray<AActor>()).NativePtr);
	}

	public unsafe static AActor? GetActorOfClassWithName(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, string ActorName)
	{
		FString ActorName2 = FString.AllocTemp(ActorName);
		AActor? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetActorOfClassWithName_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, in ActorName2));
		FString.NativeDestruct(&ActorName2);
		return orCreateUObjectByNativePointer;
	}

	public static AActor? GetActorOfClass(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetActorOfClass_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr));
	}

	public static int GetActorCountOfClass(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass)
	{
		return __GetActorCountOfClass_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr);
	}

	public unsafe static void GetActorArrayBounds(in TArray<AActor>? Actors, bool bOnlyCollidingComponents, ref FVector Center, ref FVector BoxExtent)
	{
		fixed (FVector* ptr = &Center)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &BoxExtent)
			{
				void* ptr4 = ptr3;
				__GetActorArrayBounds_Internal((Actors ?? new TArray<AActor>()).NativePtr, bOnlyCollidingComponents, ref Center, ref BoxExtent);
			}
		}
	}

	public static FVector GetActorArrayAverageLocation(in TArray<AActor>? Actors)
	{
		return __GetActorArrayAverageLocation_Internal((Actors ?? new TArray<AActor>()).NativePtr);
	}

	public unsafe static void GetAccurateRealTime(UObject? WorldContextObject, ref int Seconds, ref float PartialSeconds)
	{
		fixed (int* ptr = &Seconds)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &PartialSeconds)
			{
				void* ptr4 = ptr3;
				__GetAccurateRealTime_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ref Seconds, ref PartialSeconds);
			}
		}
	}

	public static void FlushLevelStreaming(UObject? WorldContextObject)
	{
		__FlushLevelStreaming_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static AActor? FinishSpawningActor(AActor? Actor, in FTransform SpawnTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__FinishSpawningActor_Internal(Actor?.NativePtr ?? IntPtr.Zero, in reference));
	}

	public unsafe static bool FindCollisionUV(in FHitResult? Hit, int UVChannel, ref FVector2D UV)
	{
		fixed (FVector2D* ptr = &UV)
		{
			void* ptr2 = ptr;
			return __FindCollisionUV_Internal((Hit ?? new FHitResult()).NativePtr, UVChannel, ref UV);
		}
	}

	public unsafe static bool ExportPngPhotoFromFile(string SourceFileName, string Title)
	{
		FString SourceFileName2 = FString.AllocTemp(SourceFileName);
		FString Title2 = FString.AllocTemp(Title);
		bool result = __ExportPngPhotoFromFile_Internal(in SourceFileName2, in Title2);
		FString.NativeDestruct(&SourceFileName2);
		FString.NativeDestruct(&Title2);
		return result;
	}

	public unsafe static bool ExportPngPhotoFromData(in TArray<byte>? UserData, string Title)
	{
		FString Title2 = FString.AllocTemp(Title);
		bool result = __ExportPngPhotoFromData_Internal((UserData ?? new TArray<byte>()).NativePtr, in Title2);
		FString.NativeDestruct(&Title2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableLiveStreaming(bool Enable);

	public unsafe static bool DoesSaveGameExist(string SlotName, int UserIndex)
	{
		FString SlotName2 = FString.AllocTemp(SlotName);
		bool result = __DoesSaveGameExist_Internal(in SlotName2, UserIndex);
		FString.NativeDestruct(&SlotName2);
		return result;
	}

	public unsafe static bool DeprojectScreenToWorld(APlayerController? Player, in FVector2D ScreenPosition, ref FVector WorldPosition, ref FVector WorldDirection)
	{
		fixed (FVector* ptr = &WorldPosition)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &WorldDirection)
			{
				void* ptr4 = ptr3;
				return __DeprojectScreenToWorld_Internal(Player?.NativePtr ?? IntPtr.Zero, in ScreenPosition, ref WorldPosition, ref WorldDirection);
			}
		}
	}

	public unsafe static bool DeleteGameInSlot(string SlotName, int UserIndex)
	{
		FString SlotName2 = FString.AllocTemp(SlotName);
		bool result = __DeleteGameInSlot_Internal(in SlotName2, UserIndex);
		FString.NativeDestruct(&SlotName2);
		return result;
	}

	public static void DeactivateReverbEffect(UObject? WorldContextObject, FName TagName)
	{
		__DeactivateReverbEffect_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, TagName);
	}

	public static UForceFeedbackComponent? D_SpawnForceFeedbackAttached(UForceFeedbackEffect? ForceFeedbackEffect, USceneComponent? AttachToComponent, FName AttachPointName = default(FName), FVectorDouble Location = default(FVectorDouble), FRotator Rotation = default(FRotator), EAttachLocation LocationType = EAttachLocation.KeepRelativeOffset, bool bStopWhenAttachedToDestroyed = false, bool bLooping = false, float IntensityMultiplier = 1f, float StartTime = 0f, UForceFeedbackAttenuation? AttenuationSettings = null, bool bAutoDestroy = true)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UForceFeedbackComponent>(__D_SpawnForceFeedbackAttached_Internal(ForceFeedbackEffect?.NativePtr ?? IntPtr.Zero, AttachToComponent?.NativePtr ?? IntPtr.Zero, AttachPointName, Location, Rotation, LocationType, bStopWhenAttachedToDestroyed, bLooping, IntensityMultiplier, StartTime, AttenuationSettings?.NativePtr ?? IntPtr.Zero, bAutoDestroy));
	}

	public static UForceFeedbackComponent? D_SpawnForceFeedbackAtLocation(UObject? WorldContextObject, UForceFeedbackEffect? ForceFeedbackEffect, FVectorDouble Location, FRotator Rotation = default(FRotator), bool bLooping = false, float IntensityMultiplier = 1f, float StartTime = 0f, UForceFeedbackAttenuation? AttenuationSettings = null, bool bAutoDestroy = true)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UForceFeedbackComponent>(__D_SpawnForceFeedbackAtLocation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ForceFeedbackEffect?.NativePtr ?? IntPtr.Zero, Location, Rotation, bLooping, IntensityMultiplier, StartTime, AttenuationSettings?.NativePtr ?? IntPtr.Zero, bAutoDestroy));
	}

	public unsafe static AActor? D_SpawnActorFromClassInLevel(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, in FTransformDouble SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__D_SpawnActorFromClassInLevel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, in reference, CollisionHandlingOverride));
	}

	public unsafe static bool D_ProjectWorldToScreen(APlayerController? Player, in FVectorDouble WorldPosition, ref FVector2D ScreenPosition, bool bPlayerViewportRelative = false)
	{
		fixed (FVector2D* ptr = &ScreenPosition)
		{
			void* ptr2 = ptr;
			return __D_ProjectWorldToScreen_Internal(Player?.NativePtr ?? IntPtr.Zero, in WorldPosition, ref ScreenPosition, bPlayerViewportRelative);
		}
	}

	public static void D_PlayWorldCameraShakeWithModifier(UObject? WorldContextObject, TSubclassOf<UCameraShakeBase> Shake, FVectorDouble Epicenter, float InnerRadius, float OuterRadius, float Falloff = 1f, bool bOrientShakeTowardsEpicenter = false, float ShakeModifier = 1f, float TimeDilation = 1f)
	{
		__D_PlayWorldCameraShakeWithModifier_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Shake._NativePtr, Epicenter, InnerRadius, OuterRadius, Falloff, bOrientShakeTowardsEpicenter, ShakeModifier, TimeDilation);
	}

	public static double D_GetWorldDeltaSeconds(UObject? WorldContextObject)
	{
		return __D_GetWorldDeltaSeconds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool D_GetWorldCameraLocation(UWorld? InWorld, ref FVectorDouble OutCameraLocation)
	{
		fixed (FVectorDouble* ptr = &OutCameraLocation)
		{
			void* ptr2 = ptr;
			return __D_GetWorldCameraLocation_Internal(InWorld?.NativePtr ?? IntPtr.Zero, ref OutCameraLocation);
		}
	}

	public static double D_GetTimeSeconds(UObject? WorldContextObject)
	{
		return __D_GetTimeSeconds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static double D_GetGamePlayTimeSeconds(UObject? WorldContextObject)
	{
		return __D_GetGamePlayTimeSeconds_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static AActor? D_FinishSpawningActor(AActor? Actor, in FTransformDouble SpawnTransform)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__D_FinishSpawningActor_Internal(Actor?.NativePtr ?? IntPtr.Zero, in reference));
	}

	public unsafe static bool D_DeprojectScreenToWorld(APlayerController? Player, in FVector2D ScreenPosition, ref FVectorDouble WorldPosition, ref FVector WorldDirection)
	{
		fixed (FVectorDouble* ptr = &WorldPosition)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &WorldDirection)
			{
				void* ptr4 = ptr3;
				return __D_DeprojectScreenToWorld_Internal(Player?.NativePtr ?? IntPtr.Zero, in ScreenPosition, ref WorldPosition, ref WorldDirection);
			}
		}
	}

	public unsafe static bool D_Blueprint_PredictProjectilePath_ByTraceChannel(UObject? WorldContextObject, ref FHitResult? OutHit, ref TArray<FVectorDouble>? OutPathPositions, ref FVectorDouble OutLastTraceDestination, FVectorDouble StartPos, FVector LaunchVelocity, bool bTracePath, float ProjectileRadius, ECollisionChannel TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, float DrawDebugTime, float SimFrequency = 15f, float MaxSimTime = 2f, float OverrideGravityZ = 0f)
	{
		fixed (FVectorDouble* ptr = &OutLastTraceDestination)
		{
			void* ptr2 = ptr;
			return __D_Blueprint_PredictProjectilePath_ByTraceChannel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (OutHit ?? new FHitResult()).NativePtr, (OutPathPositions ?? new TArray<FVectorDouble>()).NativePtr, ref OutLastTraceDestination, StartPos, LaunchVelocity, bTracePath, ProjectileRadius, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, DrawDebugTime, SimFrequency, MaxSimTime, OverrideGravityZ);
		}
	}

	public unsafe static AActor? D_BeginDeferredActorSpawnFromClass(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, in FTransformDouble SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined, AActor? Owner = null)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__D_BeginDeferredActorSpawnFromClass_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, in reference, CollisionHandlingOverride, Owner?.NativePtr ?? IntPtr.Zero));
	}

	public static APlayerController? CreatePlayer(UObject? WorldContextObject, int ControllerId = -1, bool bSpawnPlayerController = true)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APlayerController>(__CreatePlayer_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ControllerId, bSpawnPlayerController));
	}

	public static void ClearSoundMixModifiers(UObject? WorldContextObject)
	{
		__ClearSoundMixModifiers_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void CancelAsyncLoading();

	public unsafe static void BreakHitResult(in FHitResult? Hit, ref bool bBlockingHit, ref bool bInitialOverlap, ref float Time, ref float Distance, ref FVector Location, ref FVector ImpactPoint, ref FVector Normal, ref FVector ImpactNormal, ref UPhysicalMaterial? PhysMat, ref AActor? HitActor, ref UPrimitiveComponent? HitComponent, ref FName HitBoneName, ref int HitItem, ref int FaceIndex, ref FVector TraceStart, ref FVector TraceEnd)
	{
		nint PhysMat2 = PhysMat?.NativePtr ?? IntPtr.Zero;
		nint HitActor2 = HitActor?.NativePtr ?? IntPtr.Zero;
		nint HitComponent2 = HitComponent?.NativePtr ?? IntPtr.Zero;
		fixed (bool* ptr = &bBlockingHit)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &bInitialOverlap)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &Time)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &Distance)
					{
						void* ptr8 = ptr7;
						fixed (FVector* ptr9 = &Location)
						{
							void* ptr10 = ptr9;
							fixed (FVector* ptr11 = &ImpactPoint)
							{
								void* ptr12 = ptr11;
								fixed (FVector* ptr13 = &Normal)
								{
									void* ptr14 = ptr13;
									fixed (FVector* ptr15 = &ImpactNormal)
									{
										void* ptr16 = ptr15;
										fixed (FName* ptr17 = &HitBoneName)
										{
											void* ptr18 = ptr17;
											fixed (int* ptr19 = &HitItem)
											{
												void* ptr20 = ptr19;
												fixed (int* ptr21 = &FaceIndex)
												{
													void* ptr22 = ptr21;
													fixed (FVector* ptr23 = &TraceStart)
													{
														void* ptr24 = ptr23;
														fixed (FVector* ptr25 = &TraceEnd)
														{
															void* ptr26 = ptr25;
															__BreakHitResult_Internal((Hit ?? new FHitResult()).NativePtr, ref bBlockingHit, ref bInitialOverlap, ref Time, ref Distance, ref Location, ref ImpactPoint, ref Normal, ref ImpactNormal, ref PhysMat2, ref HitActor2, ref HitComponent2, ref HitBoneName, ref HitItem, ref FaceIndex, ref TraceStart, ref TraceEnd);
															PhysMat = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPhysicalMaterial>(PhysMat2);
															HitActor = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(HitActor2);
															HitComponent = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPrimitiveComponent>(HitComponent2);
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}

	public unsafe static bool Blueprint_PredictProjectilePath_ByTraceChannel(UObject? WorldContextObject, ref FHitResult? OutHit, ref TArray<FVector>? OutPathPositions, ref FVector OutLastTraceDestination, FVector StartPos, FVector LaunchVelocity, bool bTracePath, float ProjectileRadius, ECollisionChannel TraceChannel, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, float DrawDebugTime, float SimFrequency = 15f, float MaxSimTime = 2f, float OverrideGravityZ = 0f)
	{
		fixed (FVector* ptr = &OutLastTraceDestination)
		{
			void* ptr2 = ptr;
			return __Blueprint_PredictProjectilePath_ByTraceChannel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (OutHit ?? new FHitResult()).NativePtr, (OutPathPositions ?? new TArray<FVector>()).NativePtr, ref OutLastTraceDestination, StartPos, LaunchVelocity, bTracePath, ProjectileRadius, TraceChannel, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, DrawDebugTime, SimFrequency, MaxSimTime, OverrideGravityZ);
		}
	}

	public unsafe static bool Blueprint_PredictProjectilePath_ByObjectType(UObject? WorldContextObject, ref FHitResult? OutHit, ref TArray<FVector>? OutPathPositions, ref FVector OutLastTraceDestination, FVector StartPos, FVector LaunchVelocity, bool bTracePath, float ProjectileRadius, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, EDrawDebugTrace DrawDebugType, float DrawDebugTime, float SimFrequency = 15f, float MaxSimTime = 2f, float OverrideGravityZ = 0f)
	{
		fixed (FVector* ptr = &OutLastTraceDestination)
		{
			void* ptr2 = ptr;
			return __Blueprint_PredictProjectilePath_ByObjectType_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (OutHit ?? new FHitResult()).NativePtr, (OutPathPositions ?? new TArray<FVector>()).NativePtr, ref OutLastTraceDestination, StartPos, LaunchVelocity, bTracePath, ProjectileRadius, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, DrawDebugType, DrawDebugTime, SimFrequency, MaxSimTime, OverrideGravityZ);
		}
	}

	public static bool Blueprint_PredictProjectilePath_Advanced(UObject? WorldContextObject, in FPredictProjectilePathParams? PredictParams, ref FPredictProjectilePathResult? PredictResult)
	{
		return __Blueprint_PredictProjectilePath_Advanced_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (PredictParams ?? new FPredictProjectilePathParams()).NativePtr, (PredictResult ?? new FPredictProjectilePathResult()).NativePtr);
	}

	public unsafe static AActor? BeginSpawningActorFromClass(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, in FTransform SpawnTransform, bool bNoCollisionFail = false, AActor? Owner = null)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__BeginSpawningActorFromClass_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, in reference, bNoCollisionFail, Owner?.NativePtr ?? IntPtr.Zero));
	}

	public unsafe static AActor? BeginSpawningActorFromBlueprint(UObject? WorldContextObject, UBlueprint? Blueprint, in FTransform SpawnTransform, bool bNoCollisionFail)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__BeginSpawningActorFromBlueprint_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Blueprint?.NativePtr ?? IntPtr.Zero, in reference, bNoCollisionFail));
	}

	public unsafe static AActor? BeginDeferredActorSpawnFromClass(UObject? WorldContextObject, TSubclassOf<AActor> ActorClass, in FTransform SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride = ESpawnActorCollisionHandlingMethod.Undefined, AActor? Owner = null)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = SpawnTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__BeginDeferredActorSpawnFromClass_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, ActorClass._NativePtr, in reference, CollisionHandlingOverride, Owner?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool AreSubtitlesEnabled();

	public static bool AreAnyListenersWithinRange(UObject? WorldContextObject, in FVector Location, float MaximumRange)
	{
		return __AreAnyListenersWithinRange_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Location, MaximumRange);
	}

	public unsafe static void AnnounceAccessibleString(string AnnouncementString)
	{
		FString AnnouncementString2 = FString.AllocTemp(AnnouncementString);
		__AnnounceAccessibleString_Internal(in AnnouncementString2);
		FString.NativeDestruct(&AnnouncementString2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdatePostProcessVolumeDepthFile_Internal(nint WorldContextObject, in FString TagName, float focalDepth, float focalOffset, float maxDepth, float blurRadias, float edgeBias, float farTransition, float nearTransition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SuggestProjectileVelocity_CustomArc_Internal(nint WorldContextObject, ref FVector OutLaunchVelocity, FVector StartPos, FVector EndPos, float OverrideGravityZ, float ArcParam);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnObject_Internal(nint ObjectClass, nint Outer);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnForceFeedbackAttached_Internal(nint ForceFeedbackEffect, nint AttachToComponent, FName AttachPointName, FVector Location, FRotator Rotation, TEnumAsByte<EAttachLocation> LocationType, bool bStopWhenAttachedToDestroyed, bool bLooping, float IntensityMultiplier, float StartTime, nint AttenuationSettings, bool bAutoDestroy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnForceFeedbackAtLocation_Internal(nint WorldContextObject, nint ForceFeedbackEffect, FVector Location, FRotator Rotation, bool bLooping, float IntensityMultiplier, float StartTime, nint AttenuationSettings, bool bAutoDestroy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnDecalAttached_Internal(nint DecalMaterial, FVector DecalSize, nint AttachToComponent, FName AttachPointName, FVector Location, FRotator Rotation, TEnumAsByte<EAttachLocation> LocationType, float LifeSpan);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnDecalAtLocation_Internal(nint WorldContextObject, nint DecalMaterial, FVector DecalSize, FVector Location, FRotator Rotation, float LifeSpan);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnActorFromClassInLevel_Internal(nint WorldContextObject, nint ActorClass, in FTransform SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldOriginLocation_Internal(nint WorldContextObject, FIntVector NewLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlayerControllerID_Internal(nint Player, int ControllerId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxAudioChannelsScaled_Internal(nint WorldContextObject, float MaxChannelCountScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGlobalTimeDilation_Internal(nint WorldContextObject, float TimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGlobalPitchModulation_Internal(nint WorldContextObject, float PitchModulation, float TimeSec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGlobalListenerFocusParameters_Internal(nint WorldContextObject, float FocusAzimuthScale, float NonFocusAzimuthScale, float FocusDistanceScale, float NonFocusDistanceScale, float FocusVolumeScale, float NonFocusVolumeScale, float FocusPriorityScale, float NonFocusPriorityScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetGamePaused_Internal(nint WorldContextObject, bool bPaused);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceDisableSplitscreen_Internal(nint WorldContextObject, bool bDisable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableWorldRendering_Internal(nint WorldContextObject, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemovePlayer_Internal(nint Player, bool bDestroyPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __RebaseZeroOriginOntoLocal_Internal(nint WorldContextObject, FVector WorldLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __RebaseLocalOriginOntoZero_Internal(nint WorldContextObject, FVector WorldLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ProjectWorldToScreen_Internal(nint Player, in FVector WorldPosition, ref FVector2D ScreenPosition, bool bPlayerViewportRelative);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayWorldCameraShakeWithModifier_Internal(nint WorldContextObject, nint Shake, FVector Epicenter, float InnerRadius, float OuterRadius, float Falloff, bool bOrientShakeTowardsEpicenter, float ShakeModifier, float TimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayWorldCameraShake_Internal(nint WorldContextObject, nint Shake, FVector Epicenter, float InnerRadius, float OuterRadius, float Falloff, bool bOrientShakeTowardsEpicenter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __ParseOption_Internal(in FString Options, in FString Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenLevelBySoftObjectPtr_Internal(nint WorldContextObject, nint Level, bool bAbsolute, in FString Options);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenLevel_Internal(nint WorldContextObject, FName LevelName, bool bAbsolute, in FString Options);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeHitResult_Internal(bool bBlockingHit, bool bInitialOverlap, float Time, float Distance, FVector Location, FVector ImpactPoint, FVector Normal, FVector ImpactNormal, nint PhysMat, nint HitActor, nint HitComponent, FName HitBoneName, int HitItem, int FaceIndex, FVector TraceStart, FVector TraceEnd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __KuroFindCollisionUV_Internal(nint Hit, int UVChannel, ref FVector2D UV);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSplitscreenForceDisabled_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsGamePaused_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasOption_Internal(in FString Options, in FString InKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasLaunchOption_Internal(in FString OptionToCheck);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GrassOverlappingSphereCount_Internal(nint WorldContextObject, nint StaticMesh, FVector CenterPosition, float Radius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector __GetWorldOriginLocation_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetWorldDeltaSeconds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetWorldCameraTransform_Internal(nint InWorld, ref FTransform OutCameraTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetWorldCameraLocation_Internal(nint InWorld, ref FVector OutCameraLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetUnpausedTimeSeconds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTimeSeconds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<EPhysicalSurface> __GetSurfaceType_Internal(nint Hit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetStreamingLevel_Internal(nint WorldContextObject, FName PackageName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRealTimeSeconds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPlayerPawn_Internal(nint WorldContextObject, int PlayerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetPlayerControllerID_Internal(nint Player);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPlayerControllerFromID_Internal(nint WorldContextObject, int ControllerID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPlayerController_Internal(nint WorldContextObject, int PlayerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPlayerCharacter_Internal(nint WorldContextObject, int PlayerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPlayerCameraManager_Internal(nint WorldContextObject, int PlayerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetPlatformName_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetObjectClass_Internal(nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMaxAudioChannelCount_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetKeyValue_Internal(in FString Pair, ref FString Key, ref FString Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetIntOption_Internal(in FString Options, in FString Key, int DefaultValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGlobalTimeDilation_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGamePlayTimeSeconds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGameMode_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGameInstance_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetEnableWorldRendering_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurrentLevelName_Internal(nint WorldContextObject, bool bRemovePrefixString);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetClosestListenerLocation_Internal(nint WorldContextObject, in FVector Location, float MaximumRange, bool bAllowAttenuationOverride, ref FVector ListenerPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAudioTimeSeconds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllActorsWithTag_Internal(nint WorldContextObject, FName Tag, nint OutActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllActorsWithInterface_Internal(nint WorldContextObject, nint Interface, nint OutActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllActorsOfClassWithTag_Internal(nint WorldContextObject, nint ActorClass, FName Tag, nint OutActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllActorsOfClass_Internal(nint WorldContextObject, nint ActorClass, nint OutActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActorOfClassWithName_Internal(nint WorldContextObject, nint ActorClass, in FString ActorName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActorOfClass_Internal(nint WorldContextObject, nint ActorClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetActorCountOfClass_Internal(nint WorldContextObject, nint ActorClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActorArrayBounds_Internal(nint Actors, bool bOnlyCollidingComponents, ref FVector Center, ref FVector BoxExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetActorArrayAverageLocation_Internal(nint Actors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAccurateRealTime_Internal(nint WorldContextObject, ref int Seconds, ref float PartialSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FlushLevelStreaming_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FinishSpawningActor_Internal(nint Actor, in FTransform SpawnTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FindCollisionUV_Internal(nint Hit, int UVChannel, ref FVector2D UV);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ExportPngPhotoFromFile_Internal(in FString SourceFileName, in FString Title);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ExportPngPhotoFromData_Internal(nint UserData, in FString Title);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DoesSaveGameExist_Internal(in FString SlotName, int UserIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DeprojectScreenToWorld_Internal(nint Player, in FVector2D ScreenPosition, ref FVector WorldPosition, ref FVector WorldDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DeleteGameInSlot_Internal(in FString SlotName, int UserIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeactivateReverbEffect_Internal(nint WorldContextObject, FName TagName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_SpawnForceFeedbackAttached_Internal(nint ForceFeedbackEffect, nint AttachToComponent, FName AttachPointName, FVectorDouble Location, FRotator Rotation, TEnumAsByte<EAttachLocation> LocationType, bool bStopWhenAttachedToDestroyed, bool bLooping, float IntensityMultiplier, float StartTime, nint AttenuationSettings, bool bAutoDestroy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_SpawnForceFeedbackAtLocation_Internal(nint WorldContextObject, nint ForceFeedbackEffect, FVectorDouble Location, FRotator Rotation, bool bLooping, float IntensityMultiplier, float StartTime, nint AttenuationSettings, bool bAutoDestroy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_SpawnActorFromClassInLevel_Internal(nint WorldContextObject, nint ActorClass, in FTransformDouble SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_ProjectWorldToScreen_Internal(nint Player, in FVectorDouble WorldPosition, ref FVector2D ScreenPosition, bool bPlayerViewportRelative);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_PlayWorldCameraShakeWithModifier_Internal(nint WorldContextObject, nint Shake, FVectorDouble Epicenter, float InnerRadius, float OuterRadius, float Falloff, bool bOrientShakeTowardsEpicenter, float ShakeModifier, float TimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double __D_GetWorldDeltaSeconds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_GetWorldCameraLocation_Internal(nint InWorld, ref FVectorDouble OutCameraLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double __D_GetTimeSeconds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double __D_GetGamePlayTimeSeconds_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_FinishSpawningActor_Internal(nint Actor, in FTransformDouble SpawnTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_DeprojectScreenToWorld_Internal(nint Player, in FVector2D ScreenPosition, ref FVectorDouble WorldPosition, ref FVector WorldDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_Blueprint_PredictProjectilePath_ByTraceChannel_Internal(nint WorldContextObject, nint OutHit, nint OutPathPositions, ref FVectorDouble OutLastTraceDestination, FVectorDouble StartPos, FVector LaunchVelocity, bool bTracePath, float ProjectileRadius, TEnumAsByte<ECollisionChannel> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, float DrawDebugTime, float SimFrequency, float MaxSimTime, float OverrideGravityZ);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_BeginDeferredActorSpawnFromClass_Internal(nint WorldContextObject, nint ActorClass, in FTransformDouble SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride, nint Owner);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreatePlayer_Internal(nint WorldContextObject, int ControllerId, bool bSpawnPlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearSoundMixModifiers_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakHitResult_Internal(nint Hit, ref bool bBlockingHit, ref bool bInitialOverlap, ref float Time, ref float Distance, ref FVector Location, ref FVector ImpactPoint, ref FVector Normal, ref FVector ImpactNormal, ref nint PhysMat, ref nint HitActor, ref nint HitComponent, ref FName HitBoneName, ref int HitItem, ref int FaceIndex, ref FVector TraceStart, ref FVector TraceEnd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Blueprint_PredictProjectilePath_ByTraceChannel_Internal(nint WorldContextObject, nint OutHit, nint OutPathPositions, ref FVector OutLastTraceDestination, FVector StartPos, FVector LaunchVelocity, bool bTracePath, float ProjectileRadius, TEnumAsByte<ECollisionChannel> TraceChannel, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, float DrawDebugTime, float SimFrequency, float MaxSimTime, float OverrideGravityZ);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Blueprint_PredictProjectilePath_ByObjectType_Internal(nint WorldContextObject, nint OutHit, nint OutPathPositions, ref FVector OutLastTraceDestination, FVector StartPos, FVector LaunchVelocity, bool bTracePath, float ProjectileRadius, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, TEnumAsByte<EDrawDebugTrace> DrawDebugType, float DrawDebugTime, float SimFrequency, float MaxSimTime, float OverrideGravityZ);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Blueprint_PredictProjectilePath_Advanced_Internal(nint WorldContextObject, nint PredictParams, nint PredictResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __BeginSpawningActorFromClass_Internal(nint WorldContextObject, nint ActorClass, in FTransform SpawnTransform, bool bNoCollisionFail, nint Owner);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __BeginSpawningActorFromBlueprint_Internal(nint WorldContextObject, nint Blueprint, in FTransform SpawnTransform, bool bNoCollisionFail);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __BeginDeferredActorSpawnFromClass_Internal(nint WorldContextObject, nint ActorClass, in FTransform SpawnTransform, ESpawnActorCollisionHandlingMethod CollisionHandlingOverride, nint Owner);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AreAnyListenersWithinRange_Internal(nint WorldContextObject, in FVector Location, float MaximumRange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AnnounceAccessibleString_Internal(in FString AnnouncementString);

	static UGameplayStatics()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.GameplayStatics");
	}

	protected UGameplayStatics(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
