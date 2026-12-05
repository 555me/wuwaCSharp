using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.HotPatch;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class OnAxisCallback : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __OnAxisCallback_DelegateParams
	{
		[FieldOffset(0)]
		public float value;

		[FieldOffset(8)]
		public FString axisName;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/HotPatch/TsHotFixActionHandle.TsHotFixActionHandle_C:OnAxisCallback__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (TsHotFixActionHandle_C.__OnAxisCallback__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			TsHotFixActionHandle_C.__OnAxisCallback__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/HotPatch/TsHotFixActionHandle.TsHotFixActionHandle_C:OnAxisCallback__DelegateSignature");
		}
		return TsHotFixActionHandle_C.__OnAxisCallback__DelegateSignature_NativeFunctionPtr;
	}

	public OnAxisCallback()
	{
	}

	public OnAxisCallback(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public OnAxisCallback(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<float, string>) ?? ((Action<float, string>)Delegate.CreateDelegate(typeof(Action<float, string>), Callback.Target, Callback.Method)));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe void Add(Action<float, string> Callback)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		if (RegisterId == 0)
		{
			CallbackType val = _003C_003EO._003C0_003E__OnScriptCallback;
			if (val == null)
			{
				CallbackType val2 = OnScriptCallback;
				_003C_003EO._003C0_003E__OnScriptCallback = val2;
				val = val2;
			}
			RegisterId = UnrealScriptDelegate.RegisterDelegate(val);
		}
		((FMulticastScriptDelegate)this).Add((Delegate)Callback, RegisterId);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public void Remove(Action<float, string> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe void Broadcast(float value, string axisName)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		__OnAxisCallback_DelegateParams* ptr = (__OnAxisCallback_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->value = value;
		FString.CopyFrom((void*)(&ptr->axisName), axisName);
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(TsHotFixActionHandle_C.__OnAxisCallback__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
	}

	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	protected unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<float, string>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: FString.ToString((void*)(&((__OnAxisCallback_DelegateParams*)__Parameters)->axisName)), arg1: ((__OnAxisCallback_DelegateParams*)__Parameters)->value);
	}
}
