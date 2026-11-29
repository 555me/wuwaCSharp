using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FSharpherealTestDynDelegate_FQuat : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	private ref struct __FSharpherealTestDynDelegate_FQuat_DelegateParams
	{
		[FieldOffset(0)]
		public FQuat A;

		[FieldOffset(16)]
		public FQuat B;

		[FieldOffset(32)]
		public FQuat __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestDynDelegate_FQuat__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SharpherealTest.SharpherealTestDynDelegate_FQuat__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSharpherealTestDynDelegate_FQuat()
	{
	}

	public FSharpherealTestDynDelegate_FQuat(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestDynDelegate_FQuat(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<FQuat, FQuat, FQuat>) ?? ((Func<FQuat, FQuat, FQuat>)Delegate.CreateDelegate(typeof(Func<FQuat, FQuat, FQuat>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<FQuat, FQuat, FQuat> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe FQuat Execute(in FQuat A, in FQuat B)
	{
		__FSharpherealTestDynDelegate_FQuat_DelegateParams* ptr = (__FSharpherealTestDynDelegate_FQuat_DelegateParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->A = A;
		ptr->B = B;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FQuat _Result = ((target as Func<FQuat, FQuat, FQuat>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FSharpherealTestDynDelegate_FQuat_DelegateParams*)__Parameters)->A, ((__FSharpherealTestDynDelegate_FQuat_DelegateParams*)__Parameters)->B);
		((__FSharpherealTestDynDelegate_FQuat_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
