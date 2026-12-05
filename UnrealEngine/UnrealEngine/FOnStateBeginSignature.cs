using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnStateBeginSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnStateBeginSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint StateInstance;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SMSystem.OnStateBeginSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SMSystem.OnStateBeginSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnStateBeginSignature()
	{
	}

	public FOnStateBeginSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnStateBeginSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<USMStateInstance_Base>) ?? ((Action<USMStateInstance_Base>)Delegate.CreateDelegate(typeof(Action<USMStateInstance_Base>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<USMStateInstance_Base?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<USMStateInstance_Base?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(USMStateInstance_Base? StateInstance)
	{
		__FOnStateBeginSignature_DelegateParams* ptr = (__FOnStateBeginSignature_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->StateInstance = StateInstance?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<USMStateInstance_Base> obj = (target as Action<USMStateInstance_Base>) ?? throw new ArgumentException(target?.GetType().ToString());
		USMStateInstance_Base orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(((__FOnStateBeginSignature_DelegateParams*)__Parameters)->StateInstance);
		obj(orCreateUObjectByNativePointer);
	}
}
