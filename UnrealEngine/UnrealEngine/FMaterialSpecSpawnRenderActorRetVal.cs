using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FMaterialSpecSpawnRenderActorRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FMaterialSpecSpawnRenderActorRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public nint SkeletalMeshComponent;

		[FieldOffset(8)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.MaterialSpecSpawnRenderActorRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.MaterialSpecSpawnRenderActorRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FMaterialSpecSpawnRenderActorRetVal()
	{
	}

	public FMaterialSpecSpawnRenderActorRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMaterialSpecSpawnRenderActorRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<USkeletalMeshComponent, AActor>) ?? ((Func<USkeletalMeshComponent, AActor>)Delegate.CreateDelegate(typeof(Func<USkeletalMeshComponent, AActor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<USkeletalMeshComponent?, AActor?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe AActor? Execute(USkeletalMeshComponent? SkeletalMeshComponent)
	{
		__FMaterialSpecSpawnRenderActorRetVal_DelegateParams* ptr = (__FMaterialSpecSpawnRenderActorRetVal_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SkeletalMeshComponent = SkeletalMeshComponent?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<USkeletalMeshComponent, AActor> obj = (target as Func<USkeletalMeshComponent, AActor>) ?? throw new ArgumentException(target?.GetType().ToString());
		USkeletalMeshComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__FMaterialSpecSpawnRenderActorRetVal_DelegateParams*)__Parameters)->SkeletalMeshComponent);
		((__FMaterialSpecSpawnRenderActorRetVal_DelegateParams*)__Parameters)->__Result = obj(orCreateUObjectByNativePointer)?.NativePtr ?? IntPtr.Zero;
	}
}
