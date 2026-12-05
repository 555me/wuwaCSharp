using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUISelectableDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FLGUISelectableDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint SelectableComponent;

		[FieldOffset(8)]
		public bool bCreate;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUISelectableDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUISelectableDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUISelectableDelegate()
	{
	}

	public FLGUISelectableDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUISelectableDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UUISelectableComponent, bool>) ?? ((Action<UUISelectableComponent, bool>)Delegate.CreateDelegate(typeof(Action<UUISelectableComponent, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UUISelectableComponent?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UUISelectableComponent? SelectableComponent, bool bCreate)
	{
		__FLGUISelectableDelegate_DelegateParams* ptr = (__FLGUISelectableDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SelectableComponent = SelectableComponent?.NativePtr ?? IntPtr.Zero;
		ptr->bCreate = bCreate;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UUISelectableComponent, bool> obj = (target as Action<UUISelectableComponent, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		UUISelectableComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UUISelectableComponent>(((__FLGUISelectableDelegate_DelegateParams*)__Parameters)->SelectableComponent);
		obj(orCreateUObjectByNativePointer, ((__FLGUISelectableDelegate_DelegateParams*)__Parameters)->bCreate);
	}
}
