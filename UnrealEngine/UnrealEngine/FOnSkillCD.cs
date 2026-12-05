using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnSkillCD : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnSkillCD_DelegateParams
	{
		[FieldOffset(0)]
		public int skillIndex;

		[FieldOffset(4)]
		public float cd;
	}

	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Entity_AssistMachine:OnSkillCD__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (AKSC_Entity_AssistMachine.__OnSkillCD__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			AKSC_Entity_AssistMachine.__OnSkillCD__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSimpleCombat.KSC_Entity_AssistMachine:OnSkillCD__DelegateSignature");
		}
		return AKSC_Entity_AssistMachine.__OnSkillCD__DelegateSignature_NativeFunctionPtr;
	}

	public FOnSkillCD()
	{
	}

	public FOnSkillCD(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnSkillCD(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, float>) ?? ((Action<int, float>)Delegate.CreateDelegate(typeof(Action<int, float>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, float> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int skillIndex, float cd)
	{
		__FOnSkillCD_DelegateParams* ptr = (__FOnSkillCD_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->skillIndex = skillIndex;
		ptr->cd = cd;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, float>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnSkillCD_DelegateParams*)__Parameters)->skillIndex, ((__FOnSkillCD_DelegateParams*)__Parameters)->cd);
	}
}
