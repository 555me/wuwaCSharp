using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSpecificTagActorHitSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 240)]
	private ref struct __FSpecificTagActorHitSignature_DelegateParams
	{
		[FieldOffset(0)]
		public nint SelfActor;

		[FieldOffset(8)]
		public nint OtherActor;

		[FieldOffset(16)]
		public FVector NormalImpulse;

		[FieldOffset(28)]
		public byte HitResult;

		[FieldOffset(176)]
		public byte GameplayTags;

		[FieldOffset(208)]
		public byte RestrictGameplayTags;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.SpecificTagActorHitSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.SpecificTagActorHitSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSpecificTagActorHitSignature()
	{
	}

	public FSpecificTagActorHitSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSpecificTagActorHitSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<AActor, AActor, FVector, FHitResult, FGameplayTagContainer, FGameplayTagContainer>) ?? ((Action<AActor, AActor, FVector, FHitResult, FGameplayTagContainer, FGameplayTagContainer>)Delegate.CreateDelegate(typeof(Action<AActor, AActor, FVector, FHitResult, FGameplayTagContainer, FGameplayTagContainer>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<AActor?, AActor?, FVector, FHitResult, FGameplayTagContainer, FGameplayTagContainer> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<AActor?, AActor?, FVector, FHitResult, FGameplayTagContainer, FGameplayTagContainer> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(AActor? SelfActor, AActor? OtherActor, FVector NormalImpulse, in FHitResult? HitResult, in FGameplayTagContainer? GameplayTags, in FGameplayTagContainer? RestrictGameplayTags)
	{
		__FSpecificTagActorHitSignature_DelegateParams* ptr = (__FSpecificTagActorHitSignature_DelegateParams*)(((long)stackalloc byte[255] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SelfActor = SelfActor?.NativePtr ?? IntPtr.Zero;
		ptr->OtherActor = OtherActor?.NativePtr ?? IntPtr.Zero;
		ptr->NormalImpulse = NormalImpulse;
		if (HitResult != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), (nint)(&ptr->HitResult), HitResult.NativePtr);
		}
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
		((target as Action<AActor, AActor, FVector, FHitResult, FGameplayTagContainer, FGameplayTagContainer>) ?? throw new ArgumentException(target?.GetType().ToString()))(BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FSpecificTagActorHitSignature_DelegateParams*)__Parameters)->SelfActor), BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FSpecificTagActorHitSignature_DelegateParams*)__Parameters)->OtherActor), arg4: new FHitResult((nint)(&((__FSpecificTagActorHitSignature_DelegateParams*)__Parameters)->HitResult), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg5: new FGameplayTagContainer((nint)(&((__FSpecificTagActorHitSignature_DelegateParams*)__Parameters)->GameplayTags), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg6: new FGameplayTagContainer((nint)(&((__FSpecificTagActorHitSignature_DelegateParams*)__Parameters)->RestrictGameplayTags), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg3: ((__FSpecificTagActorHitSignature_DelegateParams*)__Parameters)->NormalImpulse);
	}
}
