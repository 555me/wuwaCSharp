using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.StateMachine;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_ActionResetPart.BP_SM_ActionResetPart_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SM_ActionResetPart_C : UASMAction, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __CanUseInAnimStateMachine_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_ActionResetPart.BP_SM_ActionResetPart_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_部位名;

	internal static int __PropertyOffset_重置激活;

	internal static int __PropertyOffset_重置血量;

	private static nint __CanUseInAnimStateMachine_NativeFunctionPtr;

	public unsafe string 部位名
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位名));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位名), value);
		}
	}

	public unsafe bool 重置激活
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_重置激活);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_重置激活) = value;
		}
	}

	public unsafe bool 重置血量
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_重置血量);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_重置血量) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_ActionResetPart.BP_SM_ActionResetPart_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SM_ActionResetPart_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SM_ActionResetPart_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe override bool CanUseInAnimStateMachine()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__CanUseInAnimStateMachine_FunctionParams* ptr = (__CanUseInAnimStateMachine_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CanUseInAnimStateMachine_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CanUseInAnimStateMachine_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe override bool CanUseInAnimStateMachine_Implementation()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__CanUseInAnimStateMachine_FunctionParams* ptr = (__CanUseInAnimStateMachine_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CanUseInAnimStateMachine_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __CanUseInAnimStateMachine_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	protected BP_SM_ActionResetPart_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
