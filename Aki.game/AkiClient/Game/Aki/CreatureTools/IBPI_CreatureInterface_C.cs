using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.CreatureTools;

[UnrealObjectPath("/Game/Aki/CreatureTools/BPI_CreatureInterface.BPI_CreatureInterface_C")]
public interface IBPI_CreatureInterface_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetEntityId_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	const string __ObjectPath = "/Game/Aki/CreatureTools/BPI_CreatureInterface.BPI_CreatureInterface_C";

	[SkipLocalsInit]
	unsafe int GetEntityId()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetEntityId_FunctionParams* ptr = (__GetEntityId_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_CreatureInterface_C_ReflectionImplementationFields.__GetEntityId_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_CreatureInterface_C_ReflectionImplementationFields.__GetEntityId_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}
}
