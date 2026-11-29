using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Manager;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class 角色状态切换时 : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __角色状态切换时_DelegateParams
	{
		[FieldOffset(0)]
		public nint 角色;

		[FieldOffset(8)]
		public TEnumAsByte<ECharacterState> 老状态;

		[FieldOffset(9)]
		public TEnumAsByte<ECharacterState> 新状态;

		[FieldOffset(10)]
		public bool 主控;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:角色状态切换时__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (BP_EventManager_C.__角色状态切换时__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			BP_EventManager_C.__角色状态切换时__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:角色状态切换时__DelegateSignature");
		}
		return BP_EventManager_C.__角色状态切换时__DelegateSignature_NativeFunctionPtr;
	}

	public 角色状态切换时()
	{
	}

	public 角色状态切换时(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public 角色状态切换时(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<TsBaseCharacter, TEnumAsByte<ECharacterState>, TEnumAsByte<ECharacterState>, bool>) ?? ((Action<TsBaseCharacter, TEnumAsByte<ECharacterState>, TEnumAsByte<ECharacterState>, bool>)Delegate.CreateDelegate(typeof(Action<TsBaseCharacter, TEnumAsByte<ECharacterState>, TEnumAsByte<ECharacterState>, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<TsBaseCharacter?, TEnumAsByte<ECharacterState>, TEnumAsByte<ECharacterState>, bool> Callback)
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

	public void Remove(Action<TsBaseCharacter?, TEnumAsByte<ECharacterState>, TEnumAsByte<ECharacterState>, bool> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(TsBaseCharacter? 角色, ECharacterState 老状态, ECharacterState 新状态, bool 主控)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		__角色状态切换时_DelegateParams* ptr = (__角色状态切换时_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		ptr->角色 = ((角色 != null) ? ((UnrealObject)角色).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->老状态, TEnumAsByte<ECharacterState>.op_Implicit(老状态));
		Unsafe.Write(&ptr->新状态, TEnumAsByte<ECharacterState>.op_Implicit(新状态));
		ptr->主控 = 主控;
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<TsBaseCharacter, TEnumAsByte<ECharacterState>, TEnumAsByte<ECharacterState>, bool> obj = (target as Action<TsBaseCharacter, TEnumAsByte<ECharacterState>, TEnumAsByte<ECharacterState>, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		TsBaseCharacter orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<TsBaseCharacter>(((__角色状态切换时_DelegateParams*)__Parameters)->角色);
		obj(orCreateUObjectByNativePointer, ((__角色状态切换时_DelegateParams*)__Parameters)->老状态, ((__角色状态切换时_DelegateParams*)__Parameters)->新状态, ((__角色状态切换时_DelegateParams*)__Parameters)->主控);
	}
}
