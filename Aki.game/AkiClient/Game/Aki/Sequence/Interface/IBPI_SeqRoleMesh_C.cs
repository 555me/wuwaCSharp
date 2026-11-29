using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Interface;

[UnrealObjectPath("/Game/Aki/Sequence/Interface/BPI_SeqRoleMesh.BPI_SeqRoleMesh_C")]
public interface IBPI_SeqRoleMesh_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __GetSeqMeshRef_FunctionParams
	{
		[FieldOffset(0)]
		public byte MeshRef;
	}

	const string __ObjectPath = "/Game/Aki/Sequence/Interface/BPI_SeqRoleMesh.BPI_SeqRoleMesh_C";

	[SkipLocalsInit]
	unsafe void GetSeqMeshRef(ref TSoftObjectPtr<USkeletalMesh> MeshRef)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqMeshRef_FunctionParams* ptr = (__GetSeqMeshRef_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SeqRoleMesh_C_ReflectionImplementationFields.__GetSeqMeshRef_NativeFunctionPtr), (void*)ptr, 1);
		if (MeshRef != (TSoftObjectPtr<USkeletalMesh>)null)
		{
			FSoftObjectPtr.NativeCopy((nint)(&ptr->MeshRef), ((UnrealObject)MeshRef).NativePtr, 1);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SeqRoleMesh_C_ReflectionImplementationFields.__GetSeqMeshRef_NativeFunctionPtr, (void*)ptr);
		if (MeshRef != (TSoftObjectPtr<USkeletalMesh>)null)
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)MeshRef).NativePtr, (nint)(&ptr->MeshRef), 1);
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SeqRoleMesh_C_ReflectionImplementationFields.__GetSeqMeshRef_NativeFunctionPtr), (void*)ptr, 1);
	}
}
