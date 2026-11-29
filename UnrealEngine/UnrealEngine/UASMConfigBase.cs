using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SMSystem.ASMConfigBase")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public abstract class UASMConfigBase : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __CanUseInAnimStateMachine_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/SMSystem.ASMConfigBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __CanUseInAnimStateMachine_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	[SkipLocalsInit]
	public unsafe virtual bool CanUseInAnimStateMachine()
	{
		__CanUseInAnimStateMachine_FunctionParams* ptr = (__CanUseInAnimStateMachine_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CanUseInAnimStateMachine_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __CanUseInAnimStateMachine_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual bool CanUseInAnimStateMachine_Implementation()
	{
		__CanUseInAnimStateMachine_FunctionParams* ptr = (__CanUseInAnimStateMachine_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__CanUseInAnimStateMachine_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __CanUseInAnimStateMachine_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UASMConfigBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/SMSystem.ASMConfigBase");
	}

	protected UASMConfigBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UASMConfigBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
