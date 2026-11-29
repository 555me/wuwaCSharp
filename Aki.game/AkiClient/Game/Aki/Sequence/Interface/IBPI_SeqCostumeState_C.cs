using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Interface;

[UnrealObjectPath("/Game/Aki/Sequence/Interface/BPI_SeqCostumeState.BPI_SeqCostumeState_C")]
public interface IBPI_SeqCostumeState_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ApplySeqCostumeState_FunctionParams
	{
		[FieldOffset(0)]
		public int State;
	}

	const string __ObjectPath = "/Game/Aki/Sequence/Interface/BPI_SeqCostumeState.BPI_SeqCostumeState_C";

	[SkipLocalsInit]
	unsafe void ClearSeqCostumeState()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SeqCostumeState_C_ReflectionImplementationFields.__ClearSeqCostumeState_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void ApplySeqCostumeState(int State)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ApplySeqCostumeState_FunctionParams* ptr = (__ApplySeqCostumeState_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SeqCostumeState_C_ReflectionImplementationFields.__ApplySeqCostumeState_NativeFunctionPtr), (void*)ptr, 1);
		ptr->State = State;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SeqCostumeState_C_ReflectionImplementationFields.__ApplySeqCostumeState_NativeFunctionPtr, (void*)ptr);
	}
}
