using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FGetLinearColor : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FGetLinearColor_DelegateParams
	{
		[FieldOffset(0)]
		public FLinearColor __Result;
	}

	public const string __ObjectPath = "/Script/UMG.Widget:GetLinearColor__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UWidget.__GetLinearColor__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UWidget.__GetLinearColor__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.Widget:GetLinearColor__DelegateSignature");
		}
		return UWidget.__GetLinearColor__DelegateSignature_NativeFunctionPtr;
	}

	public FGetLinearColor()
	{
	}

	public FGetLinearColor(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGetLinearColor(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<FLinearColor>) ?? ((Func<FLinearColor>)Delegate.CreateDelegate(typeof(Func<FLinearColor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<FLinearColor> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe FLinearColor Execute()
	{
		__FGetLinearColor_DelegateParams* ptr = (__FGetLinearColor_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FLinearColor _Result = ((target as Func<FLinearColor>) ?? throw new ArgumentException(target?.GetType().ToString()))();
		((__FGetLinearColor_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
