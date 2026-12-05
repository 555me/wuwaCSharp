using System;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Struct, Inherited = false)]
public class UnrealBlittableStructAttribute(UnrealReflectionPropertyTypeCode unrealTypeCode = UnrealReflectionPropertyTypeCode.UnrealBlittableStruct) : Attribute
{
	public UnrealReflectionPropertyTypeCode UnrealTypeCode = unrealTypeCode;
}
