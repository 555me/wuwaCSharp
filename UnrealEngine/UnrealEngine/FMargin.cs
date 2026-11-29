using System;
using System.Numerics;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 16)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/SlateCore.Margin")]
public struct FMargin(float Left, float Top, float Right, float Bottom) : IEqualityOperators<FMargin, FMargin, bool>, IEquatable<FMargin>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float Left = Left;

	[FieldOffset(4)]
	public float Top = Top;

	[FieldOffset(8)]
	public float Right = Right;

	[FieldOffset(12)]
	public float Bottom = Bottom;

	public const string __ObjectPath = "/Script/SlateCore.Margin";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FMargin left, FMargin right)
	{
		if (left.Left == right.Left && left.Top == right.Top && left.Right == right.Right)
		{
			return left.Bottom == right.Bottom;
		}
		return false;
	}

	public static bool operator !=(FMargin left, FMargin right)
	{
		return !(left == right);
	}

	public bool Equals(FMargin other)
	{
		return this == other;
	}

	public override bool Equals(object? obj)
	{
		if (obj is FMargin other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Left, Top, Right, Bottom);
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SlateCore.Margin", ref _ScriptStructPtr);
	}
}
