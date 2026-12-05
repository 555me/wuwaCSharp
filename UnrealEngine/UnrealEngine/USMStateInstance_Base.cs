#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.SMStateInstance_Base")]
[UnrealStructLayout(256, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 256)]
public abstract class USMStateInstance_Base : USMNodeInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SwitchToLinkedStateByTransition_FunctionParams
	{
		[FieldOffset(0)]
		public nint TransitionInstance;

		[FieldOffset(8)]
		public bool bRequireTransitionToPass;

		[FieldOffset(9)]
		public bool bActivateNow;

		[FieldOffset(10)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SwitchToLinkedStateByName_FunctionParams
	{
		[FieldOffset(0)]
		public FString NextStateName;

		[FieldOffset(16)]
		public bool bRequireTransitionToPass;

		[FieldOffset(17)]
		public bool bActivateNow;

		[FieldOffset(18)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SwitchToLinkedState_FunctionParams
	{
		[FieldOffset(0)]
		public nint NextStateInstance;

		[FieldOffset(8)]
		public bool bRequireTransitionToPass;

		[FieldOffset(9)]
		public bool bActivateNow;

		[FieldOffset(10)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetExcludeFromAnyState_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetEvalTransitionsOnStart_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetDisableTickTransitionEvaluation_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetAlwaysUpdate_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 3)]
	protected ref struct __SetActive_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;

		[FieldOffset(1)]
		public bool bSetAllParents;

		[FieldOffset(2)]
		public bool bActivateNow;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsStateMachine_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsEntryState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetTransitionToTake_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetTransitionByIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int Index;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetStartTime_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetServerTimeInState_FunctionParams
	{
		[FieldOffset(0)]
		public bool bOutUsedLocalTime;

		[FieldOffset(4)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetPreviousStateByName_FunctionParams
	{
		[FieldOffset(0)]
		public FString StateName;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetPreviousActiveTransition_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetPreviousActiveState_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetOutgoingTransitions_FunctionParams
	{
		[FieldOffset(0)]
		public byte Transitions;

		[FieldOffset(16)]
		public bool bExcludeAlwaysFalse;

		[FieldOffset(17)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetNextStateByTransitionIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int Index;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetNextStateByName_FunctionParams
	{
		[FieldOffset(0)]
		public FString StateName;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetIncomingTransitions_FunctionParams
	{
		[FieldOffset(0)]
		public byte Transitions;

		[FieldOffset(16)]
		public bool bExcludeAlwaysFalse;

		[FieldOffset(17)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetExcludeFromAnyState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetEvalTransitionsOnStart_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetDisableTickTransitionEvaluation_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetAlwaysUpdate_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __AreAllOutgoingTransitionsFromAnAnyState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __AreAllIncomingTransitionsFromAnAnyState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/SMSystem.SMStateInstance_Base";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnStateBeginEvent;

	private FOnStateBeginSignature? _OnStateBeginEvent;

	internal static int __PropertyOffset_OnPostStateBeginEvent;

	private FOnStateBeginSignature? _OnPostStateBeginEvent;

	internal static int __PropertyOffset_OnStateUpdateEvent;

	private FOnStateUpdateSignature? _OnStateUpdateEvent;

	internal static int __PropertyOffset_OnStateEndEvent;

	private FOnStateEndSignature? _OnStateEndEvent;

	internal static int __PropertyOffset_TakeControlType;

	internal static int __PropertyOffset_TransitionRule;

	internal static int __PropertyOffset_Task;

	internal static int __PropertyOffset_BindStates;

	private TArray<UASMBindState>? _BindStates;

	internal static int __PropertyOffset_OnEnterActions;

	private TArray<UASMAction>? _OnEnterActions;

	internal static int __PropertyOffset_OnExitActions;

	private TArray<UASMAction>? _OnExitActions;

	internal static int __PropertyOffset_NodeName;

	internal static int __PropertyOffset_IsRefNode;

	internal static int __PropertyOffset_IsOvrNode;

	internal static int __PropertyOffset_IsAnimNode;

	internal static int __PropertyOffset_IsConduitNode;

	internal static int __PropertyOffset_IsAnyStateNode;

	private static nint __SwitchToLinkedStateByTransition_NativeFunctionPtr;

	private static nint __SwitchToLinkedStateByName_NativeFunctionPtr;

	private static nint __SwitchToLinkedState_NativeFunctionPtr;

	private static nint __SetExcludeFromAnyState_NativeFunctionPtr;

	private static nint __SetEvalTransitionsOnStart_NativeFunctionPtr;

	private static nint __SetDisableTickTransitionEvaluation_NativeFunctionPtr;

	private static nint __SetAlwaysUpdate_NativeFunctionPtr;

	private static nint __SetActive_NativeFunctionPtr;

	private static nint __IsStateMachine_NativeFunctionPtr;

	private static nint __IsEntryState_NativeFunctionPtr;

	private static nint __GetTransitionToTake_NativeFunctionPtr;

	private static nint __GetTransitionByIndex_NativeFunctionPtr;

	private static nint __GetStartTime_NativeFunctionPtr;

	private static nint __GetServerTimeInState_NativeFunctionPtr;

	private static nint __GetPreviousStateByName_NativeFunctionPtr;

	private static nint __GetPreviousActiveTransition_NativeFunctionPtr;

	private static nint __GetPreviousActiveState_NativeFunctionPtr;

	private static nint __GetOutgoingTransitions_NativeFunctionPtr;

	private static nint __GetNextStateByTransitionIndex_NativeFunctionPtr;

	private static nint __GetNextStateByName_NativeFunctionPtr;

	private static nint __GetIncomingTransitions_NativeFunctionPtr;

	private static nint __GetExcludeFromAnyState_NativeFunctionPtr;

	private static nint __GetEvalTransitionsOnStart_NativeFunctionPtr;

	private static nint __GetDisableTickTransitionEvaluation_NativeFunctionPtr;

	private static nint __GetAlwaysUpdate_NativeFunctionPtr;

	private static nint __EvaluateTransitions_NativeFunctionPtr;

	private static nint __AreAllOutgoingTransitionsFromAnAnyState_NativeFunctionPtr;

	private static nint __AreAllIncomingTransitionsFromAnAnyState_NativeFunctionPtr;

	public FOnStateBeginSignature OnStateBeginEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnStateBeginEvent ?? (_OnStateBeginEvent = new FOnStateBeginSignature(NativePtr + __PropertyOffset_OnStateBeginEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStateBeginEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnStateBeginSignature OnPostStateBeginEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnPostStateBeginEvent ?? (_OnPostStateBeginEvent = new FOnStateBeginSignature(NativePtr + __PropertyOffset_OnPostStateBeginEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPostStateBeginEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnStateUpdateSignature OnStateUpdateEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnStateUpdateEvent ?? (_OnStateUpdateEvent = new FOnStateUpdateSignature(NativePtr + __PropertyOffset_OnStateUpdateEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStateUpdateEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnStateEndSignature OnStateEndEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnStateEndEvent ?? (_OnStateEndEvent = new FOnStateEndSignature(NativePtr + __PropertyOffset_OnStateEndEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStateEndEvent, value?.NativePtr ?? 0);
		}
	}

	public unsafe TEnumAsByte<ETakeControlType> TakeControlType
	{
		get
		{
			return *(TEnumAsByte<ETakeControlType>*)(NativePtr + __PropertyOffset_TakeControlType);
		}
		set
		{
			*(TEnumAsByte<ETakeControlType>*)(NativePtr + __PropertyOffset_TakeControlType) = value;
		}
	}

	public unsafe TEnumAsByte<ETransitionRule> TransitionRule
	{
		get
		{
			return *(TEnumAsByte<ETransitionRule>*)(NativePtr + __PropertyOffset_TransitionRule);
		}
		set
		{
			*(TEnumAsByte<ETransitionRule>*)(NativePtr + __PropertyOffset_TransitionRule) = value;
		}
	}

	public unsafe UASMTask? Task
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UASMTask>((void**)(NativePtr + __PropertyOffset_Task));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Task), value);
		}
	}

	public TArray<UASMBindState> BindStates
	{
		get
		{
			FastCheckIsValid();
			return _BindStates ?? (_BindStates = new TArray<UASMBindState>(NativePtr + __PropertyOffset_BindStates, this));
		}
		set
		{
			BindStates.CopyAssign(value);
		}
	}

	public TArray<UASMAction> OnEnterActions
	{
		get
		{
			FastCheckIsValid();
			return _OnEnterActions ?? (_OnEnterActions = new TArray<UASMAction>(NativePtr + __PropertyOffset_OnEnterActions, this));
		}
		set
		{
			OnEnterActions.CopyAssign(value);
		}
	}

	public TArray<UASMAction> OnExitActions
	{
		get
		{
			FastCheckIsValid();
			return _OnExitActions ?? (_OnExitActions = new TArray<UASMAction>(NativePtr + __PropertyOffset_OnExitActions, this));
		}
		set
		{
			OnExitActions.CopyAssign(value);
		}
	}

	public unsafe string NodeName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_NodeName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_NodeName), value);
		}
	}

	public unsafe bool IsRefNode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsRefNode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsRefNode) = value;
		}
	}

	public unsafe bool IsOvrNode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsOvrNode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsOvrNode) = value;
		}
	}

	public unsafe bool IsAnimNode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsAnimNode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsAnimNode) = value;
		}
	}

	public unsafe bool IsConduitNode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsConduitNode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsConduitNode) = value;
		}
	}

	public unsafe bool IsAnyStateNode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsAnyStateNode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsAnyStateNode) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	[SkipLocalsInit]
	public unsafe bool SwitchToLinkedStateByTransition(USMTransitionInstance? TransitionInstance, bool bRequireTransitionToPass = true, bool bActivateNow = true)
	{
		__SwitchToLinkedStateByTransition_FunctionParams* ptr = (__SwitchToLinkedStateByTransition_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SwitchToLinkedStateByTransition_NativeFunctionPtr, ptr);
		ptr->TransitionInstance = TransitionInstance?.NativePtr ?? IntPtr.Zero;
		ptr->bRequireTransitionToPass = bRequireTransitionToPass;
		ptr->bActivateNow = bActivateNow;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SwitchToLinkedStateByTransition_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool SwitchToLinkedStateByName(string NextStateName, bool bRequireTransitionToPass = true, bool bActivateNow = true)
	{
		__SwitchToLinkedStateByName_FunctionParams* ptr = (__SwitchToLinkedStateByName_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SwitchToLinkedStateByName_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->NextStateName, NextStateName);
		ptr->bRequireTransitionToPass = bRequireTransitionToPass;
		ptr->bActivateNow = bActivateNow;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SwitchToLinkedStateByName_NativeFunctionPtr, ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__SwitchToLinkedStateByName_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe bool SwitchToLinkedState(USMStateInstance_Base? NextStateInstance, bool bRequireTransitionToPass = true, bool bActivateNow = true)
	{
		__SwitchToLinkedState_FunctionParams* ptr = (__SwitchToLinkedState_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SwitchToLinkedState_NativeFunctionPtr, ptr);
		ptr->NextStateInstance = NextStateInstance?.NativePtr ?? IntPtr.Zero;
		ptr->bRequireTransitionToPass = bRequireTransitionToPass;
		ptr->bActivateNow = bActivateNow;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SwitchToLinkedState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void SetExcludeFromAnyState(bool bValue)
	{
		__SetExcludeFromAnyState_FunctionParams* ptr = (__SetExcludeFromAnyState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetExcludeFromAnyState_NativeFunctionPtr, ptr);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetExcludeFromAnyState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetEvalTransitionsOnStart(bool bValue)
	{
		__SetEvalTransitionsOnStart_FunctionParams* ptr = (__SetEvalTransitionsOnStart_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetEvalTransitionsOnStart_NativeFunctionPtr, ptr);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetEvalTransitionsOnStart_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetDisableTickTransitionEvaluation(bool bValue)
	{
		__SetDisableTickTransitionEvaluation_FunctionParams* ptr = (__SetDisableTickTransitionEvaluation_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetDisableTickTransitionEvaluation_NativeFunctionPtr, ptr);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetDisableTickTransitionEvaluation_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetAlwaysUpdate(bool bValue)
	{
		__SetAlwaysUpdate_FunctionParams* ptr = (__SetAlwaysUpdate_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetAlwaysUpdate_NativeFunctionPtr, ptr);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetAlwaysUpdate_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetActive(bool bValue, bool bSetAllParents = false, bool bActivateNow = true)
	{
		__SetActive_FunctionParams* ptr = (__SetActive_FunctionParams*)(((long)stackalloc byte[18] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetActive_NativeFunctionPtr, ptr);
		ptr->bValue = bValue;
		ptr->bSetAllParents = bSetAllParents;
		ptr->bActivateNow = bActivateNow;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetActive_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool IsStateMachine()
	{
		__IsStateMachine_FunctionParams* ptr = (__IsStateMachine_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsStateMachine_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsStateMachine_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool IsEntryState()
	{
		__IsEntryState_FunctionParams* ptr = (__IsEntryState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsEntryState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsEntryState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USMTransitionInstance? GetTransitionToTake()
	{
		__GetTransitionToTake_FunctionParams* ptr = (__GetTransitionToTake_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTransitionToTake_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTransitionToTake_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMTransitionInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe USMTransitionInstance? GetTransitionByIndex(int Index)
	{
		__GetTransitionByIndex_FunctionParams* ptr = (__GetTransitionByIndex_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTransitionByIndex_NativeFunctionPtr, ptr);
		ptr->Index = Index;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTransitionByIndex_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMTransitionInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe FDateTime GetStartTime()
	{
		__GetStartTime_FunctionParams* ptr = (__GetStartTime_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStartTime_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStartTime_NativeFunctionPtr, ptr);
		return new FDateTime((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe float GetServerTimeInState(ref bool bOutUsedLocalTime)
	{
		__GetServerTimeInState_FunctionParams* ptr = (__GetServerTimeInState_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetServerTimeInState_NativeFunctionPtr, ptr);
		ptr->bOutUsedLocalTime = bOutUsedLocalTime;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetServerTimeInState_NativeFunctionPtr, ptr);
		bOutUsedLocalTime = ptr->bOutUsedLocalTime;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetPreviousStateByName(string StateName)
	{
		__GetPreviousStateByName_FunctionParams* ptr = (__GetPreviousStateByName_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPreviousStateByName_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->StateName, StateName);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetPreviousStateByName_NativeFunctionPtr, ptr);
		USMStateInstance_Base? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetPreviousStateByName_NativeFunctionPtr, ptr);
		return orCreateUObjectByNativePointer;
	}

	[SkipLocalsInit]
	public unsafe USMTransitionInstance? GetPreviousActiveTransition()
	{
		__GetPreviousActiveTransition_FunctionParams* ptr = (__GetPreviousActiveTransition_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPreviousActiveTransition_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetPreviousActiveTransition_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMTransitionInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetPreviousActiveState()
	{
		__GetPreviousActiveState_FunctionParams* ptr = (__GetPreviousActiveState_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPreviousActiveState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetPreviousActiveState_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe bool GetOutgoingTransitions(ref TArray<USMTransitionInstance>? Transitions, bool bExcludeAlwaysFalse = true)
	{
		__GetOutgoingTransitions_FunctionParams* ptr = (__GetOutgoingTransitions_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetOutgoingTransitions_NativeFunctionPtr, ptr);
		TArray<USMTransitionInstance>? obj = Transitions;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Transitions));
		}
		ptr->bExcludeAlwaysFalse = bExcludeAlwaysFalse;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetOutgoingTransitions_NativeFunctionPtr, ptr);
		Transitions?.MoveAssign((nint)(&ptr->Transitions));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetOutgoingTransitions_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetNextStateByTransitionIndex(int Index)
	{
		__GetNextStateByTransitionIndex_FunctionParams* ptr = (__GetNextStateByTransitionIndex_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNextStateByTransitionIndex_NativeFunctionPtr, ptr);
		ptr->Index = Index;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNextStateByTransitionIndex_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetNextStateByName(string StateName)
	{
		__GetNextStateByName_FunctionParams* ptr = (__GetNextStateByName_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNextStateByName_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->StateName, StateName);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNextStateByName_NativeFunctionPtr, ptr);
		USMStateInstance_Base? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetNextStateByName_NativeFunctionPtr, ptr);
		return orCreateUObjectByNativePointer;
	}

	[SkipLocalsInit]
	public unsafe bool GetIncomingTransitions(ref TArray<USMTransitionInstance>? Transitions, bool bExcludeAlwaysFalse = true)
	{
		__GetIncomingTransitions_FunctionParams* ptr = (__GetIncomingTransitions_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetIncomingTransitions_NativeFunctionPtr, ptr);
		TArray<USMTransitionInstance>? obj = Transitions;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Transitions));
		}
		ptr->bExcludeAlwaysFalse = bExcludeAlwaysFalse;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetIncomingTransitions_NativeFunctionPtr, ptr);
		Transitions?.MoveAssign((nint)(&ptr->Transitions));
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__GetIncomingTransitions_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe bool GetExcludeFromAnyState()
	{
		__GetExcludeFromAnyState_FunctionParams* ptr = (__GetExcludeFromAnyState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetExcludeFromAnyState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetExcludeFromAnyState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool GetEvalTransitionsOnStart()
	{
		__GetEvalTransitionsOnStart_FunctionParams* ptr = (__GetEvalTransitionsOnStart_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEvalTransitionsOnStart_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEvalTransitionsOnStart_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool GetDisableTickTransitionEvaluation()
	{
		__GetDisableTickTransitionEvaluation_FunctionParams* ptr = (__GetDisableTickTransitionEvaluation_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDisableTickTransitionEvaluation_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetDisableTickTransitionEvaluation_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool GetAlwaysUpdate()
	{
		__GetAlwaysUpdate_FunctionParams* ptr = (__GetAlwaysUpdate_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetAlwaysUpdate_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetAlwaysUpdate_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void EvaluateTransitions()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __EvaluateTransitions_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe bool AreAllOutgoingTransitionsFromAnAnyState()
	{
		__AreAllOutgoingTransitionsFromAnAnyState_FunctionParams* ptr = (__AreAllOutgoingTransitionsFromAnAnyState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AreAllOutgoingTransitionsFromAnAnyState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __AreAllOutgoingTransitionsFromAnAnyState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool AreAllIncomingTransitionsFromAnAnyState()
	{
		__AreAllIncomingTransitionsFromAnAnyState_FunctionParams* ptr = (__AreAllIncomingTransitionsFromAnAnyState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__AreAllIncomingTransitionsFromAnAnyState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __AreAllIncomingTransitionsFromAnAnyState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static USMStateInstance_Base()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SMSystem.SMStateInstance_Base");
	}

	protected USMStateInstance_Base()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected USMStateInstance_Base(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
