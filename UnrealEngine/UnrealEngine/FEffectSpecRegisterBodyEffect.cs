using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FEffectSpecRegisterBodyEffect : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	private ref struct __FEffectSpecRegisterBodyEffect_DelegateParams
	{
		[FieldOffset(0)]
		public int EffectId;

		[FieldOffset(8)]
		public nint EffectActor;

		[FieldOffset(16)]
		public nint ContextMeshComponent;

		[FieldOffset(24)]
		public nint ContextSourceObject;

		[FieldOffset(32)]
		public nint EffectModel;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.EffectSpecRegisterBodyEffect__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.EffectSpecRegisterBodyEffect__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FEffectSpecRegisterBodyEffect()
	{
	}

	public FEffectSpecRegisterBodyEffect(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEffectSpecRegisterBodyEffect(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, AActor, USkeletalMeshComponent, UObject, UEffectModelBase>) ?? ((Action<int, AActor, USkeletalMeshComponent, UObject, UEffectModelBase>)Delegate.CreateDelegate(typeof(Action<int, AActor, USkeletalMeshComponent, UObject, UEffectModelBase>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, AActor?, USkeletalMeshComponent?, UObject?, UEffectModelBase?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int EffectId, AActor? EffectActor, USkeletalMeshComponent? ContextMeshComponent, UObject? ContextSourceObject, UEffectModelBase? EffectModel)
	{
		__FEffectSpecRegisterBodyEffect_DelegateParams* ptr = (__FEffectSpecRegisterBodyEffect_DelegateParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EffectId = EffectId;
		ptr->EffectActor = EffectActor?.NativePtr ?? IntPtr.Zero;
		ptr->ContextMeshComponent = ContextMeshComponent?.NativePtr ?? IntPtr.Zero;
		ptr->ContextSourceObject = ContextSourceObject?.NativePtr ?? IntPtr.Zero;
		ptr->EffectModel = EffectModel?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, AActor, USkeletalMeshComponent, UObject, UEffectModelBase>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FEffectSpecRegisterBodyEffect_DelegateParams*)__Parameters)->EffectActor), arg3: BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(((__FEffectSpecRegisterBodyEffect_DelegateParams*)__Parameters)->ContextMeshComponent), arg4: BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(((__FEffectSpecRegisterBodyEffect_DelegateParams*)__Parameters)->ContextSourceObject), arg5: BuiltinUtils.GetOrCreateUObjectByNativePointer<UEffectModelBase>(((__FEffectSpecRegisterBodyEffect_DelegateParams*)__Parameters)->EffectModel), arg1: ((__FEffectSpecRegisterBodyEffect_DelegateParams*)__Parameters)->EffectId);
	}
}
