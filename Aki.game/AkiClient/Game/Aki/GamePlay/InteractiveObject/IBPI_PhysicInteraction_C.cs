using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.InteractiveObject;

[UnrealObjectPath("/Game/Aki/GamePlay/InteractiveObject/BPI_PhysicInteraction.BPI_PhysicInteraction_C")]
public interface IBPI_PhysicInteraction_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsPhysicInteracted_FunctionParams
	{
		[FieldOffset(0)]
		public bool OutInteracted;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __WeightResponse_FunctionParams
	{
		[FieldOffset(0)]
		public int inMode;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GrabedResponse_FunctionParams
	{
		[FieldOffset(0)]
		public bool inGrabed;
	}

	const string __ObjectPath = "/Game/Aki/GamePlay/InteractiveObject/BPI_PhysicInteraction.BPI_PhysicInteraction_C";

	[SkipLocalsInit]
	unsafe void IsPhysicInteracted(ref bool OutInteracted)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IsPhysicInteracted_FunctionParams* ptr = (__IsPhysicInteracted_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_PhysicInteraction_C_ReflectionImplementationFields.__IsPhysicInteracted_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OutInteracted = OutInteracted;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_PhysicInteraction_C_ReflectionImplementationFields.__IsPhysicInteracted_NativeFunctionPtr, (void*)ptr);
		OutInteracted = ptr->OutInteracted;
	}

	[SkipLocalsInit]
	unsafe void WeightResponse(int inMode)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__WeightResponse_FunctionParams* ptr = (__WeightResponse_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_PhysicInteraction_C_ReflectionImplementationFields.__WeightResponse_NativeFunctionPtr), (void*)ptr, 1);
		ptr->inMode = inMode;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_PhysicInteraction_C_ReflectionImplementationFields.__WeightResponse_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void ScanResponse()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_PhysicInteraction_C_ReflectionImplementationFields.__ScanResponse_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void GrabedResponse(bool inGrabed)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GrabedResponse_FunctionParams* ptr = (__GrabedResponse_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_PhysicInteraction_C_ReflectionImplementationFields.__GrabedResponse_NativeFunctionPtr), (void*)ptr, 1);
		ptr->inGrabed = inGrabed;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_PhysicInteraction_C_ReflectionImplementationFields.__GrabedResponse_NativeFunctionPtr, (void*)ptr);
	}
}
