using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnAkPostEventCallback : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnAkPostEventCallback_DelegateParams
	{
		[FieldOffset(0)]
		public EAkCallbackType CallbackType;

		[FieldOffset(8)]
		public nint CallbackInfo;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/AkAudio.OnAkPostEventCallback__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/AkAudio.OnAkPostEventCallback__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnAkPostEventCallback()
	{
	}

	public FOnAkPostEventCallback(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnAkPostEventCallback(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<EAkCallbackType, UAkCallbackInfo>) ?? ((Action<EAkCallbackType, UAkCallbackInfo>)Delegate.CreateDelegate(typeof(Action<EAkCallbackType, UAkCallbackInfo>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<EAkCallbackType, UAkCallbackInfo?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(EAkCallbackType CallbackType, UAkCallbackInfo? CallbackInfo)
	{
		__FOnAkPostEventCallback_DelegateParams* ptr = (__FOnAkPostEventCallback_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->CallbackType = CallbackType;
		ptr->CallbackInfo = CallbackInfo?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<EAkCallbackType, UAkCallbackInfo>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<UAkCallbackInfo>(((__FOnAkPostEventCallback_DelegateParams*)__Parameters)->CallbackInfo), arg1: ((__FOnAkPostEventCallback_DelegateParams*)__Parameters)->CallbackType);
	}
}
