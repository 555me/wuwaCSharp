using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnEffectApplied : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnEffectApplied_DelegateParams
	{
		[FieldOffset(0)]
		public byte ActiveHandle;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGAS.OnEffectApplied__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGAS.OnEffectApplied__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnEffectApplied()
	{
	}

	public FOnEffectApplied(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnEffectApplied(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<FActiveGameplayEffectHandle>) ?? ((Action<FActiveGameplayEffectHandle>)Delegate.CreateDelegate(typeof(Action<FActiveGameplayEffectHandle>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<FActiveGameplayEffectHandle> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<FActiveGameplayEffectHandle> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(FActiveGameplayEffectHandle? ActiveHandle)
	{
		__FOnEffectApplied_DelegateParams* ptr = (__FOnEffectApplied_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (ActiveHandle != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FActiveGameplayEffectHandle.StaticStruct(), (nint)(&ptr->ActiveHandle), ActiveHandle.NativePtr);
		}
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FActiveGameplayEffectHandle> obj = (target as Action<FActiveGameplayEffectHandle>) ?? throw new ArgumentException(target?.GetType().ToString());
		FActiveGameplayEffectHandle obj2 = new FActiveGameplayEffectHandle((nint)(&((__FOnEffectApplied_DelegateParams*)__Parameters)->ActiveHandle), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
