using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Manager;

[UnrealObjectPath("/Game/Aki/Sequence/Manager/BPI_SequenceVelocity.BPI_SequenceVelocity_C")]
public interface IBPI_SequenceVelocity_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetSequenceVelocity_FunctionParams
	{
		[FieldOffset(0)]
		public float Velocity;
	}

	const string __ObjectPath = "/Game/Aki/Sequence/Manager/BPI_SequenceVelocity.BPI_SequenceVelocity_C";

	[SkipLocalsInit]
	unsafe void GetSequenceVelocity(ref float Velocity)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSequenceVelocity_FunctionParams* ptr = (__GetSequenceVelocity_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SequenceVelocity_C_ReflectionImplementationFields.__GetSequenceVelocity_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Velocity = Velocity;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SequenceVelocity_C_ReflectionImplementationFields.__GetSequenceVelocity_NativeFunctionPtr, (void*)ptr);
		Velocity = ptr->Velocity;
	}
}
