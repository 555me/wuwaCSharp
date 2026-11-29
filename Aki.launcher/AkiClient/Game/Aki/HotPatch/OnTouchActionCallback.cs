using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.HotPatch;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class OnTouchActionCallback : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnTouchActionCallback_DelegateParams
	{
		[FieldOffset(0)]
		public bool isPress;

		[FieldOffset(1)]
		public TEnumAsByte<ETouchIndex> TouchIndex;

		[FieldOffset(4)]
		public FVector TouchPosition;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/HotPatch/TsHotFixActionHandle.TsHotFixActionHandle_C:OnTouchActionCallback__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (TsHotFixActionHandle_C.__OnTouchActionCallback__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			TsHotFixActionHandle_C.__OnTouchActionCallback__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/HotPatch/TsHotFixActionHandle.TsHotFixActionHandle_C:OnTouchActionCallback__DelegateSignature");
		}
		return TsHotFixActionHandle_C.__OnTouchActionCallback__DelegateSignature_NativeFunctionPtr;
	}

	public OnTouchActionCallback()
	{
	}

	public OnTouchActionCallback(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public OnTouchActionCallback(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool, TEnumAsByte<ETouchIndex>, FVector>) ?? ((Action<bool, TEnumAsByte<ETouchIndex>, FVector>)Delegate.CreateDelegate(typeof(Action<bool, TEnumAsByte<ETouchIndex>, FVector>), Callback.Target, Callback.Method)));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe void Add(Action<bool, TEnumAsByte<ETouchIndex>, FVector> Callback)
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
	public void Remove(Action<bool, TEnumAsByte<ETouchIndex>, FVector> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe void Broadcast(bool isPress, ETouchIndex TouchIndex, FVector TouchPosition)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		__OnTouchActionCallback_DelegateParams* ptr = (__OnTouchActionCallback_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->isPress = isPress;
		Unsafe.Write(&ptr->TouchIndex, TEnumAsByte<ETouchIndex>.op_Implicit(TouchIndex));
		Unsafe.Write(&ptr->TouchPosition, TouchPosition);
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
	}

	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	protected unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, TEnumAsByte<ETouchIndex>, FVector>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__OnTouchActionCallback_DelegateParams*)__Parameters)->isPress, ((__OnTouchActionCallback_DelegateParams*)__Parameters)->TouchIndex, ((__OnTouchActionCallback_DelegateParams*)__Parameters)->TouchPosition);
	}
}
