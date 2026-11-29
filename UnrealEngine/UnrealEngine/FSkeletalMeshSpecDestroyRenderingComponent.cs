using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FSkeletalMeshSpecDestroyRenderingComponent : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FSkeletalMeshSpecDestroyRenderingComponent_DelegateParams
	{
		[FieldOffset(0)]
		public nint EffectActor;

		[FieldOffset(8)]
		public nint CharRenderingComponent;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.SkeletalMeshSpecDestroyRenderingComponent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.SkeletalMeshSpecDestroyRenderingComponent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSkeletalMeshSpecDestroyRenderingComponent()
	{
	}

	public FSkeletalMeshSpecDestroyRenderingComponent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSkeletalMeshSpecDestroyRenderingComponent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<AActor, UActorComponent>) ?? ((Action<AActor, UActorComponent>)Delegate.CreateDelegate(typeof(Action<AActor, UActorComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<AActor?, UActorComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(AActor? EffectActor, UActorComponent? CharRenderingComponent)
	{
		__FSkeletalMeshSpecDestroyRenderingComponent_DelegateParams* ptr = (__FSkeletalMeshSpecDestroyRenderingComponent_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EffectActor = EffectActor?.NativePtr ?? IntPtr.Zero;
		ptr->CharRenderingComponent = CharRenderingComponent?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AActor, UActorComponent> obj = (target as Action<AActor, UActorComponent>) ?? throw new ArgumentException(target?.GetType().ToString());
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FSkeletalMeshSpecDestroyRenderingComponent_DelegateParams*)__Parameters)->EffectActor);
		UActorComponent orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UActorComponent>(((__FSkeletalMeshSpecDestroyRenderingComponent_DelegateParams*)__Parameters)->CharRenderingComponent);
		obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
