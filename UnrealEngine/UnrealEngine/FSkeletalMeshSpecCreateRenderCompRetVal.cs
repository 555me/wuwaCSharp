using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FSkeletalMeshSpecCreateRenderCompRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FSkeletalMeshSpecCreateRenderCompRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public nint CharRenderingComponent;

		[FieldOffset(8)]
		public nint SkeletalMeshComponent;

		[FieldOffset(16)]
		public nint Owner;

		[FieldOffset(24)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.SkeletalMeshSpecCreateRenderCompRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.SkeletalMeshSpecCreateRenderCompRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSkeletalMeshSpecCreateRenderCompRetVal()
	{
	}

	public FSkeletalMeshSpecCreateRenderCompRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSkeletalMeshSpecCreateRenderCompRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<UActorComponent, USkeletalMeshComponent, AActor, UActorComponent>) ?? ((Func<UActorComponent, USkeletalMeshComponent, AActor, UActorComponent>)Delegate.CreateDelegate(typeof(Func<UActorComponent, USkeletalMeshComponent, AActor, UActorComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<UActorComponent?, USkeletalMeshComponent?, AActor?, UActorComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe UActorComponent? Execute(UActorComponent? CharRenderingComponent, USkeletalMeshComponent? SkeletalMeshComponent, AActor? Owner)
	{
		__FSkeletalMeshSpecCreateRenderCompRetVal_DelegateParams* ptr = (__FSkeletalMeshSpecCreateRenderCompRetVal_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->CharRenderingComponent = CharRenderingComponent?.NativePtr ?? IntPtr.Zero;
		ptr->SkeletalMeshComponent = SkeletalMeshComponent?.NativePtr ?? IntPtr.Zero;
		ptr->Owner = Owner?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<UActorComponent, USkeletalMeshComponent, AActor, UActorComponent> obj = (target as Func<UActorComponent, USkeletalMeshComponent, AActor, UActorComponent>) ?? throw new ArgumentException(target?.GetType().ToString());
		UActorComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(((__FSkeletalMeshSpecCreateRenderCompRetVal_DelegateParams*)__Parameters)->CharRenderingComponent);
		USkeletalMeshComponent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__FSkeletalMeshSpecCreateRenderCompRetVal_DelegateParams*)__Parameters)->SkeletalMeshComponent);
		AActor orCreateUObjectByNativePointer3 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FSkeletalMeshSpecCreateRenderCompRetVal_DelegateParams*)__Parameters)->Owner);
		((__FSkeletalMeshSpecCreateRenderCompRetVal_DelegateParams*)__Parameters)->__Result = obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, orCreateUObjectByNativePointer3)?.NativePtr ?? IntPtr.Zero;
	}
}
