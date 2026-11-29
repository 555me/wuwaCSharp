using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FMaterialSpecAddMaterialControllerDataRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FMaterialSpecAddMaterialControllerDataRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public nint RenderComponent;

		[FieldOffset(8)]
		public nint DataAsset;

		[FieldOffset(16)]
		public int __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.MaterialSpecAddMaterialControllerDataRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.MaterialSpecAddMaterialControllerDataRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FMaterialSpecAddMaterialControllerDataRetVal()
	{
	}

	public FMaterialSpecAddMaterialControllerDataRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMaterialSpecAddMaterialControllerDataRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<UKuroCharRenderingComponent, UKuroMaterialControllerDataAsset, int>) ?? ((Func<UKuroCharRenderingComponent, UKuroMaterialControllerDataAsset, int>)Delegate.CreateDelegate(typeof(Func<UKuroCharRenderingComponent, UKuroMaterialControllerDataAsset, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<UKuroCharRenderingComponent?, UKuroMaterialControllerDataAsset?, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe int Execute(UKuroCharRenderingComponent? RenderComponent, UKuroMaterialControllerDataAsset? DataAsset)
	{
		__FMaterialSpecAddMaterialControllerDataRetVal_DelegateParams* ptr = (__FMaterialSpecAddMaterialControllerDataRetVal_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->RenderComponent = RenderComponent?.NativePtr ?? IntPtr.Zero;
		ptr->DataAsset = DataAsset?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<UKuroCharRenderingComponent, UKuroMaterialControllerDataAsset, int> obj = (target as Func<UKuroCharRenderingComponent, UKuroMaterialControllerDataAsset, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		UKuroCharRenderingComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroCharRenderingComponent>(((__FMaterialSpecAddMaterialControllerDataRetVal_DelegateParams*)__Parameters)->RenderComponent);
		UKuroMaterialControllerDataAsset orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroMaterialControllerDataAsset>(((__FMaterialSpecAddMaterialControllerDataRetVal_DelegateParams*)__Parameters)->DataAsset);
		int _Result = obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
		((__FMaterialSpecAddMaterialControllerDataRetVal_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
