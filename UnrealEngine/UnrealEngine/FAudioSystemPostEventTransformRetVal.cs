using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FAudioSystemPostEventTransformRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 96)]
	private ref struct __FAudioSystemPostEventTransformRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public FString EventName;

		[FieldOffset(16)]
		public FTransformDouble Transform;

		[FieldOffset(80)]
		public int __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.AudioSystemPostEventTransformRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.AudioSystemPostEventTransformRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FAudioSystemPostEventTransformRetVal()
	{
	}

	public FAudioSystemPostEventTransformRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAudioSystemPostEventTransformRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<string, FTransformDouble, int>) ?? ((Func<string, FTransformDouble, int>)Delegate.CreateDelegate(typeof(Func<string, FTransformDouble, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<string, FTransformDouble, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe int Execute(string EventName, in FTransformDouble Transform)
	{
		__FAudioSystemPostEventTransformRetVal_DelegateParams* ptr = (__FAudioSystemPostEventTransformRetVal_DelegateParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->EventName, EventName);
		ptr->Transform = Transform;
		ExecuteInternal(ptr);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<string, FTransformDouble, int> obj = (target as Func<string, FTransformDouble, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FAudioSystemPostEventTransformRetVal_DelegateParams*)__Parameters)->EventName);
		int _Result = obj(arg, ((__FAudioSystemPostEventTransformRetVal_DelegateParams*)__Parameters)->Transform);
		((__FAudioSystemPostEventTransformRetVal_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
