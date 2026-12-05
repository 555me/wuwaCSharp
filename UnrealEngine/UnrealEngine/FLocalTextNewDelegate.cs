using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLocalTextNewDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	private ref struct __FLocalTextNewDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FString TextKey;

		[FieldOffset(16)]
		public nint uiText;

		[FieldOffset(24)]
		public bool isMainText;

		[FieldOffset(32)]
		public FString __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LocalTextNewDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LocalTextNewDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLocalTextNewDelegate()
	{
	}

	public FLocalTextNewDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLocalTextNewDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<string, UUIText, bool, string>) ?? ((Func<string, UUIText, bool, string>)Delegate.CreateDelegate(typeof(Func<string, UUIText, bool, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<string, UUIText?, bool, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe string Execute(string TextKey, UUIText? uiText, bool isMainText)
	{
		__FLocalTextNewDelegate_DelegateParams* ptr = (__FLocalTextNewDelegate_DelegateParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->TextKey, TextKey);
		ptr->uiText = uiText?.NativePtr ?? IntPtr.Zero;
		ptr->isMainText = isMainText;
		ExecuteInternal(ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<string, UUIText, bool, string> obj = (target as Func<string, UUIText, bool, string>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FLocalTextNewDelegate_DelegateParams*)__Parameters)->TextKey);
		UUIText orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIText>(((__FLocalTextNewDelegate_DelegateParams*)__Parameters)->uiText);
		string src = obj(arg, orCreateUObjectByNativePointer, ((__FLocalTextNewDelegate_DelegateParams*)__Parameters)->isMainText);
		FString.CopyFrom(&((__FLocalTextNewDelegate_DelegateParams*)__Parameters)->__Result, src);
	}
}
