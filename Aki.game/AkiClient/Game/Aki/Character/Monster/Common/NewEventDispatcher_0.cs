using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Monster.Common;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class NewEventDispatcher_0 : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Monster/Common/ABP_MonsterCommon.ABP_MonsterCommon_C:NewEventDispatcher_0__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (ABP_MonsterCommon_C.__NewEventDispatcher_0__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			ABP_MonsterCommon_C.__NewEventDispatcher_0__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/Character/Monster/Common/ABP_MonsterCommon.ABP_MonsterCommon_C:NewEventDispatcher_0__DelegateSignature");
		}
		return ABP_MonsterCommon_C.__NewEventDispatcher_0__DelegateSignature_NativeFunctionPtr;
	}

	public NewEventDispatcher_0()
	{
	}

	public NewEventDispatcher_0(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public NewEventDispatcher_0(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action) ?? ((Action)Delegate.CreateDelegate(typeof(Action), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action Callback)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (RegisterId == 0)
		{
			CallbackType val = _003C_003EO._003C0_003E__OnScriptCallback;
			if (val == null)
			{
				CallbackType val2 = OnScriptCallback;
				_003C_003EO._003C0_003E__OnScriptCallback = val2;
				val = val2;
			}
			RegisterId = UnrealScriptDelegate.RegisterDelegate(val);
		}
		((FMulticastScriptDelegate)this).Add((Delegate)Callback, RegisterId);
	}

	public void Remove(Action Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast()
	{
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)null);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action) ?? throw new ArgumentException(target?.GetType().ToString()))();
	}
}
