using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Editor.ExportServerFightData;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 12)]
[HasGetTypeHash]
[UnrealBlittableStruct(/*Could not decode attribute arguments.*/)]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/Editor/ExportServerFightData/STempVector.STempVector")]
public struct STempVector(float X, float Y, float Z) : IEqualityOperators<STempVector, STempVector, bool>, IEquatable<STempVector>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float X = X;

	[FieldOffset(4)]
	public float Y = Y;

	[FieldOffset(8)]
	public float Z = Z;

	public const string __ObjectPath = "/Game/Aki/Editor/ExportServerFightData/STempVector.STempVector";

	private static nint _ScriptStructPtr;

	public static bool operator ==(STempVector left, STempVector right)
	{
		if (left.X == right.X && left.Y == right.Y)
		{
			return left.Z == right.Z;
		}
		return false;
	}

	public static bool operator !=(STempVector left, STempVector right)
	{
		return !(left == right);
	}

	public bool Equals(STempVector other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is STempVector other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Editor/ExportServerFightData/STempVector.STempVector", ref _ScriptStructPtr));
	}
}
