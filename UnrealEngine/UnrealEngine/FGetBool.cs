using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FGetBool : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	private ref struct __FGetBool_DelegateParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public const string __ObjectPath = "/Script/UMG.Widget:GetBool__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UWidget.__GetBool__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UWidget.__GetBool__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.Widget:GetBool__DelegateSignature");
		}
		return UWidget.__GetBool__DelegateSignature_NativeFunctionPtr;
	}

	public FGetBool()
	{
	}

	public FGetBool(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGetBool(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<bool>) ?? ((Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe bool Execute()
	{
		__FGetBool_DelegateParams* ptr = (__FGetBool_DelegateParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		bool _Result = ((target as Func<bool>) ?? throw new ArgumentException(target?.GetType().ToString()))();
		((__FGetBool_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
