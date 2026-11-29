using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnDialogueMouthEvent : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 64)]
	private ref struct __FOnDialogueMouthEvent_DelegateParams
	{
		[FieldOffset(0)]
		public bool bShow;

		[FieldOffset(8)]
		public byte SpeakerName;

		[FieldOffset(32)]
		public byte DialogueKey;

		[FieldOffset(56)]
		public int SpeakerId;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SequenceDialogue.OnDialogueMouthEvent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SequenceDialogue.OnDialogueMouthEvent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnDialogueMouthEvent()
	{
	}

	public FOnDialogueMouthEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnDialogueMouthEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool, FText, FText, int>) ?? ((Action<bool, FText, FText, int>)Delegate.CreateDelegate(typeof(Action<bool, FText, FText, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<bool, FText, FText, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<bool, FText, FText, int> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool bShow, in FText SpeakerName, in FText DialogueKey, in int SpeakerId)
	{
		__FOnDialogueMouthEvent_DelegateParams* ptr = (__FOnDialogueMouthEvent_DelegateParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bShow = bShow;
		FText.NativeMove(&ptr->SpeakerName, (void*)SpeakerName.NativePtr);
		FText.NativeMove(&ptr->DialogueKey, (void*)DialogueKey.NativePtr);
		ptr->SpeakerId = SpeakerId;
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, FText, FText, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: new FText((nint)(&((__FOnDialogueMouthEvent_DelegateParams*)__Parameters)->SpeakerName), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg3: new FText((nint)(&((__FOnDialogueMouthEvent_DelegateParams*)__Parameters)->DialogueKey), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg1: ((__FOnDialogueMouthEvent_DelegateParams*)__Parameters)->bShow, arg4: ((__FOnDialogueMouthEvent_DelegateParams*)__Parameters)->SpeakerId);
	}
}
