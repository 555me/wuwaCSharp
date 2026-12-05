using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnShowCaptureDialogue : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 56)]
	private ref struct __FOnShowCaptureDialogue_DelegateParams
	{
		[FieldOffset(0)]
		public bool bShow;

		[FieldOffset(8)]
		public byte SpeakerName;

		[FieldOffset(32)]
		public byte DialogueKey;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/SequenceDialogue.OnShowCaptureDialogue__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/SequenceDialogue.OnShowCaptureDialogue__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnShowCaptureDialogue()
	{
	}

	public FOnShowCaptureDialogue(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnShowCaptureDialogue(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool, FText, FText>) ?? ((Action<bool, FText, FText>)Delegate.CreateDelegate(typeof(Action<bool, FText, FText>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<bool, FText, FText> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<bool, FText, FText> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool bShow, in FText SpeakerName, in FText DialogueKey)
	{
		__FOnShowCaptureDialogue_DelegateParams* ptr = (__FOnShowCaptureDialogue_DelegateParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bShow = bShow;
		FText.NativeMove(&ptr->SpeakerName, (void*)SpeakerName.NativePtr);
		FText.NativeMove(&ptr->DialogueKey, (void*)DialogueKey.NativePtr);
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, FText, FText>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: new FText((nint)(&((__FOnShowCaptureDialogue_DelegateParams*)__Parameters)->SpeakerName), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg3: new FText((nint)(&((__FOnShowCaptureDialogue_DelegateParams*)__Parameters)->DialogueKey), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg1: ((__FOnShowCaptureDialogue_DelegateParams*)__Parameters)->bShow);
	}
}
