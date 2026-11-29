using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Interface;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Interface/BPI_DayNightEvent.BPI_DayNightEvent_C")]
public interface IBPI_DayNightEvent_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Interface/BPI_DayNightEvent.BPI_DayNightEvent_C";

	[SkipLocalsInit]
	unsafe void OnEnterNight()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DayNightEvent_C_ReflectionImplementationFields.__OnEnterNight_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void OnEnterDay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_DayNightEvent_C_ReflectionImplementationFields.__OnEnterDay_NativeFunctionPtr, (void*)null);
	}
}
