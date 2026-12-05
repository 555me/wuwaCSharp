using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FEffectAudioControllerAddPlayEffectAudioPriorityRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FEffectAudioControllerAddPlayEffectAudioPriorityRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public nint EffectModel;

		[FieldOffset(8)]
		public nint EffectActor;

		[FieldOffset(16)]
		public int EffectType;

		[FieldOffset(20)]
		public int Priority;

		[FieldOffset(24)]
		public int __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.EffectAudioControllerAddPlayEffectAudioPriorityRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.EffectAudioControllerAddPlayEffectAudioPriorityRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FEffectAudioControllerAddPlayEffectAudioPriorityRetVal()
	{
	}

	public FEffectAudioControllerAddPlayEffectAudioPriorityRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEffectAudioControllerAddPlayEffectAudioPriorityRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<UEffectModelAudio, AActor, int, int, int>) ?? ((Func<UEffectModelAudio, AActor, int, int, int>)Delegate.CreateDelegate(typeof(Func<UEffectModelAudio, AActor, int, int, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<UEffectModelAudio?, AActor?, int, int, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe int Execute(UEffectModelAudio? EffectModel, AActor? EffectActor, int EffectType, int Priority)
	{
		__FEffectAudioControllerAddPlayEffectAudioPriorityRetVal_DelegateParams* ptr = (__FEffectAudioControllerAddPlayEffectAudioPriorityRetVal_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EffectModel = EffectModel?.NativePtr ?? IntPtr.Zero;
		ptr->EffectActor = EffectActor?.NativePtr ?? IntPtr.Zero;
		ptr->EffectType = EffectType;
		ptr->Priority = Priority;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<UEffectModelAudio, AActor, int, int, int> obj = (target as Func<UEffectModelAudio, AActor, int, int, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		UEffectModelAudio orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UEffectModelAudio>(((__FEffectAudioControllerAddPlayEffectAudioPriorityRetVal_DelegateParams*)__Parameters)->EffectModel);
		AActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FEffectAudioControllerAddPlayEffectAudioPriorityRetVal_DelegateParams*)__Parameters)->EffectActor);
		int _Result = obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__FEffectAudioControllerAddPlayEffectAudioPriorityRetVal_DelegateParams*)__Parameters)->EffectType, ((__FEffectAudioControllerAddPlayEffectAudioPriorityRetVal_DelegateParams*)__Parameters)->Priority);
		((__FEffectAudioControllerAddPlayEffectAudioPriorityRetVal_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
