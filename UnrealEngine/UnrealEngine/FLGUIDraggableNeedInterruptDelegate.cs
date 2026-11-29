using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIDraggableNeedInterruptDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FLGUIDraggableNeedInterruptDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint eventData;

		[FieldOffset(8)]
		public bool __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIDraggableNeedInterruptDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIDraggableNeedInterruptDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIDraggableNeedInterruptDelegate()
	{
	}

	public FLGUIDraggableNeedInterruptDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIDraggableNeedInterruptDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<ULGUIBaseEventData, bool>) ?? ((Func<ULGUIBaseEventData, bool>)Delegate.CreateDelegate(typeof(Func<ULGUIBaseEventData, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<ULGUIBaseEventData?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe bool Execute(ULGUIBaseEventData? eventData)
	{
		__FLGUIDraggableNeedInterruptDelegate_DelegateParams* ptr = (__FLGUIDraggableNeedInterruptDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->eventData = eventData?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<ULGUIBaseEventData, bool> obj = (target as Func<ULGUIBaseEventData, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		ULGUIBaseEventData orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIBaseEventData>(((__FLGUIDraggableNeedInterruptDelegate_DelegateParams*)__Parameters)->eventData);
		bool _Result = obj(orCreateUObjectByNativePointer);
		((__FLGUIDraggableNeedInterruptDelegate_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
