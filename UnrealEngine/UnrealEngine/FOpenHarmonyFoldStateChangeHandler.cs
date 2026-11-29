using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOpenHarmonyFoldStateChangeHandler : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	private ref struct __FOpenHarmonyFoldStateChangeHandler_DelegateParams
	{
		[FieldOffset(0)]
		public bool bIsFolded;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OpenHarmonyFoldStateChangeHandler__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OpenHarmonyFoldStateChangeHandler__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOpenHarmonyFoldStateChangeHandler()
	{
	}

	public FOpenHarmonyFoldStateChangeHandler(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOpenHarmonyFoldStateChangeHandler(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<bool>) ?? ((Action<bool>)Delegate.CreateDelegate(typeof(Action<bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(bool bIsFolded)
	{
		__FOpenHarmonyFoldStateChangeHandler_DelegateParams* ptr = (__FOpenHarmonyFoldStateChangeHandler_DelegateParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bIsFolded = bIsFolded;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOpenHarmonyFoldStateChangeHandler_DelegateParams*)__Parameters)->bIsFolded);
	}
}
