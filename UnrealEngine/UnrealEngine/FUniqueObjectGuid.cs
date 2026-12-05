using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
public struct FUniqueObjectGuid : IEqualityOperators<FUniqueObjectGuid, FUniqueObjectGuid, bool>, IEquatable<FUniqueObjectGuid>
{
	[FieldOffset(0)]
	public FGuid Guid;

	public static bool operator ==(FUniqueObjectGuid left, FUniqueObjectGuid right)
	{
		return left.Guid == right.Guid;
	}

	public static bool operator !=(FUniqueObjectGuid left, FUniqueObjectGuid right)
	{
		return left.Guid != right.Guid;
	}

	public bool Equals(FUniqueObjectGuid other)
	{
		return Guid == other.Guid;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FUniqueObjectGuid other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Guid.GetHashCode();
	}
}
