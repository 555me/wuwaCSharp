using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnShape2DSkillStateChange : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnShape2DSkillStateChange_DelegateParams
	{
		[FieldOffset(0)]
		public int SkillIndex;

		[FieldOffset(4)]
		public EKSC_Skill_State State;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSimpleCombat.OnShape2DSkillStateChange__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSimpleCombat.OnShape2DSkillStateChange__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnShape2DSkillStateChange()
	{
	}

	public FOnShape2DSkillStateChange(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnShape2DSkillStateChange(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, EKSC_Skill_State>) ?? ((Action<int, EKSC_Skill_State>)Delegate.CreateDelegate(typeof(Action<int, EKSC_Skill_State>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, EKSC_Skill_State> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int SkillIndex, EKSC_Skill_State State)
	{
		__FOnShape2DSkillStateChange_DelegateParams* ptr = (__FOnShape2DSkillStateChange_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SkillIndex = SkillIndex;
		ptr->State = State;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, EKSC_Skill_State>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnShape2DSkillStateChange_DelegateParams*)__Parameters)->SkillIndex, ((__FOnShape2DSkillStateChange_DelegateParams*)__Parameters)->State);
	}
}
