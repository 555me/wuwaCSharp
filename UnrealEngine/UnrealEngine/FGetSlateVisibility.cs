using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FGetSlateVisibility : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	private ref struct __FGetSlateVisibility_DelegateParams
	{
		[FieldOffset(0)]
		public ESlateVisibility __Result;
	}

	public const string __ObjectPath = "/Script/UMG.Widget:GetSlateVisibility__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UWidget.__GetSlateVisibility__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UWidget.__GetSlateVisibility__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.Widget:GetSlateVisibility__DelegateSignature");
		}
		return UWidget.__GetSlateVisibility__DelegateSignature_NativeFunctionPtr;
	}

	public FGetSlateVisibility()
	{
	}

	public FGetSlateVisibility(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGetSlateVisibility(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<ESlateVisibility>) ?? ((Func<ESlateVisibility>)Delegate.CreateDelegate(typeof(Func<ESlateVisibility>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<ESlateVisibility> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe ESlateVisibility Execute()
	{
		__FGetSlateVisibility_DelegateParams* ptr = (__FGetSlateVisibility_DelegateParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		ESlateVisibility _Result = ((target as Func<ESlateVisibility>) ?? throw new ArgumentException(target?.GetType().ToString()))();
		((__FGetSlateVisibility_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
