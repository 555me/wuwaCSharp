using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIDrawableEvent_Int32_DynamicDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	private ref struct __FLGUIDrawableEvent_Int32_DynamicDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int value;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIDrawableEvent_Int32_DynamicDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIDrawableEvent_Int32_DynamicDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIDrawableEvent_Int32_DynamicDelegate()
	{
	}

	public FLGUIDrawableEvent_Int32_DynamicDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIDrawableEvent_Int32_DynamicDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int>) ?? ((Action<int>)Delegate.CreateDelegate(typeof(Action<int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int value)
	{
		__FLGUIDrawableEvent_Int32_DynamicDelegate_DelegateParams* ptr = (__FLGUIDrawableEvent_Int32_DynamicDelegate_DelegateParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->value = value;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FLGUIDrawableEvent_Int32_DynamicDelegate_DelegateParams*)__Parameters)->value);
	}
}
