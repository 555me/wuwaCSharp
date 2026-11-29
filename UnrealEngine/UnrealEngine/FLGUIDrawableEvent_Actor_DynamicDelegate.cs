using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIDrawableEvent_Actor_DynamicDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FLGUIDrawableEvent_Actor_DynamicDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint value;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIDrawableEvent_Actor_DynamicDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIDrawableEvent_Actor_DynamicDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIDrawableEvent_Actor_DynamicDelegate()
	{
	}

	public FLGUIDrawableEvent_Actor_DynamicDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIDrawableEvent_Actor_DynamicDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<AActor>) ?? ((Action<AActor>)Delegate.CreateDelegate(typeof(Action<AActor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<AActor?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(AActor? value)
	{
		__FLGUIDrawableEvent_Actor_DynamicDelegate_DelegateParams* ptr = (__FLGUIDrawableEvent_Actor_DynamicDelegate_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->value = value?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AActor> obj = (target as Action<AActor>) ?? throw new ArgumentException(target?.GetType().ToString());
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FLGUIDrawableEvent_Actor_DynamicDelegate_DelegateParams*)__Parameters)->value);
		obj(orCreateUObjectByNativePointer);
	}
}
