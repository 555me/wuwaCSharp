using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIScrollbarDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FLGUIScrollbarDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint ScrollbarComponent;

		[FieldOffset(8)]
		public bool ativeOrInactive;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIScrollbarDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIScrollbarDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIScrollbarDelegate()
	{
	}

	public FLGUIScrollbarDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIScrollbarDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UUIScrollbarComponent, bool>) ?? ((Action<UUIScrollbarComponent, bool>)Delegate.CreateDelegate(typeof(Action<UUIScrollbarComponent, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UUIScrollbarComponent?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UUIScrollbarComponent? ScrollbarComponent, bool ativeOrInactive)
	{
		__FLGUIScrollbarDelegate_DelegateParams* ptr = (__FLGUIScrollbarDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->ScrollbarComponent = ScrollbarComponent?.NativePtr ?? IntPtr.Zero;
		ptr->ativeOrInactive = ativeOrInactive;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UUIScrollbarComponent, bool> obj = (target as Action<UUIScrollbarComponent, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		UUIScrollbarComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIScrollbarComponent>(((__FLGUIScrollbarDelegate_DelegateParams*)__Parameters)->ScrollbarComponent);
		obj(orCreateUObjectByNativePointer, ((__FLGUIScrollbarDelegate_DelegateParams*)__Parameters)->ativeOrInactive);
	}
}
