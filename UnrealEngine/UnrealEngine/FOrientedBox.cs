using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 60)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(60, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 60)]
[UnrealObjectPath("/Script/CoreUObject.OrientedBox")]
public struct FOrientedBox : IEquatable<FOrientedBox>, IEqualityOperators<FOrientedBox, FOrientedBox, bool>, IUnrealScriptStruct
{
	public static readonly FOrientedBox UnitBox = new FOrientedBox
	{
		Center = FVector.ZeroVector,
		AxisX = new FVector(1f, 0f, 0f),
		AxisY = new FVector(0f, 1f, 0f),
		AxisZ = new FVector(0f, 0f, 1f),
		ExtentX = 1f,
		ExtentY = 1f,
		ExtentZ = 1f
	};

	[FieldOffset(0)]
	public FVector Center;

	[FieldOffset(12)]
	public FVector AxisX;

	[FieldOffset(24)]
	public FVector AxisY;

	[FieldOffset(36)]
	public FVector AxisZ;

	[FieldOffset(48)]
	public float ExtentX;

	[FieldOffset(52)]
	public float ExtentY;

	[FieldOffset(56)]
	public float ExtentZ;

	public const string __ObjectPath = "/Script/CoreUObject.OrientedBox";

	private static nint _ScriptStructPtr;

	public FOrientedBox()
	{
		this = UnitBox;
	}

	public override readonly string ToString()
	{
		return $"Center={Center}, AxisX=({AxisX}), ExtentX=({ExtentX}), AxisY=({AxisY}), ExtentY={ExtentY}, AxisZ=({AxisZ}), ExtentZ=({ExtentZ})";
	}

	public static bool operator ==(FOrientedBox left, FOrientedBox right)
	{
		if (left.Center == right.Center && left.AxisX == right.AxisX && left.AxisY == right.AxisY && left.AxisZ == right.AxisZ && left.ExtentX == right.ExtentX && left.ExtentY == right.ExtentY)
		{
			return left.ExtentZ == right.ExtentZ;
		}
		return false;
	}

	public static bool operator !=(FOrientedBox left, FOrientedBox right)
	{
		return !(left == right);
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FOrientedBox fOrientedBox)
		{
			return this == fOrientedBox;
		}
		return false;
	}

	public readonly bool Equals(FOrientedBox other)
	{
		return this == other;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(Center, AxisX, AxisY, AxisZ, ExtentX, ExtentY, ExtentZ);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FOrientedBox a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void Internal_CalcVertices_float(in FOrientedBox a, float* outVerts);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern bool Internal_CalcVertices(in FOrientedBox a, FVector* outVertices);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FFloatInterval Internal_Project(in FOrientedBox a, in FVector axis);

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FOrientedBox* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public unsafe readonly void CalcVertices(Span<float> verts)
	{
		if (verts.Length < 24)
		{
			throw new ArgumentException("Output array must have at least 24 elements", "verts");
		}
		fixed (FOrientedBox* ptr = &this)
		{
			fixed (float* outVerts = verts)
			{
				Internal_CalcVertices_float(this, outVerts);
			}
		}
	}

	public unsafe readonly void CalcVertices(Span<FVector> verts)
	{
		if (verts.Length < 8)
		{
			throw new ArgumentException("Output array must have at least 8 elements", "verts");
		}
		fixed (FOrientedBox* ptr = &this)
		{
			fixed (FVector* outVertices = verts)
			{
				Internal_CalcVertices(this, outVertices);
			}
		}
	}

	public unsafe readonly FFloatInterval Project(in FVector axis)
	{
		fixed (FOrientedBox* ptr = &this)
		{
			fixed (FVector* ptr2 = &axis)
			{
				return Internal_Project(this, in axis);
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.OrientedBox", ref _ScriptStructPtr);
	}
}
