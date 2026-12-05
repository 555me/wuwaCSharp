using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FMaterialSpecRemoveMaterialControllerData : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FMaterialSpecRemoveMaterialControllerData_DelegateParams
	{
		[FieldOffset(0)]
		public nint RenderComponent;

		[FieldOffset(8)]
		public int MaterialControllerHandle;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.MaterialSpecRemoveMaterialControllerData__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.MaterialSpecRemoveMaterialControllerData__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FMaterialSpecRemoveMaterialControllerData()
	{
	}

	public FMaterialSpecRemoveMaterialControllerData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMaterialSpecRemoveMaterialControllerData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UKuroCharRenderingComponent, int>) ?? ((Action<UKuroCharRenderingComponent, int>)Delegate.CreateDelegate(typeof(Action<UKuroCharRenderingComponent, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UKuroCharRenderingComponent?, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UKuroCharRenderingComponent? RenderComponent, int MaterialControllerHandle)
	{
		__FMaterialSpecRemoveMaterialControllerData_DelegateParams* ptr = (__FMaterialSpecRemoveMaterialControllerData_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->RenderComponent = RenderComponent?.NativePtr ?? IntPtr.Zero;
		ptr->MaterialControllerHandle = MaterialControllerHandle;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UKuroCharRenderingComponent, int> obj = (target as Action<UKuroCharRenderingComponent, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		UKuroCharRenderingComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroCharRenderingComponent>(((__FMaterialSpecRemoveMaterialControllerData_DelegateParams*)__Parameters)->RenderComponent);
		obj(orCreateUObjectByNativePointer, ((__FMaterialSpecRemoveMaterialControllerData_DelegateParams*)__Parameters)->MaterialControllerHandle);
	}
}
