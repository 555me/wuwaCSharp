using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FEnvironmentUpdatedDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAudio.KuroAudioEnvironmentSubsystem:EnvironmentUpdatedDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UKuroAudioEnvironmentSubsystem.__EnvironmentUpdatedDelegate__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UKuroAudioEnvironmentSubsystem.__EnvironmentUpdatedDelegate__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroAudio.KuroAudioEnvironmentSubsystem:EnvironmentUpdatedDelegate__DelegateSignature");
		}
		return UKuroAudioEnvironmentSubsystem.__EnvironmentUpdatedDelegate__DelegateSignature_NativeFunctionPtr;
	}

	public FEnvironmentUpdatedDelegate()
	{
	}

	public FEnvironmentUpdatedDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEnvironmentUpdatedDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action) ?? ((Action)Delegate.CreateDelegate(typeof(Action), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast()
	{
		BroadcastInternal(null);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action) ?? throw new ArgumentException(target?.GetType().ToString()))();
	}
}
