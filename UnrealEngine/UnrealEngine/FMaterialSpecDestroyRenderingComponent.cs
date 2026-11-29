using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FMaterialSpecDestroyRenderingComponent : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FMaterialSpecDestroyRenderingComponent_DelegateParams
	{
		[FieldOffset(0)]
		public nint RenderComponent;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.MaterialSpecDestroyRenderingComponent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.MaterialSpecDestroyRenderingComponent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FMaterialSpecDestroyRenderingComponent()
	{
	}

	public FMaterialSpecDestroyRenderingComponent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMaterialSpecDestroyRenderingComponent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UKuroCharRenderingComponent>) ?? ((Action<UKuroCharRenderingComponent>)Delegate.CreateDelegate(typeof(Action<UKuroCharRenderingComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UKuroCharRenderingComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UKuroCharRenderingComponent? RenderComponent)
	{
		__FMaterialSpecDestroyRenderingComponent_DelegateParams* ptr = (__FMaterialSpecDestroyRenderingComponent_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->RenderComponent = RenderComponent?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UKuroCharRenderingComponent> obj = (target as Action<UKuroCharRenderingComponent>) ?? throw new ArgumentException(target?.GetType().ToString());
		UKuroCharRenderingComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroCharRenderingComponent>(((__FMaterialSpecDestroyRenderingComponent_DelegateParams*)__Parameters)->RenderComponent);
		obj(orCreateUObjectByNativePointer);
	}
}
