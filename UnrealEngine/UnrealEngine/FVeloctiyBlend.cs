using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/KuroAnim.VeloctiyBlend")]
public struct FVeloctiyBlend(float Forward, float Backward, float Left, float Right) : IEqualityOperators<FVeloctiyBlend, FVeloctiyBlend, bool>, IEquatable<FVeloctiyBlend>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float Forward = Forward;

	[FieldOffset(4)]
	public float Backward = Backward;

	[FieldOffset(8)]
	public float Left = Left;

	[FieldOffset(12)]
	public float Right = Right;

	public const string __ObjectPath = "/Script/KuroAnim.VeloctiyBlend";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FVeloctiyBlend left, FVeloctiyBlend right)
	{
		if (left.Forward == right.Forward && left.Backward == right.Backward && left.Left == right.Left)
		{
			return left.Right == right.Right;
		}
		return false;
	}

	public static bool operator !=(FVeloctiyBlend left, FVeloctiyBlend right)
	{
		return !(left == right);
	}

	public bool Equals(FVeloctiyBlend other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FVeloctiyBlend other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Forward, Backward, Left, Right);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAnim.VeloctiyBlend", ref _ScriptStructPtr);
	}
}
