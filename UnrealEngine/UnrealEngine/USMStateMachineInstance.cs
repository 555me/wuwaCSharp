#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.SMStateMachineInstance")]
[UnrealStructLayout(296, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 296)]
public class USMStateMachineInstance : USMStateInstance_Base, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetWaitForEndState_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetReuseIfNotEndState_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetReuseCurrentState_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetWaitForEndState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetStateMachineReference_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetReuseIfNotEndState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetReuseCurrentState_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetEntryStates_FunctionParams
	{
		[FieldOffset(0)]
		public byte EntryStates;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __GetContainedStateByName_FunctionParams
	{
		[FieldOffset(0)]
		public FString StateName;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetAllStateInstances_FunctionParams
	{
		[FieldOffset(0)]
		public byte StateInstances;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetActiveStates_FunctionParams
	{
		[FieldOffset(0)]
		public byte ActiveStates;
	}

	public new const string __ObjectPath = "/Script/SMSystem.SMStateMachineInstance";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Children;

	private TArray<USMStateInstance_Base>? _Children;

	internal static int __PropertyOffset_TransitionList;

	private TArray<USMTransitionInstance>? _TransitionList;

	private static nint __SetWaitForEndState_NativeFunctionPtr;

	private static nint __SetReuseIfNotEndState_NativeFunctionPtr;

	private static nint __SetReuseCurrentState_NativeFunctionPtr;

	private static nint __GetWaitForEndState_NativeFunctionPtr;

	private static nint __GetStateMachineReference_NativeFunctionPtr;

	private static nint __GetReuseIfNotEndState_NativeFunctionPtr;

	private static nint __GetReuseCurrentState_NativeFunctionPtr;

	private static nint __GetEntryStates_NativeFunctionPtr;

	private static nint __GetContainedStateByName_NativeFunctionPtr;

	private static nint __GetAllStateInstances_NativeFunctionPtr;

	private static nint __GetActiveStates_NativeFunctionPtr;

	public TArray<USMStateInstance_Base> Children
	{
		get
		{
			FastCheckIsValid();
			return _Children ?? (_Children = new TArray<USMStateInstance_Base>(NativePtr + __PropertyOffset_Children, this));
		}
		set
		{
			Children.CopyAssign(value);
		}
	}

	public TArray<USMTransitionInstance> TransitionList
	{
		get
		{
			FastCheckIsValid();
			return _TransitionList ?? (_TransitionList = new TArray<USMTransitionInstance>(NativePtr + __PropertyOffset_TransitionList, this));
		}
		set
		{
			TransitionList.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USMStateMachineInstance()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USMStateMachineInstance(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetWaitForEndState(bool bValue)
	{
		__SetWaitForEndState_FunctionParams* ptr = (__SetWaitForEndState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetWaitForEndState_NativeFunctionPtr, ptr);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetWaitForEndState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetReuseIfNotEndState(bool bValue)
	{
		__SetReuseIfNotEndState_FunctionParams* ptr = (__SetReuseIfNotEndState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetReuseIfNotEndState_NativeFunctionPtr, ptr);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetReuseIfNotEndState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void SetReuseCurrentState(bool bValue)
	{
		__SetReuseCurrentState_FunctionParams* ptr = (__SetReuseCurrentState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetReuseCurrentState_NativeFunctionPtr, ptr);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetReuseCurrentState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool GetWaitForEndState()
	{
		__GetWaitForEndState_FunctionParams* ptr = (__GetWaitForEndState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetWaitForEndState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetWaitForEndState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USMInstance? GetStateMachineReference()
	{
		__GetStateMachineReference_FunctionParams* ptr = (__GetStateMachineReference_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStateMachineReference_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStateMachineReference_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe bool GetReuseIfNotEndState()
	{
		__GetReuseIfNotEndState_FunctionParams* ptr = (__GetReuseIfNotEndState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetReuseIfNotEndState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetReuseIfNotEndState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool GetReuseCurrentState()
	{
		__GetReuseCurrentState_FunctionParams* ptr = (__GetReuseCurrentState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetReuseCurrentState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetReuseCurrentState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void GetEntryStates(ref TArray<USMStateInstance_Base>? EntryStates)
	{
		__GetEntryStates_FunctionParams* ptr = (__GetEntryStates_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetEntryStates_NativeFunctionPtr, ptr);
		TArray<USMStateInstance_Base>? obj = EntryStates;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->EntryStates));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetEntryStates_NativeFunctionPtr, ptr);
		EntryStates?.MoveAssign((nint)(&ptr->EntryStates));
		UnrealReflectionUtils.DestroyStruct(__GetEntryStates_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe USMStateInstance_Base? GetContainedStateByName(string StateName)
	{
		__GetContainedStateByName_FunctionParams* ptr = (__GetContainedStateByName_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetContainedStateByName_NativeFunctionPtr, ptr);
		FString.CopyFrom(&ptr->StateName, StateName);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetContainedStateByName_NativeFunctionPtr, ptr);
		USMStateInstance_Base? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetContainedStateByName_NativeFunctionPtr, ptr);
		return orCreateUObjectByNativePointer;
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
	public unsafe void GetActiveStates(ref TArray<USMStateInstance_Base>? ActiveStates)
	{
		__GetActiveStates_FunctionParams* ptr = (__GetActiveStates_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetActiveStates_NativeFunctionPtr, ptr);
		TArray<USMStateInstance_Base>? obj = ActiveStates;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->ActiveStates));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetActiveStates_NativeFunctionPtr, ptr);
		ActiveStates?.MoveAssign((nint)(&ptr->ActiveStates));
		UnrealReflectionUtils.DestroyStruct(__GetActiveStates_NativeFunctionPtr, ptr);
	}

	static USMStateMachineInstance()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SMSystem.SMStateMachineInstance");
	}

	protected USMStateMachineInstance(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
