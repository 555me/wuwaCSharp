using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FCustomWidgetNavigationDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FCustomWidgetNavigationDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public EUINavigation Navigation;

		[FieldOffset(8)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/UMG.CustomWidgetNavigationDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.CustomWidgetNavigationDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FCustomWidgetNavigationDelegate()
	{
	}

	public FCustomWidgetNavigationDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCustomWidgetNavigationDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<EUINavigation, UWidget>) ?? ((Func<EUINavigation, UWidget>)Delegate.CreateDelegate(typeof(Func<EUINavigation, UWidget>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<EUINavigation, UWidget?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe UWidget? Execute(EUINavigation Navigation)
	{
		__FCustomWidgetNavigationDelegate_DelegateParams* ptr = (__FCustomWidgetNavigationDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Navigation = Navigation;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UWidget>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((__FCustomWidgetNavigationDelegate_DelegateParams*)__Parameters)->__Result = ((target as Func<EUINavigation, UWidget>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FCustomWidgetNavigationDelegate_DelegateParams*)__Parameters)->Navigation)?.NativePtr ?? IntPtr.Zero;
	}
}
