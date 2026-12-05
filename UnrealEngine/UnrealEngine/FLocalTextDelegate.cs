using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLocalTextDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	private ref struct __FLocalTextDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FString TableName;

		[FieldOffset(16)]
		public int TextKey;

		[FieldOffset(24)]
		public nint uiText;

		[FieldOffset(32)]
		public FString __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LocalTextDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LocalTextDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLocalTextDelegate()
	{
	}

	public FLocalTextDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLocalTextDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<string, int, UUIText, string>) ?? ((Func<string, int, UUIText, string>)Delegate.CreateDelegate(typeof(Func<string, int, UUIText, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<string, int, UUIText?, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe string Execute(string TableName, int TextKey, UUIText? uiText)
	{
		__FLocalTextDelegate_DelegateParams* ptr = (__FLocalTextDelegate_DelegateParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->TableName, TableName);
		ptr->TextKey = TextKey;
		ptr->uiText = uiText?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		string src = ((target as Func<string, int, UUIText, string>) ?? throw new ArgumentException(target?.GetType().ToString()))(FString.ToString(&((__FLocalTextDelegate_DelegateParams*)__Parameters)->TableName), arg3: BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIText>(((__FLocalTextDelegate_DelegateParams*)__Parameters)->uiText), arg2: ((__FLocalTextDelegate_DelegateParams*)__Parameters)->TextKey);
		FString.CopyFrom(&((__FLocalTextDelegate_DelegateParams*)__Parameters)->__Result, src);
	}
}
