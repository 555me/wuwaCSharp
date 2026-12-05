using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnDialogueEvent : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 56)]
	private ref struct __FOnDialogueEvent_DelegateParams
	{
		[FieldOffset(0)]
		public bool bShow;

		[FieldOffset(8)]
		public byte DialogueID;

		[FieldOffset(32)]
		public int GuardTime;

		[FieldOffset(36)]
		public int AudioDelay;

		[FieldOffset(40)]
		public int AudioTransitionDuration;

		[FieldOffset(44)]
		public ELanguageAudio LanguageType;

		[FieldOffset(48)]
		public int AutoPlayDelay;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SequenceDialogue.OnDialogueEvent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SequenceDialogue.OnDialogueEvent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnDialogueEvent()
	{
	}

	public FOnDialogueEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnDialogueEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool, FText, int, int, int, ELanguageAudio, int>) ?? ((Action<bool, FText, int, int, int, ELanguageAudio, int>)Delegate.CreateDelegate(typeof(Action<bool, FText, int, int, int, ELanguageAudio, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<bool, FText, int, int, int, ELanguageAudio, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<bool, FText, int, int, int, ELanguageAudio, int> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool bShow, in FText DialogueID, int GuardTime, int AudioDelay, int AudioTransitionDuration, ELanguageAudio LanguageType, int AutoPlayDelay)
	{
		__FOnDialogueEvent_DelegateParams* ptr = (__FOnDialogueEvent_DelegateParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bShow = bShow;
		FText.NativeMove(&ptr->DialogueID, (void*)DialogueID.NativePtr);
		ptr->GuardTime = GuardTime;
		ptr->AudioDelay = AudioDelay;
		ptr->AudioTransitionDuration = AudioTransitionDuration;
		ptr->LanguageType = LanguageType;
		ptr->AutoPlayDelay = AutoPlayDelay;
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, FText, int, int, int, ELanguageAudio, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: new FText((nint)(&((__FOnDialogueEvent_DelegateParams*)__Parameters)->DialogueID), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg1: ((__FOnDialogueEvent_DelegateParams*)__Parameters)->bShow, arg3: ((__FOnDialogueEvent_DelegateParams*)__Parameters)->GuardTime, arg4: ((__FOnDialogueEvent_DelegateParams*)__Parameters)->AudioDelay, arg5: ((__FOnDialogueEvent_DelegateParams*)__Parameters)->AudioTransitionDuration, arg6: ((__FOnDialogueEvent_DelegateParams*)__Parameters)->LanguageType, arg7: ((__FOnDialogueEvent_DelegateParams*)__Parameters)->AutoPlayDelay);
	}
}
