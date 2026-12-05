using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnDialogueMouthWithUnisonEvent : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnDialogueMouthWithUnisonEvent_ScriptDelegate(bool bShow, in FText SpeakerName, in FText DialogueKey, in int SpeakerId, in TArray<int>? UnisonIdList);

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	private ref struct __FOnDialogueMouthWithUnisonEvent_DelegateParams
	{
		[FieldOffset(0)]
		public bool bShow;

		[FieldOffset(8)]
		public byte SpeakerName;

		[FieldOffset(32)]
		public byte DialogueKey;

		[FieldOffset(56)]
		public int SpeakerId;

		[FieldOffset(64)]
		public byte UnisonIdList;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SequenceDialogue.OnDialogueMouthWithUnisonEvent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SequenceDialogue.OnDialogueMouthWithUnisonEvent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnDialogueMouthWithUnisonEvent()
	{
	}

	public FOnDialogueMouthWithUnisonEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnDialogueMouthWithUnisonEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as FOnDialogueMouthWithUnisonEvent_ScriptDelegate) ?? ((FOnDialogueMouthWithUnisonEvent_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnDialogueMouthWithUnisonEvent_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(FOnDialogueMouthWithUnisonEvent_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(FOnDialogueMouthWithUnisonEvent_ScriptDelegate Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool bShow, in FText SpeakerName, in FText DialogueKey, in int SpeakerId, in TArray<int>? UnisonIdList)
	{
		__FOnDialogueMouthWithUnisonEvent_DelegateParams* ptr = (__FOnDialogueMouthWithUnisonEvent_DelegateParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bShow = bShow;
		FText.NativeMove(&ptr->SpeakerName, (void*)SpeakerName.NativePtr);
		FText.NativeMove(&ptr->DialogueKey, (void*)DialogueKey.NativePtr);
		ptr->SpeakerId = SpeakerId;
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
		FOnDialogueMouthWithUnisonEvent_ScriptDelegate obj = (target as FOnDialogueMouthWithUnisonEvent_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		FText SpeakerName = new FText((nint)(&((__FOnDialogueMouthWithUnisonEvent_DelegateParams*)__Parameters)->SpeakerName), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		FText DialogueKey = new FText((nint)(&((__FOnDialogueMouthWithUnisonEvent_DelegateParams*)__Parameters)->DialogueKey), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		TArray<int> UnisonIdList = new TArray<int>((nint)(&((__FOnDialogueMouthWithUnisonEvent_DelegateParams*)__Parameters)->UnisonIdList), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(((__FOnDialogueMouthWithUnisonEvent_DelegateParams*)__Parameters)->bShow, in SpeakerName, in DialogueKey, in ((__FOnDialogueMouthWithUnisonEvent_DelegateParams*)__Parameters)->SpeakerId, in UnisonIdList);
		FText.NativeCopy(&((__FOnDialogueMouthWithUnisonEvent_DelegateParams*)__Parameters)->SpeakerName, (void*)SpeakerName.NativePtr);
		FText.NativeCopy(&((__FOnDialogueMouthWithUnisonEvent_DelegateParams*)__Parameters)->DialogueKey, (void*)DialogueKey.NativePtr);
		UnisonIdList?.CopyTo((nint)(&((__FOnDialogueMouthWithUnisonEvent_DelegateParams*)__Parameters)->UnisonIdList));
	}
}
