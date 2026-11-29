using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnMontageBlendingOutStartedMCDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnMontageBlendingOutStartedMCDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint Montage;

		[FieldOffset(8)]
		public bool bInterrupted;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.OnMontageBlendingOutStartedMCDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.OnMontageBlendingOutStartedMCDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnMontageBlendingOutStartedMCDelegate()
	{
	}

	public FOnMontageBlendingOutStartedMCDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnMontageBlendingOutStartedMCDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UAnimMontage, bool>) ?? ((Action<UAnimMontage, bool>)Delegate.CreateDelegate(typeof(Action<UAnimMontage, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UAnimMontage?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<UAnimMontage?, bool> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UAnimMontage? Montage, bool bInterrupted)
	{
		__FOnMontageBlendingOutStartedMCDelegate_DelegateParams* ptr = (__FOnMontageBlendingOutStartedMCDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Montage = Montage?.NativePtr ?? IntPtr.Zero;
		ptr->bInterrupted = bInterrupted;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UAnimMontage, bool> obj = (target as Action<UAnimMontage, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		UAnimMontage orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimMontage>(((__FOnMontageBlendingOutStartedMCDelegate_DelegateParams*)__Parameters)->Montage);
		obj(orCreateUObjectByNativePointer, ((__FOnMontageBlendingOutStartedMCDelegate_DelegateParams*)__Parameters)->bInterrupted);
	}
}
