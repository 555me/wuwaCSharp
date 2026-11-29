using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 8)]
[UnrealObjectPath("/Script/KuroBuildingGridSystem.KuroBuildingGridCellVector")]
public struct FKuroBuildingGridCellVector(int X, int Y) : IEqualityOperators<FKuroBuildingGridCellVector, FKuroBuildingGridCellVector, bool>, IEquatable<FKuroBuildingGridCellVector>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public int X = X;

	[FieldOffset(4)]
	public int Y = Y;

	public const string __ObjectPath = "/Script/KuroBuildingGridSystem.KuroBuildingGridCellVector";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FKuroBuildingGridCellVector left, FKuroBuildingGridCellVector right)
	{
		if (left.X == right.X)
		{
			return left.Y == right.Y;
		}
		return false;
	}

	public static bool operator !=(FKuroBuildingGridCellVector left, FKuroBuildingGridCellVector right)
	{
		return !(left == right);
	}

	public bool Equals(FKuroBuildingGridCellVector other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FKuroBuildingGridCellVector other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(X, Y);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroBuildingGridSystem.KuroBuildingGridCellVector", ref _ScriptStructPtr);
	}
}
