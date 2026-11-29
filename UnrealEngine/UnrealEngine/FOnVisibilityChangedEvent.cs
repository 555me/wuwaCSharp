using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnVisibilityChangedEvent : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	private ref struct __FOnVisibilityChangedEvent_DelegateParams
	{
		[FieldOffset(0)]
		public ESlateVisibility InVisibility;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/UMG.OnVisibilityChangedEvent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.OnVisibilityChangedEvent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnVisibilityChangedEvent()
	{
	}

	public FOnVisibilityChangedEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnVisibilityChangedEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<ESlateVisibility>) ?? ((Action<ESlateVisibility>)Delegate.CreateDelegate(typeof(Action<ESlateVisibility>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<ESlateVisibility> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<ESlateVisibility> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(ESlateVisibility InVisibility)
	{
		__FOnVisibilityChangedEvent_DelegateParams* ptr = (__FOnVisibilityChangedEvent_DelegateParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->InVisibility = InVisibility;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<ESlateVisibility>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnVisibilityChangedEvent_DelegateParams*)__Parameters)->InVisibility);
	}
}
