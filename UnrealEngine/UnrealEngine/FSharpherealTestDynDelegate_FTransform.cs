using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FSharpherealTestDynDelegate_FTransform : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 144)]
	private ref struct __FSharpherealTestDynDelegate_FTransform_DelegateParams
	{
		[FieldOffset(0)]
		public FTransform A;

		[FieldOffset(48)]
		public FTransform B;

		[FieldOffset(96)]
		public FTransform __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestDynDelegate_FTransform__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SharpherealTest.SharpherealTestDynDelegate_FTransform__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSharpherealTestDynDelegate_FTransform()
	{
	}

	public FSharpherealTestDynDelegate_FTransform(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestDynDelegate_FTransform(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<FTransform, FTransform, FTransform>) ?? ((Func<FTransform, FTransform, FTransform>)Delegate.CreateDelegate(typeof(Func<FTransform, FTransform, FTransform>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<FTransform, FTransform, FTransform> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe FTransform Execute(in FTransform A, in FTransform B)
	{
		__FSharpherealTestDynDelegate_FTransform_DelegateParams* ptr = (__FSharpherealTestDynDelegate_FTransform_DelegateParams*)(((long)stackalloc byte[159] + 15L) & -16);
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
		FTransform _Result = ((target as Func<FTransform, FTransform, FTransform>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FSharpherealTestDynDelegate_FTransform_DelegateParams*)__Parameters)->A, ((__FSharpherealTestDynDelegate_FTransform_DelegateParams*)__Parameters)->B);
		((__FSharpherealTestDynDelegate_FTransform_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
