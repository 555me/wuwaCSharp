using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnForceFeedbackFinished : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnForceFeedbackFinished_DelegateParams
	{
		[FieldOffset(0)]
		public nint ForceFeedbackComponent;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.OnForceFeedbackFinished__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.OnForceFeedbackFinished__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnForceFeedbackFinished()
	{
	}

	public FOnForceFeedbackFinished(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnForceFeedbackFinished(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UForceFeedbackComponent>) ?? ((Action<UForceFeedbackComponent>)Delegate.CreateDelegate(typeof(Action<UForceFeedbackComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UForceFeedbackComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<UForceFeedbackComponent?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UForceFeedbackComponent? ForceFeedbackComponent)
	{
		__FOnForceFeedbackFinished_DelegateParams* ptr = (__FOnForceFeedbackFinished_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->ForceFeedbackComponent = ForceFeedbackComponent?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UForceFeedbackComponent> obj = (target as Action<UForceFeedbackComponent>) ?? throw new ArgumentException(target?.GetType().ToString());
		UForceFeedbackComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UForceFeedbackComponent>(((__FOnForceFeedbackFinished_DelegateParams*)__Parameters)->ForceFeedbackComponent);
		obj(orCreateUObjectByNativePointer);
	}
}
