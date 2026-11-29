using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.PCG.PBD_PhysicBridge.BP;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/PCG/PBD_PhysicBridge/BP/BPI_BridgeModels_BrokenMobile.BPI_BridgeModels_BrokenMobile_C")]
public interface IBPI_BridgeModels_BrokenMobile_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/PCG/PBD_PhysicBridge/BP/BPI_BridgeModels_BrokenMobile.BPI_BridgeModels_BrokenMobile_C";

	[SkipLocalsInit]
	unsafe void BreakTrigger()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_BridgeModels_BrokenMobile_C_ReflectionImplementationFields.__BreakTrigger_NativeFunctionPtr, (void*)null);
	}
}
