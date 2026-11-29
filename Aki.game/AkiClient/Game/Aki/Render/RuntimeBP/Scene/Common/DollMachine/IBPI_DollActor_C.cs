using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Common.DollMachine;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Common/DollMachine/BPI_DollActor.BPI_DollActor_C")]
public interface IBPI_DollActor_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __PlayGrabEffectByTransform_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsEndless;

		[FieldOffset(16)]
		public FTransformDouble Transform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __TogglePlayGrabAnim_FunctionParams
	{
		[FieldOffset(0)]
		public bool Enable;

		[FieldOffset(4)]
		public float Rate;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __TogglePlayShow_FunctionParams
	{
		[FieldOffset(0)]
		public bool Toggle;

		[FieldOffset(4)]
		public float PlayRate;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __PlayGrabEffectByLocation_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble Location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetPhysicsParameters_FunctionParams
	{
		[FieldOffset(0)]
		public float AngularDamping;

		[FieldOffset(4)]
		public float LineraDamping;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __PlayGrabEffect_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsEndless;

		[FieldOffset(8)]
		public FVectorDouble Location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __SetVisible_FunctionParams
	{
		[FieldOffset(0)]
		public bool ToggleVisibility;

		[FieldOffset(1)]
		public bool TogglePhysics;
	}

	const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Common/DollMachine/BPI_DollActor.BPI_DollActor_C";

	[SkipLocalsInit]
	unsafe void PlayGrabEffectByTransform(bool IsEndless, FTransformDouble Transform)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__PlayGrabEffectByTransform_FunctionParams* ptr = (__PlayGrabEffectByTransform_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_DollActor_C_ReflectionImplementationFields.__PlayGrabEffectByTransform_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsEndless = IsEndless;
		Unsafe.Write(&ptr->Transform, Transform);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DollActor_C_ReflectionImplementationFields.__PlayGrabEffectByTransform_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void TogglePlayGrabAnim(bool Enable, float Rate)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TogglePlayGrabAnim_FunctionParams* ptr = (__TogglePlayGrabAnim_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_DollActor_C_ReflectionImplementationFields.__TogglePlayGrabAnim_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Enable = Enable;
		ptr->Rate = Rate;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DollActor_C_ReflectionImplementationFields.__TogglePlayGrabAnim_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void TogglePlayShow(bool Toggle, float PlayRate)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TogglePlayShow_FunctionParams* ptr = (__TogglePlayShow_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_DollActor_C_ReflectionImplementationFields.__TogglePlayShow_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Toggle = Toggle;
		ptr->PlayRate = PlayRate;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DollActor_C_ReflectionImplementationFields.__TogglePlayShow_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void PlayTimeEffect()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DollActor_C_ReflectionImplementationFields.__PlayTimeEffect_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void ResetPhysics()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DollActor_C_ReflectionImplementationFields.__ResetPhysics_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void PlayGrabEffectByLocation(FVectorDouble Location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__PlayGrabEffectByLocation_FunctionParams* ptr = (__PlayGrabEffectByLocation_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_DollActor_C_ReflectionImplementationFields.__PlayGrabEffectByLocation_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Location, Location);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DollActor_C_ReflectionImplementationFields.__PlayGrabEffectByLocation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void SetPhysicsParameters(float AngularDamping, float LineraDamping)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetPhysicsParameters_FunctionParams* ptr = (__SetPhysicsParameters_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_DollActor_C_ReflectionImplementationFields.__SetPhysicsParameters_NativeFunctionPtr), (void*)ptr, 1);
		ptr->AngularDamping = AngularDamping;
		ptr->LineraDamping = LineraDamping;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DollActor_C_ReflectionImplementationFields.__SetPhysicsParameters_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void PlaySpawnEffect()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DollActor_C_ReflectionImplementationFields.__PlaySpawnEffect_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void PlayGrabEffect(bool IsEndless, FVectorDouble Location)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__PlayGrabEffect_FunctionParams* ptr = (__PlayGrabEffect_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_DollActor_C_ReflectionImplementationFields.__PlayGrabEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsEndless = IsEndless;
		Unsafe.Write(&ptr->Location, Location);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DollActor_C_ReflectionImplementationFields.__PlayGrabEffect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void SetVisible(bool ToggleVisibility, bool TogglePhysics)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetVisible_FunctionParams* ptr = (__SetVisible_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_DollActor_C_ReflectionImplementationFields.__SetVisible_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ToggleVisibility = ToggleVisibility;
		ptr->TogglePhysics = TogglePhysics;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DollActor_C_ReflectionImplementationFields.__SetVisible_NativeFunctionPtr, (void*)ptr);
	}
}
