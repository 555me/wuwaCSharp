using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLTweenRotatorSetterDynamic : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	private ref struct __FLTweenRotatorSetterDynamic_DelegateParams
	{
		[FieldOffset(0)]
		public FRotator value;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LTween.LTweenRotatorSetterDynamic__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LTween.LTweenRotatorSetterDynamic__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLTweenRotatorSetterDynamic()
	{
	}

	public FLTweenRotatorSetterDynamic(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLTweenRotatorSetterDynamic(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FRotator>) ?? ((Action<FRotator>)Delegate.CreateDelegate(typeof(Action<FRotator>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FRotator> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in FRotator value)
	{
		__FLTweenRotatorSetterDynamic_DelegateParams* ptr = (__FLTweenRotatorSetterDynamic_DelegateParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->value = value;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FRotator>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FLTweenRotatorSetterDynamic_DelegateParams*)__Parameters)->value);
	}
}
