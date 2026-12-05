using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FMaterialSpecGetRenderingComponentByRenderActorRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FMaterialSpecGetRenderingComponentByRenderActorRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public nint Actor;

		[FieldOffset(8)]
		public nint SkeletalMeshComponent;

		[FieldOffset(16)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.MaterialSpecGetRenderingComponentByRenderActorRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.MaterialSpecGetRenderingComponentByRenderActorRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FMaterialSpecGetRenderingComponentByRenderActorRetVal()
	{
	}

	public FMaterialSpecGetRenderingComponentByRenderActorRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMaterialSpecGetRenderingComponentByRenderActorRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<AActor, USkeletalMeshComponent, UKuroCharRenderingComponent>) ?? ((Func<AActor, USkeletalMeshComponent, UKuroCharRenderingComponent>)Delegate.CreateDelegate(typeof(Func<AActor, USkeletalMeshComponent, UKuroCharRenderingComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<AActor?, USkeletalMeshComponent?, UKuroCharRenderingComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe UKuroCharRenderingComponent? Execute(AActor? Actor, USkeletalMeshComponent? SkeletalMeshComponent)
	{
		__FMaterialSpecGetRenderingComponentByRenderActorRetVal_DelegateParams* ptr = (__FMaterialSpecGetRenderingComponentByRenderActorRetVal_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		ptr->SkeletalMeshComponent = SkeletalMeshComponent?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroCharRenderingComponent>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<AActor, USkeletalMeshComponent, UKuroCharRenderingComponent> obj = (target as Func<AActor, USkeletalMeshComponent, UKuroCharRenderingComponent>) ?? throw new ArgumentException(target?.GetType().ToString());
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FMaterialSpecGetRenderingComponentByRenderActorRetVal_DelegateParams*)__Parameters)->Actor);
		USkeletalMeshComponent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__FMaterialSpecGetRenderingComponentByRenderActorRetVal_DelegateParams*)__Parameters)->SkeletalMeshComponent);
		((__FMaterialSpecGetRenderingComponentByRenderActorRetVal_DelegateParams*)__Parameters)->__Result = obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2)?.NativePtr ?? IntPtr.Zero;
	}
}
