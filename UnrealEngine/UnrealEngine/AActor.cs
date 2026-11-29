#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Actor")]
[UnrealStructLayout(1040, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1040)]
public class AActor : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 216)]
	protected ref struct __ReceiveHit_FunctionParams
	{
		[FieldOffset(0)]
		public nint MyComp;

		[FieldOffset(8)]
		public nint Other;

		[FieldOffset(16)]
		public nint OtherComp;

		[FieldOffset(24)]
		public bool bSelfMoved;

		[FieldOffset(28)]
		public FVector HitLocation;

		[FieldOffset(40)]
		public FVector HitNormal;

		[FieldOffset(52)]
		public FVector NormalImpulse;

		[FieldOffset(64)]
		public byte Hit;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ReceiveActorOnReleased_FunctionParams
	{
		[FieldOffset(0)]
		public byte ButtonReleased;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveActorOnInputTouchLeave_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> FingerIndex;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveActorOnInputTouchEnter_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> FingerIndex;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveActorOnInputTouchEnd_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> FingerIndex;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveActorOnInputTouchBegin_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<ETouchIndex> FingerIndex;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ReceiveActorOnClicked_FunctionParams
	{
		[FieldOffset(0)]
		public byte ButtonPressed;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveActorEndOverlap_FunctionParams
	{
		[FieldOffset(0)]
		public nint OtherActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceiveActorBeginOverlap_FunctionParams
	{
		[FieldOffset(0)]
		public nint OtherActor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __K2_OnEndViewTarget_FunctionParams
	{
		[FieldOffset(0)]
		public nint PC;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __K2_OnBecomeViewTarget_FunctionParams
	{
		[FieldOffset(0)]
		public nint PC;
	}

	public new const string __ObjectPath = "/Script/Engine.Actor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PrimaryActorTick;

	private FActorTickFunction? _PrimaryActorTick;

	internal static int __PropertyOffset_bNetTemporary;

	internal static byte __PropertyMask_bNetTemporary;

	internal static int __PropertyOffset_bNetStartup;

	internal static byte __PropertyMask_bNetStartup;

	internal static int __PropertyOffset_bOnlyRelevantToOwner;

	internal static byte __PropertyMask_bOnlyRelevantToOwner;

	internal static int __PropertyOffset_bAlwaysRelevant;

	internal static byte __PropertyMask_bAlwaysRelevant;

	internal static int __PropertyOffset_bReplicateMovement;

	internal static byte __PropertyMask_bReplicateMovement;

	internal static int __PropertyOffset_bHidden;

	internal static byte __PropertyMask_bHidden;

	internal static int __PropertyOffset_bViewableInRender;

	internal static byte __PropertyMask_bViewableInRender;

	internal static int __PropertyOffset_bTearOff;

	internal static byte __PropertyMask_bTearOff;

	internal static int __PropertyOffset_bForceHidden;

	internal static byte __PropertyMask_bForceHidden;

	internal static int __PropertyOffset_bIsAliveSpawnableAfterSequenceClean;

	internal static int __PropertyOffset_bExchangedRoles;

	internal static byte __PropertyMask_bExchangedRoles;

	internal static int __PropertyOffset_bNetLoadOnClient;

	internal static byte __PropertyMask_bNetLoadOnClient;

	internal static int __PropertyOffset_bNetUseOwnerRelevancy;

	internal static byte __PropertyMask_bNetUseOwnerRelevancy;

	internal static int __PropertyOffset_bRelevantForNetworkReplays;

	internal static byte __PropertyMask_bRelevantForNetworkReplays;

	internal static int __PropertyOffset_bRelevantForLevelBounds;

	internal static byte __PropertyMask_bRelevantForLevelBounds;

	internal static int __PropertyOffset_bReplayRewindable;

	internal static byte __PropertyMask_bReplayRewindable;

	internal static int __PropertyOffset_bAllowTickBeforeBeginPlay;

	internal static byte __PropertyMask_bAllowTickBeforeBeginPlay;

	internal static int __PropertyOffset_bAutoDestroyWhenFinished;

	internal static byte __PropertyMask_bAutoDestroyWhenFinished;

	internal static int __PropertyOffset_bCanBeDamaged;

	internal static byte __PropertyMask_bCanBeDamaged;

	internal static int __PropertyOffset_bBlockInput;

	internal static byte __PropertyMask_bBlockInput;

	internal static int __PropertyOffset_bCollideWhenPlacing;

	internal static byte __PropertyMask_bCollideWhenPlacing;

	internal static int __PropertyOffset_bFindCameraComponentWhenViewTarget;

	internal static byte __PropertyMask_bFindCameraComponentWhenViewTarget;

	internal static int __PropertyOffset_bGenerateOverlapEventsDuringLevelStreaming;

	internal static byte __PropertyMask_bGenerateOverlapEventsDuringLevelStreaming;

	internal static int __PropertyOffset_bIgnoresOriginShifting;

	internal static byte __PropertyMask_bIgnoresOriginShifting;

	internal static int __PropertyOffset_bEnableAutoLODGeneration;

	internal static byte __PropertyMask_bEnableAutoLODGeneration;

	internal static int __PropertyOffset_bIsEditorOnlyActor;

	internal static byte __PropertyMask_bIsEditorOnlyActor;

	internal static int __PropertyOffset_bPlatformMobile;

	internal static byte __PropertyMask_bPlatformMobile;

	internal static int __PropertyOffset_bPlatformDeskTop;

	internal static byte __PropertyMask_bPlatformDeskTop;

	internal static int __PropertyOffset_bPlatformMac;

	internal static byte __PropertyMask_bPlatformMac;

	internal static int __PropertyOffset_bInvolveCook;

	internal static byte __PropertyMask_bInvolveCook;

	internal static int __PropertyOffset_bActorSeamlessTraveled;

	internal static byte __PropertyMask_bActorSeamlessTraveled;

	internal static int __PropertyOffset_bIsPermanentActor;

	internal static byte __PropertyMask_bIsPermanentActor;

	internal static int __PropertyOffset_bEnableBeginAndEndPlayDebugLog;

	internal static byte __PropertyMask_bEnableBeginAndEndPlayDebugLog;

	internal static int __PropertyOffset_bKuroHiddenDebugLog;

	internal static byte __PropertyMask_bKuroHiddenDebugLog;

	internal static int __PropertyOffset_bSpawnInUIScene;

	internal static byte __PropertyMask_bSpawnInUIScene;

	internal static int __PropertyOffset_bReplicates;

	internal static byte __PropertyMask_bReplicates;

	internal static int __PropertyOffset_bCanBeInCluster;

	internal static byte __PropertyMask_bCanBeInCluster;

	internal static int __PropertyOffset_bAllowReceiveTickEventOnDedicatedServer;

	internal static byte __PropertyMask_bAllowReceiveTickEventOnDedicatedServer;

	internal static int __PropertyOffset_bActorEnableCollision;

	internal static byte __PropertyMask_bActorEnableCollision;

	internal static int __PropertyOffset_bActorIsBeingDestroyed;

	internal static byte __PropertyMask_bActorIsBeingDestroyed;

	internal static int __PropertyOffset_InitialLifeSpan;

	internal static int __PropertyOffset_CustomTimeDilation;

	internal static int __PropertyOffset_Owner;

	internal static int __PropertyOffset_NetDriverName;

	internal static int __PropertyOffset_BlueprintTypeName;

	internal static int __PropertyOffset_KuroEntityType;

	internal static int __PropertyOffset_RuntimeGrid;

	internal static int __PropertyOffset_SpawnCollisionHandlingMethod;

	internal static int __PropertyOffset_InputPriority;

	internal static int __PropertyOffset_NetCullDistanceSquared;

	internal static int __PropertyOffset_NetTag;

	internal static int __PropertyOffset_NetUpdateFrequency;

	internal static int __PropertyOffset_MinNetUpdateFrequency;

	internal static int __PropertyOffset_NetPriority;

	internal static int __PropertyOffset_Instigator;

	internal static int __PropertyOffset_Children;

	private TArray<AActor>? _Children;

	internal static int __PropertyOffset_RootComponent;

	internal static int __PropertyOffset_Layers;

	private TArray<FName>? _Layers;

	internal static int __PropertyOffset_ParentComponent;

	internal static int __PropertyOffset_Tags;

	private TArray<FName>? _Tags;

	internal static int __PropertyOffset_OnActorBeginOverlap;

	private FActorBeginOverlapSignature? _OnActorBeginOverlap;

	internal static int __PropertyOffset_OnActorEndOverlap;

	private FActorEndOverlapSignature? _OnActorEndOverlap;

	internal static int __PropertyOffset_OnBeginCursorOver;

	private FActorBeginCursorOverSignature? _OnBeginCursorOver;

	internal static int __PropertyOffset_OnEndCursorOver;

	private FActorEndCursorOverSignature? _OnEndCursorOver;

	internal static int __PropertyOffset_OnClicked;

	private FActorOnClickedSignature? _OnClicked;

	internal static int __PropertyOffset_OnReleased;

	private FActorOnReleasedSignature? _OnReleased;

	internal static int __PropertyOffset_OnInputTouchBegin;

	private FActorOnInputTouchBeginSignature? _OnInputTouchBegin;

	internal static int __PropertyOffset_OnInputTouchEnd;

	private FActorOnInputTouchEndSignature? _OnInputTouchEnd;

	internal static int __PropertyOffset_OnInputTouchEnter;

	private FActorBeginTouchOverSignature? _OnInputTouchEnter;

	internal static int __PropertyOffset_OnInputTouchLeave;

	private FActorEndTouchOverSignature? _OnInputTouchLeave;

	internal static int __PropertyOffset_OnActorHit;

	private FActorHitSignature? _OnActorHit;

	internal static int __PropertyOffset_OnDestroyed;

	private FActorDestroyedSignature? _OnDestroyed;

	internal static int __PropertyOffset_OnEndPlay;

	private FActorEndPlaySignature? _OnEndPlay;

	internal static int __PropertyOffset_InstanceComponents;

	private TArray<UActorComponent>? _InstanceComponents;

	internal static int __PropertyOffset_BlueprintCreatedComponents;

	private TArray<UActorComponent>? _BlueprintCreatedComponents;

	internal static int __PropertyOffset_MoveIgnoreActors;

	private TArray<AActor>? _MoveIgnoreActors;

	public FActorTickFunction PrimaryActorTick
	{
		get
		{
			FastCheckIsValid();
			return _PrimaryActorTick ?? (_PrimaryActorTick = new FActorTickFunction(NativePtr + __PropertyOffset_PrimaryActorTick, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FActorTickFunction.StaticStruct(), NativePtr + __PropertyOffset_PrimaryActorTick, value.NativePtr);
		}
	}

	public unsafe bool bNetTemporary
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNetTemporary) & __PropertyMask_bNetTemporary) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNetTemporary) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNetTemporary) & ~__PropertyMask_bNetTemporary) | (value ? __PropertyMask_bNetTemporary : 0));
		}
	}

	public unsafe bool bNetStartup
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNetStartup) & __PropertyMask_bNetStartup) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNetStartup) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNetStartup) & ~__PropertyMask_bNetStartup) | (value ? __PropertyMask_bNetStartup : 0));
		}
	}

	public unsafe bool bOnlyRelevantToOwner
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOnlyRelevantToOwner) & __PropertyMask_bOnlyRelevantToOwner) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOnlyRelevantToOwner) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOnlyRelevantToOwner) & ~__PropertyMask_bOnlyRelevantToOwner) | (value ? __PropertyMask_bOnlyRelevantToOwner : 0));
		}
	}

	public unsafe bool bAlwaysRelevant
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAlwaysRelevant) & __PropertyMask_bAlwaysRelevant) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAlwaysRelevant) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAlwaysRelevant) & ~__PropertyMask_bAlwaysRelevant) | (value ? __PropertyMask_bAlwaysRelevant : 0));
		}
	}

	public unsafe bool bReplicateMovement
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReplicateMovement) & __PropertyMask_bReplicateMovement) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReplicateMovement) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReplicateMovement) & ~__PropertyMask_bReplicateMovement) | (value ? __PropertyMask_bReplicateMovement : 0));
		}
	}

	public unsafe bool bHidden
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHidden) & __PropertyMask_bHidden) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHidden) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHidden) & ~__PropertyMask_bHidden) | (value ? __PropertyMask_bHidden : 0));
		}
	}

	public unsafe bool bViewableInRender
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bViewableInRender) & __PropertyMask_bViewableInRender) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bViewableInRender) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bViewableInRender) & ~__PropertyMask_bViewableInRender) | (value ? __PropertyMask_bViewableInRender : 0));
		}
	}

	public unsafe bool bTearOff
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTearOff) & __PropertyMask_bTearOff) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTearOff) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTearOff) & ~__PropertyMask_bTearOff) | (value ? __PropertyMask_bTearOff : 0));
		}
	}

	public unsafe bool bForceHidden
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceHidden) & __PropertyMask_bForceHidden) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceHidden) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceHidden) & ~__PropertyMask_bForceHidden) | (value ? __PropertyMask_bForceHidden : 0));
		}
	}

	public unsafe bool bIsAliveSpawnableAfterSequenceClean
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsAliveSpawnableAfterSequenceClean);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsAliveSpawnableAfterSequenceClean) = value;
		}
	}

	public unsafe bool bExchangedRoles
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bExchangedRoles) & __PropertyMask_bExchangedRoles) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bExchangedRoles) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bExchangedRoles) & ~__PropertyMask_bExchangedRoles) | (value ? __PropertyMask_bExchangedRoles : 0));
		}
	}

	public unsafe bool bNetLoadOnClient
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNetLoadOnClient) & __PropertyMask_bNetLoadOnClient) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNetLoadOnClient) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNetLoadOnClient) & ~__PropertyMask_bNetLoadOnClient) | (value ? __PropertyMask_bNetLoadOnClient : 0));
		}
	}

	public unsafe bool bNetUseOwnerRelevancy
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNetUseOwnerRelevancy) & __PropertyMask_bNetUseOwnerRelevancy) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNetUseOwnerRelevancy) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNetUseOwnerRelevancy) & ~__PropertyMask_bNetUseOwnerRelevancy) | (value ? __PropertyMask_bNetUseOwnerRelevancy : 0));
		}
	}

	public unsafe bool bRelevantForNetworkReplays
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRelevantForNetworkReplays) & __PropertyMask_bRelevantForNetworkReplays) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRelevantForNetworkReplays) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRelevantForNetworkReplays) & ~__PropertyMask_bRelevantForNetworkReplays) | (value ? __PropertyMask_bRelevantForNetworkReplays : 0));
		}
	}

	public unsafe bool bRelevantForLevelBounds
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRelevantForLevelBounds) & __PropertyMask_bRelevantForLevelBounds) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRelevantForLevelBounds) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRelevantForLevelBounds) & ~__PropertyMask_bRelevantForLevelBounds) | (value ? __PropertyMask_bRelevantForLevelBounds : 0));
		}
	}

	public unsafe bool bReplayRewindable
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReplayRewindable) & __PropertyMask_bReplayRewindable) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReplayRewindable) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReplayRewindable) & ~__PropertyMask_bReplayRewindable) | (value ? __PropertyMask_bReplayRewindable : 0));
		}
	}

	public unsafe bool bAllowTickBeforeBeginPlay
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowTickBeforeBeginPlay) & __PropertyMask_bAllowTickBeforeBeginPlay) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowTickBeforeBeginPlay) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowTickBeforeBeginPlay) & ~__PropertyMask_bAllowTickBeforeBeginPlay) | (value ? __PropertyMask_bAllowTickBeforeBeginPlay : 0));
		}
	}

	public unsafe bool bAutoDestroyWhenFinished
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoDestroyWhenFinished) & __PropertyMask_bAutoDestroyWhenFinished) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoDestroyWhenFinished) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoDestroyWhenFinished) & ~__PropertyMask_bAutoDestroyWhenFinished) | (value ? __PropertyMask_bAutoDestroyWhenFinished : 0));
		}
	}

	public unsafe bool bCanBeDamaged
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanBeDamaged) & __PropertyMask_bCanBeDamaged) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanBeDamaged) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanBeDamaged) & ~__PropertyMask_bCanBeDamaged) | (value ? __PropertyMask_bCanBeDamaged : 0));
		}
	}

	public unsafe bool bBlockInput
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBlockInput) & __PropertyMask_bBlockInput) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBlockInput) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBlockInput) & ~__PropertyMask_bBlockInput) | (value ? __PropertyMask_bBlockInput : 0));
		}
	}

	public unsafe bool bCollideWhenPlacing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCollideWhenPlacing) & __PropertyMask_bCollideWhenPlacing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCollideWhenPlacing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCollideWhenPlacing) & ~__PropertyMask_bCollideWhenPlacing) | (value ? __PropertyMask_bCollideWhenPlacing : 0));
		}
	}

	public unsafe bool bFindCameraComponentWhenViewTarget
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFindCameraComponentWhenViewTarget) & __PropertyMask_bFindCameraComponentWhenViewTarget) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFindCameraComponentWhenViewTarget) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFindCameraComponentWhenViewTarget) & ~__PropertyMask_bFindCameraComponentWhenViewTarget) | (value ? __PropertyMask_bFindCameraComponentWhenViewTarget : 0));
		}
	}

	public unsafe bool bGenerateOverlapEventsDuringLevelStreaming
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateOverlapEventsDuringLevelStreaming) & __PropertyMask_bGenerateOverlapEventsDuringLevelStreaming) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateOverlapEventsDuringLevelStreaming) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateOverlapEventsDuringLevelStreaming) & ~__PropertyMask_bGenerateOverlapEventsDuringLevelStreaming) | (value ? __PropertyMask_bGenerateOverlapEventsDuringLevelStreaming : 0));
		}
	}

	public unsafe bool bIgnoresOriginShifting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoresOriginShifting) & __PropertyMask_bIgnoresOriginShifting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoresOriginShifting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoresOriginShifting) & ~__PropertyMask_bIgnoresOriginShifting) | (value ? __PropertyMask_bIgnoresOriginShifting : 0));
		}
	}

	public unsafe bool bEnableAutoLODGeneration
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableAutoLODGeneration) & __PropertyMask_bEnableAutoLODGeneration) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableAutoLODGeneration) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableAutoLODGeneration) & ~__PropertyMask_bEnableAutoLODGeneration) | (value ? __PropertyMask_bEnableAutoLODGeneration : 0));
		}
	}

	public unsafe bool bIsEditorOnlyActor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsEditorOnlyActor) & __PropertyMask_bIsEditorOnlyActor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsEditorOnlyActor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsEditorOnlyActor) & ~__PropertyMask_bIsEditorOnlyActor) | (value ? __PropertyMask_bIsEditorOnlyActor : 0));
		}
	}

	public unsafe bool bPlatformMobile
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPlatformMobile) & __PropertyMask_bPlatformMobile) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPlatformMobile) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPlatformMobile) & ~__PropertyMask_bPlatformMobile) | (value ? __PropertyMask_bPlatformMobile : 0));
		}
	}

	public unsafe bool bPlatformDeskTop
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPlatformDeskTop) & __PropertyMask_bPlatformDeskTop) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPlatformDeskTop) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPlatformDeskTop) & ~__PropertyMask_bPlatformDeskTop) | (value ? __PropertyMask_bPlatformDeskTop : 0));
		}
	}

	public unsafe bool bPlatformMac
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPlatformMac) & __PropertyMask_bPlatformMac) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPlatformMac) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPlatformMac) & ~__PropertyMask_bPlatformMac) | (value ? __PropertyMask_bPlatformMac : 0));
		}
	}

	public unsafe bool bInvolveCook
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInvolveCook) & __PropertyMask_bInvolveCook) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInvolveCook) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInvolveCook) & ~__PropertyMask_bInvolveCook) | (value ? __PropertyMask_bInvolveCook : 0));
		}
	}

	public unsafe bool bActorSeamlessTraveled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bActorSeamlessTraveled) & __PropertyMask_bActorSeamlessTraveled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bActorSeamlessTraveled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bActorSeamlessTraveled) & ~__PropertyMask_bActorSeamlessTraveled) | (value ? __PropertyMask_bActorSeamlessTraveled : 0));
		}
	}

	public unsafe bool bIsPermanentActor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsPermanentActor) & __PropertyMask_bIsPermanentActor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsPermanentActor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsPermanentActor) & ~__PropertyMask_bIsPermanentActor) | (value ? __PropertyMask_bIsPermanentActor : 0));
		}
	}

	public unsafe bool bEnableBeginAndEndPlayDebugLog
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableBeginAndEndPlayDebugLog) & __PropertyMask_bEnableBeginAndEndPlayDebugLog) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableBeginAndEndPlayDebugLog) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableBeginAndEndPlayDebugLog) & ~__PropertyMask_bEnableBeginAndEndPlayDebugLog) | (value ? __PropertyMask_bEnableBeginAndEndPlayDebugLog : 0));
		}
	}

	public unsafe bool bKuroHiddenDebugLog
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bKuroHiddenDebugLog) & __PropertyMask_bKuroHiddenDebugLog) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bKuroHiddenDebugLog) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bKuroHiddenDebugLog) & ~__PropertyMask_bKuroHiddenDebugLog) | (value ? __PropertyMask_bKuroHiddenDebugLog : 0));
		}
	}

	public unsafe bool bSpawnInUIScene
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSpawnInUIScene) & __PropertyMask_bSpawnInUIScene) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSpawnInUIScene) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSpawnInUIScene) & ~__PropertyMask_bSpawnInUIScene) | (value ? __PropertyMask_bSpawnInUIScene : 0));
		}
	}

	public unsafe bool bReplicates
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReplicates) & __PropertyMask_bReplicates) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReplicates) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReplicates) & ~__PropertyMask_bReplicates) | (value ? __PropertyMask_bReplicates : 0));
		}
	}

	public unsafe bool bCanBeInCluster
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanBeInCluster) & __PropertyMask_bCanBeInCluster) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanBeInCluster) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanBeInCluster) & ~__PropertyMask_bCanBeInCluster) | (value ? __PropertyMask_bCanBeInCluster : 0));
		}
	}

	public unsafe bool bAllowReceiveTickEventOnDedicatedServer
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowReceiveTickEventOnDedicatedServer) & __PropertyMask_bAllowReceiveTickEventOnDedicatedServer) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowReceiveTickEventOnDedicatedServer) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowReceiveTickEventOnDedicatedServer) & ~__PropertyMask_bAllowReceiveTickEventOnDedicatedServer) | (value ? __PropertyMask_bAllowReceiveTickEventOnDedicatedServer : 0));
		}
	}

	public unsafe bool bActorEnableCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bActorEnableCollision) & __PropertyMask_bActorEnableCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bActorEnableCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bActorEnableCollision) & ~__PropertyMask_bActorEnableCollision) | (value ? __PropertyMask_bActorEnableCollision : 0));
		}
	}

	public unsafe bool bActorIsBeingDestroyed
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bActorIsBeingDestroyed) & __PropertyMask_bActorIsBeingDestroyed) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bActorIsBeingDestroyed) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bActorIsBeingDestroyed) & ~__PropertyMask_bActorIsBeingDestroyed) | (value ? __PropertyMask_bActorIsBeingDestroyed : 0));
		}
	}

	public unsafe float InitialLifeSpan
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InitialLifeSpan);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InitialLifeSpan) = value;
		}
	}

	public unsafe float CustomTimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CustomTimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CustomTimeDilation) = value;
		}
	}

	public unsafe AActor? Owner
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_Owner));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Owner), value);
		}
	}

	public unsafe FName NetDriverName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_NetDriverName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_NetDriverName) = value;
		}
	}

	public unsafe FName BlueprintTypeName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_BlueprintTypeName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_BlueprintTypeName) = value;
		}
	}

	public unsafe uint KuroEntityType
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_KuroEntityType);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_KuroEntityType) = value;
		}
	}

	public unsafe FName RuntimeGrid
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_RuntimeGrid);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_RuntimeGrid) = value;
		}
	}

	public unsafe ESpawnActorCollisionHandlingMethod SpawnCollisionHandlingMethod
	{
		get
		{
			return *(ESpawnActorCollisionHandlingMethod*)(NativePtr + __PropertyOffset_SpawnCollisionHandlingMethod);
		}
		set
		{
			*(ESpawnActorCollisionHandlingMethod*)(NativePtr + __PropertyOffset_SpawnCollisionHandlingMethod) = value;
		}
	}

	public unsafe int InputPriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_InputPriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_InputPriority) = value;
		}
	}

	public unsafe float NetCullDistanceSquared
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetCullDistanceSquared);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetCullDistanceSquared) = value;
		}
	}

	public unsafe int NetTag
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NetTag);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NetTag) = value;
		}
	}

	public unsafe float NetUpdateFrequency
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetUpdateFrequency);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetUpdateFrequency) = value;
		}
	}

	public unsafe float MinNetUpdateFrequency
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinNetUpdateFrequency);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinNetUpdateFrequency) = value;
		}
	}

	public unsafe float NetPriority
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NetPriority);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NetPriority) = value;
		}
	}

	public unsafe APawn? Instigator
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<APawn>((void**)(NativePtr + __PropertyOffset_Instigator));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Instigator), value);
		}
	}

	public TArray<AActor> Children
	{
		get
		{
			FastCheckIsValid();
			return _Children ?? (_Children = new TArray<AActor>(NativePtr + __PropertyOffset_Children, this));
		}
		set
		{
			Children.CopyAssign(value);
		}
	}

	public unsafe USceneComponent? RootComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_RootComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RootComponent), value);
		}
	}

	public TArray<FName> Layers
	{
		get
		{
			FastCheckIsValid();
			return _Layers ?? (_Layers = new TArray<FName>(NativePtr + __PropertyOffset_Layers, this));
		}
		set
		{
			Layers.CopyAssign(value);
		}
	}

	public unsafe TWeakObjectPtr<UChildActorComponent> ParentComponent
	{
		get
		{
			return *(TWeakObjectPtr<UChildActorComponent>*)(NativePtr + __PropertyOffset_ParentComponent);
		}
		set
		{
			*(TWeakObjectPtr<UChildActorComponent>*)(NativePtr + __PropertyOffset_ParentComponent) = value;
		}
	}

	public TArray<FName> Tags
	{
		get
		{
			FastCheckIsValid();
			return _Tags ?? (_Tags = new TArray<FName>(NativePtr + __PropertyOffset_Tags, this));
		}
		set
		{
			Tags.CopyAssign(value);
		}
	}

	public FActorBeginOverlapSignature OnActorBeginOverlap
	{
		get
		{
			FastCheckIsValid();
			return _OnActorBeginOverlap ?? (_OnActorBeginOverlap = new FActorBeginOverlapSignature(NativePtr + __PropertyOffset_OnActorBeginOverlap, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnActorBeginOverlap, value?.NativePtr ?? 0);
		}
	}

	public FActorEndOverlapSignature OnActorEndOverlap
	{
		get
		{
			FastCheckIsValid();
			return _OnActorEndOverlap ?? (_OnActorEndOverlap = new FActorEndOverlapSignature(NativePtr + __PropertyOffset_OnActorEndOverlap, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnActorEndOverlap, value?.NativePtr ?? 0);
		}
	}

	public FActorBeginCursorOverSignature OnBeginCursorOver
	{
		get
		{
			FastCheckIsValid();
			return _OnBeginCursorOver ?? (_OnBeginCursorOver = new FActorBeginCursorOverSignature(NativePtr + __PropertyOffset_OnBeginCursorOver, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnBeginCursorOver, value?.NativePtr ?? 0);
		}
	}

	public FActorEndCursorOverSignature OnEndCursorOver
	{
		get
		{
			FastCheckIsValid();
			return _OnEndCursorOver ?? (_OnEndCursorOver = new FActorEndCursorOverSignature(NativePtr + __PropertyOffset_OnEndCursorOver, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnEndCursorOver, value?.NativePtr ?? 0);
		}
	}

	public FActorOnClickedSignature OnClicked
	{
		get
		{
			FastCheckIsValid();
			return _OnClicked ?? (_OnClicked = new FActorOnClickedSignature(NativePtr + __PropertyOffset_OnClicked, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnClicked, value?.NativePtr ?? 0);
		}
	}

	public FActorOnReleasedSignature OnReleased
	{
		get
		{
			FastCheckIsValid();
			return _OnReleased ?? (_OnReleased = new FActorOnReleasedSignature(NativePtr + __PropertyOffset_OnReleased, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnReleased, value?.NativePtr ?? 0);
		}
	}

	public FActorOnInputTouchBeginSignature OnInputTouchBegin
	{
		get
		{
			FastCheckIsValid();
			return _OnInputTouchBegin ?? (_OnInputTouchBegin = new FActorOnInputTouchBeginSignature(NativePtr + __PropertyOffset_OnInputTouchBegin, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnInputTouchBegin, value?.NativePtr ?? 0);
		}
	}

	public FActorOnInputTouchEndSignature OnInputTouchEnd
	{
		get
		{
			FastCheckIsValid();
			return _OnInputTouchEnd ?? (_OnInputTouchEnd = new FActorOnInputTouchEndSignature(NativePtr + __PropertyOffset_OnInputTouchEnd, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnInputTouchEnd, value?.NativePtr ?? 0);
		}
	}

	public FActorBeginTouchOverSignature OnInputTouchEnter
	{
		get
		{
			FastCheckIsValid();
			return _OnInputTouchEnter ?? (_OnInputTouchEnter = new FActorBeginTouchOverSignature(NativePtr + __PropertyOffset_OnInputTouchEnter, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnInputTouchEnter, value?.NativePtr ?? 0);
		}
	}

	public FActorEndTouchOverSignature OnInputTouchLeave
	{
		get
		{
			FastCheckIsValid();
			return _OnInputTouchLeave ?? (_OnInputTouchLeave = new FActorEndTouchOverSignature(NativePtr + __PropertyOffset_OnInputTouchLeave, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnInputTouchLeave, value?.NativePtr ?? 0);
		}
	}

	public FActorHitSignature OnActorHit
	{
		get
		{
			FastCheckIsValid();
			return _OnActorHit ?? (_OnActorHit = new FActorHitSignature(NativePtr + __PropertyOffset_OnActorHit, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnActorHit, value?.NativePtr ?? 0);
		}
	}

	public FActorDestroyedSignature OnDestroyed
	{
		get
		{
			FastCheckIsValid();
			return _OnDestroyed ?? (_OnDestroyed = new FActorDestroyedSignature(NativePtr + __PropertyOffset_OnDestroyed, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnDestroyed, value?.NativePtr ?? 0);
		}
	}

	public FActorEndPlaySignature OnEndPlay
	{
		get
		{
			FastCheckIsValid();
			return _OnEndPlay ?? (_OnEndPlay = new FActorEndPlaySignature(NativePtr + __PropertyOffset_OnEndPlay, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnEndPlay, value?.NativePtr ?? 0);
		}
	}

	public TArray<UActorComponent> InstanceComponents
	{
		get
		{
			FastCheckIsValid();
			return _InstanceComponents ?? (_InstanceComponents = new TArray<UActorComponent>(NativePtr + __PropertyOffset_InstanceComponents, this));
		}
		set
		{
			InstanceComponents.CopyAssign(value);
		}
	}

	public TArray<UActorComponent> BlueprintCreatedComponents
	{
		get
		{
			FastCheckIsValid();
			return _BlueprintCreatedComponents ?? (_BlueprintCreatedComponents = new TArray<UActorComponent>(NativePtr + __PropertyOffset_BlueprintCreatedComponents, this));
		}
		set
		{
			BlueprintCreatedComponents.CopyAssign(value);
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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool WasRecentlyRenderedOnScreen(float Tolerance = 0.2f)
	{
		return __WasRecentlyRenderedOnScreen_Internal(NativePtr, Tolerance);
	}

	public bool WasRecentlyRendered(float Tolerance = 0.2f)
	{
		return __WasRecentlyRendered_Internal(NativePtr, Tolerance);
	}

	public bool WasRecentlyPassVisibilityTest(float Tolerance = 0.2f)
	{
		return __WasRecentlyPassVisibilityTest_Internal(NativePtr, Tolerance);
	}

	public virtual void UserConstructionScript()
	{
		__UserConstructionScript_Internal(NativePtr);
	}

	public void TearOff()
	{
		__TearOff_Internal(NativePtr);
	}

	public void SnapRootComponentTo(AActor? InParentActor, FName InSocketName)
	{
		__SnapRootComponentTo_Internal(NativePtr, InParentActor?.NativePtr ?? IntPtr.Zero, InSocketName);
	}

	public void SetTickGroup(ETickingGroup NewTickGroup)
	{
		__SetTickGroup_Internal(NativePtr, NewTickGroup);
	}

	public void SetTickableWhenPaused(bool bTickableWhenPaused)
	{
		__SetTickableWhenPaused_Internal(NativePtr, bTickableWhenPaused);
	}

	public void SetReplicates(bool bInReplicates)
	{
		__SetReplicates_Internal(NativePtr, bInReplicates);
	}

	public void SetReplicateMovement(bool bInReplicateMovement)
	{
		__SetReplicateMovement_Internal(NativePtr, bInReplicateMovement);
	}

	public void SetPrimitiveEntityType(uint type)
	{
		__SetPrimitiveEntityType_Internal(NativePtr, type);
	}

	public void SetPrimitiveBlueprintTypeName(FName Name)
	{
		__SetPrimitiveBlueprintTypeName_Internal(NativePtr, Name);
	}

	public void SetOwner(AActor? NewOwner)
	{
		__SetOwner_Internal(NativePtr, NewOwner?.NativePtr ?? IntPtr.Zero);
	}

	public void SetLifeSpan(float InLifespan)
	{
		__SetLifeSpan_Internal(NativePtr, InLifespan);
	}

	public void SetKuroOnlyTickOutside(bool OnlyTickOutside)
	{
		__SetKuroOnlyTickOutside_Internal(NativePtr, OnlyTickOutside);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetKuroNetMode(EKuroNetMode KNM);

	public void SetKuroFadeGroup(int Group)
	{
		__SetKuroFadeGroup_Internal(NativePtr, Group);
	}

	public void SetIsIgnoreUpdateOverlap(bool bShouldIgnoreUpdateOverlap)
	{
		__SetIsIgnoreUpdateOverlap_Internal(NativePtr, bShouldIgnoreUpdateOverlap);
	}

	public void SetForceHidden(bool bForce)
	{
		__SetForceHidden_Internal(NativePtr, bForce);
	}

	public void SetAutoDestroyWhenFinished(bool bVal)
	{
		__SetAutoDestroyWhenFinished_Internal(NativePtr, bVal);
	}

	public void SetActorViewableInRender(bool bNewViewable)
	{
		__SetActorViewableInRender_Internal(NativePtr, bNewViewable);
	}

	public void SetActorTickInterval(float TickInterval)
	{
		__SetActorTickInterval_Internal(NativePtr, TickInterval);
	}

	public void SetActorTickEnabled(bool bEnabled)
	{
		__SetActorTickEnabled_Internal(NativePtr, bEnabled);
	}

	public void SetActorScale3D(FVector NewScale3D)
	{
		__SetActorScale3D_Internal(NativePtr, NewScale3D);
	}

	public void SetActorRelativeScale3D(FVector NewRelativeScale)
	{
		__SetActorRelativeScale3D_Internal(NativePtr, NewRelativeScale);
	}

	public void SetActorHiddenInGame(bool bNewHidden)
	{
		__SetActorHiddenInGame_Internal(NativePtr, bNewHidden);
	}

	public void SetActorEnableCollision(bool bNewActorEnableCollision)
	{
		__SetActorEnableCollision_Internal(NativePtr, bNewActorEnableCollision);
	}

	public void RemoveTickPrerequisiteComponent(UActorComponent? PrerequisiteComponent)
	{
		__RemoveTickPrerequisiteComponent_Internal(NativePtr, PrerequisiteComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void RemoveTickPrerequisiteActor(AActor? PrerequisiteActor)
	{
		__RemoveTickPrerequisiteActor_Internal(NativePtr, PrerequisiteActor?.NativePtr ?? IntPtr.Zero);
	}

	public void RefreshKuroFadeGroup()
	{
		__RefreshKuroFadeGroup_Internal(NativePtr);
	}

	public virtual void ReceiveTick(float DeltaSeconds)
	{
		__ReceiveTick_Internal(NativePtr, DeltaSeconds);
	}

	public virtual void ReceiveHit(UPrimitiveComponent? MyComp, AActor? Other, UPrimitiveComponent? OtherComp, bool bSelfMoved, FVector HitLocation, FVector HitNormal, FVector NormalImpulse, in FHitResult? Hit)
	{
		__ReceiveHit_Internal(NativePtr, MyComp?.NativePtr ?? IntPtr.Zero, Other?.NativePtr ?? IntPtr.Zero, OtherComp?.NativePtr ?? IntPtr.Zero, bSelfMoved, HitLocation, HitNormal, NormalImpulse, (Hit ?? new FHitResult()).NativePtr);
	}

	public virtual void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		__ReceiveEndPlay_Internal(NativePtr, EndPlayReason);
	}

	public virtual void ReceiveDestroyed()
	{
		__ReceiveDestroyed_Internal(NativePtr);
	}

	public virtual void ReceiveBeginPlay()
	{
		__ReceiveBeginPlay_Internal(NativePtr);
	}

	public virtual void ReceiveActorOnReleased(FKey? ButtonReleased)
	{
		__ReceiveActorOnReleased_Internal(NativePtr, (ButtonReleased ?? new FKey()).NativePtr);
	}

	public virtual void ReceiveActorOnInputTouchLeave(ETouchIndex FingerIndex)
	{
		__ReceiveActorOnInputTouchLeave_Internal(NativePtr, FingerIndex);
	}

	public virtual void ReceiveActorOnInputTouchEnter(ETouchIndex FingerIndex)
	{
		__ReceiveActorOnInputTouchEnter_Internal(NativePtr, FingerIndex);
	}

	public virtual void ReceiveActorOnInputTouchEnd(ETouchIndex FingerIndex)
	{
		__ReceiveActorOnInputTouchEnd_Internal(NativePtr, FingerIndex);
	}

	public virtual void ReceiveActorOnInputTouchBegin(ETouchIndex FingerIndex)
	{
		__ReceiveActorOnInputTouchBegin_Internal(NativePtr, FingerIndex);
	}

	public virtual void ReceiveActorOnClicked(FKey? ButtonPressed)
	{
		__ReceiveActorOnClicked_Internal(NativePtr, (ButtonPressed ?? new FKey()).NativePtr);
	}

	public virtual void ReceiveActorEndOverlap(AActor? OtherActor)
	{
		__ReceiveActorEndOverlap_Internal(NativePtr, OtherActor?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveActorEndCursorOver()
	{
		__ReceiveActorEndCursorOver_Internal(NativePtr);
	}

	public virtual void ReceiveActorBeginOverlap(AActor? OtherActor)
	{
		__ReceiveActorBeginOverlap_Internal(NativePtr, OtherActor?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveActorBeginCursorOver()
	{
		__ReceiveActorBeginCursorOver_Internal(NativePtr);
	}

	public void PrestreamTextures(float Seconds, bool bEnableStreaming, int CinematicTextureGroups = 0)
	{
		__PrestreamTextures_Internal(NativePtr, Seconds, bEnableStreaming, CinematicTextureGroups);
	}

	public void OnRep_ReplicateMovement()
	{
		__OnRep_ReplicateMovement_Internal(NativePtr);
	}

	public void OnRep_ReplicatedMovement()
	{
		__OnRep_ReplicatedMovement_Internal(NativePtr);
	}

	public void OnRep_Owner()
	{
		__OnRep_Owner_Internal(NativePtr);
	}

	public void OnRep_Instigator()
	{
		__OnRep_Instigator_Internal(NativePtr);
	}

	public void OnRep_AttachmentReplication()
	{
		__OnRep_AttachmentReplication_Internal(NativePtr);
	}

	public void MakeNoise(float Loudness = 1f, APawn? NoiseInstigator = null, FVector NoiseLocation = default(FVector), float MaxRange = 0f, FName Tag = default(FName))
	{
		__MakeNoise_Internal(NativePtr, Loudness, NoiseInstigator?.NativePtr ?? IntPtr.Zero, NoiseLocation, MaxRange, Tag);
	}

	public UMaterialInstanceDynamic? MakeMIDForMaterial(UMaterialInterface? Parent)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(__MakeMIDForMaterial_Internal(NativePtr, Parent?.NativePtr ?? IntPtr.Zero));
	}

	public void KuroTickActorOutside(float DeltaSeconds)
	{
		__KuroTickActorOutside_Internal(NativePtr, DeltaSeconds);
	}

	public void Kuro_SetRole(EKuroNetRole InRole)
	{
		__Kuro_SetRole_Internal(NativePtr, InRole);
	}

	public void Kuro_OnRep_ReplicatedMovement()
	{
		__Kuro_OnRep_ReplicatedMovement_Internal(NativePtr);
	}

	public TEnumAsByte<EKuroNetRole> Kuro_GetLocalRole()
	{
		return __Kuro_GetLocalRole_Internal(NativePtr);
	}

	public bool K2_TeleportTo(FVector DestLocation, FRotator DestRotation)
	{
		return __K2_TeleportTo_Internal(NativePtr, DestLocation, DestRotation);
	}

	public void K2_SetDeferedConcurrentUpdateTransform(bool bEnable)
	{
		__K2_SetDeferedConcurrentUpdateTransform_Internal(NativePtr, bEnable);
	}

	public unsafe bool K2_SetActorTransformForce(in FTransform NewTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = NewTransform;
		return __K2_SetActorTransformForce_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public unsafe bool K2_SetActorTransform(in FTransform NewTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = NewTransform;
		return __K2_SetActorTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public bool K2_SetActorRotation(FRotator NewRotation, bool bTeleportPhysics)
	{
		return __K2_SetActorRotation_Internal(NativePtr, NewRotation, bTeleportPhysics);
	}

	public unsafe void K2_SetActorRelativeTransform(in FTransform NewRelativeTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = NewRelativeTransform;
		__K2_SetActorRelativeTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_SetActorRelativeRotation(FRotator NewRelativeRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_SetActorRelativeRotation_Internal(NativePtr, NewRelativeRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_SetActorRelativeLocation(FVector NewRelativeLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_SetActorRelativeLocation_Internal(NativePtr, NewRelativeLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public bool K2_SetActorLocationAndRotation(FVector NewLocation, FRotator NewRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		return __K2_SetActorLocationAndRotation_Internal(NativePtr, NewLocation, NewRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public bool K2_SetActorLocation(FVector NewLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		return __K2_SetActorLocation_Internal(NativePtr, NewLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public virtual void K2_OnReset()
	{
		__K2_OnReset_Internal(NativePtr);
	}

	public virtual void K2_OnEndViewTarget(APlayerController? PC)
	{
		__K2_OnEndViewTarget_Internal(NativePtr, PC?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void K2_OnBecomeViewTarget(APlayerController? PC)
	{
		__K2_OnBecomeViewTarget_Internal(NativePtr, PC?.NativePtr ?? IntPtr.Zero);
	}

	public bool K2_KuroTeleportTo(FVector DestLocation, FRotator DestRotation)
	{
		return __K2_KuroTeleportTo_Internal(NativePtr, DestLocation, DestRotation);
	}

	public bool K2_KuroSetActorRotation(FRotator NewRotation, bool bSweep, bool bTeleportPhysics, bool bIgnoreOverlap = false)
	{
		return __K2_KuroSetActorRotation_Internal(NativePtr, NewRotation, bSweep, bTeleportPhysics, bIgnoreOverlap);
	}

	public USceneComponent? K2_GetRootComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(__K2_GetRootComponent_Internal(NativePtr));
	}

	public TArray<UActorComponent> K2_GetComponentsByClass(TSubclassOf<UActorComponent> ComponentClass)
	{
		return new TArray<UActorComponent>(__K2_GetComponentsByClass_Internal(NativePtr, ComponentClass._NativePtr), null);
	}

	public FRotator K2_GetActorRotation()
	{
		return __K2_GetActorRotation_Internal(NativePtr);
	}

	public FQuat K2_GetActorQuaternion()
	{
		return __K2_GetActorQuaternion_Internal(NativePtr);
	}

	public FVector K2_GetActorLocation()
	{
		return __K2_GetActorLocation_Internal(NativePtr);
	}

	public void K2_DetachFromActor(EDetachmentRule LocationRule = EDetachmentRule.KeepRelative, EDetachmentRule RotationRule = EDetachmentRule.KeepRelative, EDetachmentRule ScaleRule = EDetachmentRule.KeepRelative)
	{
		__K2_DetachFromActor_Internal(NativePtr, LocationRule, RotationRule, ScaleRule);
	}

	public void K2_DestroyComponent(UActorComponent? Component)
	{
		__K2_DestroyComponent_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero);
	}

	public void K2_DestroyActor()
	{
		__K2_DestroyActor_Internal(NativePtr);
	}

	public void K2_AttachToComponent(USceneComponent? Parent, FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies, bool bCalcWorldOrigin = true)
	{
		__K2_AttachToComponent_Internal(NativePtr, Parent?.NativePtr ?? IntPtr.Zero, SocketName, LocationRule, RotationRule, ScaleRule, bWeldSimulatedBodies, bCalcWorldOrigin);
	}

	public void K2_AttachToActor(AActor? ParentActor, FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies, bool bCalcWorldOrigin = true)
	{
		__K2_AttachToActor_Internal(NativePtr, ParentActor?.NativePtr ?? IntPtr.Zero, SocketName, LocationRule, RotationRule, ScaleRule, bWeldSimulatedBodies, bCalcWorldOrigin);
	}

	public void K2_AttachRootComponentToActor(AActor? InParentActor, FName InSocketName = default(FName), EAttachLocation AttachLocationType = EAttachLocation.KeepRelativeOffset, bool bWeldSimulatedBodies = true)
	{
		__K2_AttachRootComponentToActor_Internal(NativePtr, InParentActor?.NativePtr ?? IntPtr.Zero, InSocketName, AttachLocationType, bWeldSimulatedBodies);
	}

	public void K2_AttachRootComponentTo(USceneComponent? InParent, FName InSocketName = default(FName), EAttachLocation AttachLocationType = EAttachLocation.KeepRelativeOffset, bool bWeldSimulatedBodies = true)
	{
		__K2_AttachRootComponentTo_Internal(NativePtr, InParent?.NativePtr ?? IntPtr.Zero, InSocketName, AttachLocationType, bWeldSimulatedBodies);
	}

	public unsafe void K2_AddActorWorldTransformKeepScale(in FTransform DeltaTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = DeltaTransform;
		__K2_AddActorWorldTransformKeepScale_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public unsafe void K2_AddActorWorldTransform(in FTransform DeltaTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = DeltaTransform;
		__K2_AddActorWorldTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_AddActorWorldRotation(FRotator DeltaRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_AddActorWorldRotation_Internal(NativePtr, DeltaRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_AddActorWorldOffset(FVector DeltaLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_AddActorWorldOffset_Internal(NativePtr, DeltaLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public unsafe void K2_AddActorLocalTransform(in FTransform NewTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = NewTransform;
		__K2_AddActorLocalTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_AddActorLocalRotation(FRotator DeltaRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_AddActorLocalRotation_Internal(NativePtr, DeltaRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void K2_AddActorLocalOffset(FVector DeltaLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__K2_AddActorLocalOffset_Internal(NativePtr, DeltaLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public bool IsUEOrignal()
	{
		return __IsUEOrignal_Internal(NativePtr);
	}

	public bool IsOverlappingActor(AActor? Other)
	{
		return __IsOverlappingActor_Internal(NativePtr, Other?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsIgnoreUpdateOverlap()
	{
		return __IsIgnoreUpdateOverlap_Internal(NativePtr);
	}

	public bool IsChildActor()
	{
		return __IsChildActor_Internal(NativePtr);
	}

	public bool IsAutonomousProxy()
	{
		return __IsAutonomousProxy_Internal(NativePtr);
	}

	public bool IsActorTickEnabled()
	{
		return __IsActorTickEnabled_Internal(NativePtr);
	}

	public bool IsActorBeingDestroyed()
	{
		return __IsActorBeingDestroyed_Internal(NativePtr);
	}

	public void IgnoreActorWhenMoving(AActor? Actor, bool bShouldIgnore, bool bBoth)
	{
		__IgnoreActorWhenMoving_Internal(NativePtr, Actor?.NativePtr ?? IntPtr.Zero, bShouldIgnore, bBoth);
	}

	public bool HasKuroFadeGroupOverride()
	{
		return __HasKuroFadeGroupOverride_Internal(NativePtr);
	}

	public bool HasAuthority()
	{
		return __HasAuthority_Internal(NativePtr);
	}

	public float GetVerticalDistanceTo(AActor? OtherActor)
	{
		return __GetVerticalDistanceTo_Internal(NativePtr, OtherActor?.NativePtr ?? IntPtr.Zero);
	}

	public FVector GetVelocity()
	{
		return __GetVelocity_Internal(NativePtr);
	}

	public FTransform GetTransformWithUpdate()
	{
		return __GetTransformWithUpdate_Internal(NativePtr);
	}

	public FTransform GetTransform()
	{
		return __GetTransform_Internal(NativePtr);
	}

	public bool GetTickableWhenPaused()
	{
		return __GetTickableWhenPaused_Internal(NativePtr);
	}

	public float GetSquaredHorizontalDistanceTo(AActor? OtherActor)
	{
		return __GetSquaredHorizontalDistanceTo_Internal(NativePtr, OtherActor?.NativePtr ?? IntPtr.Zero);
	}

	public float GetSquaredDistanceTo(AActor? OtherActor)
	{
		return __GetSquaredDistanceTo_Internal(NativePtr, OtherActor?.NativePtr ?? IntPtr.Zero);
	}

	public uint GetPrimitiveEntityType()
	{
		return __GetPrimitiveEntityType_Internal(NativePtr);
	}

	public FName GetPrimitiveBlueprintTypeName()
	{
		return __GetPrimitiveBlueprintTypeName_Internal(NativePtr);
	}

	public UChildActorComponent? GetParentComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UChildActorComponent>(__GetParentComponent_Internal(NativePtr));
	}

	public AActor? GetParentActor()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetParentActor_Internal(NativePtr));
	}

	public AActor? GetOwner()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetOwner_Internal(NativePtr));
	}

	public void GetOverlappingComponents(ref TArray<UPrimitiveComponent>? OverlappingComponents)
	{
		__GetOverlappingComponents_Internal(NativePtr, (OverlappingComponents ?? new TArray<UPrimitiveComponent>()).NativePtr);
	}

	public void GetOverlappingActors(ref TArray<AActor>? OverlappingActors, TSubclassOf<AActor> ClassFilter = default(TSubclassOf<AActor>))
	{
		__GetOverlappingActors_Internal(NativePtr, (OverlappingActors ?? new TArray<AActor>()).NativePtr, ClassFilter._NativePtr);
	}

	public float GetLifeSpan()
	{
		return __GetLifeSpan_Internal(NativePtr);
	}

	public FTransform GetLevelTransform()
	{
		return __GetLevelTransform_Internal(NativePtr);
	}

	public ULevel? GetLevel()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevel>(__GetLevel_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern TEnumAsByte<EKuroNetMode> GetKuroNetMode();

	public int GetKuroFadeGroup()
	{
		return __GetKuroFadeGroup_Internal(NativePtr);
	}

	public FTransform GetInverseTransform()
	{
		return __GetInverseTransform_Internal(NativePtr);
	}

	public AController? GetInstigatorController()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AController>(__GetInstigatorController_Internal(NativePtr));
	}

	public APawn? GetInstigator()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__GetInstigator_Internal(NativePtr));
	}

	public FVector GetInputVectorAxisValue(FKey? InputAxisKey)
	{
		return __GetInputVectorAxisValue_Internal(NativePtr, (InputAxisKey ?? new FKey()).NativePtr);
	}

	public float GetInputAxisValue(FName InputAxisName)
	{
		return __GetInputAxisValue_Internal(NativePtr, InputAxisName);
	}

	public float GetInputAxisKeyValue(FKey? InputAxisKey)
	{
		return __GetInputAxisKeyValue_Internal(NativePtr, (InputAxisKey ?? new FKey()).NativePtr);
	}

	public float GetHorizontalDotProductTo(AActor? OtherActor)
	{
		return __GetHorizontalDotProductTo_Internal(NativePtr, OtherActor?.NativePtr ?? IntPtr.Zero);
	}

	public float GetHorizontalDistanceTo(AActor? OtherActor)
	{
		return __GetHorizontalDistanceTo_Internal(NativePtr, OtherActor?.NativePtr ?? IntPtr.Zero);
	}

	public float GetGameTimeSinceCreation()
	{
		return __GetGameTimeSinceCreation_Internal(NativePtr);
	}

	public float GetDotProductTo(AActor? OtherActor)
	{
		return __GetDotProductTo_Internal(NativePtr, OtherActor?.NativePtr ?? IntPtr.Zero);
	}

	public float GetDistanceTo(AActor? OtherActor)
	{
		return __GetDistanceTo_Internal(NativePtr, OtherActor?.NativePtr ?? IntPtr.Zero);
	}

	public TArray<UActorComponent> GetComponentsByTag(TSubclassOf<UActorComponent> ComponentClass, FName Tag)
	{
		return new TArray<UActorComponent>(__GetComponentsByTag_Internal(NativePtr, ComponentClass._NativePtr, Tag), null);
	}

	public TArray<UActorComponent> GetComponentsByInterface(UClassStackOnlyPtr Interface)
	{
		return new TArray<UActorComponent>(__GetComponentsByInterface_Internal(NativePtr, Interface._NativePtr), null);
	}

	public UActorComponent? GetComponentByClass(TSubclassOf<UActorComponent> ComponentClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(__GetComponentByClass_Internal(NativePtr, ComponentClass._NativePtr));
	}

	public AActor? GetAttachRootParentActor()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetAttachRootParentActor_Internal(NativePtr));
	}

	public FName GetAttachParentSocketName()
	{
		return __GetAttachParentSocketName_Internal(NativePtr);
	}

	public AActor? GetAttachParentActor()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetAttachParentActor_Internal(NativePtr));
	}

	public void GetAttachedActors(ref TArray<AActor>? OutActors, bool bResetArray = true)
	{
		__GetAttachedActors_Internal(NativePtr, (OutActors ?? new TArray<AActor>()).NativePtr, bResetArray);
	}

	public void GetAttachedActorDescendants(ref TArray<AActor>? OutActors, bool bResetArray = true)
	{
		__GetAttachedActorDescendants_Internal(NativePtr, (OutActors ?? new TArray<AActor>()).NativePtr, bResetArray);
	}

	public void GetAllChildActors(ref TArray<AActor>? ChildActors, bool bIncludeDescendants = true)
	{
		__GetAllChildActors_Internal(NativePtr, (ChildActors ?? new TArray<AActor>()).NativePtr, bIncludeDescendants);
	}

	public FVector GetActorUpVector()
	{
		return __GetActorUpVector_Internal(NativePtr);
	}

	public float GetActorTimeDilation()
	{
		return __GetActorTimeDilation_Internal(NativePtr);
	}

	public float GetActorTickInterval()
	{
		return __GetActorTickInterval_Internal(NativePtr);
	}

	public FVector GetActorScale3D()
	{
		return __GetActorScale3D_Internal(NativePtr);
	}

	public FVector GetActorRightVector()
	{
		return __GetActorRightVector_Internal(NativePtr);
	}

	public FVector GetActorRelativeScale3D()
	{
		return __GetActorRelativeScale3D_Internal(NativePtr);
	}

	public FVector GetActorForwardVector()
	{
		return __GetActorForwardVector_Internal(NativePtr);
	}

	public unsafe void GetActorEyesViewPoint(ref FVector OutLocation, ref FRotator OutRotation, int CameraIndex = 0)
	{
		fixed (FVector* ptr = &OutLocation)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &OutRotation)
			{
				void* ptr4 = ptr3;
				__GetActorEyesViewPoint_Internal(NativePtr, ref OutLocation, ref OutRotation, CameraIndex);
			}
		}
	}

	public bool GetActorEnableCollision()
	{
		return __GetActorEnableCollision_Internal(NativePtr);
	}

	public unsafe void GetActorBounds(bool bOnlyCollidingComponents, ref FVector Origin, ref FVector BoxExtent, bool bIncludeFromChildActors = false)
	{
		fixed (FVector* ptr = &Origin)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &BoxExtent)
			{
				void* ptr4 = ptr3;
				__GetActorBounds_Internal(NativePtr, bOnlyCollidingComponents, ref Origin, ref BoxExtent, bIncludeFromChildActors);
			}
		}
	}

	public void ForceNetUpdate()
	{
		__ForceNetUpdate_Internal(NativePtr);
	}

	public void FlushNetDormancy()
	{
		__FlushNetDormancy_Internal(NativePtr);
	}

	public unsafe void FinishAddComponent(UActorComponent? Component, bool bManualAttachment, in FTransform RelativeTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = RelativeTransform;
		__FinishAddComponent_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero, bManualAttachment, in reference);
	}

	public void EnableInput(APlayerController? PlayerController)
	{
		__EnableInput_Internal(NativePtr, PlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public void DisableInput(APlayerController? PlayerController)
	{
		__DisableInput_Internal(NativePtr, PlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public void DetachRootComponentFromParent(bool bMaintainWorldPosition = true)
	{
		__DetachRootComponentFromParent_Internal(NativePtr, bMaintainWorldPosition);
	}

	public void D_SetActorScale3D(FVectorDouble NewScale3D)
	{
		__D_SetActorScale3D_Internal(NativePtr, NewScale3D);
	}

	public bool D_K2_TeleportTo(FVectorDouble DestLocation, FRotator DestRotation)
	{
		return __D_K2_TeleportTo_Internal(NativePtr, DestLocation, DestRotation);
	}

	public unsafe bool D_K2_SetActorTransformForce(in FTransformDouble NewTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = NewTransform;
		return __D_K2_SetActorTransformForce_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public unsafe bool D_K2_SetActorTransform(in FTransformDouble NewTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = NewTransform;
		return __D_K2_SetActorTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public unsafe void D_K2_SetActorRelativeTransform(in FTransformDouble NewRelativeTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = NewRelativeTransform;
		__D_K2_SetActorRelativeTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void D_K2_SetActorRelativeLocation(FVectorDouble NewRelativeLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__D_K2_SetActorRelativeLocation_Internal(NativePtr, NewRelativeLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public bool D_K2_SetActorLocationAndRotation(FVectorDouble NewLocation, FRotator NewRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		return __D_K2_SetActorLocationAndRotation_Internal(NativePtr, NewLocation, NewRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public bool D_K2_SetActorLocation(FVectorDouble NewLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		return __D_K2_SetActorLocation_Internal(NativePtr, NewLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public bool D_K2_KuroTeleportTo(FVectorDouble DestLocation, FRotator DestRotation)
	{
		return __D_K2_KuroTeleportTo_Internal(NativePtr, DestLocation, DestRotation);
	}

	public FVectorDouble D_K2_GetActorLocation()
	{
		return __D_K2_GetActorLocation_Internal(NativePtr);
	}

	public unsafe void D_K2_AddActorWorldTransform(in FTransformDouble DeltaTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = DeltaTransform;
		__D_K2_AddActorWorldTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void D_K2_AddActorWorldOffset(FVectorDouble DeltaLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__D_K2_AddActorWorldOffset_Internal(NativePtr, DeltaLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public unsafe void D_K2_AddActorLocalTransform(in FTransformDouble NewTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = NewTransform;
		__D_K2_AddActorLocalTransform_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public void D_K2_AddActorLocalOffset(FVectorDouble DeltaLocation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport)
	{
		__D_K2_AddActorLocalOffset_Internal(NativePtr, DeltaLocation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport);
	}

	public FVectorDouble D_GetVelocity()
	{
		return __D_GetVelocity_Internal(NativePtr);
	}

	public FTransformDouble D_GetTransformWithUpdate()
	{
		return __D_GetTransformWithUpdate_Internal(NativePtr);
	}

	public FTransformDouble D_GetTransform()
	{
		return __D_GetTransform_Internal(NativePtr);
	}

	public FTransformDouble D_GetInverseTransform()
	{
		return __D_GetInverseTransform_Internal(NativePtr);
	}

	public double D_GetGameTimeSinceCreation()
	{
		return __D_GetGameTimeSinceCreation_Internal(NativePtr);
	}

	public double D_GetDistanceTo(AActor? OtherActor)
	{
		return __D_GetDistanceTo_Internal(NativePtr, OtherActor?.NativePtr ?? IntPtr.Zero);
	}

	public FVectorDouble D_GetActorUpVector()
	{
		return __D_GetActorUpVector_Internal(NativePtr);
	}

	public FVectorDouble D_GetActorScale3D()
	{
		return __D_GetActorScale3D_Internal(NativePtr);
	}

	public FVectorDouble D_GetActorRightVector()
	{
		return __D_GetActorRightVector_Internal(NativePtr);
	}

	public FVectorDouble D_GetActorForwardVector()
	{
		return __D_GetActorForwardVector_Internal(NativePtr);
	}

	public unsafe void D_GetActorBounds(bool bOnlyCollidingComponents, ref FVectorDouble Origin, ref FVector BoxExtent, bool bIncludeFromChildActors = false)
	{
		fixed (FVectorDouble* ptr = &Origin)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &BoxExtent)
			{
				void* ptr4 = ptr3;
				__D_GetActorBounds_Internal(NativePtr, bOnlyCollidingComponents, ref Origin, ref BoxExtent, bIncludeFromChildActors);
			}
		}
	}

	public unsafe UActorComponent? D_AddComponentByClass(TSubclassOf<UActorComponent> Class, bool bManualAttachment, in FTransformDouble RelativeTransform, bool bDeferredFinish, FName ComponentName = default(FName))
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = RelativeTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(__D_AddComponentByClass_Internal(NativePtr, Class._NativePtr, bManualAttachment, in reference, bDeferredFinish, ComponentName));
	}

	public void ClearMoveIgnoreActors(bool bClearBoth)
	{
		__ClearMoveIgnoreActors_Internal(NativePtr, bClearBoth);
	}

	public void ClearKuroFadeGroupOverride()
	{
		__ClearKuroFadeGroupOverride_Internal(NativePtr);
	}

	public void AddTickPrerequisiteComponent(UActorComponent? PrerequisiteComponent)
	{
		__AddTickPrerequisiteComponent_Internal(NativePtr, PrerequisiteComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void AddTickPrerequisiteActor(AActor? PrerequisiteActor)
	{
		__AddTickPrerequisiteActor_Internal(NativePtr, PrerequisiteActor?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe UActorComponent? AddComponentByClass(TSubclassOf<UActorComponent> Class, bool bManualAttachment, in FTransform RelativeTransform, bool bDeferredFinish, FName ComponentName = default(FName))
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = RelativeTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(__AddComponentByClass_Internal(NativePtr, Class._NativePtr, bManualAttachment, in reference, bDeferredFinish, ComponentName));
	}

	public unsafe UActorComponent? AddComponent(FName TemplateName, bool bManualAttachment, in FTransform RelativeTransform, UObject? ComponentTemplateContext, bool bDeferredFinish = false)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = RelativeTransform;
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(__AddComponent_Internal(NativePtr, TemplateName, bManualAttachment, in reference, ComponentTemplateContext?.NativePtr ?? IntPtr.Zero, bDeferredFinish));
	}

	public bool ActorHasTag(FName Tag)
	{
		return __ActorHasTag_Internal(NativePtr, Tag);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __WasRecentlyRenderedOnScreen_Internal(nint @this, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __WasRecentlyRendered_Internal(nint @this, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __WasRecentlyPassVisibilityTest_Internal(nint @this, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UserConstructionScript_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TearOff_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SnapRootComponentTo_Internal(nint @this, nint InParentActor, FName InSocketName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickGroup_Internal(nint @this, TEnumAsByte<ETickingGroup> NewTickGroup);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickableWhenPaused_Internal(nint @this, bool bTickableWhenPaused);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetReplicates_Internal(nint @this, bool bInReplicates);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetReplicateMovement_Internal(nint @this, bool bInReplicateMovement);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPrimitiveEntityType_Internal(nint @this, uint type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPrimitiveBlueprintTypeName_Internal(nint @this, FName Name);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOwner_Internal(nint @this, nint NewOwner);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLifeSpan_Internal(nint @this, float InLifespan);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroOnlyTickOutside_Internal(nint @this, bool OnlyTickOutside);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroFadeGroup_Internal(nint @this, int Group);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsIgnoreUpdateOverlap_Internal(nint @this, bool bShouldIgnoreUpdateOverlap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceHidden_Internal(nint @this, bool bForce);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAutoDestroyWhenFinished_Internal(nint @this, bool bVal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActorViewableInRender_Internal(nint @this, bool bNewViewable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActorTickInterval_Internal(nint @this, float TickInterval);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActorTickEnabled_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActorScale3D_Internal(nint @this, FVector NewScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActorRelativeScale3D_Internal(nint @this, FVector NewRelativeScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActorHiddenInGame_Internal(nint @this, bool bNewHidden);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActorEnableCollision_Internal(nint @this, bool bNewActorEnableCollision);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveTickPrerequisiteComponent_Internal(nint @this, nint PrerequisiteComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveTickPrerequisiteActor_Internal(nint @this, nint PrerequisiteActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshKuroFadeGroup_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveTick_Internal(nint @this, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveHit_Internal(nint @this, nint MyComp, nint Other, nint OtherComp, bool bSelfMoved, FVector HitLocation, FVector HitNormal, FVector NormalImpulse, nint Hit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveEndPlay_Internal(nint @this, TEnumAsByte<EEndPlayReason> EndPlayReason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveDestroyed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveBeginPlay_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActorOnReleased_Internal(nint @this, nint ButtonReleased);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActorOnInputTouchLeave_Internal(nint @this, TEnumAsByte<ETouchIndex> FingerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActorOnInputTouchEnter_Internal(nint @this, TEnumAsByte<ETouchIndex> FingerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActorOnInputTouchEnd_Internal(nint @this, TEnumAsByte<ETouchIndex> FingerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActorOnInputTouchBegin_Internal(nint @this, TEnumAsByte<ETouchIndex> FingerIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActorOnClicked_Internal(nint @this, nint ButtonPressed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActorEndOverlap_Internal(nint @this, nint OtherActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActorEndCursorOver_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActorBeginOverlap_Internal(nint @this, nint OtherActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveActorBeginCursorOver_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PrestreamTextures_Internal(nint @this, float Seconds, bool bEnableStreaming, int CinematicTextureGroups);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ReplicateMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ReplicatedMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_Owner_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_Instigator_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_AttachmentReplication_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MakeNoise_Internal(nint @this, float Loudness, nint NoiseInstigator, FVector NoiseLocation, float MaxRange, FName Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeMIDForMaterial_Internal(nint @this, nint Parent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroTickActorOutside_Internal(nint @this, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Kuro_SetRole_Internal(nint @this, TEnumAsByte<EKuroNetRole> InRole);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Kuro_OnRep_ReplicatedMovement_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<EKuroNetRole> __Kuro_GetLocalRole_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_TeleportTo_Internal(nint @this, FVector DestLocation, FRotator DestRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetDeferedConcurrentUpdateTransform_Internal(nint @this, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_SetActorTransformForce_Internal(nint @this, in FTransform NewTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_SetActorTransform_Internal(nint @this, in FTransform NewTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_SetActorRotation_Internal(nint @this, FRotator NewRotation, bool bTeleportPhysics);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetActorRelativeTransform_Internal(nint @this, in FTransform NewRelativeTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetActorRelativeRotation_Internal(nint @this, FRotator NewRelativeRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetActorRelativeLocation_Internal(nint @this, FVector NewRelativeLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_SetActorLocationAndRotation_Internal(nint @this, FVector NewLocation, FRotator NewRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_SetActorLocation_Internal(nint @this, FVector NewLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnReset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnEndViewTarget_Internal(nint @this, nint PC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_OnBecomeViewTarget_Internal(nint @this, nint PC);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_KuroTeleportTo_Internal(nint @this, FVector DestLocation, FRotator DestRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_KuroSetActorRotation_Internal(nint @this, FRotator NewRotation, bool bSweep, bool bTeleportPhysics, bool bIgnoreOverlap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __K2_GetRootComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __K2_GetComponentsByClass_Internal(nint @this, nint ComponentClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __K2_GetActorRotation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __K2_GetActorQuaternion_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __K2_GetActorLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_DetachFromActor_Internal(nint @this, EDetachmentRule LocationRule, EDetachmentRule RotationRule, EDetachmentRule ScaleRule);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_DestroyComponent_Internal(nint @this, nint Component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_DestroyActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AttachToComponent_Internal(nint @this, nint Parent, FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies, bool bCalcWorldOrigin);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AttachToActor_Internal(nint @this, nint ParentActor, FName SocketName, EAttachmentRule LocationRule, EAttachmentRule RotationRule, EAttachmentRule ScaleRule, bool bWeldSimulatedBodies, bool bCalcWorldOrigin);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AttachRootComponentToActor_Internal(nint @this, nint InParentActor, FName InSocketName, TEnumAsByte<EAttachLocation> AttachLocationType, bool bWeldSimulatedBodies);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AttachRootComponentTo_Internal(nint @this, nint InParent, FName InSocketName, TEnumAsByte<EAttachLocation> AttachLocationType, bool bWeldSimulatedBodies);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddActorWorldTransformKeepScale_Internal(nint @this, in FTransform DeltaTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddActorWorldTransform_Internal(nint @this, in FTransform DeltaTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddActorWorldRotation_Internal(nint @this, FRotator DeltaRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddActorWorldOffset_Internal(nint @this, FVector DeltaLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddActorLocalTransform_Internal(nint @this, in FTransform NewTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddActorLocalRotation_Internal(nint @this, FRotator DeltaRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_AddActorLocalOffset_Internal(nint @this, FVector DeltaLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsUEOrignal_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsOverlappingActor_Internal(nint @this, nint Other);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsIgnoreUpdateOverlap_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsChildActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAutonomousProxy_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsActorTickEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsActorBeingDestroyed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __IgnoreActorWhenMoving_Internal(nint @this, nint Actor, bool bShouldIgnore, bool bBoth);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasKuroFadeGroupOverride_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasAuthority_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetVerticalDistanceTo_Internal(nint @this, nint OtherActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetVelocity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetTransformWithUpdate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetTickableWhenPaused_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSquaredHorizontalDistanceTo_Internal(nint @this, nint OtherActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSquaredDistanceTo_Internal(nint @this, nint OtherActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern uint __GetPrimitiveEntityType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetPrimitiveBlueprintTypeName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetParentComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetParentActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOwner_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetOverlappingComponents_Internal(nint @this, nint OverlappingComponents);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetOverlappingActors_Internal(nint @this, nint OverlappingActors, nint ClassFilter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetLifeSpan_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetLevelTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetKuroFadeGroup_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetInverseTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstigatorController_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstigator_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetInputVectorAxisValue_Internal(nint @this, nint InputAxisKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInputAxisValue_Internal(nint @this, FName InputAxisName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInputAxisKeyValue_Internal(nint @this, nint InputAxisKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetHorizontalDotProductTo_Internal(nint @this, nint OtherActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetHorizontalDistanceTo_Internal(nint @this, nint OtherActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGameTimeSinceCreation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDotProductTo_Internal(nint @this, nint OtherActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDistanceTo_Internal(nint @this, nint OtherActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetComponentsByTag_Internal(nint @this, nint ComponentClass, FName Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetComponentsByInterface_Internal(nint @this, nint Interface);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetComponentByClass_Internal(nint @this, nint ComponentClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAttachRootParentActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetAttachParentSocketName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAttachParentActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAttachedActors_Internal(nint @this, nint OutActors, bool bResetArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAttachedActorDescendants_Internal(nint @this, nint OutActors, bool bResetArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllChildActors_Internal(nint @this, nint ChildActors, bool bIncludeDescendants);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetActorUpVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetActorTimeDilation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetActorTickInterval_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetActorScale3D_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetActorRightVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetActorRelativeScale3D_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetActorForwardVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActorEyesViewPoint_Internal(nint @this, ref FVector OutLocation, ref FRotator OutRotation, int CameraIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetActorEnableCollision_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetActorBounds_Internal(nint @this, bool bOnlyCollidingComponents, ref FVector Origin, ref FVector BoxExtent, bool bIncludeFromChildActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceNetUpdate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FlushNetDormancy_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FinishAddComponent_Internal(nint @this, nint Component, bool bManualAttachment, in FTransform RelativeTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableInput_Internal(nint @this, nint PlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DisableInput_Internal(nint @this, nint PlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DetachRootComponentFromParent_Internal(nint @this, bool bMaintainWorldPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetActorScale3D_Internal(nint @this, FVectorDouble NewScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_K2_TeleportTo_Internal(nint @this, FVectorDouble DestLocation, FRotator DestRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_K2_SetActorTransformForce_Internal(nint @this, in FTransformDouble NewTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_K2_SetActorTransform_Internal(nint @this, in FTransformDouble NewTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_SetActorRelativeTransform_Internal(nint @this, in FTransformDouble NewRelativeTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_SetActorRelativeLocation_Internal(nint @this, FVectorDouble NewRelativeLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_K2_SetActorLocationAndRotation_Internal(nint @this, FVectorDouble NewLocation, FRotator NewRotation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_K2_SetActorLocation_Internal(nint @this, FVectorDouble NewLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_K2_KuroTeleportTo_Internal(nint @this, FVectorDouble DestLocation, FRotator DestRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_K2_GetActorLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_AddActorWorldTransform_Internal(nint @this, in FTransformDouble DeltaTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_AddActorWorldOffset_Internal(nint @this, FVectorDouble DeltaLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_AddActorLocalTransform_Internal(nint @this, in FTransformDouble NewTransform, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_K2_AddActorLocalOffset_Internal(nint @this, FVectorDouble DeltaLocation, bool bSweep, nint SweepHitResult, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetVelocity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetTransformWithUpdate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetInverseTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double __D_GetGameTimeSinceCreation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double __D_GetDistanceTo_Internal(nint @this, nint OtherActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetActorUpVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetActorScale3D_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetActorRightVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetActorForwardVector_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_GetActorBounds_Internal(nint @this, bool bOnlyCollidingComponents, ref FVectorDouble Origin, ref FVector BoxExtent, bool bIncludeFromChildActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_AddComponentByClass_Internal(nint @this, nint Class, bool bManualAttachment, in FTransformDouble RelativeTransform, bool bDeferredFinish, FName ComponentName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearMoveIgnoreActors_Internal(nint @this, bool bClearBoth);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearKuroFadeGroupOverride_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTickPrerequisiteComponent_Internal(nint @this, nint PrerequisiteComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTickPrerequisiteActor_Internal(nint @this, nint PrerequisiteActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddComponentByClass_Internal(nint @this, nint Class, bool bManualAttachment, in FTransform RelativeTransform, bool bDeferredFinish, FName ComponentName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddComponent_Internal(nint @this, FName TemplateName, bool bManualAttachment, in FTransform RelativeTransform, nint ComponentTemplateContext, bool bDeferredFinish);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ActorHasTag_Internal(nint @this, FName Tag);

	static AActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Actor");
	}

	protected AActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
