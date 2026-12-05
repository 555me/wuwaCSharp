using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Manager;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class 角色部位弱点打击时 : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __角色部位弱点打击时_DelegateParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public FGameplayTag 部位Tag;

		[FieldOffset(24)]
		public nint 攻击者;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:角色部位弱点打击时__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (BP_EventManager_C.__角色部位弱点打击时__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			BP_EventManager_C.__角色部位弱点打击时__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:角色部位弱点打击时__DelegateSignature");
		}
		return BP_EventManager_C.__角色部位弱点打击时__DelegateSignature_NativeFunctionPtr;
	}

	public 角色部位弱点打击时()
	{
	}

	public 角色部位弱点打击时(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public 角色部位弱点打击时(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<TsBaseCharacter, FGameplayTag, TsBaseCharacter>) ?? ((Action<TsBaseCharacter, FGameplayTag, TsBaseCharacter>)Delegate.CreateDelegate(typeof(Action<TsBaseCharacter, FGameplayTag, TsBaseCharacter>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<TsBaseCharacter?, FGameplayTag, TsBaseCharacter?> Callback)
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

	public void Remove(Action<TsBaseCharacter?, FGameplayTag, TsBaseCharacter?> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(TsBaseCharacter? 角色, FGameplayTag 部位Tag, TsBaseCharacter? 攻击者)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		__角色部位弱点打击时_DelegateParams* ptr = (__角色部位弱点打击时_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->部位Tag, 部位Tag);
		ptr->攻击者 = ((攻击者 != null) ? ((UnrealObject)攻击者).NativePtr : IntPtr.Zero);
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<TsBaseCharacter, FGameplayTag, TsBaseCharacter>) ?? throw new ArgumentException(target?.GetType().ToString()))(BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(((__角色部位弱点打击时_DelegateParams*)__Parameters)->角色), arg3: BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(((__角色部位弱点打击时_DelegateParams*)__Parameters)->攻击者), arg2: ((__角色部位弱点打击时_DelegateParams*)__Parameters)->部位Tag);
	}
}
