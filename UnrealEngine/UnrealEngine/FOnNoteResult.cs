using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnNoteResult : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	private ref struct __FOnNoteResult_DelegateParams
	{
		[FieldOffset(0)]
		public int NoteIndex;

		[FieldOffset(4)]
		public EKuroRhythmGameNoteType NoteType;

		[FieldOffset(5)]
		public EKuroRhythmGameRating Result;

		[FieldOffset(8)]
		public FVectorDouble WorldPosition;

		[FieldOffset(32)]
		public FQuat Rotation;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroRhythmGame.OnNoteResult__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroRhythmGame.OnNoteResult__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnNoteResult()
	{
	}

	public FOnNoteResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnNoteResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, EKuroRhythmGameNoteType, EKuroRhythmGameRating, FVectorDouble, FQuat>) ?? ((Action<int, EKuroRhythmGameNoteType, EKuroRhythmGameRating, FVectorDouble, FQuat>)Delegate.CreateDelegate(typeof(Action<int, EKuroRhythmGameNoteType, EKuroRhythmGameRating, FVectorDouble, FQuat>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int, EKuroRhythmGameNoteType, EKuroRhythmGameRating, FVectorDouble, FQuat> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<int, EKuroRhythmGameNoteType, EKuroRhythmGameRating, FVectorDouble, FQuat> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int NoteIndex, EKuroRhythmGameNoteType NoteType, EKuroRhythmGameRating Result, FVectorDouble WorldPosition, FQuat Rotation)
	{
		__FOnNoteResult_DelegateParams* ptr = (__FOnNoteResult_DelegateParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->NoteIndex = NoteIndex;
		ptr->NoteType = NoteType;
		ptr->Result = Result;
		ptr->WorldPosition = WorldPosition;
		ptr->Rotation = Rotation;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, EKuroRhythmGameNoteType, EKuroRhythmGameRating, FVectorDouble, FQuat>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnNoteResult_DelegateParams*)__Parameters)->NoteIndex, ((__FOnNoteResult_DelegateParams*)__Parameters)->NoteType, ((__FOnNoteResult_DelegateParams*)__Parameters)->Result, ((__FOnNoteResult_DelegateParams*)__Parameters)->WorldPosition, ((__FOnNoteResult_DelegateParams*)__Parameters)->Rotation);
	}
}
