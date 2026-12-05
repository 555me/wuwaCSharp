using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 8)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 8)]
[UnrealObjectPath("/Script/CoreUObject.Vector2D")]
public struct FVector2D : IEquatable<FVector2D>, IEqualityOperators<FVector2D, FVector2D, bool>, IVector2D, IUnrealScriptStruct
{
	public static readonly FVector2D ZeroVector = new FVector2D(0f, 0f);

	public static readonly FVector2D UnitVector = new FVector2D(1f, 1f);

	public static readonly FVector2D Unit45Deg = new FVector2D(0.70710677f, 0.70710677f);

	[FieldOffset(0)]
	public float X;

	[FieldOffset(4)]
	public float Y;

	public const string __ObjectPath = "/Script/CoreUObject.Vector2D";

	private static nint _ScriptStructPtr;

	public float this[int index]
	{
		readonly get
		{
			return index switch
			{
				0 => X, 
				1 => Y, 
				_ => throw new IndexOutOfRangeException(), 
			};
		}
		set
		{
			switch (index)
			{
			case 0:
				X = value;
				break;
			case 1:
				Y = value;
				break;
			default:
				throw new IndexOutOfRangeException();
			}
		}
	}

	double IVector2D.X
	{
		get
		{
			return X;
		}
		set
		{
			X = (float)value;
		}
	}

	double IVector2D.Y
	{
		get
		{
			return Y;
		}
		set
		{
			Y = (float)value;
		}
	}

	[Conditional("ENABLE_NAN_DIAGNOSTIC")]
	public void DiagnosticCheckNaN()
	{
		if (!SharpherealAssert.Ensure(!ContainsNaN(), "FVector2D contains NaN: {0}", this))
		{
			this = ZeroVector;
		}
	}

	public FVector2D()
	{
		X = 0f;
		Y = 0f;
	}

	public FVector2D(float inX, float inY)
	{
		X = inX;
		Y = inY;
	}

	public FVector2D(float inF)
		: this(inF, inF)
	{
	}

	public FVector2D(in FIntPoint inPos)
		: this(inPos.X, inPos.Y)
	{
	}

	public FVector2D(in FVector v)
		: this(v.X, v.Y)
	{
	}

	public static FVector2D operator *(float scale, in FVector2D v)
	{
		return v * scale;
	}

	public static FVector2D operator -(in FVector2D v)
	{
		return new FVector2D(0f - v.X, 0f - v.Y);
	}

	public static FVector2D operator +(in FVector2D a, in FVector2D b)
	{
		return new FVector2D(a.X + b.X, a.Y + b.Y);
	}

	public static FVector2D operator +(in FVector2D v, float a)
	{
		return new FVector2D(v.X + a, v.Y + a);
	}

	public static FVector2D operator -(in FVector2D a, in FVector2D b)
	{
		return new FVector2D(a.X - b.X, a.Y - b.Y);
	}

	public static FVector2D operator -(in FVector2D v, float a)
	{
		return new FVector2D(v.X - a, v.Y - a);
	}

	public static FVector2D operator *(in FVector2D v, float scale)
	{
		return new FVector2D(v.X * scale, v.Y * scale);
	}

	public static FVector2D operator *(in FVector2D a, in FVector2D b)
	{
		return new FVector2D(a.X * b.X, a.Y * b.Y);
	}

	public static FVector2D operator /(in FVector2D a, in FVector2D b)
	{
		return new FVector2D(a.X / b.X, a.Y / b.Y);
	}

	public static FVector2D operator /(in FVector2D v, float scale)
	{
		return v * (1f / scale);
	}

	public static bool operator <(in FVector2D a, in FVector2D b)
	{
		if (a.X < b.X)
		{
			return a.Y < b.Y;
		}
		return false;
	}

	public static bool operator >(in FVector2D a, in FVector2D b)
	{
		if (a.X > b.X)
		{
			return a.Y > b.Y;
		}
		return false;
	}

	public static bool operator <=(in FVector2D a, in FVector2D b)
	{
		if (a.X <= b.X)
		{
			return a.Y <= b.Y;
		}
		return false;
	}

	public static bool operator >=(in FVector2D a, in FVector2D b)
	{
		if (a.X >= b.X)
		{
			return a.Y >= b.Y;
		}
		return false;
	}

	public static float operator |(in FVector2D a, in FVector2D b)
	{
		return a.X * b.X + a.Y * b.Y;
	}

	public static float operator ^(in FVector2D a, in FVector2D b)
	{
		return a.X * b.Y - a.Y * b.X;
	}

	public static implicit operator FVector2D(in FVector4 a)
	{
		return new FVector2D(a.X, a.Y);
	}

	public static bool operator ==(FVector2D a, FVector2D b)
	{
		if (a.X == b.X)
		{
			return a.Y == b.Y;
		}
		return false;
	}

	public static bool operator !=(FVector2D a, FVector2D b)
	{
		if (a.X == b.X)
		{
			return a.Y != b.Y;
		}
		return true;
	}

	public readonly bool Equals(FVector2D other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FVector2D fVector2D)
		{
			return this == fVector2D;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(X, Y);
	}

	public override readonly string ToString()
	{
		return $"X={X} Y={Y}";
	}

