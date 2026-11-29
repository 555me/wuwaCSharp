using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIExtendToggleDynamicDelegateOneParams : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FLGUIExtendToggleDynamicDelegateOneParams_DelegateParams
	{
		[FieldOffset(0)]
		public nint eventData;

		[FieldOffset(8)]
		public bool __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIExtendToggleDynamicDelegateOneParams__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIExtendToggleDynamicDelegateOneParams__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIExtendToggleDynamicDelegateOneParams()
	{
	}

	public FLGUIExtendToggleDynamicDelegateOneParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIExtendToggleDynamicDelegateOneParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<ULGUIPointerEventData, bool>) ?? ((Func<ULGUIPointerEventData, bool>)Delegate.CreateDelegate(typeof(Func<ULGUIPointerEventData, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<ULGUIPointerEventData?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe bool Execute(ULGUIPointerEventData? eventData)
	{
		__FLGUIExtendToggleDynamicDelegateOneParams_DelegateParams* ptr = (__FLGUIExtendToggleDynamicDelegateOneParams_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->eventData = eventData?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<ULGUIPointerEventData, bool> obj = (target as Func<ULGUIPointerEventData, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		ULGUIPointerEventData orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(((__FLGUIExtendToggleDynamicDelegateOneParams_DelegateParams*)__Parameters)->eventData);
		bool _Result = obj(orCreateUObjectByNativePointer);
		((__FLGUIExtendToggleDynamicDelegateOneParams_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
