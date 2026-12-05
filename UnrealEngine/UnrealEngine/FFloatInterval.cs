using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 8)]
[UnrealObjectPath("/Script/CoreUObject.FloatInterval")]
public struct FFloatInterval : IEquatable<FFloatInterval>, IEqualityOperators<FFloatInterval, FFloatInterval, bool>, IUnrealScriptStruct
{
	public static readonly FFloatInterval Invalid = new FFloatInterval();

	[FieldOffset(0)]
	public float Min;

	[FieldOffset(4)]
	public float Max;

	public const string __ObjectPath = "/Script/CoreUObject.FloatInterval";

	private static nint _ScriptStructPtr;

	public FFloatInterval()
	{
		Min = float.MaxValue;
		Max = float.MinValue;
	}

	public FFloatInterval(float min, float max)
	{
		Min = min;
		Max = max;
	}

	public static bool operator ==(FFloatInterval left, FFloatInterval right)
	{
		if (left.Min == right.Min)
		{
			return left.Max == right.Max;
		}
		return false;
	}

	public static bool operator !=(FFloatInterval left, FFloatInterval right)
	{
		if (left.Min == right.Min)
		{
			return left.Max != right.Max;
		}
		return true;
	}

	public readonly bool Equals(FFloatInterval other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FFloatInterval fFloatInterval)
		{
			return this == fFloatInterval;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(Min, Max);
	}

	public override readonly string ToString()
	{
		return $"Min={Min}, Max={Max}";
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Add(ref FFloatInterval a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Subtract(ref FFloatInterval a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Size(in FFloatInterval a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsValid(in FFloatInterval a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Contains(in FFloatInterval a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Expand(ref FFloatInterval a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Include(ref FFloatInterval a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Interpolate(in FFloatInterval a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FFloatInterval Internal_Intersect(in FFloatInterval a, in FFloatInterval b);

	public unsafe void Add(float x)
	{
		fixed (FFloatInterval* ptr = &this)
		{
			Internal_Add(ref this, x);
		}
	}

	public unsafe void Subtract(float x)
	{
		fixed (FFloatInterval* ptr = &this)
		{
			Internal_Subtract(ref this, x);
		}
	}

	public unsafe readonly float Size()
	{
		fixed (FFloatInterval* ptr = &this)
		{
			return Internal_Size(this);
		}
	}

	public unsafe readonly bool IsValid()
	{
		fixed (FFloatInterval* ptr = &this)
		{
			return Internal_IsValid(this);
		}
	}

	public unsafe readonly bool Contains(float element)
	{
		fixed (FFloatInterval* ptr = &this)
		{
			return Internal_Contains(this, element);
		}
	}

	public unsafe void Expand(float expandAmount)
	{
		fixed (FFloatInterval* ptr = &this)
		{
			Internal_Expand(ref this, expandAmount);
		}
	}

	public unsafe void Include(float x)
	{
		fixed (FFloatInterval* ptr = &this)
		{
			Internal_Include(ref this, x);
		}
	}

	public unsafe readonly float Interpolate(float alpha)
	{
		fixed (FFloatInterval* ptr = &this)
		{
			return Internal_Interpolate(this, alpha);
		}
	}

	public unsafe static FFloatInterval Intersect(in FFloatInterval a, in FFloatInterval b)
	{
		fixed (FFloatInterval* ptr = &a)
		{
			fixed (FFloatInterval* ptr2 = &b)
			{
				return Internal_Intersect(in a, in b);
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.FloatInterval", ref _ScriptStructPtr);
	}
}
