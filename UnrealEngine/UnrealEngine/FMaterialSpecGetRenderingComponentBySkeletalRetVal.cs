using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FMaterialSpecGetRenderingComponentBySkeletalRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FMaterialSpecGetRenderingComponentBySkeletalRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public nint SkeletalMeshComponent;

		[FieldOffset(8)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.MaterialSpecGetRenderingComponentBySkeletalRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.MaterialSpecGetRenderingComponentBySkeletalRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FMaterialSpecGetRenderingComponentBySkeletalRetVal()
	{
	}

	public FMaterialSpecGetRenderingComponentBySkeletalRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMaterialSpecGetRenderingComponentBySkeletalRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<USkeletalMeshComponent, UKuroCharRenderingComponent>) ?? ((Func<USkeletalMeshComponent, UKuroCharRenderingComponent>)Delegate.CreateDelegate(typeof(Func<USkeletalMeshComponent, UKuroCharRenderingComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<USkeletalMeshComponent?, UKuroCharRenderingComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe UKuroCharRenderingComponent? Execute(USkeletalMeshComponent? SkeletalMeshComponent)
	{
		__FMaterialSpecGetRenderingComponentBySkeletalRetVal_DelegateParams* ptr = (__FMaterialSpecGetRenderingComponentBySkeletalRetVal_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SkeletalMeshComponent = SkeletalMeshComponent?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroCharRenderingComponent>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<USkeletalMeshComponent, UKuroCharRenderingComponent> obj = (target as Func<USkeletalMeshComponent, UKuroCharRenderingComponent>) ?? throw new ArgumentException(target?.GetType().ToString());
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__FMaterialSpecGetRenderingComponentBySkeletalRetVal_DelegateParams*)__Parameters)->SkeletalMeshComponent);
		((__FMaterialSpecGetRenderingComponentBySkeletalRetVal_DelegateParams*)__Parameters)->__Result = obj(orCreateUObjectByNativePointer)?.NativePtr ?? IntPtr.Zero;
	}
}
