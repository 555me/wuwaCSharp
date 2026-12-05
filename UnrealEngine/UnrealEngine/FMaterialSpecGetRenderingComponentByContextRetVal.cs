using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FMaterialSpecGetRenderingComponentByContextRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FMaterialSpecGetRenderingComponentByContextRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(8)]
		public nint ContextSourceObject;

		[FieldOffset(16)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.MaterialSpecGetRenderingComponentByContextRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.MaterialSpecGetRenderingComponentByContextRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FMaterialSpecGetRenderingComponentByContextRetVal()
	{
	}

	public FMaterialSpecGetRenderingComponentByContextRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMaterialSpecGetRenderingComponentByContextRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<int, UObject, UKuroCharRenderingComponent>) ?? ((Func<int, UObject, UKuroCharRenderingComponent>)Delegate.CreateDelegate(typeof(Func<int, UObject, UKuroCharRenderingComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<int, UObject?, UKuroCharRenderingComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe UKuroCharRenderingComponent? Execute(int EntityId, UObject? ContextSourceObject)
	{
		__FMaterialSpecGetRenderingComponentByContextRetVal_DelegateParams* ptr = (__FMaterialSpecGetRenderingComponentByContextRetVal_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EntityId = EntityId;
		ptr->ContextSourceObject = ContextSourceObject?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroCharRenderingComponent>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((__FMaterialSpecGetRenderingComponentByContextRetVal_DelegateParams*)__Parameters)->__Result = ((target as Func<int, UObject, UKuroCharRenderingComponent>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(((__FMaterialSpecGetRenderingComponentByContextRetVal_DelegateParams*)__Parameters)->ContextSourceObject), arg1: ((__FMaterialSpecGetRenderingComponentByContextRetVal_DelegateParams*)__Parameters)->EntityId)?.NativePtr ?? IntPtr.Zero;
	}
}
