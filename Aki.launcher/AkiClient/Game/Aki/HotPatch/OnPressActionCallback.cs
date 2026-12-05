using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.HotPatch;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class OnPressActionCallback : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __OnPressActionCallback_DelegateParams
	{
		[FieldOffset(0)]
		public bool isPress;

		[FieldOffset(8)]
		public FString actionName;

		[FieldOffset(24)]
		public byte key;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/HotPatch/TsHotFixActionHandle.TsHotFixActionHandle_C:OnPressActionCallback__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (TsHotFixActionHandle_C.__OnPressActionCallback__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			TsHotFixActionHandle_C.__OnPressActionCallback__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/HotPatch/TsHotFixActionHandle.TsHotFixActionHandle_C:OnPressActionCallback__DelegateSignature");
		}
		return TsHotFixActionHandle_C.__OnPressActionCallback__DelegateSignature_NativeFunctionPtr;
	}

	public OnPressActionCallback()
	{
	}

	public OnPressActionCallback(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public OnPressActionCallback(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool, string, FKey>) ?? ((Action<bool, string, FKey>)Delegate.CreateDelegate(typeof(Action<bool, string, FKey>), Callback.Target, Callback.Method)));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	public unsafe void Add(Action<bool, string, FKey> Callback)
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
	public void Remove(Action<bool, string, FKey> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining | MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	public unsafe void Broadcast(bool isPress, string actionName, FKey? key)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		__OnPressActionCallback_DelegateParams* ptr = (__OnPressActionCallback_DelegateParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->isPress = isPress;
		FString.CopyFrom((void*)(&ptr->actionName), actionName);
		if ((UnrealScriptStructProxy)(object)key != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), (nint)(&ptr->key), ((UnrealObject)key).NativePtr, 1, false);
		}
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(TsHotFixActionHandle_C.__OnPressActionCallback__DelegateSignature_NativeFunctionPtr), (void*)ptr, 1);
	}

	[MethodImpl(MethodImplOptions.AggressiveOptimization)]
	[SkipLocalsInit]
	protected unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, string, FKey>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: FString.ToString((void*)(&((__OnPressActionCallback_DelegateParams*)__Parameters)->actionName)), arg3: new FKey((nint)(&((__OnPressActionCallback_DelegateParams*)__Parameters)->key), true, true), arg1: ((__OnPressActionCallback_DelegateParams*)__Parameters)->isPress);
	}
}
