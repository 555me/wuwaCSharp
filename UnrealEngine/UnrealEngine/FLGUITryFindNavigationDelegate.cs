using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUITryFindNavigationDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FLGUITryFindNavigationDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public ELGUINavigationDirection direction;

		[FieldOffset(8)]
		public nint SelectableComponent;

		[FieldOffset(16)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUITryFindNavigationDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUITryFindNavigationDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUITryFindNavigationDelegate()
	{
	}

	public FLGUITryFindNavigationDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUITryFindNavigationDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<ELGUINavigationDirection, UUISelectableComponent, USceneComponent>) ?? ((Func<ELGUINavigationDirection, UUISelectableComponent, USceneComponent>)Delegate.CreateDelegate(typeof(Func<ELGUINavigationDirection, UUISelectableComponent, USceneComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<ELGUINavigationDirection, UUISelectableComponent?, USceneComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe USceneComponent? Execute(ELGUINavigationDirection direction, UUISelectableComponent? SelectableComponent)
	{
		__FLGUITryFindNavigationDelegate_DelegateParams* ptr = (__FLGUITryFindNavigationDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->direction = direction;
		ptr->SelectableComponent = SelectableComponent?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((__FLGUITryFindNavigationDelegate_DelegateParams*)__Parameters)->__Result = ((target as Func<ELGUINavigationDirection, UUISelectableComponent, USceneComponent>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<UUISelectableComponent>(((__FLGUITryFindNavigationDelegate_DelegateParams*)__Parameters)->SelectableComponent), arg1: ((__FLGUITryFindNavigationDelegate_DelegateParams*)__Parameters)->direction)?.NativePtr ?? IntPtr.Zero;
	}
}
