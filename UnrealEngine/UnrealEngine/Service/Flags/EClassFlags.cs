using System;

namespace UnrealEngine.Service.Flags;

[Flags]
public enum EClassFlags : uint
{
	CLASS_None = 0u,
	CLASS_Abstract = 1u,
	CLASS_DefaultConfig = 2u,
	CLASS_Config = 4u,
	CLASS_Transient = 8u,
	CLASS_Parsed = 0x10u,
	CLASS_MatchedSerializers = 0x20u,
	CLASS_ProjectUserConfig = 0x40u,
	CLASS_Native = 0x80u,
	CLASS_NoExport = 0x100u,
	CLASS_NotPlaceable = 0x200u,
	CLASS_PerObjectConfig = 0x400u,
	CLASS_ReplicationDataIsSetUp = 0x800u,
	CLASS_EditInlineNew = 0x1000u,
	CLASS_CollapseCategories = 0x2000u,
	CLASS_Interface = 0x4000u,
	CLASS_CustomConstructor = 0x8000u,
	CLASS_Const = 0x10000u,
	CLASS_LayoutChanging = 0x20000u,
	CLASS_CompiledFromBlueprint = 0x40000u,
	CLASS_MinimalAPI = 0x80000u,
	CLASS_RequiredAPI = 0x100000u,
	CLASS_DefaultToInstanced = 0x200000u,
	CLASS_TokenStreamAssembled = 0x400000u,
	CLASS_HasInstancedReference = 0x800000u,
	CLASS_Hidden = 0x1000000u,
	CLASS_Deprecated = 0x2000000u,
	CLASS_HideDropDown = 0x4000000u,
	CLASS_GlobalUserConfig = 0x8000000u,
	CLASS_Intrinsic = 0x10000000u,
	CLASS_Constructed = 0x20000000u,
	CLASS_ConfigDoNotCheckDefaults = 0x40000000u,
	CLASS_NewerVersionExists = 0x80000000u
}
