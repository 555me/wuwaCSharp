using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIExtendToggleWithEventDataDynamicDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FLGUIExtendToggleWithEventDataDynamicDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public EToggleState State;

		[FieldOffset(8)]
		public nint eventData;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIExtendToggleWithEventDataDynamicDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIExtendToggleWithEventDataDynamicDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIExtendToggleWithEventDataDynamicDelegate()
	{
	}

	public FLGUIExtendToggleWithEventDataDynamicDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIExtendToggleWithEventDataDynamicDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<EToggleState, ULGUIPointerEventData>) ?? ((Action<EToggleState, ULGUIPointerEventData>)Delegate.CreateDelegate(typeof(Action<EToggleState, ULGUIPointerEventData>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<EToggleState, ULGUIPointerEventData?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(EToggleState State, ULGUIPointerEventData? eventData)
	{
		__FLGUIExtendToggleWithEventDataDynamicDelegate_DelegateParams* ptr = (__FLGUIExtendToggleWithEventDataDynamicDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->State = State;
		ptr->eventData = eventData?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<EToggleState, ULGUIPointerEventData>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(((__FLGUIExtendToggleWithEventDataDynamicDelegate_DelegateParams*)__Parameters)->eventData), arg1: ((__FLGUIExtendToggleWithEventDataDynamicDelegate_DelegateParams*)__Parameters)->State);
	}
}
