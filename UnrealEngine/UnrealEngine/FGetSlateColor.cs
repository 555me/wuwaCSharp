using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FGetSlateColor : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	private ref struct __FGetSlateColor_DelegateParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	public const string __ObjectPath = "/Script/UMG.Widget:GetSlateColor__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UWidget.__GetSlateColor__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UWidget.__GetSlateColor__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.Widget:GetSlateColor__DelegateSignature");
		}
		return UWidget.__GetSlateColor__DelegateSignature_NativeFunctionPtr;
	}

	public FGetSlateColor()
	{
	}

	public FGetSlateColor(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGetSlateColor(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<FSlateColor>) ?? ((Func<FSlateColor>)Delegate.CreateDelegate(typeof(Func<FSlateColor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<FSlateColor> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe FSlateColor Execute()
	{
		__FGetSlateColor_DelegateParams* ptr = (__FGetSlateColor_DelegateParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ExecuteInternal(ptr);
		FSlateColor result = new FSlateColor((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(UWidget.__GetSlateColor__DelegateSignature_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FSlateColor fSlateColor = ((target as Func<FSlateColor>) ?? throw new ArgumentException(target?.GetType().ToString()))();
		if (fSlateColor != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSlateColor.StaticStruct(), (nint)(&((__FGetSlateColor_DelegateParams*)__Parameters)->__Result), fSlateColor.NativePtr);
		}
	}
}
