using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Manager;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class 角色部位血量变化时 : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __角色部位血量变化时_DelegateParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FGameplayTag 部位Tag;

		[FieldOffset(20)]
		public float 变化前血量比例;

		[FieldOffset(24)]
		public float 变化后血量比例;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:角色部位血量变化时__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (BP_EventManager_C.__角色部位血量变化时__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			BP_EventManager_C.__角色部位血量变化时__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:角色部位血量变化时__DelegateSignature");
		}
		return BP_EventManager_C.__角色部位血量变化时__DelegateSignature_NativeFunctionPtr;
	}

	public 角色部位血量变化时()
	{
	}

	public 角色部位血量变化时(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public 角色部位血量变化时(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<TsBaseCharacter, FGameplayTag, float, float>) ?? ((Action<TsBaseCharacter, FGameplayTag, float, float>)Delegate.CreateDelegate(typeof(Action<TsBaseCharacter, FGameplayTag, float, float>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<TsBaseCharacter?, FGameplayTag, float, float> Callback)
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

	public void Remove(Action<TsBaseCharacter?, FGameplayTag, float, float> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(TsBaseCharacter? 角色, FGameplayTag 部位Tag, float 变化前血量比例, float 变化后血量比例)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		__角色部位血量变化时_DelegateParams* ptr = (__角色部位血量变化时_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->部位Tag, 部位Tag);
		ptr->变化前血量比例 = 变化前血量比例;
		ptr->变化后血量比例 = 变化后血量比例;
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<TsBaseCharacter, FGameplayTag, float, float> obj = (target as Action<TsBaseCharacter, FGameplayTag, float, float>) ?? throw new ArgumentException(target?.GetType().ToString());
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(((__角色部位血量变化时_DelegateParams*)__Parameters)->角色);
		obj(orCreateUObjectByNativePointer, ((__角色部位血量变化时_DelegateParams*)__Parameters)->部位Tag, ((__角色部位血量变化时_DelegateParams*)__Parameters)->变化前血量比例, ((__角色部位血量变化时_DelegateParams*)__Parameters)->变化后血量比例);
	}
}
