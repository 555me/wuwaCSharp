using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnDialogueAudioEvent : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FOnDialogueAudioEvent_DelegateParams
	{
		[FieldOffset(0)]
		public bool bShow;

		[FieldOffset(8)]
		public FString AudioKey;

		[FieldOffset(24)]
		public int AudioTransitionDuration;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SequenceDialogue.OnDialogueAudioEvent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SequenceDialogue.OnDialogueAudioEvent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnDialogueAudioEvent()
	{
	}

	public FOnDialogueAudioEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnDialogueAudioEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool, string, int>) ?? ((Action<bool, string, int>)Delegate.CreateDelegate(typeof(Action<bool, string, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<bool, string, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<bool, string, int> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool bShow, string AudioKey, int AudioTransitionDuration)
	{
		__FOnDialogueAudioEvent_DelegateParams* ptr = (__FOnDialogueAudioEvent_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bShow = bShow;
		FString.CopyFrom(&ptr->AudioKey, AudioKey);
		ptr->AudioTransitionDuration = AudioTransitionDuration;
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, string, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: FString.ToString(&((__FOnDialogueAudioEvent_DelegateParams*)__Parameters)->AudioKey), arg1: ((__FOnDialogueAudioEvent_DelegateParams*)__Parameters)->bShow, arg3: ((__FOnDialogueAudioEvent_DelegateParams*)__Parameters)->AudioTransitionDuration);
	}
}
