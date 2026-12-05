using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnGlobalFootstepMaterialUpdateDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnGlobalFootstepMaterialUpdateDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint Material;
	}

	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroGlobalGI:OnGlobalFootstepMaterialUpdateDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (AKuroGlobalGI.__OnGlobalFootstepMaterialUpdateDelegate__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			AKuroGlobalGI.__OnGlobalFootstepMaterialUpdateDelegate__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroGlobalGI:OnGlobalFootstepMaterialUpdateDelegate__DelegateSignature");
		}
		return AKuroGlobalGI.__OnGlobalFootstepMaterialUpdateDelegate__DelegateSignature_NativeFunctionPtr;
	}

	public FOnGlobalFootstepMaterialUpdateDelegate()
	{
	}

	public FOnGlobalFootstepMaterialUpdateDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnGlobalFootstepMaterialUpdateDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UPhysicalMaterial>) ?? ((Action<UPhysicalMaterial>)Delegate.CreateDelegate(typeof(Action<UPhysicalMaterial>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UPhysicalMaterial?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UPhysicalMaterial? Material)
	{
		__FOnGlobalFootstepMaterialUpdateDelegate_DelegateParams* ptr = (__FOnGlobalFootstepMaterialUpdateDelegate_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Material = Material?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UPhysicalMaterial> obj = (target as Action<UPhysicalMaterial>) ?? throw new ArgumentException(target?.GetType().ToString());
		UPhysicalMaterial orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UPhysicalMaterial>(((__FOnGlobalFootstepMaterialUpdateDelegate_DelegateParams*)__Parameters)->Material);
		obj(orCreateUObjectByNativePointer);
	}
}
