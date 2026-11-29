#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.SMInstance")]
[UnrealStructLayout(1552, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1552)]
public class USMInstance : UObject, IUnrealUObject, IUnrealObject, ISMInstanceInterface, IUnrealNativeInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __Update_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __Tick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __TakeTransitionChain_FunctionParams
	{
		[FieldOffset(0)]
		public byte InTransitionChain;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SwitchActiveStateByQualifiedName_FunctionParams
	{
		[FieldOffset(0)]
		public FString InFullPath;

		[FieldOffset(16)]
		public bool bDeactivateOtherStates;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SwitchActiveState_FunctionParams
	{
		[FieldOffset(0)]
		public nint NewStateInstance;

		[FieldOffset(8)]
		public bool bDeactivateOtherStates;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __StartWithNewContext_FunctionParams
	{
		[FieldOffset(0)]
		public nint Context;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetTickOnManualUpdate_FunctionParams
	{
		[FieldOffset(0)]
		public bool Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetTickInterval_FunctionParams
	{
		[FieldOffset(0)]
		public float Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetTickBeforeBeginPlay_FunctionParams
	{
		[FieldOffset(0)]
		public bool Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetStopOnEndState_FunctionParams
	{
		[FieldOffset(0)]
		public bool Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetStateMachineClass_FunctionParams
	{
		[FieldOffset(0)]
		public TSubclassOf<USMStateMachineInstance> NewStateMachineClass;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetStateHistoryMaxCount_FunctionParams
	{
		[FieldOffset(0)]
		public int NewSize;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SetGuidRedirectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte InGuidMap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetContext_FunctionParams
	{
		[FieldOffset(0)]
		public nint Context;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetCanTickWhenPaused_FunctionParams
	{
		[FieldOffset(0)]
		public bool Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetCanEverTick_FunctionParams
	{
		[FieldOffset(0)]
		public bool Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetAutoManageTime_FunctionParams
	{
		[FieldOffset(0)]
		public bool Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __RunUpdateAsReference_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __OnStateMachineUpdate_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnStateMachineInitialStateLoaded_FunctionParams
	{
		[FieldOffset(0)]
		public FGuid StateGuid;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __LoadFromState_FunctionParams
	{
		[FieldOffset(0)]
		public FGuid FromGuid;

		[FieldOffset(16)]
		public bool bAllParents;

		[FieldOffset(17)]
		public bool bNotify;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __LoadFromMultipleStates_FunctionParams
	{
		[FieldOffset(0)]
		public byte FromGuids;

		[FieldOffset(16)]
		public bool bNotify;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsTickableWhenPaused_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsTickable_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsInitialized_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsInEndState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsActive_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __Internal_Update_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __Internal_EventCleanup_FunctionParams
	{
		[FieldOffset(0)]
		public FGuid PathGuid;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __Internal_EvaluateAndTakeTransitionChainByGuid_FunctionParams
	{
		[FieldOffset(0)]
		public FGuid PathGuid;

		[FieldOffset(16)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __Initialize_FunctionParams
	{
		[FieldOffset(0)]
		public nint Context;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __HasStarted_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetTransitionInstanceByGuid_FunctionParams
	{
		[FieldOffset(0)]
		public FGuid Guid;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetTickInterval_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetStopOnEndState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetStateMachineClass_FunctionParams
	{
		[FieldOffset(0)]
		public TSubclassOf<USMStateMachineInstance> __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetStateInstanceByQualifiedName_FunctionParams
	{
		[FieldOffset(0)]
		public FString InFullPath;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetStateInstanceByGuid_FunctionParams
	{
		[FieldOffset(0)]
		public FGuid Guid;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetStateHistoryMaxCount_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetSingleActiveStateInstance_FunctionParams
	{
		[FieldOffset(0)]
		public bool bCheckNested;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __GetSingleActiveStateGuid_FunctionParams
	{
		[FieldOffset(0)]
		public bool bCheckNested;

		[FieldOffset(4)]
		public FGuid __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetRootStateMachineNodeInstance_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetRootStateMachineInstance_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetReferenceOwner_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetReferencedInstanceByGuid_FunctionParams
	{
		[FieldOffset(0)]
		public FGuid Guid;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetPrimaryReferenceOwner_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetNodeInstanceByGuid_FunctionParams
	{
		[FieldOffset(0)]
		public FGuid Guid;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetNestedActiveStateName_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetNestedActiveStateGuid_FunctionParams
	{
		[FieldOffset(0)]
		public FGuid __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetMasterReferenceOwner_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __GetGuidRedirectMap_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetContext_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllTransitionInstances_FunctionParams
	{
		[FieldOffset(0)]
		public byte TransitionInstances;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllStateInstances_FunctionParams
	{
		[FieldOffset(0)]
		public byte StateInstances;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllRootNodeInstance_FunctionParams
	{
		[FieldOffset(0)]
		public byte Nodes;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetAllReferencedInstances_FunctionParams
	{
		[FieldOffset(0)]
		public bool bIncludeChildren;

		[FieldOffset(8)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllCurrentStateGuids_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllActiveStateInstances_FunctionParams
	{
		[FieldOffset(0)]
		public byte ActiveStateInstances;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllActiveStateGuids_FunctionParams
	{
		[FieldOffset(0)]
		public byte ActiveGuids;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetActiveStateName_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetActiveStateInstance_FunctionParams
	{
		[FieldOffset(0)]
		public bool bCheckNested;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetActiveStateGuid_FunctionParams
	{
		[FieldOffset(0)]
		public FGuid __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __EvaluateAndTakeTransitionChain_FunctionParams
	{
		[FieldOffset(0)]
		public nint InFirstTransitionInstance;

		[FieldOffset(8)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __EvaluateAndFindTransitionChain_FunctionParams
	{
		[FieldOffset(0)]
		public nint InFirstTransitionInstance;

		[FieldOffset(8)]
		public byte OutTransitionChain;

		[FieldOffset(24)]
		public nint OutDestinationState;

		[FieldOffset(32)]
		public bool bRequirePreviousStateActive;

		[FieldOffset(33)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __CanTickOnManualUpdate_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __CanEverTick_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __CanAutoManageTime_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __AreInitialStatesSetFromLoad_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	internal static int __InterfaceOffset_ISMInstanceInterface;

	public new const string __ObjectPath = "/Script/SMSystem.SMInstance";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RootStateMachineGuid;

	internal static int __PropertyOffset_AllRootNodeInstances;

	private TArray<USMStateMachineInstance>? _AllRootNodeInstances;

	internal static int __PropertyOffset_OnPreStateMachineInitializedEvent;

	private FOnStateMachineInitializedSignature? _OnPreStateMachineInitializedEvent;

	internal static int __PropertyOffset_OnStateMachineInitializedEvent;

	private FOnStateMachineInitializedSignature? _OnStateMachineInitializedEvent;

	internal static int __PropertyOffset_OnStateMachineStartedEvent;

	private FOnStateMachineStartedSignature? _OnStateMachineStartedEvent;

	internal static int __PropertyOffset_OnStateMachineUpdatedEvent;

	private FOnStateMachineUpdatedSignature? _OnStateMachineUpdatedEvent;

	internal static int __PropertyOffset_OnStateMachineStoppedEvent;

	private FOnStateMachineStoppedSignature? _OnStateMachineStoppedEvent;

	internal static int __PropertyOffset_R_StateMachineContext;

	internal static int __PropertyOffset_ReferenceOwner;

	internal static int __PropertyOffset_StateMachineClass;

	internal static int __PropertyOffset_bAutoManageTime;

	internal static byte __PropertyMask_bAutoManageTime;

	internal static int __PropertyOffset_bStopOnEndState;

	internal static byte __PropertyMask_bStopOnEndState;

	internal static int __PropertyOffset_bCanEverTick;

	internal static byte __PropertyMask_bCanEverTick;

	internal static int __PropertyOffset_bCanTickWhenPaused;

	internal static byte __PropertyMask_bCanTickWhenPaused;

	internal static int __PropertyOffset_bTickRegistered;

	internal static byte __PropertyMask_bTickRegistered;

	internal static int __PropertyOffset_bTickBeforeInitialize;

	internal static byte __PropertyMask_bTickBeforeInitialize;

	internal static int __PropertyOffset_bTickBeforeBeginPlay;

	internal static byte __PropertyMask_bTickBeforeBeginPlay;

	internal static int __PropertyOffset_TickInterval;

	internal static int __PropertyOffset_StateHistoryMaxCount;

	internal static int __PropertyOffset_bEnableLogging;

	internal static byte __PropertyMask_bEnableLogging;

	internal static int __PropertyOffset_bLogStateChange;

	internal static byte __PropertyMask_bLogStateChange;

	internal static int __PropertyOffset_bLogTransitionTaken;

	internal static byte __PropertyMask_bLogTransitionTaken;

	internal static int __PropertyOffset_bCanReplicateAsReference;

	internal static byte __PropertyMask_bCanReplicateAsReference;

	internal static int __PropertyOffset_PathGuidRedirectMap;

	private TMap<FGuid, FGuid>? _PathGuidRedirectMap;

	internal static int __PropertyOffset_ReferenceTemplates;

	private TArray<UObject>? _ReferenceTemplates;

	private static nint __Update_NativeFunctionPtr;

	private static nint __Tick_NativeFunctionPtr;

	private static nint __TakeTransitionChain_NativeFunctionPtr;

	private static nint __SwitchActiveStateByQualifiedName_NativeFunctionPtr;

	private static nint __SwitchActiveState_NativeFunctionPtr;

	private static nint __Stop_NativeFunctionPtr;

	private static nint __StartWithNewContext_NativeFunctionPtr;

	private static nint __Start_NativeFunctionPtr;

	private static nint __Shutdown_NativeFunctionPtr;

	private static nint __SetTickOnManualUpdate_NativeFunctionPtr;

	private static nint __SetTickInterval_NativeFunctionPtr;

	private static nint __SetTickBeforeBeginPlay_NativeFunctionPtr;

	private static nint __SetStopOnEndState_NativeFunctionPtr;

	private static nint __SetStateMachineClass_NativeFunctionPtr;

	private static nint __SetStateHistoryMaxCount_NativeFunctionPtr;

	private static nint __SetGuidRedirectMap_NativeFunctionPtr;

	private static nint __SetContext_NativeFunctionPtr;

	private static nint __SetCanTickWhenPaused_NativeFunctionPtr;

	private static nint __SetCanEverTick_NativeFunctionPtr;

	private static nint __SetAutoManageTime_NativeFunctionPtr;

	private static nint __RunUpdateAsReference_NativeFunctionPtr;

	private static nint __Restart_NativeFunctionPtr;

	private static nint __ReplicatedStop_NativeFunctionPtr;

	private static nint __ReplicatedStart_NativeFunctionPtr;

	private static nint __ReplicatedRestart_NativeFunctionPtr;

	private static nint __REP_OnReplicatedReferencesLoaded_NativeFunctionPtr;

	private static nint __PreloadAllNodeInstances_NativeFunctionPtr;

	private static nint __OnStateMachineUpdate_NativeFunctionPtr;

	private static nint __OnStateMachineStop_NativeFunctionPtr;

	private static nint __OnStateMachineStart_NativeFunctionPtr;

	private static nint __OnStateMachineInitialStateLoaded_NativeFunctionPtr;

	private static nint __OnStateMachineInitialized_NativeFunctionPtr;

	private static nint __OnPreStateMachineInitialized_NativeFunctionPtr;

	private static nint __OnPostCompile_NativeFunctionPtr;

	private static nint __LoadFromState_NativeFunctionPtr;

	private static nint __LoadFromMultipleStates_NativeFunctionPtr;

	private static nint __IsTickableWhenPaused_NativeFunctionPtr;

	private static nint __IsTickable_NativeFunctionPtr;

	private static nint __IsInitialized_NativeFunctionPtr;

	private static nint __IsInEndState_NativeFunctionPtr;

	private static nint __IsActive_NativeFunctionPtr;

	private static nint __Internal_Update_NativeFunctionPtr;

	private static nint __Internal_EventUpdate_NativeFunctionPtr;

	private static nint __Internal_EventCleanup_NativeFunctionPtr;

	private static nint __Internal_EvaluateAndTakeTransitionChainByGuid_NativeFunctionPtr;

	private static nint __Initialize_NativeFunctionPtr;

	private static nint __HasStarted_NativeFunctionPtr;

	private static nint __GetTransitionInstanceByGuid_NativeFunctionPtr;

	private static nint __GetTickInterval_NativeFunctionPtr;

	private static nint __GetStopOnEndState_NativeFunctionPtr;

	private static nint __GetStateMachineClass_NativeFunctionPtr;

	private static nint __GetStateInstanceByQualifiedName_NativeFunctionPtr;

	private static nint __GetStateInstanceByGuid_NativeFunctionPtr;

	private static nint __GetStateHistoryMaxCount_NativeFunctionPtr;

	private static nint __GetSingleActiveStateInstance_NativeFunctionPtr;

	private static nint __GetSingleActiveStateGuid_NativeFunctionPtr;

	private static nint __GetRootStateMachineNodeInstance_NativeFunctionPtr;

	private static nint __GetRootStateMachineInstance_NativeFunctionPtr;

	private static nint __GetReferenceOwner_NativeFunctionPtr;

	private static nint __GetReferencedInstanceByGuid_NativeFunctionPtr;

	private static nint __GetPrimaryReferenceOwner_NativeFunctionPtr;

	private static nint __GetNodeInstanceByGuid_NativeFunctionPtr;

	private static nint __GetNestedActiveStateName_NativeFunctionPtr;

	private static nint __GetNestedActiveStateGuid_NativeFunctionPtr;

	private static nint __GetMasterReferenceOwner_NativeFunctionPtr;

	private static nint __GetGuidRedirectMap_NativeFunctionPtr;

	private static nint __GetContext_NativeFunctionPtr;

	private static nint __GetAllTransitionInstances_NativeFunctionPtr;

	private static nint __GetAllStateInstances_NativeFunctionPtr;

	private static nint __GetAllRootNodeInstance_NativeFunctionPtr;

	private static nint __GetAllReferencedInstances_NativeFunctionPtr;

	private static nint __GetAllCurrentStateGuids_NativeFunctionPtr;

	private static nint __GetAllActiveStateInstances_NativeFunctionPtr;

	private static nint __GetAllActiveStateGuids_NativeFunctionPtr;

	private static nint __GetActiveStateName_NativeFunctionPtr;

	private static nint __GetActiveStateInstance_NativeFunctionPtr;

	private static nint __GetActiveStateGuid_NativeFunctionPtr;

	private static nint __EvaluateTransitions_NativeFunctionPtr;

	private static nint __EvaluateAndTakeTransitionChain_NativeFunctionPtr;

	private static nint __EvaluateAndFindTransitionChain_NativeFunctionPtr;

	private static nint __ClearStateHistory_NativeFunctionPtr;

	private static nint __ClearLoadedStates_NativeFunctionPtr;

	private static nint __CanTickOnManualUpdate_NativeFunctionPtr;

	private static nint __CanEverTick_NativeFunctionPtr;

	private static nint __CanAutoManageTime_NativeFunctionPtr;

	private static nint __AreInitialStatesSetFromLoad_NativeFunctionPtr;

	public unsafe FGuid RootStateMachineGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_RootStateMachineGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_RootStateMachineGuid) = value;
		}
	}

	public TArray<USMStateMachineInstance> AllRootNodeInstances
	{
		get
		{
			FastCheckIsValid();
			return _AllRootNodeInstances ?? (_AllRootNodeInstances = new TArray<USMStateMachineInstance>(NativePtr + __PropertyOffset_AllRootNodeInstances, this));
		}
		set
		{
			AllRootNodeInstances.CopyAssign(value);
		}
	}

	public FOnStateMachineInitializedSignature OnPreStateMachineInitializedEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnPreStateMachineInitializedEvent ?? (_OnPreStateMachineInitializedEvent = new FOnStateMachineInitializedSignature(NativePtr + __PropertyOffset_OnPreStateMachineInitializedEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPreStateMachineInitializedEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnStateMachineInitializedSignature OnStateMachineInitializedEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnStateMachineInitializedEvent ?? (_OnStateMachineInitializedEvent = new FOnStateMachineInitializedSignature(NativePtr + __PropertyOffset_OnStateMachineInitializedEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStateMachineInitializedEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnStateMachineStartedSignature OnStateMachineStartedEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnStateMachineStartedEvent ?? (_OnStateMachineStartedEvent = new FOnStateMachineStartedSignature(NativePtr + __PropertyOffset_OnStateMachineStartedEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStateMachineStartedEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnStateMachineUpdatedSignature OnStateMachineUpdatedEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnStateMachineUpdatedEvent ?? (_OnStateMachineUpdatedEvent = new FOnStateMachineUpdatedSignature(NativePtr + __PropertyOffset_OnStateMachineUpdatedEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStateMachineUpdatedEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnStateMachineStoppedSignature OnStateMachineStoppedEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnStateMachineStoppedEvent ?? (_OnStateMachineStoppedEvent = new FOnStateMachineStoppedSignature(NativePtr + __PropertyOffset_OnStateMachineStoppedEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStateMachineStoppedEvent, value?.NativePtr ?? 0);
		}
	}

	public unsafe UObject? R_StateMachineContext
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_R_StateMachineContext));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_R_StateMachineContext), value);
		}
	}

	public unsafe USMInstance? ReferenceOwner
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USMInstance>((void**)(NativePtr + __PropertyOffset_ReferenceOwner));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ReferenceOwner), value);
		}
	}

	public unsafe TSubclassOf<USMStateMachineInstance> StateMachineClass
	{
		get
		{
			return *(TSubclassOf<USMStateMachineInstance>*)(NativePtr + __PropertyOffset_StateMachineClass);
		}
		set
		{
			*(TSubclassOf<USMStateMachineInstance>*)(NativePtr + __PropertyOffset_StateMachineClass) = value;
		}
	}

	public unsafe bool bAutoManageTime
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoManageTime) & __PropertyMask_bAutoManageTime) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoManageTime) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoManageTime) & ~__PropertyMask_bAutoManageTime) | (value ? __PropertyMask_bAutoManageTime : 0));
		}
	}

	public unsafe bool bStopOnEndState
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStopOnEndState) & __PropertyMask_bStopOnEndState) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStopOnEndState) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStopOnEndState) & ~__PropertyMask_bStopOnEndState) | (value ? __PropertyMask_bStopOnEndState : 0));
		}
	}

	public unsafe bool bCanEverTick
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanEverTick) & __PropertyMask_bCanEverTick) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanEverTick) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanEverTick) & ~__PropertyMask_bCanEverTick) | (value ? __PropertyMask_bCanEverTick : 0));
		}
	}

	public unsafe bool bCanTickWhenPaused
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanTickWhenPaused) & __PropertyMask_bCanTickWhenPaused) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanTickWhenPaused) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanTickWhenPaused) & ~__PropertyMask_bCanTickWhenPaused) | (value ? __PropertyMask_bCanTickWhenPaused : 0));
		}
	}

	public unsafe bool bTickRegistered
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTickRegistered) & __PropertyMask_bTickRegistered) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTickRegistered) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTickRegistered) & ~__PropertyMask_bTickRegistered) | (value ? __PropertyMask_bTickRegistered : 0));
		}
	}

	public unsafe bool bTickBeforeInitialize
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTickBeforeInitialize) & __PropertyMask_bTickBeforeInitialize) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTickBeforeInitialize) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTickBeforeInitialize) & ~__PropertyMask_bTickBeforeInitialize) | (value ? __PropertyMask_bTickBeforeInitialize : 0));
		}
	}

	public unsafe bool bTickBeforeBeginPlay
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTickBeforeBeginPlay) & __PropertyMask_bTickBeforeBeginPlay) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTickBeforeBeginPlay) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTickBeforeBeginPlay) & ~__PropertyMask_bTickBeforeBeginPlay) | (value ? __PropertyMask_bTickBeforeBeginPlay : 0));
		}
	}

	public unsafe float TickInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TickInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TickInterval) = value;
		}
	}

	public unsafe int StateHistoryMaxCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StateHistoryMaxCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StateHistoryMaxCount) = value;
		}
	}

	public unsafe bool bEnableLogging
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableLogging) & __PropertyMask_bEnableLogging) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableLogging) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableLogging) & ~__PropertyMask_bEnableLogging) | (value ? __PropertyMask_bEnableLogging : 0));
		}
	}

	public unsafe bool bLogStateChange
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLogStateChange) & __PropertyMask_bLogStateChange) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLogStateChange) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLogStateChange) & ~__PropertyMask_bLogStateChange) | (value ? __PropertyMask_bLogStateChange : 0));
		}
	}

	public unsafe bool bLogTransitionTaken
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLogTransitionTaken) & __PropertyMask_bLogTransitionTaken) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLogTransitionTaken) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLogTransitionTaken) & ~__PropertyMask_bLogTransitionTaken) | (value ? __PropertyMask_bLogTransitionTaken : 0));
		}
	}

	public unsafe bool bCanReplicateAsReference
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanReplicateAsReference) & __PropertyMask_bCanReplicateAsReference) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanReplicateAsReference) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanReplicateAsReference) & ~__PropertyMask_bCanReplicateAsReference) | (value ? __PropertyMask_bCanReplicateAsReference : 0));
		}
	}

	public TMap<FGuid, FGuid> PathGuidRedirectMap
	{
		get
		{
			FastCheckIsValid();
			return _PathGuidRedirectMap ?? (_PathGuidRedirectMap = new TMap<FGuid, FGuid>(NativePtr + __PropertyOffset_PathGuidRedirectMap, this));
		}
		set
		{
			PathGuidRedirectMap.CopyAssign(value);
		}
	}

	public TArray<UObject> ReferenceTemplates
	{
		get
		{
			FastCheckIsValid();
			return _ReferenceTemplates ?? (_ReferenceTemplates = new TArray<UObject>(NativePtr + __PropertyOffset_ReferenceTemplates, this));
		}
		set
		{
			ReferenceTemplates.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	int ISMInstanceInterface.InterfaceOffset()
	{
		return __InterfaceOffset_ISMInstanceInterface;
	}

	public USMInstance()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USMInstance(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void Update(float DeltaSeconds = 0f)
	{
		__Update_FunctionParams* ptr = (__Update_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Update_NativeFunctionPtr, ptr);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Update_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Tick(float DeltaTime)
	{
		__Tick_FunctionParams* ptr = (__Tick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Tick_NativeFunctionPtr, ptr);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __Tick_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void Tick_Implementation(float DeltaTime)
	{
		__Tick_FunctionParams* ptr = (__Tick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Tick_NativeFunctionPtr, ptr);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Tick_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool TakeTransitionChain(in TArray<USMTransitionInstance>? InTransitionChain)
	{
		__TakeTransitionChain_FunctionParams* ptr = (__TakeTransitionChain_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TakeTransitionChain_NativeFunctionPtr, ptr);
		TArray<USMTransitionInstance>? obj = InTransitionChain;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InTransitionChain));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __TakeTransitionChain_NativeFunctionPtr, ptr);
		InTransitionChain?.MoveAssign((nint)(&ptr->InTransitionChain));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__TakeTransitionChain_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe void SwitchActiveStateByQualifiedName(string InFullPath, bool bDeactivateOtherStates = true)
	{
		__SwitchActiveStateByQualifiedName_FunctionParams* ptr = (__SwitchActiveStateByQualifiedName_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SwitchActiveStateByQualifiedName_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->InFullPath, InFullPath);
		ptr->bDeactivateOtherStates = bDeactivateOtherStates;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SwitchActiveStateByQualifiedName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__SwitchActiveStateByQualifiedName_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SwitchActiveState(USMStateInstance_Base? NewStateInstance, bool bDeactivateOtherStates = true)
	{
		__SwitchActiveState_FunctionParams* ptr = (__SwitchActiveState_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SwitchActiveState_NativeFunctionPtr, ptr);
		ptr->NewStateInstance = NewStateInstance?.NativePtr ?? IntPtr.Zero;
		ptr->bDeactivateOtherStates = bDeactivateOtherStates;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SwitchActiveState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void Stop()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __Stop_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void StartWithNewContext(UObject? Context)
	{
		__StartWithNewContext_FunctionParams* ptr = (__StartWithNewContext_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartWithNewContext_NativeFunctionPtr, ptr);
		ptr->Context = Context?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __StartWithNewContext_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void Start()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __Start_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void Shutdown()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __Shutdown_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void SetTickOnManualUpdate(bool Value)
	{
		__SetTickOnManualUpdate_FunctionParams* ptr = (__SetTickOnManualUpdate_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTickOnManualUpdate_NativeFunctionPtr, ptr);
		ptr->Value = Value;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetTickOnManualUpdate_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetTickInterval(float Value)
	{
		__SetTickInterval_FunctionParams* ptr = (__SetTickInterval_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTickInterval_NativeFunctionPtr, ptr);
		ptr->Value = Value;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetTickInterval_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetTickBeforeBeginPlay(bool Value)
	{
		__SetTickBeforeBeginPlay_FunctionParams* ptr = (__SetTickBeforeBeginPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTickBeforeBeginPlay_NativeFunctionPtr, ptr);
		ptr->Value = Value;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetTickBeforeBeginPlay_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetStopOnEndState(bool Value)
	{
		__SetStopOnEndState_FunctionParams* ptr = (__SetStopOnEndState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetStopOnEndState_NativeFunctionPtr, ptr);
		ptr->Value = Value;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetStopOnEndState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetStateMachineClass(TSubclassOf<USMStateMachineInstance> NewStateMachineClass)
	{
		__SetStateMachineClass_FunctionParams* ptr = (__SetStateMachineClass_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetStateMachineClass_NativeFunctionPtr, ptr);
		ptr->NewStateMachineClass = NewStateMachineClass;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetStateMachineClass_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetStateHistoryMaxCount(int NewSize)
	{
		__SetStateHistoryMaxCount_FunctionParams* ptr = (__SetStateHistoryMaxCount_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetStateHistoryMaxCount_NativeFunctionPtr, ptr);
		ptr->NewSize = NewSize;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetStateHistoryMaxCount_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetGuidRedirectMap(in TMap<FGuid, FGuid>? InGuidMap)
	{
		__SetGuidRedirectMap_FunctionParams* ptr = (__SetGuidRedirectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetGuidRedirectMap_NativeFunctionPtr, ptr);
		TMap<FGuid, FGuid>? obj = InGuidMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InGuidMap));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetGuidRedirectMap_NativeFunctionPtr, ptr);
		InGuidMap?.MoveAssign((nint)(&ptr->InGuidMap));
		UnrealReflectionUtils.DestroyStruct(__SetGuidRedirectMap_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetContext(UObject? Context)
	{
		__SetContext_FunctionParams* ptr = (__SetContext_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetContext_NativeFunctionPtr, ptr);
		ptr->Context = Context?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetContext_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetCanTickWhenPaused(bool Value)
	{
		__SetCanTickWhenPaused_FunctionParams* ptr = (__SetCanTickWhenPaused_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCanTickWhenPaused_NativeFunctionPtr, ptr);
		ptr->Value = Value;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetCanTickWhenPaused_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetCanEverTick(bool Value)
	{
		__SetCanEverTick_FunctionParams* ptr = (__SetCanEverTick_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCanEverTick_NativeFunctionPtr, ptr);
		ptr->Value = Value;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetCanEverTick_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetAutoManageTime(bool Value)
	{
		__SetAutoManageTime_FunctionParams* ptr = (__SetAutoManageTime_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetAutoManageTime_NativeFunctionPtr, ptr);
		ptr->Value = Value;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetAutoManageTime_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void RunUpdateAsReference(float DeltaSeconds)
	{
		__RunUpdateAsReference_FunctionParams* ptr = (__RunUpdateAsReference_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__RunUpdateAsReference_NativeFunctionPtr, ptr);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(NativePtr, __RunUpdateAsReference_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void Restart()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __Restart_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void ReplicatedStop()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ReplicatedStop_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void ReplicatedStart()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ReplicatedStart_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void ReplicatedRestart()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ReplicatedRestart_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void REP_OnReplicatedReferencesLoaded()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __REP_OnReplicatedReferencesLoaded_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void PreloadAllNodeInstances()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __PreloadAllNodeInstances_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnStateMachineUpdate(float DeltaSeconds)
	{
		__OnStateMachineUpdate_FunctionParams* ptr = (__OnStateMachineUpdate_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OnStateMachineUpdate_NativeFunctionPtr, ptr);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __OnStateMachineUpdate_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnStateMachineUpdate_Implementation(float DeltaSeconds)
	{
		__OnStateMachineUpdate_FunctionParams* ptr = (__OnStateMachineUpdate_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OnStateMachineUpdate_NativeFunctionPtr, ptr);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnStateMachineUpdate_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnStateMachineStop()
	{
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __OnStateMachineStop_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnStateMachineStop_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnStateMachineStop_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnStateMachineStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __OnStateMachineStart_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnStateMachineStart_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnStateMachineStart_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnStateMachineInitialStateLoaded(in FGuid StateGuid)
	{
		__OnStateMachineInitialStateLoaded_FunctionParams* ptr = (__OnStateMachineInitialStateLoaded_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OnStateMachineInitialStateLoaded_NativeFunctionPtr, ptr);
		ptr->StateGuid = StateGuid;
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __OnStateMachineInitialStateLoaded_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnStateMachineInitialStateLoaded_Implementation(in FGuid StateGuid)
	{
		__OnStateMachineInitialStateLoaded_FunctionParams* ptr = (__OnStateMachineInitialStateLoaded_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__OnStateMachineInitialStateLoaded_NativeFunctionPtr, ptr);
		ptr->StateGuid = StateGuid;
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnStateMachineInitialStateLoaded_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnStateMachineInitialized()
	{
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __OnStateMachineInitialized_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnStateMachineInitialized_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnStateMachineInitialized_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnPreStateMachineInitialized()
	{
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __OnPreStateMachineInitialized_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnPreStateMachineInitialized_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnPreStateMachineInitialized_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnPostCompile()
	{
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __OnPostCompile_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnPostCompile_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnPostCompile_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void LoadFromState(in FGuid FromGuid, bool bAllParents = true, bool bNotify = true)
	{
		__LoadFromState_FunctionParams* ptr = (__LoadFromState_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__LoadFromState_NativeFunctionPtr, ptr);
		ptr->FromGuid = FromGuid;
		ptr->bAllParents = bAllParents;
		ptr->bNotify = bNotify;
		UnrealReflectionUtils.CallUFunction(NativePtr, __LoadFromState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void LoadFromMultipleStates(in TArray<FGuid>? FromGuids, bool bNotify = true)
	{
		__LoadFromMultipleStates_FunctionParams* ptr = (__LoadFromMultipleStates_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__LoadFromMultipleStates_NativeFunctionPtr, ptr);
		TArray<FGuid>? obj = FromGuids;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->FromGuids));
		}
		ptr->bNotify = bNotify;
		UnrealReflectionUtils.CallUFunction(NativePtr, __LoadFromMultipleStates_NativeFunctionPtr, ptr);
		FromGuids?.MoveAssign((nint)(&ptr->FromGuids));
		UnrealReflectionUtils.DestroyStruct(__LoadFromMultipleStates_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool IsTickableWhenPaused()
	{
		__IsTickableWhenPaused_FunctionParams* ptr = (__IsTickableWhenPaused_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsTickableWhenPaused_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsTickableWhenPaused_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool IsTickable()
	{
		__IsTickable_FunctionParams* ptr = (__IsTickable_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsTickable_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsTickable_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool IsInitialized()
	{
		__IsInitialized_FunctionParams* ptr = (__IsInitialized_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsInitialized_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsInitialized_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool IsInEndState()
	{
		__IsInEndState_FunctionParams* ptr = (__IsInEndState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsInEndState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsInEndState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool IsActive()
	{
		__IsActive_FunctionParams* ptr = (__IsActive_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsActive_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsActive_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void Internal_Update(float DeltaSeconds)
	{
		__Internal_Update_FunctionParams* ptr = (__Internal_Update_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Internal_Update_NativeFunctionPtr, ptr);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Internal_Update_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void Internal_EventUpdate()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __Internal_EventUpdate_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void Internal_EventCleanup(in FGuid PathGuid)
	{
		__Internal_EventCleanup_FunctionParams* ptr = (__Internal_EventCleanup_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Internal_EventCleanup_NativeFunctionPtr, ptr);
		ptr->PathGuid = PathGuid;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Internal_EventCleanup_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool Internal_EvaluateAndTakeTransitionChainByGuid(in FGuid PathGuid)
	{
		__Internal_EvaluateAndTakeTransitionChainByGuid_FunctionParams* ptr = (__Internal_EvaluateAndTakeTransitionChainByGuid_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Internal_EvaluateAndTakeTransitionChainByGuid_NativeFunctionPtr, ptr);
		ptr->PathGuid = PathGuid;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Internal_EvaluateAndTakeTransitionChainByGuid_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void Initialize(UObject? Context)
	{
		__Initialize_FunctionParams* ptr = (__Initialize_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Initialize_NativeFunctionPtr, ptr);
		ptr->Context = Context?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Initialize_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool HasStarted()
	{
		__HasStarted_FunctionParams* ptr = (__HasStarted_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__HasStarted_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __HasStarted_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USMTransitionInstance? GetTransitionInstanceByGuid(in FGuid Guid)
	{
		__GetTransitionInstanceByGuid_FunctionParams* ptr = (__GetTransitionInstanceByGuid_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTransitionInstanceByGuid_NativeFunctionPtr, ptr);
		ptr->Guid = Guid;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTransitionInstanceByGuid_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMTransitionInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe float GetTickInterval()
	{
		__GetTickInterval_FunctionParams* ptr = (__GetTickInterval_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTickInterval_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTickInterval_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool GetStopOnEndState()
	{
		__GetStopOnEndState_FunctionParams* ptr = (__GetStopOnEndState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStopOnEndState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStopOnEndState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe TSubclassOf<USMStateMachineInstance> GetStateMachineClass()
	{
		__GetStateMachineClass_FunctionParams* ptr = (__GetStateMachineClass_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStateMachineClass_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStateMachineClass_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetStateInstanceByQualifiedName(string InFullPath)
	{
		__GetStateInstanceByQualifiedName_FunctionParams* ptr = (__GetStateInstanceByQualifiedName_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStateInstanceByQualifiedName_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->InFullPath, InFullPath);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStateInstanceByQualifiedName_NativeFunctionPtr, ptr);
		USMStateInstance_Base? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetStateInstanceByQualifiedName_NativeFunctionPtr, ptr);
		return orCreateUObjectByNativePointer;
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetStateInstanceByGuid(in FGuid Guid)
	{
		__GetStateInstanceByGuid_FunctionParams* ptr = (__GetStateInstanceByGuid_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStateInstanceByGuid_NativeFunctionPtr, ptr);
		ptr->Guid = Guid;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStateInstanceByGuid_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe int GetStateHistoryMaxCount()
	{
		__GetStateHistoryMaxCount_FunctionParams* ptr = (__GetStateHistoryMaxCount_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStateHistoryMaxCount_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStateHistoryMaxCount_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetSingleActiveStateInstance(bool bCheckNested = true)
	{
		__GetSingleActiveStateInstance_FunctionParams* ptr = (__GetSingleActiveStateInstance_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSingleActiveStateInstance_NativeFunctionPtr, ptr);
		ptr->bCheckNested = bCheckNested;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSingleActiveStateInstance_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe FGuid GetSingleActiveStateGuid(bool bCheckNested = true)
	{
		__GetSingleActiveStateGuid_FunctionParams* ptr = (__GetSingleActiveStateGuid_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSingleActiveStateGuid_NativeFunctionPtr, ptr);
		ptr->bCheckNested = bCheckNested;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSingleActiveStateGuid_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USMStateMachineInstance? GetRootStateMachineNodeInstance()
	{
		__GetRootStateMachineNodeInstance_FunctionParams* ptr = (__GetRootStateMachineNodeInstance_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRootStateMachineNodeInstance_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetRootStateMachineNodeInstance_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateMachineInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe USMStateMachineInstance? GetRootStateMachineInstance()
	{
		__GetRootStateMachineInstance_FunctionParams* ptr = (__GetRootStateMachineInstance_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRootStateMachineInstance_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetRootStateMachineInstance_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateMachineInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe USMInstance? GetReferenceOwner()
	{
		__GetReferenceOwner_FunctionParams* ptr = (__GetReferenceOwner_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetReferenceOwner_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetReferenceOwner_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe USMInstance? GetReferencedInstanceByGuid(in FGuid Guid)
	{
		__GetReferencedInstanceByGuid_FunctionParams* ptr = (__GetReferencedInstanceByGuid_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetReferencedInstanceByGuid_NativeFunctionPtr, ptr);
		ptr->Guid = Guid;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetReferencedInstanceByGuid_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe USMInstance? GetPrimaryReferenceOwner()
	{
		__GetPrimaryReferenceOwner_FunctionParams* ptr = (__GetPrimaryReferenceOwner_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPrimaryReferenceOwner_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetPrimaryReferenceOwner_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe USMNodeInstance? GetNodeInstanceByGuid(in FGuid Guid)
	{
		__GetNodeInstanceByGuid_FunctionParams* ptr = (__GetNodeInstanceByGuid_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNodeInstanceByGuid_NativeFunctionPtr, ptr);
		ptr->Guid = Guid;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNodeInstanceByGuid_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMNodeInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe string GetNestedActiveStateName()
	{
		__GetNestedActiveStateName_FunctionParams* ptr = (__GetNestedActiveStateName_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNestedActiveStateName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNestedActiveStateName_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetNestedActiveStateName_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe FGuid GetNestedActiveStateGuid()
	{
		__GetNestedActiveStateGuid_FunctionParams* ptr = (__GetNestedActiveStateGuid_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNestedActiveStateGuid_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNestedActiveStateGuid_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USMInstance? GetMasterReferenceOwner()
	{
		__GetMasterReferenceOwner_FunctionParams* ptr = (__GetMasterReferenceOwner_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetMasterReferenceOwner_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetMasterReferenceOwner_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe TMap<FGuid, FGuid> GetGuidRedirectMap()
	{
		__GetGuidRedirectMap_FunctionParams* ptr = (__GetGuidRedirectMap_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetGuidRedirectMap_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetGuidRedirectMap_NativeFunctionPtr, ptr);
		TMap<FGuid, FGuid> result = new TMap<FGuid, FGuid>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetGuidRedirectMap_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe UObject? GetContext()
	{
		__GetContext_FunctionParams* ptr = (__GetContext_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetContext_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetContext_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe void GetAllTransitionInstances(ref TArray<USMTransitionInstance>? TransitionInstances)
	{
		__GetAllTransitionInstances_FunctionParams* ptr = (__GetAllTransitionInstances_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllTransitionInstances_NativeFunctionPtr, ptr);
		TArray<USMTransitionInstance>? obj = TransitionInstances;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->TransitionInstances));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAllTransitionInstances_NativeFunctionPtr, ptr);
		TransitionInstances?.MoveAssign((nint)(&ptr->TransitionInstances));
		UnrealReflectionUtils.DestroyStruct(__GetAllTransitionInstances_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void GetAllStateInstances(ref TArray<USMStateInstance_Base>? StateInstances)
	{
		__GetAllStateInstances_FunctionParams* ptr = (__GetAllStateInstances_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllStateInstances_NativeFunctionPtr, ptr);
		TArray<USMStateInstance_Base>? obj = StateInstances;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->StateInstances));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAllStateInstances_NativeFunctionPtr, ptr);
		StateInstances?.MoveAssign((nint)(&ptr->StateInstances));
		UnrealReflectionUtils.DestroyStruct(__GetAllStateInstances_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void GetAllRootNodeInstance(ref TArray<USMStateMachineInstance>? Nodes)
	{
		__GetAllRootNodeInstance_FunctionParams* ptr = (__GetAllRootNodeInstance_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllRootNodeInstance_NativeFunctionPtr, ptr);
		TArray<USMStateMachineInstance>? obj = Nodes;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Nodes));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAllRootNodeInstance_NativeFunctionPtr, ptr);
		Nodes?.MoveAssign((nint)(&ptr->Nodes));
		UnrealReflectionUtils.DestroyStruct(__GetAllRootNodeInstance_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe TArray<USMInstance> GetAllReferencedInstances(bool bIncludeChildren = false)
	{
		__GetAllReferencedInstances_FunctionParams* ptr = (__GetAllReferencedInstances_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllReferencedInstances_NativeFunctionPtr, ptr);
		ptr->bIncludeChildren = bIncludeChildren;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAllReferencedInstances_NativeFunctionPtr, ptr);
		TArray<USMInstance> result = new TArray<USMInstance>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetAllReferencedInstances_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe TArray<FGuid> GetAllCurrentStateGuids()
	{
		__GetAllCurrentStateGuids_FunctionParams* ptr = (__GetAllCurrentStateGuids_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllCurrentStateGuids_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAllCurrentStateGuids_NativeFunctionPtr, ptr);
		TArray<FGuid> result = new TArray<FGuid>((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(__GetAllCurrentStateGuids_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe void GetAllActiveStateInstances(ref TArray<USMStateInstance_Base>? ActiveStateInstances)
	{
		__GetAllActiveStateInstances_FunctionParams* ptr = (__GetAllActiveStateInstances_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllActiveStateInstances_NativeFunctionPtr, ptr);
		TArray<USMStateInstance_Base>? obj = ActiveStateInstances;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->ActiveStateInstances));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAllActiveStateInstances_NativeFunctionPtr, ptr);
		ActiveStateInstances?.MoveAssign((nint)(&ptr->ActiveStateInstances));
		UnrealReflectionUtils.DestroyStruct(__GetAllActiveStateInstances_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void GetAllActiveStateGuids(ref TArray<FGuid>? ActiveGuids)
	{
		__GetAllActiveStateGuids_FunctionParams* ptr = (__GetAllActiveStateGuids_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAllActiveStateGuids_NativeFunctionPtr, ptr);
		TArray<FGuid>? obj = ActiveGuids;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->ActiveGuids));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAllActiveStateGuids_NativeFunctionPtr, ptr);
		ActiveGuids?.MoveAssign((nint)(&ptr->ActiveGuids));
		UnrealReflectionUtils.DestroyStruct(__GetAllActiveStateGuids_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe string GetActiveStateName()
	{
		__GetActiveStateName_FunctionParams* ptr = (__GetActiveStateName_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetActiveStateName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetActiveStateName_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetActiveStateName_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetActiveStateInstance(bool bCheckNested = true)
	{
		__GetActiveStateInstance_FunctionParams* ptr = (__GetActiveStateInstance_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetActiveStateInstance_NativeFunctionPtr, ptr);
		ptr->bCheckNested = bCheckNested;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetActiveStateInstance_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe FGuid GetActiveStateGuid()
	{
		__GetActiveStateGuid_FunctionParams* ptr = (__GetActiveStateGuid_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetActiveStateGuid_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetActiveStateGuid_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void EvaluateTransitions()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __EvaluateTransitions_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe bool EvaluateAndTakeTransitionChain(USMTransitionInstance? InFirstTransitionInstance)
	{
		__EvaluateAndTakeTransitionChain_FunctionParams* ptr = (__EvaluateAndTakeTransitionChain_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__EvaluateAndTakeTransitionChain_NativeFunctionPtr, ptr);
		ptr->InFirstTransitionInstance = InFirstTransitionInstance?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __EvaluateAndTakeTransitionChain_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool EvaluateAndFindTransitionChain(USMTransitionInstance? InFirstTransitionInstance, ref TArray<USMTransitionInstance>? OutTransitionChain, ref USMStateInstance_Base? OutDestinationState, bool bRequirePreviousStateActive = true)
	{
		__EvaluateAndFindTransitionChain_FunctionParams* ptr = (__EvaluateAndFindTransitionChain_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__EvaluateAndFindTransitionChain_NativeFunctionPtr, ptr);
		ptr->InFirstTransitionInstance = InFirstTransitionInstance?.NativePtr ?? IntPtr.Zero;
		TArray<USMTransitionInstance>? obj = OutTransitionChain;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->OutTransitionChain));
		}
		ptr->OutDestinationState = OutDestinationState?.NativePtr ?? IntPtr.Zero;
		ptr->bRequirePreviousStateActive = bRequirePreviousStateActive;
		UnrealReflectionUtils.CallUFunction(NativePtr, __EvaluateAndFindTransitionChain_NativeFunctionPtr, ptr);
		OutTransitionChain?.MoveAssign((nint)(&ptr->OutTransitionChain));
		OutDestinationState = BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->OutDestinationState);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__EvaluateAndFindTransitionChain_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe void ClearStateHistory()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ClearStateHistory_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void ClearLoadedStates()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __ClearLoadedStates_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe bool CanTickOnManualUpdate()
	{
		__CanTickOnManualUpdate_FunctionParams* ptr = (__CanTickOnManualUpdate_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CanTickOnManualUpdate_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __CanTickOnManualUpdate_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool CanEverTick()
	{
		__CanEverTick_FunctionParams* ptr = (__CanEverTick_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CanEverTick_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __CanEverTick_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool CanAutoManageTime()
	{
		__CanAutoManageTime_FunctionParams* ptr = (__CanAutoManageTime_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CanAutoManageTime_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __CanAutoManageTime_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool AreInitialStatesSetFromLoad()
	{
		__AreInitialStatesSetFromLoad_FunctionParams* ptr = (__AreInitialStatesSetFromLoad_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AreInitialStatesSetFromLoad_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __AreInitialStatesSetFromLoad_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static USMInstance()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SMSystem.SMInstance");
	}

	protected USMInstance(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
