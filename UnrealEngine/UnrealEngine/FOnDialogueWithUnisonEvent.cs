using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnDialogueWithUnisonEvent : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnDialogueWithUnisonEvent_ScriptDelegate(bool bShow, in FText DialogueID, int GuardTime, int AudioDelay, int AudioTransitionDuration, ELanguageAudio LanguageType, int AutoPlayDelay, in TArray<int>? UnisonIdList);

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	private ref struct __FOnDialogueWithUnisonEvent_DelegateParams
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

		[FieldOffset(56)]
		public byte UnisonIdList;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SequenceDialogue.OnDialogueWithUnisonEvent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SequenceDialogue.OnDialogueWithUnisonEvent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnDialogueWithUnisonEvent()
	{
	}

	public FOnDialogueWithUnisonEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnDialogueWithUnisonEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as FOnDialogueWithUnisonEvent_ScriptDelegate) ?? ((FOnDialogueWithUnisonEvent_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnDialogueWithUnisonEvent_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(FOnDialogueWithUnisonEvent_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(FOnDialogueWithUnisonEvent_ScriptDelegate Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool bShow, in FText DialogueID, int GuardTime, int AudioDelay, int AudioTransitionDuration, ELanguageAudio LanguageType, int AutoPlayDelay, in TArray<int>? UnisonIdList)
	{
		__FOnDialogueWithUnisonEvent_DelegateParams* ptr = (__FOnDialogueWithUnisonEvent_DelegateParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bShow = bShow;
		FText.NativeMove(&ptr->DialogueID, (void*)DialogueID.NativePtr);
		ptr->GuardTime = GuardTime;
		ptr->AudioDelay = AudioDelay;
		ptr->AudioTransitionDuration = AudioTransitionDuration;
		ptr->LanguageType = LanguageType;
		ptr->AutoPlayDelay = AutoPlayDelay;
		TArray<int>? obj = UnisonIdList;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->UnisonIdList));
		}
		BroadcastInternal(ptr);
		UnisonIdList?.MoveAssign((nint)(&ptr->UnisonIdList));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnDialogueWithUnisonEvent_ScriptDelegate obj = (target as FOnDialogueWithUnisonEvent_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		FText DialogueID = new FText((nint)(&((__FOnDialogueWithUnisonEvent_DelegateParams*)__Parameters)->DialogueID), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		TArray<int> UnisonIdList = new TArray<int>((nint)(&((__FOnDialogueWithUnisonEvent_DelegateParams*)__Parameters)->UnisonIdList), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(((__FOnDialogueWithUnisonEvent_DelegateParams*)__Parameters)->bShow, in DialogueID, ((__FOnDialogueWithUnisonEvent_DelegateParams*)__Parameters)->GuardTime, ((__FOnDialogueWithUnisonEvent_DelegateParams*)__Parameters)->AudioDelay, ((__FOnDialogueWithUnisonEvent_DelegateParams*)__Parameters)->AudioTransitionDuration, ((__FOnDialogueWithUnisonEvent_DelegateParams*)__Parameters)->LanguageType, ((__FOnDialogueWithUnisonEvent_DelegateParams*)__Parameters)->AutoPlayDelay, in UnisonIdList);
		FText.NativeCopy(&((__FOnDialogueWithUnisonEvent_DelegateParams*)__Parameters)->DialogueID, (void*)DialogueID.NativePtr);
		UnisonIdList?.CopyTo((nint)(&((__FOnDialogueWithUnisonEvent_DelegateParams*)__Parameters)->UnisonIdList));
	}
}
