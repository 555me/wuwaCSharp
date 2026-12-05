using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FAudioSystemGetAkComponentRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FAudioSystemGetAkComponentRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public bool FromPrimaryRole;

		[FieldOffset(8)]
		public nint Actor;

		[FieldOffset(16)]
		public nint __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.AudioSystemGetAkComponentRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.AudioSystemGetAkComponentRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FAudioSystemGetAkComponentRetVal()
	{
	}

	public FAudioSystemGetAkComponentRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAudioSystemGetAkComponentRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<bool, AActor, UAkComponent>) ?? ((Func<bool, AActor, UAkComponent>)Delegate.CreateDelegate(typeof(Func<bool, AActor, UAkComponent>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<bool, AActor?, UAkComponent?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe UAkComponent? Execute(bool FromPrimaryRole, AActor? Actor)
	{
		__FAudioSystemGetAkComponentRetVal_DelegateParams* ptr = (__FAudioSystemGetAkComponentRetVal_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->FromPrimaryRole = FromPrimaryRole;
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkComponent>(ptr->__Result);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((__FAudioSystemGetAkComponentRetVal_DelegateParams*)__Parameters)->__Result = ((target as Func<bool, AActor, UAkComponent>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FAudioSystemGetAkComponentRetVal_DelegateParams*)__Parameters)->Actor), arg1: ((__FAudioSystemGetAkComponentRetVal_DelegateParams*)__Parameters)->FromPrimaryRole)?.NativePtr ?? IntPtr.Zero;
	}
}
