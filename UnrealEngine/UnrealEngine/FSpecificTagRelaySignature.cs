using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSpecificTagRelaySignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FSpecificTagRelaySignature_DelegateParams
	{
		[FieldOffset(0)]
		public byte GameplayTags;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.SpecificTagRelaySignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.SpecificTagRelaySignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSpecificTagRelaySignature()
	{
	}

	public FSpecificTagRelaySignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSpecificTagRelaySignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<FGameplayTagContainer>) ?? ((Action<FGameplayTagContainer>)Delegate.CreateDelegate(typeof(Action<FGameplayTagContainer>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<FGameplayTagContainer> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<FGameplayTagContainer> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(in FGameplayTagContainer? GameplayTags)
	{
		__FSpecificTagRelaySignature_DelegateParams* ptr = (__FSpecificTagRelaySignature_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (GameplayTags != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), (nint)(&ptr->GameplayTags), GameplayTags.NativePtr);
		}
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FGameplayTagContainer> obj = (target as Action<FGameplayTagContainer>) ?? throw new ArgumentException(target?.GetType().ToString());
		FGameplayTagContainer obj2 = new FGameplayTagContainer((nint)(&((__FSpecificTagRelaySignature_DelegateParams*)__Parameters)->GameplayTags), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
