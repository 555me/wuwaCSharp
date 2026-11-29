using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FSharpherealTestDynDelegate0 : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	private ref struct __FSharpherealTestDynDelegate0_DelegateParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestDynDelegate0__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SharpherealTest.SharpherealTestDynDelegate0__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSharpherealTestDynDelegate0()
	{
	}

	public FSharpherealTestDynDelegate0(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestDynDelegate0(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<int>) ?? ((Func<int>)Delegate.CreateDelegate(typeof(Func<int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe int Execute()
	{
		__FSharpherealTestDynDelegate0_DelegateParams* ptr = (__FSharpherealTestDynDelegate0_DelegateParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		int _Result = ((target as Func<int>) ?? throw new ArgumentException(target?.GetType().ToString()))();
		((__FSharpherealTestDynDelegate0_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
