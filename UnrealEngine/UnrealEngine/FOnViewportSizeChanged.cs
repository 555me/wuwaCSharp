using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnViewportSizeChanged : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnViewportSizeChanged_DelegateParams
	{
		[FieldOffset(0)]
		public FIntPoint NewViewportSize;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.OnViewportSizeChanged__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.OnViewportSizeChanged__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnViewportSizeChanged()
	{
	}

	public FOnViewportSizeChanged(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnViewportSizeChanged(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FIntPoint>) ?? ((Action<FIntPoint>)Delegate.CreateDelegate(typeof(Action<FIntPoint>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FIntPoint> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(FIntPoint NewViewportSize)
	{
		__FOnViewportSizeChanged_DelegateParams* ptr = (__FOnViewportSizeChanged_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->NewViewportSize = NewViewportSize;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FIntPoint>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnViewportSizeChanged_DelegateParams*)__Parameters)->NewViewportSize);
	}
}
