using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIDrawableEvent_Class_DynamicDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FLGUIDrawableEvent_Class_DynamicDelegate_ScriptDelegate(UClassStackOnlyPtr value);

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FLGUIDrawableEvent_Class_DynamicDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public UClassStackOnlyPtr value;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIDrawableEvent_Class_DynamicDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIDrawableEvent_Class_DynamicDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIDrawableEvent_Class_DynamicDelegate()
	{
	}

	public FLGUIDrawableEvent_Class_DynamicDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIDrawableEvent_Class_DynamicDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FLGUIDrawableEvent_Class_DynamicDelegate_ScriptDelegate) ?? ((FLGUIDrawableEvent_Class_DynamicDelegate_ScriptDelegate)Delegate.CreateDelegate(typeof(FLGUIDrawableEvent_Class_DynamicDelegate_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FLGUIDrawableEvent_Class_DynamicDelegate_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UClassStackOnlyPtr value)
	{
		__FLGUIDrawableEvent_Class_DynamicDelegate_DelegateParams* ptr = (__FLGUIDrawableEvent_Class_DynamicDelegate_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->value = value;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as FLGUIDrawableEvent_Class_DynamicDelegate_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FLGUIDrawableEvent_Class_DynamicDelegate_DelegateParams*)__Parameters)->value);
	}
}
