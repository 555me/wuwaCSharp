using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnStateUpdateSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnStateUpdateSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint StateInstance;

		[FieldOffset(8)]
		public float DeltaSeconds;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SMSystem.OnStateUpdateSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SMSystem.OnStateUpdateSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnStateUpdateSignature()
	{
	}

	public FOnStateUpdateSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnStateUpdateSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<USMStateInstance_Base, float>) ?? ((Action<USMStateInstance_Base, float>)Delegate.CreateDelegate(typeof(Action<USMStateInstance_Base, float>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<USMStateInstance_Base?, float> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<USMStateInstance_Base?, float> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(USMStateInstance_Base? StateInstance, float DeltaSeconds)
	{
		__FOnStateUpdateSignature_DelegateParams* ptr = (__FOnStateUpdateSignature_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->StateInstance = StateInstance?.NativePtr ?? IntPtr.Zero;
		ptr->DeltaSeconds = DeltaSeconds;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<USMStateInstance_Base, float> obj = (target as Action<USMStateInstance_Base, float>) ?? throw new ArgumentException(target?.GetType().ToString());
		USMStateInstance_Base orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USMStateInstance_Base>(((__FOnStateUpdateSignature_DelegateParams*)__Parameters)->StateInstance);
		obj(orCreateUObjectByNativePointer, ((__FOnStateUpdateSignature_DelegateParams*)__Parameters)->DeltaSeconds);
	}
}
