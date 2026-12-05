using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIFindDefaultNavigationDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FLGUIFindDefaultNavigationDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public ELGUINavigationDirection direction;

		[FieldOffset(8)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIFindDefaultNavigationDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIFindDefaultNavigationDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIFindDefaultNavigationDelegate()
	{
	}

	public FLGUIFindDefaultNavigationDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIFindDefaultNavigationDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<ELGUINavigationDirection, USceneComponent>) ?? ((Func<ELGUINavigationDirection, USceneComponent>)Delegate.CreateDelegate(typeof(Func<ELGUINavigationDirection, USceneComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<ELGUINavigationDirection, USceneComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe USceneComponent? Execute(ELGUINavigationDirection direction)
	{
		__FLGUIFindDefaultNavigationDelegate_DelegateParams* ptr = (__FLGUIFindDefaultNavigationDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->direction = direction;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((__FLGUIFindDefaultNavigationDelegate_DelegateParams*)__Parameters)->__Result = ((target as Func<ELGUINavigationDirection, USceneComponent>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FLGUIFindDefaultNavigationDelegate_DelegateParams*)__Parameters)->direction)?.NativePtr ?? IntPtr.Zero;
	}
}
