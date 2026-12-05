using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnTransitionEnteredSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnTransitionEnteredSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint TransitionInstance;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SMSystem.OnTransitionEnteredSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SMSystem.OnTransitionEnteredSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnTransitionEnteredSignature()
	{
	}

	public FOnTransitionEnteredSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnTransitionEnteredSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<USMTransitionInstance>) ?? ((Action<USMTransitionInstance>)Delegate.CreateDelegate(typeof(Action<USMTransitionInstance>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<USMTransitionInstance?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<USMTransitionInstance?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(USMTransitionInstance? TransitionInstance)
	{
		__FOnTransitionEnteredSignature_DelegateParams* ptr = (__FOnTransitionEnteredSignature_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->TransitionInstance = TransitionInstance?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<USMTransitionInstance> obj = (target as Action<USMTransitionInstance>) ?? throw new ArgumentException(target?.GetType().ToString());
		USMTransitionInstance orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USMTransitionInstance>(((__FOnTransitionEnteredSignature_DelegateParams*)__Parameters)->TransitionInstance);
		obj(orCreateUObjectByNativePointer);
	}
}
