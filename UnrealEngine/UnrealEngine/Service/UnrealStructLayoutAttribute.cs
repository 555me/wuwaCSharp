using System;

namespace UnrealEngine.Service;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
public class UnrealStructLayoutAttribute(int size, int pack, UnrealReflectionPropertyTypeCode unrealTypeCode = UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy) : Attribute
{
	public int Size = size;

	public int Pack = pack;

	public UnrealReflectionPropertyTypeCode UnrealTypeCode = unrealTypeCode;

	public int PropertiesSize;
}
