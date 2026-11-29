using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.SMNodeInstance")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public abstract class USMNodeInstance : UObject, IUnrealUObject, IUnrealObject, ISMInstanceInterface, IUnrealNativeInterface, IUnrealInterface
{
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

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __HasUpdated_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetTimeInState_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetStateMachineInstance_FunctionParams
	{
		[FieldOffset(0)]
		public bool bTopMostInstance;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetOwningStateMachineNodeInstance_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetNodeName_FunctionParams
	{
		[FieldOffset(0)]
		public FString __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetGuid_FunctionParams
	{
		[FieldOffset(0)]
		public FGuid __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetContext_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	internal static int __InterfaceOffset_ISMInstanceInterface;

	public new const string __ObjectPath = "/Script/SMSystem.SMNodeInstance";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TemplateGuid;

	private static nint __IsInEndState_NativeFunctionPtr;

	private static nint __IsActive_NativeFunctionPtr;

	private static nint __HasUpdated_NativeFunctionPtr;

	private static nint __GetTimeInState_NativeFunctionPtr;

	private static nint __GetStateMachineInstance_NativeFunctionPtr;

	private static nint __GetOwningStateMachineNodeInstance_NativeFunctionPtr;

	private static nint __GetNodeName_NativeFunctionPtr;

	private static nint __GetGuid_NativeFunctionPtr;

	private static nint __GetContext_NativeFunctionPtr;

	public unsafe FGuid TemplateGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_TemplateGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_TemplateGuid) = value;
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
	public unsafe bool HasUpdated()
	{
		__HasUpdated_FunctionParams* ptr = (__HasUpdated_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__HasUpdated_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __HasUpdated_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe float GetTimeInState()
	{
		__GetTimeInState_FunctionParams* ptr = (__GetTimeInState_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetTimeInState_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetTimeInState_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe USMInstance? GetStateMachineInstance(bool bTopMostInstance = false)
	{
		__GetStateMachineInstance_FunctionParams* ptr = (__GetStateMachineInstance_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetStateMachineInstance_NativeFunctionPtr, ptr);
		ptr->bTopMostInstance = bTopMostInstance;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetStateMachineInstance_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe USMStateMachineInstance? GetOwningStateMachineNodeInstance()
	{
		__GetOwningStateMachineNodeInstance_FunctionParams* ptr = (__GetOwningStateMachineNodeInstance_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetOwningStateMachineNodeInstance_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetOwningStateMachineNodeInstance_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateMachineInstance>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe string GetNodeName()
	{
		__GetNodeName_FunctionParams* ptr = (__GetNodeName_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetNodeName_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetNodeName_NativeFunctionPtr, ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(__GetNodeName_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	public unsafe FGuid GetGuid()
	{
		__GetGuid_FunctionParams* ptr = (__GetGuid_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetGuid_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetGuid_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe UObject? GetContext()
	{
		__GetContext_FunctionParams* ptr = (__GetContext_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetContext_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetContext_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(ptr->__Result);
	}

	static USMNodeInstance()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SMSystem.SMNodeInstance");
	}

	protected USMNodeInstance()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected USMNodeInstance(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
