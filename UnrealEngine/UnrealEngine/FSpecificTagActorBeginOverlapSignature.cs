using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSpecificTagActorBeginOverlapSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 80)]
	private ref struct __FSpecificTagActorBeginOverlapSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint SelfActor;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public byte GameplayTags;

		[FieldOffset(48)]
		public byte RestrictGameplayTags;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.SpecificTagActorBeginOverlapSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.SpecificTagActorBeginOverlapSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSpecificTagActorBeginOverlapSignature()
	{
	}

	public FSpecificTagActorBeginOverlapSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSpecificTagActorBeginOverlapSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<AActor, AActor, FGameplayTagContainer, FGameplayTagContainer>) ?? ((Action<AActor, AActor, FGameplayTagContainer, FGameplayTagContainer>)Delegate.CreateDelegate(typeof(Action<AActor, AActor, FGameplayTagContainer, FGameplayTagContainer>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<AActor?, AActor?, FGameplayTagContainer, FGameplayTagContainer> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<AActor?, AActor?, FGameplayTagContainer, FGameplayTagContainer> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(AActor? SelfActor, AActor? OtherActor, in FGameplayTagContainer? GameplayTags, in FGameplayTagContainer? RestrictGameplayTags)
	{
		__FSpecificTagActorBeginOverlapSignature_DelegateParams* ptr = (__FSpecificTagActorBeginOverlapSignature_DelegateParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SelfActor = SelfActor?.NativePtr ?? IntPtr.Zero;
		ptr->OtherActor = OtherActor?.NativePtr ?? IntPtr.Zero;
		if (GameplayTags != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), (nint)(&ptr->GameplayTags), GameplayTags.NativePtr);
		}
		if (RestrictGameplayTags != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), (nint)(&ptr->RestrictGameplayTags), RestrictGameplayTags.NativePtr);
		}
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AActor, AActor, FGameplayTagContainer, FGameplayTagContainer> obj = (target as Action<AActor, AActor, FGameplayTagContainer, FGameplayTagContainer>) ?? throw new ArgumentException(target?.GetType().ToString());
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FSpecificTagActorBeginOverlapSignature_DelegateParams*)__Parameters)->SelfActor);
		AActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FSpecificTagActorBeginOverlapSignature_DelegateParams*)__Parameters)->OtherActor);
		FGameplayTagContainer arg = new FGameplayTagContainer((nint)(&((__FSpecificTagActorBeginOverlapSignature_DelegateParams*)__Parameters)->GameplayTags), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		FGameplayTagContainer arg2 = new FGameplayTagContainer((nint)(&((__FSpecificTagActorBeginOverlapSignature_DelegateParams*)__Parameters)->RestrictGameplayTags), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, arg, arg2);
	}
}
