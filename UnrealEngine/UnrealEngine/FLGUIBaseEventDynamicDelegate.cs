using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIBaseEventDynamicDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FLGUIBaseEventDynamicDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint eventData;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIBaseEventDynamicDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIBaseEventDynamicDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIBaseEventDynamicDelegate()
	{
	}

	public FLGUIBaseEventDynamicDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIBaseEventDynamicDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<ULGUIBaseEventData>) ?? ((Action<ULGUIBaseEventData>)Delegate.CreateDelegate(typeof(Action<ULGUIBaseEventData>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<ULGUIBaseEventData?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(ULGUIBaseEventData? eventData)
	{
		__FLGUIBaseEventDynamicDelegate_DelegateParams* ptr = (__FLGUIBaseEventDynamicDelegate_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->eventData = eventData?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<ULGUIBaseEventData> obj = (target as Action<ULGUIBaseEventData>) ?? throw new ArgumentException(target?.GetType().ToString());
		ULGUIBaseEventData orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIBaseEventData>(((__FLGUIBaseEventDynamicDelegate_DelegateParams*)__Parameters)->eventData);
		obj(orCreateUObjectByNativePointer);
	}
}
