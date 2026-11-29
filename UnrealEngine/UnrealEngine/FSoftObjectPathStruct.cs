using System;
using System.Runtime.InteropServices;
using System.Text;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit)]
public readonly struct FSoftObjectPathStruct : IEquatable<FSoftObjectPathStruct>
{
	[FieldOffset(0)]
	public readonly FName AssetPathName;

	[FieldOffset(16)]
	private readonly FString SubPathString;

	public unsafe static implicit operator FSoftObjectPath(in FSoftObjectPathStruct st)
	{
		fixed (FSoftObjectPathStruct* nativePtr = &st)
		{
			return new FSoftObjectPath((nint)nativePtr, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
		}
	}

	public static bool operator ==(in FSoftObjectPathStruct a, in FSoftObjectPathStruct b)
	{
		if (a.AssetPathName == b.AssetPathName)
		{
			return a.SubPathString == b.SubPathString;
		}
		return false;
	}

	public static bool operator !=(in FSoftObjectPathStruct a, in FSoftObjectPathStruct b)
	{
		return !(a == b);
	}

	public bool Equals(FSoftObjectPathStruct other)
	{
		if (AssetPathName.Equals(other.AssetPathName))
		{
			return SubPathString.Equals(other.SubPathString);
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FSoftObjectPathStruct other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(AssetPathName, SubPathString);
	}

	public override string ToString()
	{
		if (!SubPathString.IsEmpty())
		{
			StringBuilder stringBuilder = new StringBuilder();
			FName assetPathName = AssetPathName;
			if (!assetPathName.IsNone())
			{
				stringBuilder.Append(assetPathName.ToString());
			}
			FString subPathString = SubPathString;
			stringBuilder.Append(':');
			stringBuilder.Append(subPathString.ToString());
			return stringBuilder.ToString();
		}
		return AssetPathName.ToString();
	}
}
