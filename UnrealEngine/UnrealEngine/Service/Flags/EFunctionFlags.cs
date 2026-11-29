using System;

namespace UnrealEngine.Service.Flags;

[Flags]
public enum EFunctionFlags : uint
{
	FUNC_None = 0u,
	FUNC_Final = 1u,
	FUNC_RequiredAPI = 2u,
	FUNC_BlueprintAuthorityOnly = 4u,
	FUNC_BlueprintCosmetic = 8u,
	FUNC_Net = 0x40u,
	FUNC_NetReliable = 0x80u,
	FUNC_NetRequest = 0x100u,
	FUNC_Exec = 0x200u,
	FUNC_Native = 0x400u,
	FUNC_Event = 0x800u,
	FUNC_NetResponse = 0x1000u,
	FUNC_Static = 0x2000u,
	FUNC_NetMulticast = 0x4000u,
	FUNC_UbergraphFunction = 0x8000u,
	FUNC_MulticastDelegate = 0x10000u,
	FUNC_Public = 0x20000u,
	FUNC_Private = 0x40000u,
	FUNC_Protected = 0x80000u,
	FUNC_Delegate = 0x100000u,
	FUNC_NetServer = 0x200000u,
	FUNC_HasOutParms = 0x400000u,
	FUNC_HasDefaults = 0x800000u,
	FUNC_NetClient = 0x1000000u,
	FUNC_DLLImport = 0x2000000u,
	FUNC_BlueprintCallable = 0x4000000u,
	FUNC_BlueprintEvent = 0x8000000u,
	FUNC_BlueprintPure = 0x10000000u,
	FUNC_EditorOnly = 0x20000000u,
	FUNC_Const = 0x40000000u,
	FUNC_NetValidate = 0x80000000u,
	FUNC_BlueprintNativeEvent = FUNC_Native | FUNC_Event | FUNC_BlueprintEvent,
	FUNC_BlueprintImplementableEvent = 0x8000800u,
	FUNC_AllFlags = uint.MaxValue
}
