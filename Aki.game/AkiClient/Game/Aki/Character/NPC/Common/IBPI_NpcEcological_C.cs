using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.NPC.Common;

[UnrealObjectPath("/Game/Aki/Character/NPC/Common/BPI_NpcEcological.BPI_NpcEcological_C")]
public interface IBPI_NpcEcological_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	const string __ObjectPath = "/Game/Aki/Character/NPC/Common/BPI_NpcEcological.BPI_NpcEcological_C";

	[SkipLocalsInit]
	unsafe void HandlePlayerAttackEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_NpcEcological_C_ReflectionImplementationFields.__HandlePlayerAttackEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void HandlePlayerAttack()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_NpcEcological_C_ReflectionImplementationFields.__HandlePlayerAttack_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void HandlePlayerImpactEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_NpcEcological_C_ReflectionImplementationFields.__HandlePlayerImpactEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void HandlePlayerImpact()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_NpcEcological_C_ReflectionImplementationFields.__HandlePlayerImpact_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void HandlePlayerExit()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_NpcEcological_C_ReflectionImplementationFields.__HandlePlayerExit_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void HandlePlayerEnter()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_NpcEcological_C_ReflectionImplementationFields.__HandlePlayerEnter_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void HandleQuestChanged()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_NpcEcological_C_ReflectionImplementationFields.__HandleQuestChanged_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void HandleDayStateChanged()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_NpcEcological_C_ReflectionImplementationFields.__HandleDayStateChanged_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void HandleWeatherChanged()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_NpcEcological_C_ReflectionImplementationFields.__HandleWeatherChanged_NativeFunctionPtr, (void*)null);
	}
}
