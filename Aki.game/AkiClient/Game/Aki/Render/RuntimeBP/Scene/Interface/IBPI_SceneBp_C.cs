using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interface;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interface/BPI_SceneBp.BPI_SceneBp_C")]
public interface IBPI_SceneBp_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ShouldStopOnHide_FunctionParams
	{
		[FieldOffset(0)]
		public bool ret;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetAoiRange_FunctionParams
	{
		[FieldOffset(0)]
		public int ret;
	}

	const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interface/BPI_SceneBp.BPI_SceneBp_C";

	[SkipLocalsInit]
	unsafe void ShouldStopOnHide(ref bool ret)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ShouldStopOnHide_FunctionParams* ptr = (__ShouldStopOnHide_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SceneBp_C_ReflectionImplementationFields.__ShouldStopOnHide_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ret = ret;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SceneBp_C_ReflectionImplementationFields.__ShouldStopOnHide_NativeFunctionPtr, (void*)ptr);
		ret = ptr->ret;
	}

	[SkipLocalsInit]
	unsafe void Resume()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SceneBp_C_ReflectionImplementationFields.__Resume_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void Pause()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SceneBp_C_ReflectionImplementationFields.__Pause_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void GetAoiRange(ref int ret)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetAoiRange_FunctionParams* ptr = (__GetAoiRange_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_SceneBp_C_ReflectionImplementationFields.__GetAoiRange_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ret = ret;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SceneBp_C_ReflectionImplementationFields.__GetAoiRange_NativeFunctionPtr, (void*)ptr);
		ret = ptr->ret;
	}

	[SkipLocalsInit]
	unsafe void Stop()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SceneBp_C_ReflectionImplementationFields.__Stop_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void Start()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SceneBp_C_ReflectionImplementationFields.__Start_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void TickOutside()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_SceneBp_C_ReflectionImplementationFields.__TickOutside_NativeFunctionPtr, (void*)null);
	}
}
