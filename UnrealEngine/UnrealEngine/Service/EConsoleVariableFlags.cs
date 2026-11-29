using System;

namespace UnrealEngine.Service;

[Flags]
public enum EConsoleVariableFlags : uint
{
	ECVF_FlagMask = 0xFFFFu,
	ECVF_Default = 0u,
	ECVF_Cheat = 1u,
	ECVF_ReadOnly = 4u,
	ECVF_Unregistered = 8u,
	ECVF_CreatedFromIni = 0x10u,
	ECVF_RenderThreadSafe = 0x20u,
	ECVF_Scalability = 0x40u,
	ECVF_ScalabilityGroup = 0x80u,
	ECVF_SetFlagMask = 0xFF0000u,
	ECVF_Set_NoSinkCall_Unsafe = 0x10000u,
	ECVF_SetByMask = ~(ECVF_FlagMask | ECVF_SetFlagMask),
	ECVF_SetByConstructor = ~(ECVF_FlagMask | ECVF_SetFlagMask | ECVF_SetByMask),
	ECVF_SetByScalability = 0x1000000u,
	ECVF_SetByGameSetting = 0x2000000u,
	ECVF_SetByProjectSetting = 0x3000000u,
	ECVF_SetBySystemSettingsIni = 0x4000000u,
	ECVF_SetByDeviceProfile = 0x5000000u,
	ECVF_SetByConsoleVariablesIni = 0x6000000u,
	ECVF_SetByCommandline = 0x7000000u,
	ECVF_SetByCode = 0x8000000u,
	ECVF_SetByConsole = 0x9000000u
}
