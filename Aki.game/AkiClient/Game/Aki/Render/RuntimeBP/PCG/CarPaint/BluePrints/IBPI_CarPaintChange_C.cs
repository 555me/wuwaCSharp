using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.PCG.CarPaint.BluePrints;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/PCG/CarPaint/BluePrints/BPI_CarPaintChange.BPI_CarPaintChange_C")]
public interface IBPI_CarPaintChange_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetColorFunctionByBPI_FunctionParams
	{
		[FieldOffset(0)]
		public bool _bool;
	}

	const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/PCG/CarPaint/BluePrints/BPI_CarPaintChange.BPI_CarPaintChange_C";

	[SkipLocalsInit]
	unsafe void SetColorFunctionByBPI(bool _bool)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetColorFunctionByBPI_FunctionParams* ptr = (__SetColorFunctionByBPI_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_CarPaintChange_C_ReflectionImplementationFields.__SetColorFunctionByBPI_NativeFunctionPtr), (void*)ptr, 1);
		ptr->_bool = _bool;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_CarPaintChange_C_ReflectionImplementationFields.__SetColorFunctionByBPI_NativeFunctionPtr, (void*)ptr);
	}
}
