using System;

namespace UnrealEngine.Service.Flags;

[Flags]
public enum EStructFlags
{
	STRUCT_NoFlags = 0,
	STRUCT_Native = 1,
	STRUCT_IdenticalNative = 2,
	STRUCT_HasInstancedReference = 4,
	STRUCT_NoExport = 8,
	STRUCT_Atomic = 0x10,
	STRUCT_Immutable = 0x20,
	STRUCT_AddStructReferencedObjects = 0x40,
	STRUCT_RequiredAPI = 0x200,
	STRUCT_NetSerializeNative = 0x400,
	STRUCT_SerializeNative = 0x800,
	STRUCT_CopyNative = 0x1000,
	STRUCT_IsPlainOldData = 0x2000,
	STRUCT_NoDestructor = 0x4000,
	STRUCT_ZeroConstructor = 0x8000,
	STRUCT_ExportTextItemNative = 0x10000,
	STRUCT_ImportTextItemNative = 0x20000,
	STRUCT_PostSerializeNative = 0x40000,
	STRUCT_SerializeFromMismatchedTag = 0x80000,
	STRUCT_NetDeltaSerializeNative = 0x100000,
	STRUCT_PostScriptConstruct = 0x200000,
	STRUCT_NetSharedSerialization = 0x400000,
	STRUCT_Trashed = 0x800000,
	STRUCT_Inherit = STRUCT_HasInstancedReference | STRUCT_Atomic,
	STRUCT_ComputedFlags = STRUCT_IdenticalNative | STRUCT_AddStructReferencedObjects | STRUCT_NetSerializeNative | STRUCT_SerializeNative | STRUCT_CopyNative | STRUCT_IsPlainOldData | STRUCT_NoDestructor | STRUCT_ZeroConstructor | STRUCT_ExportTextItemNative | STRUCT_ImportTextItemNative | STRUCT_PostSerializeNative | STRUCT_SerializeFromMismatchedTag | STRUCT_NetDeltaSerializeNative | STRUCT_PostScriptConstruct | STRUCT_NetSharedSerialization
}
