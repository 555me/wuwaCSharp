using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Common.DollMachine;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class OnBeginPlay : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __OnBeginPlay_DelegateParams
	{
		[FieldOffset(0)]
		public nint Actor;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Common/DollMachine/BP_DollActor.BP_DollActor_C:OnBeginPlay__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (BP_DollActor_C.__OnBeginPlay__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			BP_DollActor_C.__OnBeginPlay__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Scene/Common/DollMachine/BP_DollActor.BP_DollActor_C:OnBeginPlay__DelegateSignature");
		}
		return BP_DollActor_C.__OnBeginPlay__DelegateSignature_NativeFunctionPtr;
	}

	public OnBeginPlay()
	{
	}

	public OnBeginPlay(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public OnBeginPlay(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<BP_DollActor_C>) ?? ((Action<BP_DollActor_C>)Delegate.CreateDelegate(typeof(Action<BP_DollActor_C>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<BP_DollActor_C?> Callback)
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

	public void Remove(Action<BP_DollActor_C?> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(BP_DollActor_C? Actor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__OnBeginPlay_DelegateParams* ptr = (__OnBeginPlay_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->Actor = ((Actor != null) ? ((UnrealObject)Actor).NativePtr : IntPtr.Zero);
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<BP_DollActor_C> obj = (target as Action<BP_DollActor_C>) ?? throw new ArgumentException(target?.GetType().ToString());
		BP_DollActor_C orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_DollActor_C>(((__OnBeginPlay_DelegateParams*)__Parameters)->Actor);
		obj(orCreateUObjectByNativePointer);
	}
}
