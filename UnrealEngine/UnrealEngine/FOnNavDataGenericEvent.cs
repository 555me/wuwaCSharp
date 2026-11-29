using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnNavDataGenericEvent : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnNavDataGenericEvent_DelegateParams
	{
		[FieldOffset(0)]
		public nint NavData;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/NavigationSystem.OnNavDataGenericEvent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/NavigationSystem.OnNavDataGenericEvent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnNavDataGenericEvent()
	{
	}

	public FOnNavDataGenericEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnNavDataGenericEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<ANavigationData>) ?? ((Action<ANavigationData>)Delegate.CreateDelegate(typeof(Action<ANavigationData>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<ANavigationData?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<ANavigationData?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(ANavigationData? NavData)
	{
		__FOnNavDataGenericEvent_DelegateParams* ptr = (__FOnNavDataGenericEvent_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->NavData = NavData?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<ANavigationData> obj = (target as Action<ANavigationData>) ?? throw new ArgumentException(target?.GetType().ToString());
		ANavigationData orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ANavigationData>(((__FOnNavDataGenericEvent_DelegateParams*)__Parameters)->NavData);
		obj(orCreateUObjectByNativePointer);
	}
}
