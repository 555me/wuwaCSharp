using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/CoreUObject.Vector2DDouble")]
public struct FVector2DDouble : IEquatable<FVector2DDouble>, IEqualityOperators<FVector2DDouble, FVector2DDouble, bool>, IUnrealScriptStruct
{
	public static readonly FVector2DDouble ZeroVector = new FVector2DDouble(0.0, 0.0);

	public static readonly FVector2DDouble UnitVector = new FVector2DDouble(1.0, 1.0);

	public static readonly FVector2DDouble Unit45Deg = new FVector2DDouble(0.7071067690849304, 0.7071067690849304);

	[FieldOffset(0)]
	public double X;

	[FieldOffset(8)]
	public double Y;

	public const string __ObjectPath = "/Script/CoreUObject.Vector2DDouble";

	private static nint _ScriptStructPtr;

	public double this[int index]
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

	[Conditional("ENABLE_NAN_DIAGNOSTIC")]
	public void DiagnosticCheckNaN()
	{
		if (!SharpherealAssert.Ensure(!ContainsNaN(), "FVector2DDouble contains NaN: {0}", this))
		{
			this = ZeroVector;
		}
	}

	public FVector2DDouble()
	{
		X = 0.0;
		Y = 0.0;
	}

	public FVector2DDouble(double inX, double inY)
	{
		X = inX;
		Y = inY;
	}

	public FVector2DDouble(double inF)
		: this(inF, inF)
	{
	}

	public FVector2DDouble(in FIntPoint inPos)
		: this(inPos.X, inPos.Y)
	{
	}

	public static FVector2DDouble operator *(double scale, in FVector2DDouble v)
	{
		return v * scale;
	}

	public static FVector2DDouble operator -(in FVector2DDouble v)
	{
		return new FVector2DDouble(0.0 - v.X, 0.0 - v.Y);
	}

	public static bool operator <(in FVector2DDouble a, in FVector2DDouble b)
	{
		if (a.X < b.X)
		{
			return a.Y < b.Y;
		}
		return false;
	}

	public static bool operator >(in FVector2DDouble a, in FVector2DDouble b)
	{
		if (a.X > b.X)
		{
			return a.Y > b.Y;
		}
		return false;
	}

	public static bool operator <=(in FVector2DDouble a, in FVector2DDouble b)
	{
		if (a.X <= b.X)
		{
			return a.Y <= b.Y;
		}
		return false;
	}

	public static bool operator >=(in FVector2DDouble a, in FVector2DDouble b)
	{
		if (a.X >= b.X)
		{
			return a.Y >= b.Y;
		}
		return false;
	}

