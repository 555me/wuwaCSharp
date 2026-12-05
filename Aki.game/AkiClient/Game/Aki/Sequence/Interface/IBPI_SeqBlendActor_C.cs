using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Sequence.Interface;

[UnrealObjectPath("/Game/Aki/Sequence/Interface/BPI_SeqBlendActor.BPI_SeqBlendActor_C")]
public interface IBPI_SeqBlendActor_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __EndSeqSwitchPose_FunctionParams
	{
		[FieldOffset(0)]
		public nint To;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __BeginSeqSwitchPose_FunctionParams
	{
		[FieldOffset(0)]
		public nint From;

		[FieldOffset(8)]
		public nint To;

		[FieldOffset(16)]
		public float SwitchTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetSeqBlendMesh_FunctionParams
	{
		[FieldOffset(0)]
		public nint Mesh;
	}

	const string __ObjectPath = "/Game/Aki/Sequence/Interface/BPI_SeqBlendActor.BPI_SeqBlendActor_C";

	[SkipLocalsInit]
	unsafe void EndSeqSwitchPose(AActor? To)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EndSeqSwitchPose_FunctionParams* ptr = (__EndSeqSwitchPose_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SeqBlendActor_C_ReflectionImplementationFields.__EndSeqSwitchPose_NativeFunctionPtr), (void*)ptr, 1);
		ptr->To = ((To != null) ? ((UnrealObject)To).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SeqBlendActor_C_ReflectionImplementationFields.__EndSeqSwitchPose_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void BeginSeqSwitchPose(AActor? From, AActor? To, float SwitchTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BeginSeqSwitchPose_FunctionParams* ptr = (__BeginSeqSwitchPose_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SeqBlendActor_C_ReflectionImplementationFields.__BeginSeqSwitchPose_NativeFunctionPtr), (void*)ptr, 1);
		ptr->From = ((From != null) ? ((UnrealObject)From).NativePtr : IntPtr.Zero);
		ptr->To = ((To != null) ? ((UnrealObject)To).NativePtr : IntPtr.Zero);
		ptr->SwitchTime = SwitchTime;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SeqBlendActor_C_ReflectionImplementationFields.__BeginSeqSwitchPose_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void GetSeqBlendMesh(ref USkeletalMeshComponent? Mesh)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetSeqBlendMesh_FunctionParams* ptr = (__GetSeqBlendMesh_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SeqBlendActor_C_ReflectionImplementationFields.__GetSeqBlendMesh_NativeFunctionPtr), (void*)ptr, 1);
		USkeletalMeshComponent? obj = Mesh;
		ptr->Mesh = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SeqBlendActor_C_ReflectionImplementationFields.__GetSeqBlendMesh_NativeFunctionPtr, (void*)ptr);
		Mesh = BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(ptr->Mesh);
	}
}
