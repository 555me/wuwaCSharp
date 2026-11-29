using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 32)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.FieldPath, PropertiesSize = 32)]
public struct FFieldPath : IEqualityOperators<FFieldPath, FFieldPath, bool>, IEquatable<FFieldPath>
{
	[FieldOffset(0)]
	private nint ResolvedField = 0;

	[FieldOffset(8)]
	private TWeakObjectPtr<UStruct> ResolvedOwner = default;

	[FieldOffset(16)]
	private FScriptArray_NativeStruct Path = default;

	public FFieldPath()
	{
	}

	public static bool operator ==(FFieldPath left, FFieldPath right)
	{
		throw new NotImplementedException();
	}

	public static bool operator !=(FFieldPath left, FFieldPath right)
	{
		throw new NotImplementedException();
	}

	public bool Equals(FFieldPath other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FFieldPath other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		throw new NotImplementedException();
	}
}