	public readonly bool Equals(FVector2DDouble other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FVector2DDouble fVector2DDouble)
		{
			return this == fVector2DDouble;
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

	public readonly double Component(int index)
	{
		return this[index];
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Eq(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_NotEq(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_Add(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_AddDouble(in FVector2DDouble a, double bias);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_Sub(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_SubDouble(in FVector2DDouble a, double bias);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_Mul(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_MulDouble(in FVector2DDouble a, double scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_Div(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_DivDouble(in FVector2DDouble a, double scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_Or(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_Xor(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_Min(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_Max(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_DotProduct(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_CrossProduct(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_Distance(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_DistSquared(in FVector2DDouble a, in FVector2DDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FVector2DDouble a, in FVector2DDouble b, double tolerance = 9.999999747378752E-05);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Set(ref FVector2DDouble a, double x, double y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_GetMax(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_GetAbsMax(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_GetMin(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_GetAbs(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_Size(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_SizeSquared(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_GetRotated(in FVector2DDouble a, double angleDeg);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsNearlyZero(in FVector2DDouble a, double tolerance = 9.999999747378752E-05);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsZero(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Normalize(ref FVector2DDouble a, double tolerance = 9.99999993922529E-09);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_GetSafeNormal(in FVector2DDouble a, double tolerance = 9.99999993922529E-09);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_ToDirectionAndLength(in FVector2DDouble a, out FVector2DDouble outDirection, out double outLength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_IntPoint(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_RoundToVector(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_ClampAxes(in FVector2DDouble a, double minAxisVal, double maxAxisVal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2DDouble Internal_GetSignVector(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_SphericalToUnitCartesian(in FVector2DDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_InitFromString(ref FVector2DDouble a, in FCSharpStringView str);

	public static bool operator ==(FVector2DDouble a, FVector2DDouble b)
	{
		return Internal_Eq(in a, in b);
	}

	public static bool operator !=(FVector2DDouble a, FVector2DDouble b)
	{
		return Internal_NotEq(in a, in b);
	}

	public unsafe static FVector2DDouble operator +(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FVector2DDouble operator +(in FVector2DDouble a, double bias)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			return Internal_AddDouble(in a, bias);
		}
	}

	public unsafe static FVector2DDouble operator -(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FVector2DDouble operator -(in FVector2DDouble a, double bias)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			return Internal_SubDouble(in a, bias);
		}
	}

	public unsafe static FVector2DDouble operator *(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FVector2DDouble operator *(in FVector2DDouble a, double scale)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			return Internal_MulDouble(in a, scale);
		}
	}

	public unsafe static FVector2DDouble operator /(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_Div(in a, in b);
			}
		}
	}

	public unsafe static FVector2DDouble operator /(in FVector2DDouble a, double scale)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			return Internal_DivDouble(in a, scale);
		}
	}

	public unsafe static double operator |(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_Or(in a, in b);
			}
		}
	}

	public unsafe static double operator ^(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_Xor(in a, in b);
			}
		}
	}

	public unsafe static FVector2DDouble Min(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_Min(in a, in b);
			}
		}
	}

	public unsafe static FVector2DDouble Max(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_Max(in a, in b);
			}
		}
	}

	public unsafe static double DotProduct(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_DotProduct(in a, in b);
			}
		}
	}

	public unsafe static double CrossProduct(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_CrossProduct(in a, in b);
			}
		}
	}

	public unsafe static double Distance(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_Distance(in a, in b);
			}
		}
	}

	public unsafe static double DistSquared(in FVector2DDouble a, in FVector2DDouble b)
	{
		fixed (FVector2DDouble* ptr = &a)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_DistSquared(in a, in b);
			}
		}
	}

	public unsafe readonly bool Equals(in FVector2DDouble b, double tolerance = 9.999999747378752E-05)
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			fixed (FVector2DDouble* ptr2 = &b)
			{
				return Internal_Equals(this, in b, tolerance);
			}
		}
	}

	public unsafe void Set(double x, double y)
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			Internal_Set(ref this, x, y);
		}
	}

	public unsafe readonly double GetMax()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_GetMax(this);
		}
	}

	public unsafe readonly double GetAbsMax()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_GetAbsMax(this);
		}
	}

	public unsafe readonly double GetMin()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_GetMin(this);
		}
	}

	public unsafe readonly FVector2DDouble GetAbs()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_GetAbs(this);
		}
	}

	public unsafe readonly double Size()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_Size(this);
		}
	}

	public unsafe readonly double SizeSquared()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_SizeSquared(this);
		}
	}

	public unsafe readonly FVector2DDouble GetRotated(double angleDeg)
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_GetRotated(this, angleDeg);
		}
	}

	public unsafe readonly bool IsNearlyZero(double tolerance = 9.999999747378752E-05)
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_IsNearlyZero(this, tolerance);
		}
	}

	public unsafe readonly bool IsZero()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_IsZero(this);
		}
	}

	public unsafe void Normalize(double tolerance = 9.99999993922529E-09)
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			Internal_Normalize(ref this, tolerance);
		}
	}

	public unsafe readonly FVector2DDouble GetSafeNormal(double tolerance = 9.99999993922529E-09)
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_GetSafeNormal(this, tolerance);
		}
	}

	public unsafe readonly void ToDirectionAndLength(out FVector2DDouble outDirection, out double outLength)
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			fixed (FVector2DDouble* ptr2 = &outDirection)
			{
				fixed (double* ptr3 = &outLength)
				{
					Internal_ToDirectionAndLength(this, out outDirection, out outLength);
				}
			}
		}
	}

	public unsafe readonly FIntPoint IntPoint()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_IntPoint(this);
		}
	}

	public unsafe readonly FVector2DDouble RoundToVector()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_RoundToVector(this);
		}
	}

	public unsafe readonly FVector2DDouble ClampAxes(double minAxisVal, double maxAxisVal)
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_ClampAxes(this, minAxisVal, maxAxisVal);
		}
	}

	public unsafe readonly FVector2DDouble GetSignVector()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_GetSignVector(this);
		}
	}

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public unsafe readonly FVectorDouble SphericalToUnitCartesian()
	{
		fixed (FVector2DDouble* ptr = &this)
		{
			return Internal_SphericalToUnitCartesian(this);
		}
	}

	public unsafe void InitFromString(string? str)
	{
		if (str == null || str.Length == 0)
		{
			X = (Y = 0.0);
			return;
		}
		fixed (FVector2DDouble* ptr = &this)
		{
			fixed (char* ptr2 = str)
			{
				Internal_InitFromString(ref this, new FCSharpStringView(ptr2, str.Length));
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Vector2DDouble", ref _ScriptStructPtr);
	}
}
