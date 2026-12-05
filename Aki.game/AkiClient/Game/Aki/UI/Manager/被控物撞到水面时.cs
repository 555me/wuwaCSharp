using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Manager;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class 被控物撞到水面时 : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __被控物撞到水面时_DelegateParams
	{
		[FieldOffset(0)]
		public nint 被控物;

		[FieldOffset(8)]
		public nint 水面;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:被控物撞到水面时__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (BP_EventManager_C.__被控物撞到水面时__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			BP_EventManager_C.__被控物撞到水面时__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:被控物撞到水面时__DelegateSignature");
		}
		return BP_EventManager_C.__被控物撞到水面时__DelegateSignature_NativeFunctionPtr;
	}

	public 被控物撞到水面时()
	{
	}

	public 被控物撞到水面时(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public 被控物撞到水面时(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<AActor, AActor>) ?? ((Action<AActor, AActor>)Delegate.CreateDelegate(typeof(Action<AActor, AActor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<AActor?, AActor?> Callback)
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

	public void Remove(Action<AActor?, AActor?> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(AActor? 被控物, AActor? 水面)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__被控物撞到水面时_DelegateParams* ptr = (__被控物撞到水面时_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->被控物 = ((被控物 != null) ? ((UnrealObject)被控物).NativePtr : IntPtr.Zero);
		ptr->水面 = ((水面 != null) ? ((UnrealObject)水面).NativePtr : IntPtr.Zero);
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AActor, AActor> obj = (target as Action<AActor, AActor>) ?? throw new ArgumentException(target?.GetType().ToString());
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__被控物撞到水面时_DelegateParams*)__Parameters)->被控物);
		AActor orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__被控物撞到水面时_DelegateParams*)__Parameters)->水面);
		obj(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
