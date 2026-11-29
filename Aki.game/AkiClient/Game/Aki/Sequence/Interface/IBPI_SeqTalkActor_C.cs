using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Interface;

[UnrealObjectPath("/Game/Aki/Sequence/Interface/BPI_SeqTalkActor.BPI_SeqTalkActor_C")]
public interface IBPI_SeqTalkActor_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetSeqMouthAnimInstance_FunctionParams
	{
		[FieldOffset(0)]
		public nint AnimInstance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetSeqTalkId_FunctionParams
	{
		[FieldOffset(0)]
		public int TalkID;

		[FieldOffset(4)]
		public int TalkID_SP;
	}

	const string __ObjectPath = "/Game/Aki/Sequence/Interface/BPI_SeqTalkActor.BPI_SeqTalkActor_C";

	[SkipLocalsInit]
	unsafe void GetSeqMouthAnimInstance(ref UAnimInstance? AnimInstance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqMouthAnimInstance_FunctionParams* ptr = (__GetSeqMouthAnimInstance_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SeqTalkActor_C_ReflectionImplementationFields.__GetSeqMouthAnimInstance_NativeFunctionPtr), (void*)ptr, 1);
		UAnimInstance? obj = AnimInstance;
		ptr->AnimInstance = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SeqTalkActor_C_ReflectionImplementationFields.__GetSeqMouthAnimInstance_NativeFunctionPtr, (void*)ptr);
		AnimInstance = BuiltinUtils.GetOrCreateUObjectByNativePointer<UAnimInstance>(ptr->AnimInstance);
	}

	[SkipLocalsInit]
	unsafe void GetSeqTalkId(ref int TalkID, ref int TalkID_SP)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqTalkId_FunctionParams* ptr = (__GetSeqTalkId_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SeqTalkActor_C_ReflectionImplementationFields.__GetSeqTalkId_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TalkID = TalkID;
		ptr->TalkID_SP = TalkID_SP;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SeqTalkActor_C_ReflectionImplementationFields.__GetSeqTalkId_NativeFunctionPtr, (void*)ptr);
		TalkID = ptr->TalkID;
		TalkID_SP = ptr->TalkID_SP;
	}
}
