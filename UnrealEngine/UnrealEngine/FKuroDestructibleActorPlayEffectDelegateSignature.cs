using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FKuroDestructibleActorPlayEffectDelegateSignature : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 80)]
	private ref struct __FKuroDestructibleActorPlayEffectDelegateSignature_DelegateParams
	{
		[FieldOffset(0)]
		public byte EffectData;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleActorPlayEffectDelegateSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroDestructibleActorPlayEffectDelegateSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroDestructibleActorPlayEffectDelegateSignature()
	{
	}

	public FKuroDestructibleActorPlayEffectDelegateSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroDestructibleActorPlayEffectDelegateSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FKuroDestructibleEffect>) ?? ((Action<FKuroDestructibleEffect>)Delegate.CreateDelegate(typeof(Action<FKuroDestructibleEffect>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FKuroDestructibleEffect> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(FKuroDestructibleEffect? EffectData)
	{
		__FKuroDestructibleActorPlayEffectDelegateSignature_DelegateParams* ptr = (__FKuroDestructibleActorPlayEffectDelegateSignature_DelegateParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (EffectData != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroDestructibleEffect.StaticStruct(), (nint)(&ptr->EffectData), EffectData.NativePtr);
		}
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FKuroDestructibleEffect> obj = (target as Action<FKuroDestructibleEffect>) ?? throw new ArgumentException(target?.GetType().ToString());
		FKuroDestructibleEffect obj2 = new FKuroDestructibleEffect((nint)(&((__FKuroDestructibleActorPlayEffectDelegateSignature_DelegateParams*)__Parameters)->EffectData), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