	public readonly float Component(int index)
	{
		return this[index];
	}

	public void Set(float inX, float inY)
	{
		X = inX;
		Y = inY;
	}

	public static float DotProduct(in FVector2D a, in FVector2D b)
	{
		return a | b;
	}

	public static float CrossProduct(in FVector2D a, in FVector2D b)
	{
		return a ^ b;
	}

	public static FVector2D Max(in FVector2D a, in FVector2D b)
	{
		return new FVector2D(Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));
	}

	public static FVector2D Min(in FVector2D a, in FVector2D b)
	{
		return new FVector2D(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y));
	}

	public readonly float GetMax()
	{
		return Math.Max(X, Y);
	}

	public readonly float GetMin()
	{
		return Math.Min(X, Y);
	}

	public readonly bool IsZero()
	{
		if (X == 0f)
		{
			return Y == 0f;
		}
		return false;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Distance(in FVector2D a, in FVector2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_DistSquared(in FVector2D a, in FVector2D b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FVector2D a, in FVector2D b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetAbsMax(in FVector2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_GetAbs(in FVector2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Length(in FVector2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Size(in FVector2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_SizeSquared(in FVector2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_GetRotated(in FVector2D a, float angleDeg);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsNearlyZero(in FVector2D a, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Normalize(ref FVector2D a, float tolerance = 1E-08f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_GetSafeNormal(in FVector2D a, float tolerance = 1E-08f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_ToDirectionAndLength(in FVector2D a, out FVector2D outDirection, out float outLength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_IntPoint(in FVector2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_RoundToVector(in FVector2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_ClampAxes(in FVector2D a, float minAxisVal, float maxAxisVal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_GetSignVector(in FVector2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FVector2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_SphericalToUnitCartesian(in FVector2D a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_InitFromString(ref FVector2D a, in FCSharpStringView str);

	public unsafe static float Distance(in FVector2D a, in FVector2D b)
	{
		fixed (FVector2D* ptr = &a)
		{
			fixed (FVector2D* ptr2 = &b)
			{
				return Internal_Distance(in a, in b);
			}
		}
	}

	public unsafe static float DistSquared(in FVector2D a, in FVector2D b)
	{
		fixed (FVector2D* ptr = &a)
		{
			fixed (FVector2D* ptr2 = &b)
			{
				return Internal_DistSquared(in a, in b);
			}
		}
	}

	public unsafe readonly bool Equals(in FVector2D b, float tolerance = 0.0001f)
	{
		fixed (FVector2D* ptr = &this)
		{
			fixed (FVector2D* ptr2 = &b)
			{
				return Internal_Equals(this, in b, tolerance);
			}
		}
	}

	public unsafe readonly float GetAbsMax()
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_GetAbsMax(this);
		}
	}

	public unsafe readonly FVector2D GetAbs()
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_GetAbs(this);
		}
	}

	public unsafe readonly float Length()
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_Length(this);
		}
	}

	public unsafe readonly float Size()
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_Size(this);
		}
	}

	public unsafe readonly float SizeSquared()
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_SizeSquared(this);
		}
	}

	public unsafe readonly FVector2D GetRotated(float angleDeg)
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_GetRotated(this, angleDeg);
		}
	}

	public unsafe readonly bool IsNearlyZero(float tolerance = 0.0001f)
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_IsNearlyZero(this, tolerance);
		}
	}

	public unsafe void Normalize(float tolerance = 1E-08f)
	{
		fixed (FVector2D* ptr = &this)
		{
			Internal_Normalize(ref this, tolerance);
		}
	}

	public unsafe readonly FVector2D GetSafeNormal(float tolerance = 1E-08f)
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_GetSafeNormal(this, tolerance);
		}
	}

	public unsafe readonly void ToDirectionAndLength(out FVector2D outDirection, out float outLength)
	{
		fixed (FVector2D* ptr = &this)
		{
			fixed (FVector2D* ptr2 = &outDirection)
			{
				fixed (float* ptr3 = &outLength)
				{
					Internal_ToDirectionAndLength(this, out outDirection, out outLength);
				}
			}
		}
	}

	public unsafe readonly FIntPoint IntPoint()
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_IntPoint(this);
		}
	}

	public unsafe readonly FVector2D RoundToVector()
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_RoundToVector(this);
		}
	}

	public unsafe readonly FVector2D ClampAxes(float minAxisVal, float maxAxisVal)
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_ClampAxes(this, minAxisVal, maxAxisVal);
		}
	}

	public unsafe readonly FVector2D GetSignVector()
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_GetSignVector(this);
		}
	}

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public unsafe readonly FVector SphericalToUnitCartesian()
	{
		fixed (FVector2D* ptr = &this)
		{
			return Internal_SphericalToUnitCartesian(this);
		}
	}

	public unsafe void InitFromString(string? str)
	{
		if (str == null || str.Length == 0)
		{
			X = (Y = 0f);
			return;
		}
		fixed (FVector2D* ptr = &this)
		{
			fixed (char* ptr2 = str)
			{
				Internal_InitFromString(ref this, new FCSharpStringView(ptr2, str.Length));
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Vector2D", ref _ScriptStructPtr);
	}
}
