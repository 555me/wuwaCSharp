using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FGetText : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FGetText_DelegateParams
	{
		[FieldOffset(0)]
		public byte __Result;
	}

	public const string __ObjectPath = "/Script/UMG.Widget:GetText__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UWidget.__GetText__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UWidget.__GetText__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.Widget:GetText__DelegateSignature");
		}
		return UWidget.__GetText__DelegateSignature_NativeFunctionPtr;
	}

	public FGetText()
	{
	}

	public FGetText(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGetText(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<FText>) ?? ((Func<FText>)Delegate.CreateDelegate(typeof(Func<FText>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<FText> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe FText Execute()
	{
		__FGetText_DelegateParams* ptr = (__FGetText_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ExecuteInternal(ptr);
		FText result = new FText((nint)(&ptr->__Result), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UnrealReflectionUtils.DestroyStruct(UWidget.__GetText__DelegateSignature_NativeFunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FText fText = ((target as Func<FText>) ?? throw new ArgumentException(target?.GetType().ToString()))();
		FText.NativeCopy(&((__FGetText_DelegateParams*)__Parameters)->__Result, (void*)fText.NativePtr);
	}
}
