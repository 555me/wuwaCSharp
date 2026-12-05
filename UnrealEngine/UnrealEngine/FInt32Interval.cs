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
[UnrealObjectPath("/Script/CoreUObject.Int32Interval")]
public struct FInt32Interval : IEquatable<FInt32Interval>, IEqualityOperators<FInt32Interval, FInt32Interval, bool>, IUnrealScriptStruct
{
	public static readonly FInt32Interval Invalid = new FInt32Interval();

	[FieldOffset(0)]
	public int Min;

	[FieldOffset(4)]
	public int Max;

	public const string __ObjectPath = "/Script/CoreUObject.Int32Interval";

	private static nint _ScriptStructPtr;

	public FInt32Interval()
	{
		Min = int.MaxValue;
		Max = int.MinValue;
	}

	public FInt32Interval(int min, int max)
	{
		Min = min;
		Max = max;
	}

	public readonly bool Equals(FInt32Interval other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FInt32Interval fInt32Interval)
		{
			return this == fInt32Interval;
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

	public static bool operator ==(FInt32Interval left, FInt32Interval right)
	{
		if (left.Min == right.Min)
		{
			return left.Max == right.Max;
		}
		return false;
	}

	public static bool operator !=(FInt32Interval left, FInt32Interval right)
	{
		if (left.Min == right.Min)
		{
			return left.Max != right.Max;
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Add(ref FInt32Interval a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Subtract(ref FInt32Interval a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int Internal_Size(in FInt32Interval a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsValid(in FInt32Interval a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Contains(in FInt32Interval a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Expand(ref FInt32Interval a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Include(ref FInt32Interval a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int Internal_Interpolate(in FInt32Interval a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FInt32Interval Internal_Intersect(in FInt32Interval a, in FInt32Interval b);

	public unsafe void Add(int x)
	{
		fixed (FInt32Interval* ptr = &this)
		{
			Internal_Add(ref this, x);
		}
	}

	public unsafe void Subtract(int x)
	{
		fixed (FInt32Interval* ptr = &this)
		{
			Internal_Subtract(ref this, x);
		}
	}

	public unsafe readonly int Size()
	{
		fixed (FInt32Interval* ptr = &this)
		{
			return Internal_Size(this);
		}
	}

	public unsafe readonly bool IsValid()
	{
		fixed (FInt32Interval* ptr = &this)
		{
			return Internal_IsValid(this);
		}
	}

	public unsafe readonly bool Contains(int element)
	{
		fixed (FInt32Interval* ptr = &this)
		{
			return Internal_Contains(this, element);
		}
	}

	public unsafe void Expand(int expandAmount)
	{
		fixed (FInt32Interval* ptr = &this)
		{
			Internal_Expand(ref this, expandAmount);
		}
	}

	public unsafe void Include(int x)
	{
		fixed (FInt32Interval* ptr = &this)
		{
			Internal_Include(ref this, x);
		}
	}

	public unsafe readonly int Interpolate(float alpha)
	{
		fixed (FInt32Interval* ptr = &this)
		{
			return Internal_Interpolate(this, alpha);
		}
	}

	public unsafe static FInt32Interval Intersect(in FInt32Interval a, in FInt32Interval b)
	{
		fixed (FInt32Interval* ptr = &a)
		{
			fixed (FInt32Interval* ptr2 = &b)
			{
				return Internal_Intersect(in a, in b);
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Int32Interval", ref _ScriptStructPtr);
	}
}
