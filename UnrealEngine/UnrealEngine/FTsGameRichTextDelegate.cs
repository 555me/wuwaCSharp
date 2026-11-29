using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FTsGameRichTextDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	private ref struct __FTsGameRichTextDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FString RichTextType;

		[FieldOffset(16)]
		public byte Params;

		[FieldOffset(32)]
		public FString __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.TsGameRichTextDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.TsGameRichTextDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FTsGameRichTextDelegate()
	{
	}

	public FTsGameRichTextDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTsGameRichTextDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<string, TArray<string>, string>) ?? ((Func<string, TArray<string>, string>)Delegate.CreateDelegate(typeof(Func<string, TArray<string>, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<string, TArray<string>, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe string Execute(string RichTextType, TArray<string>? Params)
	{
		__FTsGameRichTextDelegate_DelegateParams* ptr = (__FTsGameRichTextDelegate_DelegateParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->RichTextType, RichTextType);
		Params?.CopyTo((nint)(&ptr->Params));
		ExecuteInternal(ptr);
		string result = FString.ToString(&ptr->__Result);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
		return result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<string, TArray<string>, string> obj = (target as Func<string, TArray<string>, string>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FTsGameRichTextDelegate_DelegateParams*)__Parameters)->RichTextType);
		TArray<string> arg2 = new TArray<string>((nint)(&((__FTsGameRichTextDelegate_DelegateParams*)__Parameters)->Params), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		string src = obj(arg, arg2);
		FString.CopyFrom(&((__FTsGameRichTextDelegate_DelegateParams*)__Parameters)->__Result, src);
	}
}
