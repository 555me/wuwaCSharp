#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.SMTransitionInstance")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class USMTransitionInstance : USMNodeInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetPriorityOrder_FunctionParams
	{
		[FieldOffset(0)]
		public int Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetCanEvalWithStartState_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetCanEvaluateFromEvent_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetCanEvaluate_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsTransitionFromAnyState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetSourceStateForActiveTransition_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetServerTimestamp_FunctionParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetPriorityOrder_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetPreviousStateInstance_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetNextStateInstance_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetDestinationStateForActiveTransition_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetCanEvalWithStartState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetCanEvaluateFromEvent_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetCanEvaluate_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __DoesTransitionPass_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/SMSystem.SMTransitionInstance";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PriorityOrder;

	internal static int __PropertyOffset_OnTransitionEnteredEvent;

	private FOnTransitionEnteredSignature? _OnTransitionEnteredEvent;

	internal static int __PropertyOffset_TransitionPredictionType;

	internal static int __PropertyOffset_Condition;

	internal static int __PropertyOffset_From;

	internal static int __PropertyOffset_To;

	private static nint __SetPriorityOrder_NativeFunctionPtr;

	private static nint __SetCanEvalWithStartState_NativeFunctionPtr;

	private static nint __SetCanEvaluateFromEvent_NativeFunctionPtr;

	private static nint __SetCanEvaluate_NativeFunctionPtr;

	private static nint __IsTransitionFromAnyState_NativeFunctionPtr;

	private static nint __GetSourceStateForActiveTransition_NativeFunctionPtr;

	private static nint __GetServerTimestamp_NativeFunctionPtr;

	private static nint __GetPriorityOrder_NativeFunctionPtr;

	private static nint __GetPreviousStateInstance_NativeFunctionPtr;

	private static nint __GetNextStateInstance_NativeFunctionPtr;

	private static nint __GetDestinationStateForActiveTransition_NativeFunctionPtr;

	private static nint __GetCanEvalWithStartState_NativeFunctionPtr;

	private static nint __GetCanEvaluateFromEvent_NativeFunctionPtr;

	private static nint __GetCanEvaluate_NativeFunctionPtr;

	private static nint __EvaluateFromManuallyBoundEvent_NativeFunctionPtr;

	private static nint __DoesTransitionPass_NativeFunctionPtr;

	public unsafe int PriorityOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PriorityOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PriorityOrder) = value;
		}
	}

	public FOnTransitionEnteredSignature OnTransitionEnteredEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnTransitionEnteredEvent ?? (_OnTransitionEnteredEvent = new FOnTransitionEnteredSignature(NativePtr + __PropertyOffset_OnTransitionEnteredEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTransitionEnteredEvent, value?.NativePtr ?? 0);
		}
	}

	public unsafe TEnumAsByte<ETransitionPredictionType> TransitionPredictionType
	{
		get
		{
			return *(TEnumAsByte<ETransitionPredictionType>*)(NativePtr + __PropertyOffset_TransitionPredictionType);
		}
		set
		{
			*(TEnumAsByte<ETransitionPredictionType>*)(NativePtr + __PropertyOffset_TransitionPredictionType) = value;
		}
	}

	public unsafe UASMConditionBase? Condition
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UASMConditionBase>((void**)(NativePtr + __PropertyOffset_Condition));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Condition), value);
		}
	}

	public unsafe USMStateInstance_Base? From
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USMStateInstance_Base>((void**)(NativePtr + __PropertyOffset_From));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_From), value);
		}
	}

	public unsafe USMStateInstance_Base? To
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USMStateInstance_Base>((void**)(NativePtr + __PropertyOffset_To));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_To), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USMTransitionInstance()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USMTransitionInstance(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetPriorityOrder(int Value)
	{
		__SetPriorityOrder_FunctionParams* ptr = (__SetPriorityOrder_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetPriorityOrder_NativeFunctionPtr, ptr);
		ptr->Value = Value;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetPriorityOrder_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetCanEvalWithStartState(bool bValue)
	{
		__SetCanEvalWithStartState_FunctionParams* ptr = (__SetCanEvalWithStartState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCanEvalWithStartState_NativeFunctionPtr, ptr);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetCanEvalWithStartState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetCanEvaluateFromEvent(bool bValue)
	{
		__SetCanEvaluateFromEvent_FunctionParams* ptr = (__SetCanEvaluateFromEvent_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCanEvaluateFromEvent_NativeFunctionPtr, ptr);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetCanEvaluateFromEvent_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetCanEvaluate(bool bValue)
	{
		__SetCanEvaluate_FunctionParams* ptr = (__SetCanEvaluate_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetCanEvaluate_NativeFunctionPtr, ptr);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetCanEvaluate_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool IsTransitionFromAnyState()
	{
		__IsTransitionFromAnyState_FunctionParams* ptr = (__IsTransitionFromAnyState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsTransitionFromAnyState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsTransitionFromAnyState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetSourceStateForActiveTransition()
	{
		__GetSourceStateForActiveTransition_FunctionParams* ptr = (__GetSourceStateForActiveTransition_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSourceStateForActiveTransition_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetSourceStateForActiveTransition_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe FDateTime GetServerTimestamp()
	{
		__GetServerTimestamp_FunctionParams* ptr = (__GetServerTimestamp_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetServerTimestamp_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetServerTimestamp_NativeFunctionPtr, ptr);
		return new FDateTime((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
	}

	[SkipLocalsInit]
	public unsafe int GetPriorityOrder()
	{
		__GetPriorityOrder_FunctionParams* ptr = (__GetPriorityOrder_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPriorityOrder_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetPriorityOrder_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetPreviousStateInstance()
	{
		__GetPreviousStateInstance_FunctionParams* ptr = (__GetPreviousStateInstance_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPreviousStateInstance_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetPreviousStateInstance_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetNextStateInstance()
	{
		__GetNextStateInstance_FunctionParams* ptr = (__GetNextStateInstance_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNextStateInstance_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNextStateInstance_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetDestinationStateForActiveTransition()
	{
		__GetDestinationStateForActiveTransition_FunctionParams* ptr = (__GetDestinationStateForActiveTransition_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetDestinationStateForActiveTransition_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetDestinationStateForActiveTransition_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe bool GetCanEvalWithStartState()
	{
		__GetCanEvalWithStartState_FunctionParams* ptr = (__GetCanEvalWithStartState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCanEvalWithStartState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetCanEvalWithStartState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool GetCanEvaluateFromEvent()
	{
		__GetCanEvaluateFromEvent_FunctionParams* ptr = (__GetCanEvaluateFromEvent_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCanEvaluateFromEvent_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetCanEvaluateFromEvent_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool GetCanEvaluate()
	{
		__GetCanEvaluate_FunctionParams* ptr = (__GetCanEvaluate_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetCanEvaluate_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetCanEvaluate_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void EvaluateFromManuallyBoundEvent()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __EvaluateFromManuallyBoundEvent_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe bool DoesTransitionPass()
	{
		__DoesTransitionPass_FunctionParams* ptr = (__DoesTransitionPass_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DoesTransitionPass_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __DoesTransitionPass_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static USMTransitionInstance()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SMSystem.SMTransitionInstance");
	}

	protected USMTransitionInstance(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
