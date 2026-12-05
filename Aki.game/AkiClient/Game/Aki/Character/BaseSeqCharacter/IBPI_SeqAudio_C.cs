using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseSeqCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseSeqCharacter/BPI_SeqAudio.BPI_SeqAudio_C")]
public interface IBPI_SeqAudio_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetSeqAudio_FunctionParams
	{
		[FieldOffset(0)]
		public nint SeqAudio;
	}

	const string __ObjectPath = "/Game/Aki/Character/BaseSeqCharacter/BPI_SeqAudio.BPI_SeqAudio_C";

	[SkipLocalsInit]
	unsafe void GetSeqAudio(ref SeqAudio_Seq_V2_C? SeqAudio)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqAudio_FunctionParams* ptr = (__GetSeqAudio_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SeqAudio_C_ReflectionImplementationFields.__GetSeqAudio_NativeFunctionPtr), (void*)ptr, 1);
		SeqAudio_Seq_V2_C? obj = SeqAudio;
		ptr->SeqAudio = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SeqAudio_C_ReflectionImplementationFields.__GetSeqAudio_NativeFunctionPtr, (void*)ptr);
		SeqAudio = BuiltinUtils.GetOrCreateUObjectByNativePointer<SeqAudio_Seq_V2_C>(ptr->SeqAudio);
	}
}
