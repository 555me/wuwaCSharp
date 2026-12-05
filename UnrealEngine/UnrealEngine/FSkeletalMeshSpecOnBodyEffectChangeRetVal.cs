using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FSkeletalMeshSpecOnBodyEffectChangeRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	private ref struct __FSkeletalMeshSpecOnBodyEffectChangeRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public float Opacity;

		[FieldOffset(8)]
		public nint CharRenderingComponent;

		[FieldOffset(16)]
		public nint SkeletalMeshComponent;

		[FieldOffset(24)]
		public nint Owner;

		[FieldOffset(32)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.SkeletalMeshSpecOnBodyEffectChangeRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.SkeletalMeshSpecOnBodyEffectChangeRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSkeletalMeshSpecOnBodyEffectChangeRetVal()
	{
	}

	public FSkeletalMeshSpecOnBodyEffectChangeRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSkeletalMeshSpecOnBodyEffectChangeRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<float, UActorComponent, USkeletalMeshComponent, AActor, UActorComponent>) ?? ((Func<float, UActorComponent, USkeletalMeshComponent, AActor, UActorComponent>)Delegate.CreateDelegate(typeof(Func<float, UActorComponent, USkeletalMeshComponent, AActor, UActorComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<float, UActorComponent?, USkeletalMeshComponent?, AActor?, UActorComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe UActorComponent? Execute(float Opacity, UActorComponent? CharRenderingComponent, USkeletalMeshComponent? SkeletalMeshComponent, AActor? Owner)
	{
		__FSkeletalMeshSpecOnBodyEffectChangeRetVal_DelegateParams* ptr = (__FSkeletalMeshSpecOnBodyEffectChangeRetVal_DelegateParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Opacity = Opacity;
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
		((__FSkeletalMeshSpecOnBodyEffectChangeRetVal_DelegateParams*)__Parameters)->__Result = ((target as Func<float, UActorComponent, USkeletalMeshComponent, AActor, UActorComponent>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(((__FSkeletalMeshSpecOnBodyEffectChangeRetVal_DelegateParams*)__Parameters)->CharRenderingComponent), arg3: BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__FSkeletalMeshSpecOnBodyEffectChangeRetVal_DelegateParams*)__Parameters)->SkeletalMeshComponent), arg4: BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FSkeletalMeshSpecOnBodyEffectChangeRetVal_DelegateParams*)__Parameters)->Owner), arg1: ((__FSkeletalMeshSpecOnBodyEffectChangeRetVal_DelegateParams*)__Parameters)->Opacity)?.NativePtr ?? IntPtr.Zero;
	}
}
