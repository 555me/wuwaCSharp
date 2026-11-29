using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Interface;

[UnrealObjectPath("/Game/Aki/Sequence/Interface/BPI_SeqBindingActor.BPI_SeqBindingActor_C")]
public interface IBPI_SeqBindingActor_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetSeqBindingTag_FunctionParams
	{
		[FieldOffset(0)]
		public FName Tag;
	}

	const string __ObjectPath = "/Game/Aki/Sequence/Interface/BPI_SeqBindingActor.BPI_SeqBindingActor_C";

	[SkipLocalsInit]
	unsafe void GetSeqBindingTag(ref FName Tag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqBindingTag_FunctionParams* ptr = (__GetSeqBindingTag_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SeqBindingActor_C_ReflectionImplementationFields.__GetSeqBindingTag_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Tag, Tag);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SeqBindingActor_C_ReflectionImplementationFields.__GetSeqBindingTag_NativeFunctionPtr, (void*)ptr);
		Tag = ptr->Tag;
	}
}
