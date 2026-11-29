using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.UI.Manager;

[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public sealed class 子弹撞到水面时 : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 64)]
	private ref struct __子弹撞到水面时_DelegateParams
	{
		[FieldOffset(0)]
		public FVectorDouble ImpactPoint;

		[FieldOffset(24)]
		public nint Config;

		[FieldOffset(32)]
		public FVectorDouble OriginPoint;

		[FieldOffset(56)]
		public int Id;
	}

	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static CallbackType _003C0_003E__OnScriptCallback;
	}

	public const string __ObjectPath = "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:子弹撞到水面时__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		return UFunctionStackOnlyPtr.op_Implicit(StaticFunctionPtr());
	}

	private static nint StaticFunctionPtr()
	{
		if (BP_EventManager_C.__子弹撞到水面时__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			BP_EventManager_C.__子弹撞到水面时__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked((UnrealUObject)null, "/Game/Aki/UI/Manager/BP_EventManager.BP_EventManager_C:子弹撞到水面时__DelegateSignature");
		}
		return BP_EventManager_C.__子弹撞到水面时__DelegateSignature_NativeFunctionPtr;
	}

	public 子弹撞到水面时()
	{
	}

	public 子弹撞到水面时(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public 子弹撞到水面时(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<FVectorDouble, BP_SceneBattleInteract_C, FVectorDouble, int>) ?? ((Action<FVectorDouble, BP_SceneBattleInteract_C, FVectorDouble, int>)Delegate.CreateDelegate(typeof(Action<FVectorDouble, BP_SceneBattleInteract_C, FVectorDouble, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<FVectorDouble, BP_SceneBattleInteract_C?, FVectorDouble, int> Callback)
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

	public void Remove(Action<FVectorDouble, BP_SceneBattleInteract_C?, FVectorDouble, int> Callback)
	{
		((FMulticastScriptDelegate)this).Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(FVectorDouble ImpactPoint, BP_SceneBattleInteract_C? Config, FVectorDouble OriginPoint, int Id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		__子弹撞到水面时_DelegateParams* ptr = (__子弹撞到水面时_DelegateParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(StaticFunctionPtr()), (void*)ptr, 1);
		Unsafe.Write(&ptr->ImpactPoint, ImpactPoint);
		ptr->Config = ((Config != null) ? ((UnrealObject)Config).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->OriginPoint, OriginPoint);
		ptr->Id = Id;
		((FMulticastScriptDelegate)this).BroadcastInternal((void*)ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FVectorDouble, BP_SceneBattleInteract_C, FVectorDouble, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_SceneBattleInteract_C>(((__子弹撞到水面时_DelegateParams*)__Parameters)->Config), arg1: ((__子弹撞到水面时_DelegateParams*)__Parameters)->ImpactPoint, arg3: ((__子弹撞到水面时_DelegateParams*)__Parameters)->OriginPoint, arg4: ((__子弹撞到水面时_DelegateParams*)__Parameters)->Id);
	}
}
