using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnMontageStartedMCDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnMontageStartedMCDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint Montage;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.OnMontageStartedMCDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.OnMontageStartedMCDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnMontageStartedMCDelegate()
	{
	}

	public FOnMontageStartedMCDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnMontageStartedMCDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UAnimMontage>) ?? ((Action<UAnimMontage>)Delegate.CreateDelegate(typeof(Action<UAnimMontage>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UAnimMontage?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<UAnimMontage?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UAnimMontage? Montage)
	{
		__FOnMontageStartedMCDelegate_DelegateParams* ptr = (__FOnMontageStartedMCDelegate_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Montage = Montage?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UAnimMontage> obj = (target as Action<UAnimMontage>) ?? throw new ArgumentException(target?.GetType().ToString());
		UAnimMontage orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimMontage>(((__FOnMontageStartedMCDelegate_DelegateParams*)__Parameters)->Montage);
		obj(orCreateUObjectByNativePointer);
	}
}
