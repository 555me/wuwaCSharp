using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/BPI_Animation.BPI_Animation_C")]
public interface IBPI_Animation_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InterfaceSetBodyPitch_FunctionParams
	{
		[FieldOffset(0)]
		public float TargetPitch;

		[FieldOffset(4)]
		public float Time;

		[FieldOffset(8)]
		public byte Curve;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __InterfaceControlPoint_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Offset;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InterfaceManipulateInteractDirection_FunctionParams
	{
		[FieldOffset(0)]
		public float 角度;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __InterfaceFixHookDirect_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Offset;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InterfaceSimulateJump_FunctionParams
	{
		[FieldOffset(0)]
		public float Speed;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InterfaceJumpPressed_FunctionParams
	{
		[FieldOffset(0)]
		public float Speed;
	}

	const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/BPI_Animation.BPI_Animation_C";

	[SkipLocalsInit]
	unsafe void InterfaceSetBodyPitch(float TargetPitch, float Time, SFloatCurve? Curve)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceSetBodyPitch_FunctionParams* ptr = (__InterfaceSetBodyPitch_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_Animation_C_ReflectionImplementationFields.__InterfaceSetBodyPitch_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TargetPitch = TargetPitch;
		ptr->Time = Time;
		if ((UnrealScriptStructProxy)(object)Curve != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SFloatCurve.StaticStruct(), (nint)(&ptr->Curve), ((UnrealObject)Curve).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_Animation_C_ReflectionImplementationFields.__InterfaceSetBodyPitch_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void InterfaceControlPoint(FVector Offset)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceControlPoint_FunctionParams* ptr = (__InterfaceControlPoint_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_Animation_C_ReflectionImplementationFields.__InterfaceControlPoint_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Offset, Offset);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_Animation_C_ReflectionImplementationFields.__InterfaceControlPoint_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void InterfaceManipulateInteractDirection(float 角度)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceManipulateInteractDirection_FunctionParams* ptr = (__InterfaceManipulateInteractDirection_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_Animation_C_ReflectionImplementationFields.__InterfaceManipulateInteractDirection_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角度 = 角度;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_Animation_C_ReflectionImplementationFields.__InterfaceManipulateInteractDirection_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void InterfaceFixHookDirect(FVector Offset)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceFixHookDirect_FunctionParams* ptr = (__InterfaceFixHookDirect_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_Animation_C_ReflectionImplementationFields.__InterfaceFixHookDirect_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Offset, Offset);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_Animation_C_ReflectionImplementationFields.__InterfaceFixHookDirect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void InterfaceSimulateJump(float Speed)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceSimulateJump_FunctionParams* ptr = (__InterfaceSimulateJump_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_Animation_C_ReflectionImplementationFields.__InterfaceSimulateJump_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Speed = Speed;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_Animation_C_ReflectionImplementationFields.__InterfaceSimulateJump_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void ClimbDash()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_Animation_C_ReflectionImplementationFields.__ClimbDash_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void InterfaceJumpPressed(ref float Speed)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceJumpPressed_FunctionParams* ptr = (__InterfaceJumpPressed_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_Animation_C_ReflectionImplementationFields.__InterfaceJumpPressed_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Speed = Speed;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_Animation_C_ReflectionImplementationFields.__InterfaceJumpPressed_NativeFunctionPtr, (void*)ptr);
		Speed = ptr->Speed;
	}
}
