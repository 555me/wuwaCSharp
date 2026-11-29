#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PlayerController")]
[UnrealStructLayout(2032, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2032)]
public class APlayerController : AController, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PlayerController";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AcknowledgedPawn;

	internal static int __PropertyOffset_ChangeRotationOnPossess;

	internal static byte __PropertyMask_ChangeRotationOnPossess;

	internal static int __PropertyOffset_PlayerCameraManager;

	internal static int __PropertyOffset_AdditionalPlayerCameraManagers;

	private TArray<APlayerCameraManager>? _AdditionalPlayerCameraManagers;

	internal static int __PropertyOffset_PlayerCameraManagerClass;

	internal static int __PropertyOffset_bAutoManageActiveCameraTarget;

	internal static int __PropertyOffset_TargetViewRotation;

	internal static int __PropertyOffset_SmoothTargetViewRotationSpeed;

	internal static int __PropertyOffset_HiddenActors;

	private TArray<AActor>? _HiddenActors;

	internal static int __PropertyOffset_HiddenPrimitiveComponents;

	private TArray<TWeakObjectPtr<UPrimitiveComponent>>? _HiddenPrimitiveComponents;

	internal static int __PropertyOffset_LastSpectatorStateSynchTime;

	internal static int __PropertyOffset_LastSpectatorSyncLocation;

	internal static int __PropertyOffset_LastSpectatorSyncRotation;

	internal static int __PropertyOffset_ClientCap;

	internal static int __PropertyOffset_CheatManager;

	internal static int __PropertyOffset_CheatClass;

	internal static int __PropertyOffset_bPlayerIsWaiting;

	internal static byte __PropertyMask_bPlayerIsWaiting;

	internal static int __PropertyOffset_NetPlayerIndex;

	internal static int __PropertyOffset_InputYawScale;

	internal static int __PropertyOffset_InputPitchScale;

	internal static int __PropertyOffset_InputRollScale;

	internal static int __PropertyOffset_bShowMouseCursor;

	internal static byte __PropertyMask_bShowMouseCursor;

	internal static int __PropertyOffset_bEnableClickEvents;

	internal static byte __PropertyMask_bEnableClickEvents;

	internal static int __PropertyOffset_bEnableTouchEvents;

	internal static byte __PropertyMask_bEnableTouchEvents;

	internal static int __PropertyOffset_bEnableMouseOverEvents;

	internal static byte __PropertyMask_bEnableMouseOverEvents;

	internal static int __PropertyOffset_bEnableTouchOverEvents;

	internal static byte __PropertyMask_bEnableTouchOverEvents;

	internal static int __PropertyOffset_bForceFeedbackEnabled;

	internal static byte __PropertyMask_bForceFeedbackEnabled;

	internal static int __PropertyOffset_bEnableStreamingSource;

	internal static byte __PropertyMask_bEnableStreamingSource;

	internal static int __PropertyOffset_bStreamingSourceShouldActivate;

	internal static byte __PropertyMask_bStreamingSourceShouldActivate;

	internal static int __PropertyOffset_TargetBehavior;

	internal static int __PropertyOffset_TargetGrids;

	private TArray<FName>? _TargetGrids;

	internal static int __PropertyOffset_bStreamingSourceShouldBlockOnSlowStreaming;

	internal static byte __PropertyMask_bStreamingSourceShouldBlockOnSlowStreaming;

	internal static int __PropertyOffset_StreamingSourcePriority;

	internal static int __PropertyOffset_StreamingSourceDebugColor;

	internal static int __PropertyOffset_StreamingSourceShapes;

	private TArray<FStreamingSourceShape>? _StreamingSourceShapes;

	internal static int __PropertyOffset_ForceFeedbackScale;

	internal static int __PropertyOffset_ClickEventKeys;

	private TArray<FKey>? _ClickEventKeys;

	internal static int __PropertyOffset_DefaultMouseCursor;

	internal static int __PropertyOffset_CurrentMouseCursor;

	internal static int __PropertyOffset_DefaultClickTraceChannel;

	internal static int __PropertyOffset_CurrentClickTraceChannel;

	internal static int __PropertyOffset_HitResultTraceDistance;

	internal static int __PropertyOffset_SeamlessTravelCount;

	internal static int __PropertyOffset_LastCompletedSeamlessTravelCount;

	internal static int __PropertyOffset_SeamlessCameraActor;

	internal static int __PropertyOffset_bUseSeamlessCameraActor;

	internal static byte __PropertyMask_bUseSeamlessCameraActor;

	internal static int __PropertyOffset_bShouldPerformFullTickWhenPaused;

	internal static byte __PropertyMask_bShouldPerformFullTickWhenPaused;

	internal static int __PropertyOffset_bIsLocalPlayerController;

	internal static int __PropertyOffset_SpawnLocation;

	public unsafe APawn? AcknowledgedPawn
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<APawn>((void**)(NativePtr + __PropertyOffset_AcknowledgedPawn));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AcknowledgedPawn), value);
		}
	}

	public unsafe bool ChangeRotationOnPossess
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ChangeRotationOnPossess) & __PropertyMask_ChangeRotationOnPossess) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ChangeRotationOnPossess) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ChangeRotationOnPossess) & ~__PropertyMask_ChangeRotationOnPossess) | (value ? __PropertyMask_ChangeRotationOnPossess : 0));
		}
	}

	public unsafe APlayerCameraManager? PlayerCameraManager
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<APlayerCameraManager>((void**)(NativePtr + __PropertyOffset_PlayerCameraManager));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PlayerCameraManager), value);
		}
	}

	public TArray<APlayerCameraManager> AdditionalPlayerCameraManagers
	{
		get
		{
			FastCheckIsValid();
			return _AdditionalPlayerCameraManagers ?? (_AdditionalPlayerCameraManagers = new TArray<APlayerCameraManager>(NativePtr + __PropertyOffset_AdditionalPlayerCameraManagers, this));
		}
		set
		{
			AdditionalPlayerCameraManagers.CopyAssign(value);
		}
	}

	public unsafe TSubclassOf<APlayerCameraManager> PlayerCameraManagerClass
	{
		get
		{
			return *(TSubclassOf<APlayerCameraManager>*)(NativePtr + __PropertyOffset_PlayerCameraManagerClass);
		}
		set
		{
			*(TSubclassOf<APlayerCameraManager>*)(NativePtr + __PropertyOffset_PlayerCameraManagerClass) = value;
		}
	}

	public unsafe bool bAutoManageActiveCameraTarget
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAutoManageActiveCameraTarget);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAutoManageActiveCameraTarget) = value;
		}
	}

	public unsafe FRotator TargetViewRotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_TargetViewRotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_TargetViewRotation) = value;
		}
	}

	public unsafe float SmoothTargetViewRotationSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SmoothTargetViewRotationSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SmoothTargetViewRotationSpeed) = value;
		}
	}

	public TArray<AActor> HiddenActors
	{
		get
		{
			FastCheckIsValid();
			return _HiddenActors ?? (_HiddenActors = new TArray<AActor>(NativePtr + __PropertyOffset_HiddenActors, this));
		}
		set
		{
			HiddenActors.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<UPrimitiveComponent>> HiddenPrimitiveComponents
	{
		get
		{
			FastCheckIsValid();
			return _HiddenPrimitiveComponents ?? (_HiddenPrimitiveComponents = new TArray<TWeakObjectPtr<UPrimitiveComponent>>(NativePtr + __PropertyOffset_HiddenPrimitiveComponents, this));
		}
		set
		{
			HiddenPrimitiveComponents.CopyAssign(value);
		}
	}

	public unsafe float LastSpectatorStateSynchTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LastSpectatorStateSynchTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LastSpectatorStateSynchTime) = value;
		}
	}

	public unsafe FVector LastSpectatorSyncLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LastSpectatorSyncLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LastSpectatorSyncLocation) = value;
		}
	}

	public unsafe FRotator LastSpectatorSyncRotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_LastSpectatorSyncRotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_LastSpectatorSyncRotation) = value;
		}
	}

	public unsafe int ClientCap
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ClientCap);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ClientCap) = value;
		}
	}

	public unsafe UCheatManager? CheatManager
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCheatManager>((void**)(NativePtr + __PropertyOffset_CheatManager));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CheatManager), value);
		}
	}

	public unsafe TSubclassOf<UCheatManager> CheatClass
	{
		get
		{
			return *(TSubclassOf<UCheatManager>*)(NativePtr + __PropertyOffset_CheatClass);
		}
		set
		{
			*(TSubclassOf<UCheatManager>*)(NativePtr + __PropertyOffset_CheatClass) = value;
		}
	}

	public unsafe bool bPlayerIsWaiting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPlayerIsWaiting) & __PropertyMask_bPlayerIsWaiting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPlayerIsWaiting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPlayerIsWaiting) & ~__PropertyMask_bPlayerIsWaiting) | (value ? __PropertyMask_bPlayerIsWaiting : 0));
		}
	}

	public unsafe byte NetPlayerIndex
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_NetPlayerIndex);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_NetPlayerIndex) = value;
		}
	}

	public unsafe float InputYawScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InputYawScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InputYawScale) = value;
		}
	}

	public unsafe float InputPitchScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InputPitchScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InputPitchScale) = value;
		}
	}

	public unsafe float InputRollScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InputRollScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InputRollScale) = value;
		}
	}

	public unsafe bool bShowMouseCursor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShowMouseCursor) & __PropertyMask_bShowMouseCursor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShowMouseCursor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShowMouseCursor) & ~__PropertyMask_bShowMouseCursor) | (value ? __PropertyMask_bShowMouseCursor : 0));
		}
	}

	public unsafe bool bEnableClickEvents
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableClickEvents) & __PropertyMask_bEnableClickEvents) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableClickEvents) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableClickEvents) & ~__PropertyMask_bEnableClickEvents) | (value ? __PropertyMask_bEnableClickEvents : 0));
		}
	}

	public unsafe bool bEnableTouchEvents
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableTouchEvents) & __PropertyMask_bEnableTouchEvents) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableTouchEvents) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableTouchEvents) & ~__PropertyMask_bEnableTouchEvents) | (value ? __PropertyMask_bEnableTouchEvents : 0));
		}
	}

	public unsafe bool bEnableMouseOverEvents
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableMouseOverEvents) & __PropertyMask_bEnableMouseOverEvents) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableMouseOverEvents) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableMouseOverEvents) & ~__PropertyMask_bEnableMouseOverEvents) | (value ? __PropertyMask_bEnableMouseOverEvents : 0));
		}
	}

	public unsafe bool bEnableTouchOverEvents
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableTouchOverEvents) & __PropertyMask_bEnableTouchOverEvents) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableTouchOverEvents) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableTouchOverEvents) & ~__PropertyMask_bEnableTouchOverEvents) | (value ? __PropertyMask_bEnableTouchOverEvents : 0));
		}
	}

	public unsafe bool bForceFeedbackEnabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceFeedbackEnabled) & __PropertyMask_bForceFeedbackEnabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceFeedbackEnabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceFeedbackEnabled) & ~__PropertyMask_bForceFeedbackEnabled) | (value ? __PropertyMask_bForceFeedbackEnabled : 0));
		}
	}

	public unsafe bool bEnableStreamingSource
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableStreamingSource) & __PropertyMask_bEnableStreamingSource) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableStreamingSource) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableStreamingSource) & ~__PropertyMask_bEnableStreamingSource) | (value ? __PropertyMask_bEnableStreamingSource : 0));
		}
	}

	public unsafe bool bStreamingSourceShouldActivate
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStreamingSourceShouldActivate) & __PropertyMask_bStreamingSourceShouldActivate) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStreamingSourceShouldActivate) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStreamingSourceShouldActivate) & ~__PropertyMask_bStreamingSourceShouldActivate) | (value ? __PropertyMask_bStreamingSourceShouldActivate : 0));
		}
	}

	public unsafe EStreamingSourceTargetBehavior TargetBehavior
	{
		get
		{
			return *(EStreamingSourceTargetBehavior*)(NativePtr + __PropertyOffset_TargetBehavior);
		}
		set
		{
			*(EStreamingSourceTargetBehavior*)(NativePtr + __PropertyOffset_TargetBehavior) = value;
		}
	}

	public TArray<FName> TargetGrids
	{
		get
		{
			FastCheckIsValid();
			return _TargetGrids ?? (_TargetGrids = new TArray<FName>(NativePtr + __PropertyOffset_TargetGrids, this));
		}
		set
		{
			TargetGrids.CopyAssign(value);
		}
	}

	public unsafe bool bStreamingSourceShouldBlockOnSlowStreaming
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStreamingSourceShouldBlockOnSlowStreaming) & __PropertyMask_bStreamingSourceShouldBlockOnSlowStreaming) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStreamingSourceShouldBlockOnSlowStreaming) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStreamingSourceShouldBlockOnSlowStreaming) & ~__PropertyMask_bStreamingSourceShouldBlockOnSlowStreaming) | (value ? __PropertyMask_bStreamingSourceShouldBlockOnSlowStreaming : 0));
		}
	}

	public unsafe EStreamingSourcePriority StreamingSourcePriority
	{
		get
		{
			return *(EStreamingSourcePriority*)(NativePtr + __PropertyOffset_StreamingSourcePriority);
		}
		set
		{
			*(EStreamingSourcePriority*)(NativePtr + __PropertyOffset_StreamingSourcePriority) = value;
		}
	}

	public unsafe FColor StreamingSourceDebugColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_StreamingSourceDebugColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_StreamingSourceDebugColor) = value;
		}
	}

	public TArray<FStreamingSourceShape> StreamingSourceShapes
	{
		get
		{
			FastCheckIsValid();
			return _StreamingSourceShapes ?? (_StreamingSourceShapes = new TArray<FStreamingSourceShape>(NativePtr + __PropertyOffset_StreamingSourceShapes, this));
		}
		set
		{
			StreamingSourceShapes.CopyAssign(value);
		}
	}

	public unsafe float ForceFeedbackScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ForceFeedbackScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ForceFeedbackScale) = value;
		}
	}

	public TArray<FKey> ClickEventKeys
	{
		get
		{
			FastCheckIsValid();
			return _ClickEventKeys ?? (_ClickEventKeys = new TArray<FKey>(NativePtr + __PropertyOffset_ClickEventKeys, this));
		}
		set
		{
			ClickEventKeys.CopyAssign(value);
		}
	}

	public unsafe TEnumAsByte<EMouseCursor> DefaultMouseCursor
	{
		get
		{
			return *(TEnumAsByte<EMouseCursor>*)(NativePtr + __PropertyOffset_DefaultMouseCursor);
		}
		set
		{
			*(TEnumAsByte<EMouseCursor>*)(NativePtr + __PropertyOffset_DefaultMouseCursor) = value;
		}
	}

	public unsafe TEnumAsByte<EMouseCursor> CurrentMouseCursor
	{
		get
		{
			return *(TEnumAsByte<EMouseCursor>*)(NativePtr + __PropertyOffset_CurrentMouseCursor);
		}
		set
		{
			*(TEnumAsByte<EMouseCursor>*)(NativePtr + __PropertyOffset_CurrentMouseCursor) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionChannel> DefaultClickTraceChannel
	{
		get
		{
			return *(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_DefaultClickTraceChannel);
		}
		set
		{
			*(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_DefaultClickTraceChannel) = value;
		}
	}

	public unsafe TEnumAsByte<ECollisionChannel> CurrentClickTraceChannel
	{
		get
		{
			return *(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_CurrentClickTraceChannel);
		}
		set
		{
			*(TEnumAsByte<ECollisionChannel>*)(NativePtr + __PropertyOffset_CurrentClickTraceChannel) = value;
		}
	}

	public unsafe float HitResultTraceDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HitResultTraceDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HitResultTraceDistance) = value;
		}
	}

	public unsafe ushort SeamlessTravelCount
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_SeamlessTravelCount);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_SeamlessTravelCount) = value;
		}
	}

	public unsafe ushort LastCompletedSeamlessTravelCount
	{
		get
		{
			return *(ushort*)(NativePtr + __PropertyOffset_LastCompletedSeamlessTravelCount);
		}
		set
		{
			*(ushort*)(NativePtr + __PropertyOffset_LastCompletedSeamlessTravelCount) = value;
		}
	}

	public unsafe AActor? SeamlessCameraActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_SeamlessCameraActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SeamlessCameraActor), value);
		}
	}

	public unsafe bool bUseSeamlessCameraActor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseSeamlessCameraActor) & __PropertyMask_bUseSeamlessCameraActor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseSeamlessCameraActor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseSeamlessCameraActor) & ~__PropertyMask_bUseSeamlessCameraActor) | (value ? __PropertyMask_bUseSeamlessCameraActor : 0));
		}
	}

	public unsafe bool bShouldPerformFullTickWhenPaused
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldPerformFullTickWhenPaused) & __PropertyMask_bShouldPerformFullTickWhenPaused) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldPerformFullTickWhenPaused) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldPerformFullTickWhenPaused) & ~__PropertyMask_bShouldPerformFullTickWhenPaused) | (value ? __PropertyMask_bShouldPerformFullTickWhenPaused : 0));
		}
	}

	public unsafe bool bIsLocalPlayerController
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsLocalPlayerController);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsLocalPlayerController) = value;
		}
	}

	public unsafe FVector SpawnLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_SpawnLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_SpawnLocation) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public APlayerController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public APlayerController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool WasInputKeyJustReleased(FKey? Key)
	{
		return __WasInputKeyJustReleased_Internal(NativePtr, (Key ?? new FKey()).NativePtr);
	}

	public bool WasInputKeyJustPressed(FKey? Key)
	{
		return __WasInputKeyJustPressed_Internal(NativePtr, (Key ?? new FKey()).NativePtr);
	}

	public void ToggleSpeaking(bool bInSpeaking)
	{
		__ToggleSpeaking_Internal(NativePtr, bInSpeaking);
	}

	public void TestServerLevelVisibilityChange(FName PackageName, FName FileName)
	{
		__TestServerLevelVisibilityChange_Internal(NativePtr, PackageName, FileName);
	}

	public unsafe void SwitchLevel(string URL)
	{
		FString URL2 = FString.AllocTemp(URL);
		__SwitchLevel_Internal(NativePtr, in URL2);
		FString.NativeDestruct(&URL2);
	}

	public bool StreamingSourceShouldBlockOnSlowStreaming()
	{
		return __StreamingSourceShouldBlockOnSlowStreaming_Internal(NativePtr);
	}

	public bool StreamingSourceShouldActivate()
	{
		return __StreamingSourceShouldActivate_Internal(NativePtr);
	}

	public void StartFire(byte FireModeNum = 0)
	{
		__StartFire_Internal(NativePtr, FireModeNum);
	}

	public APlayerCameraManager? SpawnPlayerCameraManager()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APlayerCameraManager>(__SpawnPlayerCameraManager_Internal(NativePtr));
	}

	public void SetVirtualJoystickVisibility(bool bVisible)
	{
		__SetVirtualJoystickVisibility_Internal(NativePtr, bVisible);
	}

	public void SetViewTargetWithBlendCurve(AActor? NewViewTarget, float BlendTime = 0f, EViewTargetBlendFunction BlendFunc = EViewTargetBlendFunction.VTBlend_Linear, float BlendExp = 0f, bool bLockOutgoing = false, bool bKuroEnableBlend = false, UCurveFloat? BlendCurve = null)
	{
		__SetViewTargetWithBlendCurve_Internal(NativePtr, NewViewTarget?.NativePtr ?? IntPtr.Zero, BlendTime, BlendFunc, BlendExp, bLockOutgoing, bKuroEnableBlend, BlendCurve?.NativePtr ?? IntPtr.Zero);
	}

	public void SetViewTargetWithBlend(AActor? NewViewTarget, float BlendTime = 0f, EViewTargetBlendFunction BlendFunc = EViewTargetBlendFunction.VTBlend_Linear, float BlendExp = 0f, bool bLockOutgoing = false, bool bKuroEnableBlend = false)
	{
		__SetViewTargetWithBlend_Internal(NativePtr, NewViewTarget?.NativePtr ?? IntPtr.Zero, BlendTime, BlendFunc, BlendExp, bLockOutgoing, bKuroEnableBlend);
	}

	public unsafe void SetName(string S)
	{
		FString S2 = FString.AllocTemp(S);
		__SetName_Internal(NativePtr, in S2);
		FString.NativeDestruct(&S2);
	}

	public void SetMouseLocation(int X, int Y)
	{
		__SetMouseLocation_Internal(NativePtr, X, Y);
	}

	public void SetMouseCursorWidget(EMouseCursor Cursor, UUserWidget? CursorWidget)
	{
		__SetMouseCursorWidget_Internal(NativePtr, Cursor, CursorWidget?.NativePtr ?? IntPtr.Zero);
	}

	public void SetDisableHaptics(bool bNewDisabled)
	{
		__SetDisableHaptics_Internal(NativePtr, bNewDisabled);
	}

	public void SetControllerLightColor(FColor Color)
	{
		__SetControllerLightColor_Internal(NativePtr, Color);
	}

	public void SetCinematicMode(bool bInCinematicMode, bool bHidePlayer, bool bAffectsHUD, bool bAffectsMovement, bool bAffectsTurning)
	{
		__SetCinematicMode_Internal(NativePtr, bInCinematicMode, bHidePlayer, bAffectsHUD, bAffectsMovement, bAffectsTurning);
	}

	public void SetAudioListenerOverride(USceneComponent? AttachToComponent, FVector Location, FRotator Rotation)
	{
		__SetAudioListenerOverride_Internal(NativePtr, AttachToComponent?.NativePtr ?? IntPtr.Zero, Location, Rotation);
	}

	public void SetAudioListenerAttenuationOverride(USceneComponent? AttachToComponent, FVector AttenuationLocationOVerride)
	{
		__SetAudioListenerAttenuationOverride_Internal(NativePtr, AttachToComponent?.NativePtr ?? IntPtr.Zero, AttenuationLocationOVerride);
	}

	public void ServerViewSelf(FViewTargetTransitionParams? TransitionParams)
	{
		__ServerViewSelf_Internal(NativePtr, (TransitionParams ?? new FViewTargetTransitionParams()).NativePtr);
	}

	public void ServerViewPrevPlayer()
	{
		__ServerViewPrevPlayer_Internal(NativePtr);
	}

	public void ServerViewNextPlayer()
	{
		__ServerViewNextPlayer_Internal(NativePtr);
	}

	public void ServerVerifyViewTarget()
	{
		__ServerVerifyViewTarget_Internal(NativePtr);
	}

	public void ServerUpdateCamera(FVector_NetQuantize CamLoc, int CamPitchAndYaw)
	{
		__ServerUpdateCamera_Internal(NativePtr, CamLoc, CamPitchAndYaw);
	}

	public void ServerToggleAILogging()
	{
		__ServerToggleAILogging_Internal(NativePtr);
	}

	public void ServerShortTimeout()
	{
		__ServerShortTimeout_Internal(NativePtr);
	}

	public void ServerSetSpectatorWaiting(bool bWaiting)
	{
		__ServerSetSpectatorWaiting_Internal(NativePtr, bWaiting);
	}

	public void ServerSetSpectatorLocation(FVector NewLoc, FRotator NewRot)
	{
		__ServerSetSpectatorLocation_Internal(NativePtr, NewLoc, NewRot);
	}

	public void ServerRestartPlayer()
	{
		__ServerRestartPlayer_Internal(NativePtr);
	}

	public void ServerPause()
	{
		__ServerPause_Internal(NativePtr);
	}

	public void ServerNotifyLoadedWorld(FName WorldPackageName)
	{
		__ServerNotifyLoadedWorld_Internal(NativePtr, WorldPackageName);
	}

	public unsafe void ServerExecRPC(string Msg)
	{
		FString Msg2 = FString.AllocTemp(Msg);
		__ServerExecRPC_Internal(NativePtr, in Msg2);
		FString.NativeDestruct(&Msg2);
	}

	public unsafe void ServerExec(string Msg)
	{
		FString Msg2 = FString.AllocTemp(Msg);
		__ServerExec_Internal(NativePtr, in Msg2);
		FString.NativeDestruct(&Msg2);
	}

	public void ServerCheckClientPossessionReliable()
	{
		__ServerCheckClientPossessionReliable_Internal(NativePtr);
	}

	public void ServerCheckClientPossession()
	{
		__ServerCheckClientPossession_Internal(NativePtr);
	}

	public unsafe void ServerChangeName(string S)
	{
		FString S2 = FString.AllocTemp(S);
		__ServerChangeName_Internal(NativePtr, in S2);
		FString.NativeDestruct(&S2);
	}

	public void ServerCamera(FName NewMode)
	{
		__ServerCamera_Internal(NativePtr, NewMode);
	}

	public void ServerAcknowledgePossession(APawn? P)
	{
		__ServerAcknowledgePossession_Internal(NativePtr, P?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe void SendToConsole(string Command)
	{
		FString Command2 = FString.AllocTemp(Command);
		__SendToConsole_Internal(NativePtr, in Command2);
		FString.NativeDestruct(&Command2);
	}

	public void RestartLevel()
	{
		__RestartLevel_Internal(NativePtr);
	}

	public void ResetControllerLightColor()
	{
		__ResetControllerLightColor_Internal(NativePtr);
	}

	public void RemoveAdditionalPlayerCameraManagers()
	{
		__RemoveAdditionalPlayerCameraManagers_Internal(NativePtr);
	}

	public unsafe bool ProjectWorldLocationToScreen(FVector WorldLocation, ref FVector2D ScreenLocation, bool bPlayerViewportRelative = false)
	{
		fixed (FVector2D* ptr = &ScreenLocation)
		{
			void* ptr2 = ptr;
			return __ProjectWorldLocationToScreen_Internal(NativePtr, WorldLocation, ref ScreenLocation, bPlayerViewportRelative);
		}
	}

	public void Pause()
	{
		__Pause_Internal(NativePtr);
	}

	public void OnServerStartedVisualLogger(bool bIsLogging)
	{
		__OnServerStartedVisualLogger_Internal(NativePtr, bIsLogging);
	}

	public unsafe void LocalTravel(string URL)
	{
		FString URL2 = FString.AllocTemp(URL);
		__LocalTravel_Internal(NativePtr, in URL2);
		FString.NativeDestruct(&URL2);
	}

	public unsafe void K2_ClientTravel(string URL, ETravelType TravelType, bool bSeamless = false)
	{
		FString URL2 = FString.AllocTemp(URL);
		__K2_ClientTravel_Internal(NativePtr, in URL2, TravelType, bSeamless);
		FString.NativeDestruct(&URL2);
	}

	public void K2_ClientPlayForceFeedback(UForceFeedbackEffect? ForceFeedbackEffect, FName Tag, bool bLooping, bool bIgnoreTimeDilation, bool bPlayWhilePaused)
	{
		__K2_ClientPlayForceFeedback_Internal(NativePtr, ForceFeedbackEffect?.NativePtr ?? IntPtr.Zero, Tag, bLooping, bIgnoreTimeDilation, bPlayWhilePaused);
	}

	public bool IsStreamingSourceEnabled()
	{
		return __IsStreamingSourceEnabled_Internal(NativePtr);
	}

	public bool IsInputKeyDown(FKey? Key)
	{
		return __IsInputKeyDown_Internal(NativePtr, (Key ?? new FKey()).NativePtr);
	}

	public unsafe void GetViewportSize(ref int SizeX, ref int SizeY)
	{
		fixed (int* ptr = &SizeX)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &SizeY)
			{
				void* ptr4 = ptr3;
				__GetViewportSize_Internal(NativePtr, ref SizeX, ref SizeY);
			}
		}
	}

	public void GetStreamingSourceShapes(ref TArray<FStreamingSourceShape>? OutShapes)
	{
		__GetStreamingSourceShapes_Internal(NativePtr, (OutShapes ?? new TArray<FStreamingSourceShape>()).NativePtr);
	}

	public EStreamingSourcePriority GetStreamingSourcePriority()
	{
		return __GetStreamingSourcePriority_Internal(NativePtr);
	}

	public unsafe void GetStreamingSourceLocationAndRotation(ref FVector OutLocation, ref FRotator OutRotation)
	{
		fixed (FVector* ptr = &OutLocation)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &OutRotation)
			{
				void* ptr4 = ptr3;
				__GetStreamingSourceLocationAndRotation_Internal(NativePtr, ref OutLocation, ref OutRotation);
			}
		}
	}

	public int GetPlayerCameraManagerCount()
	{
		return __GetPlayerCameraManagerCount_Internal(NativePtr);
	}

	public APlayerCameraManager? GetPlayerCameraManager(int CameraIndex = 0)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APlayerCameraManager>(__GetPlayerCameraManager_Internal(NativePtr, CameraIndex));
	}

	public unsafe bool GetMousePosition(ref float LocationX, ref float LocationY)
	{
		fixed (float* ptr = &LocationX)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &LocationY)
			{
				void* ptr4 = ptr3;
				return __GetMousePosition_Internal(NativePtr, ref LocationX, ref LocationY);
			}
		}
	}

	public FVector GetInputVectorKeyState(FKey? Key)
	{
		return __GetInputVectorKeyState_Internal(NativePtr, (Key ?? new FKey()).NativePtr);
	}

	public unsafe void GetInputTouchState(ETouchIndex FingerIndex, ref float LocationX, ref float LocationY, ref bool bIsCurrentlyPressed)
	{
		fixed (float* ptr = &LocationX)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &LocationY)
			{
				void* ptr4 = ptr3;
				fixed (bool* ptr5 = &bIsCurrentlyPressed)
				{
					void* ptr6 = ptr5;
					__GetInputTouchState_Internal(NativePtr, FingerIndex, ref LocationX, ref LocationY, ref bIsCurrentlyPressed);
				}
			}
		}
	}

	public unsafe void GetInputMouseDelta(ref float DeltaX, ref float DeltaY)
	{
		fixed (float* ptr = &DeltaX)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &DeltaY)
			{
				void* ptr4 = ptr3;
				__GetInputMouseDelta_Internal(NativePtr, ref DeltaX, ref DeltaY);
			}
		}
	}

	public unsafe void GetInputMotionState(ref FVector Tilt, ref FVector RotationRate, ref FVector Gravity, ref FVector Acceleration)
	{
		fixed (FVector* ptr = &Tilt)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &RotationRate)
			{
				void* ptr4 = ptr3;
				fixed (FVector* ptr5 = &Gravity)
				{
					void* ptr6 = ptr5;
					fixed (FVector* ptr7 = &Acceleration)
					{
						void* ptr8 = ptr7;
						__GetInputMotionState_Internal(NativePtr, ref Tilt, ref RotationRate, ref Gravity, ref Acceleration);
					}
				}
			}
		}
	}

	public float GetInputKeyTimeDown(FKey? Key)
	{
		return __GetInputKeyTimeDown_Internal(NativePtr, (Key ?? new FKey()).NativePtr);
	}

	public float GetInputAnalogKeyState(FKey? Key)
	{
		return __GetInputAnalogKeyState_Internal(NativePtr, (Key ?? new FKey()).NativePtr);
	}

	public bool GetHitResultUnderFingerForObjects(ETouchIndex FingerIndex, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, ref FHitResult? HitResult)
	{
		return __GetHitResultUnderFingerForObjects_Internal(NativePtr, FingerIndex, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (HitResult ?? new FHitResult()).NativePtr);
	}

	public bool GetHitResultUnderFingerByChannel(ETouchIndex FingerIndex, ETraceTypeQuery TraceChannel, bool bTraceComplex, ref FHitResult? HitResult)
	{
		return __GetHitResultUnderFingerByChannel_Internal(NativePtr, FingerIndex, TraceChannel, bTraceComplex, (HitResult ?? new FHitResult()).NativePtr);
	}

	public bool GetHitResultUnderFinger(ETouchIndex FingerIndex, ECollisionChannel TraceChannel, bool bTraceComplex, ref FHitResult? HitResult)
	{
		return __GetHitResultUnderFinger_Internal(NativePtr, FingerIndex, TraceChannel, bTraceComplex, (HitResult ?? new FHitResult()).NativePtr);
	}

	public bool GetHitResultUnderCursorForObjects(in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, ref FHitResult? HitResult)
	{
		return __GetHitResultUnderCursorForObjects_Internal(NativePtr, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (HitResult ?? new FHitResult()).NativePtr);
	}

	public bool GetHitResultUnderCursorByChannel(ETraceTypeQuery TraceChannel, bool bTraceComplex, ref FHitResult? HitResult)
	{
		return __GetHitResultUnderCursorByChannel_Internal(NativePtr, TraceChannel, bTraceComplex, (HitResult ?? new FHitResult()).NativePtr);
	}

	public bool GetHitResultUnderCursor(ECollisionChannel TraceChannel, bool bTraceComplex, ref FHitResult? HitResult)
	{
		return __GetHitResultUnderCursor_Internal(NativePtr, TraceChannel, bTraceComplex, (HitResult ?? new FHitResult()).NativePtr);
	}

	public FVector GetFocalLocation()
	{
		return __GetFocalLocation_Internal(NativePtr);
	}

	public void FOV(float NewFOV)
	{
		__FOV_Internal(NativePtr, NewFOV);
	}

	public void EnableCheats()
	{
		__EnableCheats_Internal(NativePtr);
	}

	public unsafe bool DeprojectScreenPositionToWorld(float ScreenX, float ScreenY, ref FVector WorldLocation, ref FVector WorldDirection)
	{
		fixed (FVector* ptr = &WorldLocation)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &WorldDirection)
			{
				void* ptr4 = ptr3;
				return __DeprojectScreenPositionToWorld_Internal(NativePtr, ScreenX, ScreenY, ref WorldLocation, ref WorldDirection);
			}
		}
	}

	public unsafe bool DeprojectMousePositionToWorld(ref FVector WorldLocation, ref FVector WorldDirection)
	{
		fixed (FVector* ptr = &WorldLocation)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &WorldDirection)
			{
				void* ptr4 = ptr3;
				return __DeprojectMousePositionToWorld_Internal(NativePtr, ref WorldLocation, ref WorldDirection);
			}
		}
	}

	public void ConsoleKey(FKey? Key)
	{
		__ConsoleKey_Internal(NativePtr, (Key ?? new FKey()).NativePtr);
	}

	public void ClientWasKicked(in FText KickReason)
	{
		__ClientWasKicked_Internal(NativePtr, KickReason?.NativePtr ?? IntPtr.Zero);
	}

	public void ClientVoiceHandshakeComplete()
	{
		__ClientVoiceHandshakeComplete_Internal(NativePtr);
	}

	public void ClientUpdateLevelStreamingStatus(FName PackageName, bool bNewShouldBeLoaded, bool bNewShouldBeVisible, bool bNewShouldBlockOnLoad, int LODIndex)
	{
		__ClientUpdateLevelStreamingStatus_Internal(NativePtr, PackageName, bNewShouldBeLoaded, bNewShouldBeVisible, bNewShouldBlockOnLoad, LODIndex);
	}

	public unsafe void ClientTravelInternal(string URL, ETravelType TravelType, bool bSeamless, FGuid MapPackageGuid)
	{
		FString URL2 = FString.AllocTemp(URL);
		__ClientTravelInternal_Internal(NativePtr, in URL2, TravelType, bSeamless, MapPackageGuid);
		FString.NativeDestruct(&URL2);
	}

	public unsafe void ClientTravel(string URL, ETravelType TravelType, bool bSeamless, FGuid MapPackageGuid)
	{
		FString URL2 = FString.AllocTemp(URL);
		__ClientTravel_Internal(NativePtr, in URL2, TravelType, bSeamless, MapPackageGuid);
		FString.NativeDestruct(&URL2);
	}

	public void ClientStopForceFeedback(UForceFeedbackEffect? ForceFeedbackEffect, FName Tag)
	{
		__ClientStopForceFeedback_Internal(NativePtr, ForceFeedbackEffect?.NativePtr ?? IntPtr.Zero, Tag);
	}

	public void ClientStopCameraShake(TSubclassOf<UCameraShakeBase> Shake, bool bImmediately = true)
	{
		__ClientStopCameraShake_Internal(NativePtr, Shake._NativePtr, bImmediately);
	}

	public void ClientStartOnlineSession()
	{
		__ClientStartOnlineSession_Internal(NativePtr);
	}

	public void ClientStartCameraShake(TSubclassOf<UCameraShakeBase> Shake, float Scale = 1f, ECameraShakePlaySpace PlaySpace = ECameraShakePlaySpace.CameraLocal, FRotator UserPlaySpaceRot = default(FRotator), float TimeDilation = 1f)
	{
		__ClientStartCameraShake_Internal(NativePtr, Shake._NativePtr, Scale, PlaySpace, UserPlaySpaceRot, TimeDilation);
	}

	public void ClientSetViewTarget(AActor? A, FViewTargetTransitionParams? TransitionParams)
	{
		__ClientSetViewTarget_Internal(NativePtr, A?.NativePtr ?? IntPtr.Zero, (TransitionParams ?? new FViewTargetTransitionParams()).NativePtr);
	}

	public void ClientSetSpectatorWaiting(bool bWaiting)
	{
		__ClientSetSpectatorWaiting_Internal(NativePtr, bWaiting);
	}

	public void ClientSetForceMipLevelsToBeResident(UMaterialInterface? Material, float ForceDuration, int CinematicTextureGroups)
	{
		__ClientSetForceMipLevelsToBeResident_Internal(NativePtr, Material?.NativePtr ?? IntPtr.Zero, ForceDuration, CinematicTextureGroups);
	}

	public void ClientSetCinematicMode(bool bInCinematicMode, bool bAffectsMovement, bool bAffectsTurning, bool bAffectsHUD)
	{
		__ClientSetCinematicMode_Internal(NativePtr, bInCinematicMode, bAffectsMovement, bAffectsTurning, bAffectsHUD);
	}

	public void ClientSetCameraMode(FName NewCamMode)
	{
		__ClientSetCameraMode_Internal(NativePtr, NewCamMode);
	}

	public void ClientSetCameraFade(bool bEnableFading, FColor FadeColor, FVector2D FadeAlpha, float FadeTime, bool bFadeAudio, bool bHoldWhenFinished)
	{
		__ClientSetCameraFade_Internal(NativePtr, bEnableFading, FadeColor, FadeAlpha, FadeTime, bFadeAudio, bHoldWhenFinished);
	}

	public void ClientSetBlockOnAsyncLoading()
	{
		__ClientSetBlockOnAsyncLoading_Internal(NativePtr);
	}

	public void ClientReturnToMainMenuWithTextReason(in FText ReturnReason)
	{
		__ClientReturnToMainMenuWithTextReason_Internal(NativePtr, ReturnReason?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe void ClientReturnToMainMenu(string ReturnReason)
	{
		FString ReturnReason2 = FString.AllocTemp(ReturnReason);
		__ClientReturnToMainMenu_Internal(NativePtr, in ReturnReason2);
		FString.NativeDestruct(&ReturnReason2);
	}

	public void ClientRetryClientRestart(APawn? NewPawn)
	{
		__ClientRetryClientRestart_Internal(NativePtr, NewPawn?.NativePtr ?? IntPtr.Zero);
	}

	public void ClientRestart(APawn? NewPawn)
	{
		__ClientRestart_Internal(NativePtr, NewPawn?.NativePtr ?? IntPtr.Zero);
	}

	public void ClientReset()
	{
		__ClientReset_Internal(NativePtr);
	}

	public void ClientRepObjRef(UObject? Object)
	{
		__ClientRepObjRef_Internal(NativePtr, Object?.NativePtr ?? IntPtr.Zero);
	}

	public void ClientPrestreamTextures(AActor? ForcedActor, float ForceDuration, bool bEnableStreaming, int CinematicTextureGroups)
	{
		__ClientPrestreamTextures_Internal(NativePtr, ForcedActor?.NativePtr ?? IntPtr.Zero, ForceDuration, bEnableStreaming, CinematicTextureGroups);
	}

	public void ClientPrepareMapChange(FName LevelName, bool bFirst, bool bLast)
	{
		__ClientPrepareMapChange_Internal(NativePtr, LevelName, bFirst, bLast);
	}

	public unsafe void ClientMessage(string S, FName Type, float MsgLifeTime)
	{
		FString S2 = FString.AllocTemp(S);
		__ClientMessage_Internal(NativePtr, in S2, Type, MsgLifeTime);
		FString.NativeDestruct(&S2);
	}

	public void ClientIgnoreMoveInput(bool bIgnore)
	{
		__ClientIgnoreMoveInput_Internal(NativePtr, bIgnore);
	}

	public void ClientIgnoreLookInput(bool bIgnore)
	{
		__ClientIgnoreLookInput_Internal(NativePtr, bIgnore);
	}

	public void ClientGotoState(FName NewState)
	{
		__ClientGotoState_Internal(NativePtr, NewState);
	}

	public void ClientGameEnded(AActor? EndGameFocus, bool bIsWinner)
	{
		__ClientGameEnded_Internal(NativePtr, EndGameFocus?.NativePtr ?? IntPtr.Zero, bIsWinner);
	}

	public void ClientForceGarbageCollection()
	{
		__ClientForceGarbageCollection_Internal(NativePtr);
	}

	public void ClientFlushLevelStreaming()
	{
		__ClientFlushLevelStreaming_Internal(NativePtr);
	}

	public void ClientEndOnlineSession()
	{
		__ClientEndOnlineSession_Internal(NativePtr);
	}

	public void ClientEnableNetworkVoice(bool bEnable)
	{
		__ClientEnableNetworkVoice_Internal(NativePtr, bEnable);
	}

	public void ClientCommitMapChange()
	{
		__ClientCommitMapChange_Internal(NativePtr);
	}

	public void ClientClearCameraLensEffects()
	{
		__ClientClearCameraLensEffects_Internal(NativePtr);
	}

	public void ClientCapBandwidth(int Cap)
	{
		__ClientCapBandwidth_Internal(NativePtr, Cap);
	}

	public void ClientCancelPendingMapChange()
	{
		__ClientCancelPendingMapChange_Internal(NativePtr);
	}

	public void ClientAddTextureStreamingLoc(FVector InLoc, float Duration, bool bOverrideLocation)
	{
		__ClientAddTextureStreamingLoc_Internal(NativePtr, InLoc, Duration, bOverrideLocation);
	}

	public void ClearAudioListenerOverride()
	{
		__ClearAudioListenerOverride_Internal(NativePtr);
	}

	public void ClearAudioListenerAttenuationOverride()
	{
		__ClearAudioListenerAttenuationOverride_Internal(NativePtr);
	}

	public bool CanRestartPlayer()
	{
		return __CanRestartPlayer_Internal(NativePtr);
	}

	public void Camera(FName NewMode)
	{
		__Camera_Internal(NativePtr, NewMode);
	}

	public void AddYawInput(float Val)
	{
		__AddYawInput_Internal(NativePtr, Val);
	}

	public void AddRollInput(float Val)
	{
		__AddRollInput_Internal(NativePtr, Val);
	}

	public void AddPitchInput(float Val)
	{
		__AddPitchInput_Internal(NativePtr, Val);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __WasInputKeyJustReleased_Internal(nint @this, nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __WasInputKeyJustPressed_Internal(nint @this, nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleSpeaking_Internal(nint @this, bool bInSpeaking);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TestServerLevelVisibilityChange_Internal(nint @this, FName PackageName, FName FileName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SwitchLevel_Internal(nint @this, in FString URL);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StreamingSourceShouldBlockOnSlowStreaming_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StreamingSourceShouldActivate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartFire_Internal(nint @this, byte FireModeNum);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnPlayerCameraManager_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVirtualJoystickVisibility_Internal(nint @this, bool bVisible);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetViewTargetWithBlendCurve_Internal(nint @this, nint NewViewTarget, float BlendTime, TEnumAsByte<EViewTargetBlendFunction> BlendFunc, float BlendExp, bool bLockOutgoing, bool bKuroEnableBlend, nint BlendCurve);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetViewTargetWithBlend_Internal(nint @this, nint NewViewTarget, float BlendTime, TEnumAsByte<EViewTargetBlendFunction> BlendFunc, float BlendExp, bool bLockOutgoing, bool bKuroEnableBlend);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetName_Internal(nint @this, in FString S);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMouseLocation_Internal(nint @this, int X, int Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMouseCursorWidget_Internal(nint @this, TEnumAsByte<EMouseCursor> Cursor, nint CursorWidget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDisableHaptics_Internal(nint @this, bool bNewDisabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetControllerLightColor_Internal(nint @this, FColor Color);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCinematicMode_Internal(nint @this, bool bInCinematicMode, bool bHidePlayer, bool bAffectsHUD, bool bAffectsMovement, bool bAffectsTurning);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAudioListenerOverride_Internal(nint @this, nint AttachToComponent, FVector Location, FRotator Rotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAudioListenerAttenuationOverride_Internal(nint @this, nint AttachToComponent, FVector AttenuationLocationOVerride);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerViewSelf_Internal(nint @this, nint TransitionParams);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerViewPrevPlayer_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerViewNextPlayer_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerVerifyViewTarget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerUpdateCamera_Internal(nint @this, FVector_NetQuantize CamLoc, int CamPitchAndYaw);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerToggleAILogging_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerShortTimeout_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerSetSpectatorWaiting_Internal(nint @this, bool bWaiting);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerSetSpectatorLocation_Internal(nint @this, FVector NewLoc, FRotator NewRot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerRestartPlayer_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerPause_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerNotifyLoadedWorld_Internal(nint @this, FName WorldPackageName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerExecRPC_Internal(nint @this, in FString Msg);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerExec_Internal(nint @this, in FString Msg);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerCheckClientPossessionReliable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerCheckClientPossession_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerChangeName_Internal(nint @this, in FString S);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerCamera_Internal(nint @this, FName NewMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ServerAcknowledgePossession_Internal(nint @this, nint P);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SendToConsole_Internal(nint @this, in FString Command);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RestartLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetControllerLightColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAdditionalPlayerCameraManagers_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ProjectWorldLocationToScreen_Internal(nint @this, FVector WorldLocation, ref FVector2D ScreenLocation, bool bPlayerViewportRelative);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Pause_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnServerStartedVisualLogger_Internal(nint @this, bool bIsLogging);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LocalTravel_Internal(nint @this, in FString URL);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_ClientTravel_Internal(nint @this, in FString URL, TEnumAsByte<ETravelType> TravelType, bool bSeamless);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_ClientPlayForceFeedback_Internal(nint @this, nint ForceFeedbackEffect, FName Tag, bool bLooping, bool bIgnoreTimeDilation, bool bPlayWhilePaused);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStreamingSourceEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsInputKeyDown_Internal(nint @this, nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetViewportSize_Internal(nint @this, ref int SizeX, ref int SizeY);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetStreamingSourceShapes_Internal(nint @this, nint OutShapes);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EStreamingSourcePriority __GetStreamingSourcePriority_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetStreamingSourceLocationAndRotation_Internal(nint @this, ref FVector OutLocation, ref FRotator OutRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetPlayerCameraManagerCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPlayerCameraManager_Internal(nint @this, int CameraIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetMousePosition_Internal(nint @this, ref float LocationX, ref float LocationY);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetInputVectorKeyState_Internal(nint @this, nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetInputTouchState_Internal(nint @this, TEnumAsByte<ETouchIndex> FingerIndex, ref float LocationX, ref float LocationY, ref bool bIsCurrentlyPressed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetInputMouseDelta_Internal(nint @this, ref float DeltaX, ref float DeltaY);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetInputMotionState_Internal(nint @this, ref FVector Tilt, ref FVector RotationRate, ref FVector Gravity, ref FVector Acceleration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInputKeyTimeDown_Internal(nint @this, nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInputAnalogKeyState_Internal(nint @this, nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHitResultUnderFingerForObjects_Internal(nint @this, TEnumAsByte<ETouchIndex> FingerIndex, nint ObjectTypes, bool bTraceComplex, nint HitResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHitResultUnderFingerByChannel_Internal(nint @this, TEnumAsByte<ETouchIndex> FingerIndex, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint HitResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHitResultUnderFinger_Internal(nint @this, TEnumAsByte<ETouchIndex> FingerIndex, TEnumAsByte<ECollisionChannel> TraceChannel, bool bTraceComplex, nint HitResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHitResultUnderCursorForObjects_Internal(nint @this, nint ObjectTypes, bool bTraceComplex, nint HitResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHitResultUnderCursorByChannel_Internal(nint @this, TEnumAsByte<ETraceTypeQuery> TraceChannel, bool bTraceComplex, nint HitResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetHitResultUnderCursor_Internal(nint @this, TEnumAsByte<ECollisionChannel> TraceChannel, bool bTraceComplex, nint HitResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetFocalLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FOV_Internal(nint @this, float NewFOV);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableCheats_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DeprojectScreenPositionToWorld_Internal(nint @this, float ScreenX, float ScreenY, ref FVector WorldLocation, ref FVector WorldDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DeprojectMousePositionToWorld_Internal(nint @this, ref FVector WorldLocation, ref FVector WorldDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ConsoleKey_Internal(nint @this, nint Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientWasKicked_Internal(nint @this, nint KickReason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientVoiceHandshakeComplete_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientUpdateLevelStreamingStatus_Internal(nint @this, FName PackageName, bool bNewShouldBeLoaded, bool bNewShouldBeVisible, bool bNewShouldBlockOnLoad, int LODIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientTravelInternal_Internal(nint @this, in FString URL, TEnumAsByte<ETravelType> TravelType, bool bSeamless, FGuid MapPackageGuid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientTravel_Internal(nint @this, in FString URL, TEnumAsByte<ETravelType> TravelType, bool bSeamless, FGuid MapPackageGuid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientStopForceFeedback_Internal(nint @this, nint ForceFeedbackEffect, FName Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientStopCameraShake_Internal(nint @this, nint Shake, bool bImmediately);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientStartOnlineSession_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientStartCameraShake_Internal(nint @this, nint Shake, float Scale, ECameraShakePlaySpace PlaySpace, FRotator UserPlaySpaceRot, float TimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientSetViewTarget_Internal(nint @this, nint A, nint TransitionParams);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientSetSpectatorWaiting_Internal(nint @this, bool bWaiting);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientSetForceMipLevelsToBeResident_Internal(nint @this, nint Material, float ForceDuration, int CinematicTextureGroups);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientSetCinematicMode_Internal(nint @this, bool bInCinematicMode, bool bAffectsMovement, bool bAffectsTurning, bool bAffectsHUD);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientSetCameraMode_Internal(nint @this, FName NewCamMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientSetCameraFade_Internal(nint @this, bool bEnableFading, FColor FadeColor, FVector2D FadeAlpha, float FadeTime, bool bFadeAudio, bool bHoldWhenFinished);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientSetBlockOnAsyncLoading_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientReturnToMainMenuWithTextReason_Internal(nint @this, nint ReturnReason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientReturnToMainMenu_Internal(nint @this, in FString ReturnReason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientRetryClientRestart_Internal(nint @this, nint NewPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientRestart_Internal(nint @this, nint NewPawn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientReset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientRepObjRef_Internal(nint @this, nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientPrestreamTextures_Internal(nint @this, nint ForcedActor, float ForceDuration, bool bEnableStreaming, int CinematicTextureGroups);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientPrepareMapChange_Internal(nint @this, FName LevelName, bool bFirst, bool bLast);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientMessage_Internal(nint @this, in FString S, FName Type, float MsgLifeTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientIgnoreMoveInput_Internal(nint @this, bool bIgnore);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientIgnoreLookInput_Internal(nint @this, bool bIgnore);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientGotoState_Internal(nint @this, FName NewState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientGameEnded_Internal(nint @this, nint EndGameFocus, bool bIsWinner);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientForceGarbageCollection_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientFlushLevelStreaming_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientEndOnlineSession_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientEnableNetworkVoice_Internal(nint @this, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientCommitMapChange_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientClearCameraLensEffects_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientCapBandwidth_Internal(nint @this, int Cap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientCancelPendingMapChange_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClientAddTextureStreamingLoc_Internal(nint @this, FVector InLoc, float Duration, bool bOverrideLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAudioListenerOverride_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAudioListenerAttenuationOverride_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanRestartPlayer_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Camera_Internal(nint @this, FName NewMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddYawInput_Internal(nint @this, float Val);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddRollInput_Internal(nint @this, float Val);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddPitchInput_Internal(nint @this, float Val);

	static APlayerController()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PlayerController");
	}

	protected APlayerController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
