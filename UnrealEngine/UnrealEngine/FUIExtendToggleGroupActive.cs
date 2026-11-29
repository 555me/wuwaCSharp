using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FUIExtendToggleGroupActive : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FUIExtendToggleGroupActive_DelegateParams
	{
		[FieldOffset(0)]
		public nint ExtendToggleGroup;

		[FieldOffset(8)]
		public bool bCreate;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.UIExtendToggleGroupActive__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.UIExtendToggleGroupActive__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FUIExtendToggleGroupActive()
	{
	}

	public FUIExtendToggleGroupActive(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FUIExtendToggleGroupActive(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UUIExtendToggleGroup, bool>) ?? ((Action<UUIExtendToggleGroup, bool>)Delegate.CreateDelegate(typeof(Action<UUIExtendToggleGroup, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UUIExtendToggleGroup?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UUIExtendToggleGroup? ExtendToggleGroup, bool bCreate)
	{
		__FUIExtendToggleGroupActive_DelegateParams* ptr = (__FUIExtendToggleGroupActive_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->ExtendToggleGroup = ExtendToggleGroup?.NativePtr ?? IntPtr.Zero;
		ptr->bCreate = bCreate;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UUIExtendToggleGroup, bool> obj = (target as Action<UUIExtendToggleGroup, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		UUIExtendToggleGroup orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIExtendToggleGroup>(((__FUIExtendToggleGroupActive_DelegateParams*)__Parameters)->ExtendToggleGroup);
		obj(orCreateUObjectByNativePointer, ((__FUIExtendToggleGroupActive_DelegateParams*)__Parameters)->bCreate);
	}
}
