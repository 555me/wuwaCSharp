using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnToggleGroupActivationChanged : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnToggleGroupActivationChanged_DelegateParams
	{
		[FieldOffset(0)]
		public nint Toggle;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.OnToggleGroupActivationChanged__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.OnToggleGroupActivationChanged__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnToggleGroupActivationChanged()
	{
	}

	public FOnToggleGroupActivationChanged(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnToggleGroupActivationChanged(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UUIExtendToggle>) ?? ((Action<UUIExtendToggle>)Delegate.CreateDelegate(typeof(Action<UUIExtendToggle>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UUIExtendToggle?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<UUIExtendToggle?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UUIExtendToggle? Toggle)
	{
		__FOnToggleGroupActivationChanged_DelegateParams* ptr = (__FOnToggleGroupActivationChanged_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Toggle = Toggle?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UUIExtendToggle> obj = (target as Action<UUIExtendToggle>) ?? throw new ArgumentException(target?.GetType().ToString());
		UUIExtendToggle orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIExtendToggle>(((__FOnToggleGroupActivationChanged_DelegateParams*)__Parameters)->Toggle);
		obj(orCreateUObjectByNativePointer);
	}
}
