using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FEffectHandleGetOrAddEffectDynamicGroupRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FEffectHandleGetOrAddEffectDynamicGroupRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public float EffectEnableRange;

		[FieldOffset(4)]
		public FName __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.EffectHandleGetOrAddEffectDynamicGroupRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.EffectHandleGetOrAddEffectDynamicGroupRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FEffectHandleGetOrAddEffectDynamicGroupRetVal()
	{
	}

	public FEffectHandleGetOrAddEffectDynamicGroupRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEffectHandleGetOrAddEffectDynamicGroupRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<float, FName>) ?? ((Func<float, FName>)Delegate.CreateDelegate(typeof(Func<float, FName>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<float, FName> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe FName Execute(float EffectEnableRange)
	{
		__FEffectHandleGetOrAddEffectDynamicGroupRetVal_DelegateParams* ptr = (__FEffectHandleGetOrAddEffectDynamicGroupRetVal_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EffectEnableRange = EffectEnableRange;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FName _Result = ((target as Func<float, FName>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FEffectHandleGetOrAddEffectDynamicGroupRetVal_DelegateParams*)__Parameters)->EffectEnableRange);
		((__FEffectHandleGetOrAddEffectDynamicGroupRetVal_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
