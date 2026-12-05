using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FKuroMaterialControllerPostBodyInfoRuntimeReInit : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	private ref struct __FKuroMaterialControllerPostBodyInfoRuntimeReInit_DelegateParams
	{
		[FieldOffset(0)]
		public FName BodyName;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerPostBodyInfoRuntimeReInit__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerPostBodyInfoRuntimeReInit__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroMaterialControllerPostBodyInfoRuntimeReInit()
	{
	}

	public FKuroMaterialControllerPostBodyInfoRuntimeReInit(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroMaterialControllerPostBodyInfoRuntimeReInit(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FName>) ?? ((Action<FName>)Delegate.CreateDelegate(typeof(Action<FName>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FName> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(FName BodyName)
	{
		__FKuroMaterialControllerPostBodyInfoRuntimeReInit_DelegateParams* ptr = (__FKuroMaterialControllerPostBodyInfoRuntimeReInit_DelegateParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->BodyName = BodyName;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FName>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FKuroMaterialControllerPostBodyInfoRuntimeReInit_DelegateParams*)__Parameters)->BodyName);
	}
}
