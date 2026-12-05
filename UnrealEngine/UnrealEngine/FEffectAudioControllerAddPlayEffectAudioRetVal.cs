using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FEffectAudioControllerAddPlayEffectAudioRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FEffectAudioControllerAddPlayEffectAudioRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public nint EffectModel;

		[FieldOffset(8)]
		public nint EffectActor;

		[FieldOffset(16)]
		public int EffectType;

		[FieldOffset(20)]
		public int __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.EffectAudioControllerAddPlayEffectAudioRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.EffectAudioControllerAddPlayEffectAudioRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FEffectAudioControllerAddPlayEffectAudioRetVal()
	{
	}

	public FEffectAudioControllerAddPlayEffectAudioRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEffectAudioControllerAddPlayEffectAudioRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<UEffectModelAudio, AActor, int, int>) ?? ((Func<UEffectModelAudio, AActor, int, int>)Delegate.CreateDelegate(typeof(Func<UEffectModelAudio, AActor, int, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<UEffectModelAudio?, AActor?, int, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe int Execute(UEffectModelAudio? EffectModel, AActor? EffectActor, int EffectType)
	{
		__FEffectAudioControllerAddPlayEffectAudioRetVal_DelegateParams* ptr = (__FEffectAudioControllerAddPlayEffectAudioRetVal_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EffectModel = EffectModel?.NativePtr ?? IntPtr.Zero;
		ptr->EffectActor = EffectActor?.NativePtr ?? IntPtr.Zero;
		ptr->EffectType = EffectType;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<UEffectModelAudio, AActor, int, int> obj = (target as Func<UEffectModelAudio, AActor, int, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		UEffectModelAudio orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UEffectModelAudio>(((__FEffectAudioControllerAddPlayEffectAudioRetVal_DelegateParams*)__Parameters)->EffectModel);
		AActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FEffectAudioControllerAddPlayEffectAudioRetVal_DelegateParams*)__Parameters)->EffectActor);
		int _Result = obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__FEffectAudioControllerAddPlayEffectAudioRetVal_DelegateParams*)__Parameters)->EffectType);
		((__FEffectAudioControllerAddPlayEffectAudioRetVal_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
