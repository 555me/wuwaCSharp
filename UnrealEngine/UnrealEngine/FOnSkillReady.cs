using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;

namespace UnrealEngine;

public sealed class FOnSkillReady : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Entity_AssistMachine:OnSkillReady__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (AKSC_Entity_AssistMachine.__OnSkillReady__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			AKSC_Entity_AssistMachine.__OnSkillReady__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSimpleCombat.KSC_Entity_AssistMachine:OnSkillReady__DelegateSignature");
		}
		return AKSC_Entity_AssistMachine.__OnSkillReady__DelegateSignature_NativeFunctionPtr;
	}

	public FOnSkillReady()
	{
	}

	public FOnSkillReady(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnSkillReady(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action) ?? ((Action)Delegate.CreateDelegate(typeof(Action), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute()
	{
		ExecuteInternal(null);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action) ?? throw new ArgumentException(target?.GetType().ToString()))();
	}
}
