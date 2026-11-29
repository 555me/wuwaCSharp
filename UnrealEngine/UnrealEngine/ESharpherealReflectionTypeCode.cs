using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Sharphereal.ESharpherealReflectionTypeCode")]
public enum ESharpherealReflectionTypeCode : byte
{
	Unsupported,
	T_Bool,
	T_Sbyte,
	T_Byte,
	T_Short,
	T_UShort,
	T_Int,
	T_UInt,
	T_Long,
	T_ULong,
	T_Float,
	T_Double,
	T_Enum,
	T_EnumAsByte,
	T_String,
	T_Name,
	T_Text,
	T_Struct,
	T_UObject,
	T_WeakObject,
	T_SoftObject,
	T_LazyObject,
	T_Class,
	T_SoftClass,
	T_Interface,
	T_Array,
	T_Set,
	T_Map,
	T_Delegate,
	T_MulticastInlineDelegate,
	T_MulticastSparseDelegate,
	ESharpherealReflectionTypeCode_MAX
}
