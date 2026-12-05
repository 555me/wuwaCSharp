using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Effect;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Effect/BPI_EffectInterface.BPI_EffectInterface_C")]
public interface IBPI_EffectInterface_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int Handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int Handle;
	}

	const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Effect/BPI_EffectInterface.BPI_EffectInterface_C";

	[SkipLocalsInit]
	unsafe void RemoveHandle()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_EffectInterface_C_ReflectionImplementationFields.__RemoveHandle_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void SetHandle(int Handle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetHandle_FunctionParams* ptr = (__SetHandle_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_EffectInterface_C_ReflectionImplementationFields.__SetHandle_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Handle = Handle;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_EffectInterface_C_ReflectionImplementationFields.__SetHandle_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void GetHandle(ref int Handle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetHandle_FunctionParams* ptr = (__GetHandle_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_EffectInterface_C_ReflectionImplementationFields.__GetHandle_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Handle = Handle;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_EffectInterface_C_ReflectionImplementationFields.__GetHandle_NativeFunctionPtr, (void*)ptr);
		Handle = ptr->Handle;
	}
}
