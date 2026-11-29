using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FAudioSystemPostEventAkComponentRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FAudioSystemPostEventAkComponentRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public FString EventName;

		[FieldOffset(16)]
		public nint AkComponent;

		[FieldOffset(24)]
		public int __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.AudioSystemPostEventAkComponentRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.AudioSystemPostEventAkComponentRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FAudioSystemPostEventAkComponentRetVal()
	{
	}

	public FAudioSystemPostEventAkComponentRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAudioSystemPostEventAkComponentRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<string, UAkComponent, int>) ?? ((Func<string, UAkComponent, int>)Delegate.CreateDelegate(typeof(Func<string, UAkComponent, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<string, UAkComponent?, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe int Execute(string EventName, UAkComponent? AkComponent)
	{
		__FAudioSystemPostEventAkComponentRetVal_DelegateParams* ptr = (__FAudioSystemPostEventAkComponentRetVal_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->EventName, EventName);
		ptr->AkComponent = AkComponent?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<string, UAkComponent, int> obj = (target as Func<string, UAkComponent, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FAudioSystemPostEventAkComponentRetVal_DelegateParams*)__Parameters)->EventName);
		UAkComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkComponent>(((__FAudioSystemPostEventAkComponentRetVal_DelegateParams*)__Parameters)->AkComponent);
		int _Result = obj(arg, orCreateUObjectByNativePointer);
		((__FAudioSystemPostEventAkComponentRetVal_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
