using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FAsyncTraceDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FAsyncTraceDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public bool Result;

		[FieldOffset(8)]
		public nint Element;

		[FieldOffset(16)]
		public double Frame;

		[FieldOffset(24)]
		public double Index;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroData.AsyncTraceDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroData.AsyncTraceDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FAsyncTraceDelegate()
	{
	}

	public FAsyncTraceDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAsyncTraceDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<bool, UTraceBaseElement, double, double>) ?? ((Action<bool, UTraceBaseElement, double, double>)Delegate.CreateDelegate(typeof(Action<bool, UTraceBaseElement, double, double>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<bool, UTraceBaseElement?, double, double> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(bool Result, UTraceBaseElement? Element, double Frame, double Index)
	{
		__FAsyncTraceDelegate_DelegateParams* ptr = (__FAsyncTraceDelegate_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Result = Result;
		ptr->Element = Element?.NativePtr ?? IntPtr.Zero;
		ptr->Frame = Frame;
		ptr->Index = Index;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, UTraceBaseElement, double, double>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<UTraceBaseElement>(((__FAsyncTraceDelegate_DelegateParams*)__Parameters)->Element), arg1: ((__FAsyncTraceDelegate_DelegateParams*)__Parameters)->Result, arg3: ((__FAsyncTraceDelegate_DelegateParams*)__Parameters)->Frame, arg4: ((__FAsyncTraceDelegate_DelegateParams*)__Parameters)->Index);
	}
}
