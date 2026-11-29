using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 16, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 16, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/CoreUObject.Vector4")]
public struct FVector4 : IEquatable<FVector4>, IEqualityOperators<FVector4, FVector4, bool>, IUnrealScriptStruct
{
	public const int Alignment = 16;

	public static readonly FVector4 ZeroVector = new FVector4(0f, 0f, 0f, 0f);

	public static readonly FVector4 OneVector = new FVector4(1f, 1f, 1f);

	[FieldOffset(0)]
	public float X;

	[FieldOffset(4)]
	public float Y;

	[FieldOffset(8)]
	public float Z;

	[FieldOffset(12)]
	public float W;

	public const string __ObjectPath = "/Script/CoreUObject.Vector4";

	private static nint _ScriptStructPtr;

	public float this[int index]
	{
		readonly get
		{
			return index switch
			{
				0 => X, 
				1 => Y, 
				2 => Z, 
				3 => W, 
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
			case 2:
				Z = value;
				break;
			case 3:
				W = value;
				break;
			default:
				throw new IndexOutOfRangeException();
			}
		}
	}

	[Conditional("ENABLE_NAN_DIAGNOSTIC")]
	public void DiagnosticCheckNaN()
	{
		if (!SharpherealAssert.Ensure(!ContainsNaN(), "FVector4 contains NaN: {0}", this))
		{
			this = new FVector4(0f, 0f, 0f, 1f);
		}
	}

	public FVector4()
	{
		X = 0f;
		Y = 0f;
		Z = 0f;
		W = 1f;
	}

	public FVector4(in FVector v, float w = 1f)
		: this(v.X, v.Y, v.Z, w)
	{
	}

	public FVector4(in FLinearColor color)
		: this(color.R, color.G, color.B, color.A)
	{
	}

	public FVector4(in FVector2D xy, in FVector2D zw)
		: this(xy.X, xy.Y, zw.X, zw.Y)
	{
	}

	public FVector4(in FIntVector4 v)
		: this(v.X, v.Y, v.Z, v.W)
	{
	}

	public static FVector4 CreateOne(float v)
	{
		return new FVector4(v, v, v, v);
	}

	public static FVector4 operator *(float scale, in FVector4 v)
	{
		return v * scale;
	}

	public static FVector4 operator -(in FVector4 v)
	{
		return new FVector4(0f - v.X, 0f - v.Y, 0f - v.Z, 0f - v.W);
	}

	public static bool operator ==(FVector4 a, FVector4 b)
	{
		if (a.X == b.X && a.Y == b.Y && a.Z == b.Z)
		{
			return a.W == b.W;
		}
		return false;
	}

	public static bool operator !=(FVector4 a, FVector4 b)
	{
		if (a.X == b.X && a.Y == b.Y && a.Z == b.Z)
		{
			return a.W != b.W;
		}
		return true;
	}

	public readonly bool Equals(FVector4 other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FVector4 fVector)
		{
			return this == fVector;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z, W);
	}

	public override readonly string ToString()
	{
		return $"X={X} Y={Y} Z={Z} W={W}";
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_Ctor(float x, float y, float z, float w);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_Add(in FVector4 a, in FVector4 b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_Sub(in FVector4 a, in FVector4 b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_Mul(in FVector4 a, in FVector4 b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_MulFloat(in FVector4 a, float scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_Div(in FVector4 a, in FVector4 b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_DivFloat(in FVector4 a, float scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_Xor(in FVector4 a, in FVector4 b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Dot3(in FVector4 a, in FVector4 b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Dot4(in FVector4 a, in FVector4 b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FVector4 a, in FVector4 b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsUnit3(in FVector4 a, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Set(ref FVector4 a, float x, float y, float z, float w);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Size(in FVector4 a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Size3(in FVector4 a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_SizeSquared(in FVector4 a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_SizeSquared3(in FVector4 a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_GetUnsafeNormal3(in FVector4 a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_GetSafeNormal(in FVector4 a, float tolerance = 1E-08f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_ToOrientationRotator(in FVector4 a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_ToOrientationQuat(in FVector4 a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_Rotation(in FVector4 a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsNearlyZero3(in FVector4 a, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_Reflect3(in FVector4 a, in FVector4 normal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_FindBestAxisVectors3(in FVector4 a, out FVector4 outAxis1, out FVector4 outAxis2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FVector4 a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_InitFromString(ref FVector4 a, in FCSharpStringView str);

	public FVector4(float x = 0f, float y = 0f, float z = 0f, float w = 1f)
	{
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	public unsafe static FVector4 operator +(in FVector4 a, in FVector4 b)
	{
		fixed (FVector4* ptr = &a)
		{
			fixed (FVector4* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FVector4 operator -(in FVector4 a, in FVector4 b)
	{
		fixed (FVector4* ptr = &a)
		{
			fixed (FVector4* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FVector4 operator *(in FVector4 a, in FVector4 b)
	{
		fixed (FVector4* ptr = &a)
		{
			fixed (FVector4* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FVector4 operator *(in FVector4 a, float scale)
	{
		fixed (FVector4* ptr = &a)
		{
			return Internal_MulFloat(in a, scale);
		}
	}

	public unsafe static FVector4 operator /(in FVector4 a, in FVector4 b)
	{
		fixed (FVector4* ptr = &a)
		{
			fixed (FVector4* ptr2 = &b)
			{
				return Internal_Div(in a, in b);
			}
		}
	}

	public unsafe static FVector4 operator /(in FVector4 a, float scale)
	{
		fixed (FVector4* ptr = &a)
		{
			return Internal_DivFloat(in a, scale);
		}
	}

	public unsafe static FVector4 operator ^(in FVector4 a, in FVector4 b)
	{
		fixed (FVector4* ptr = &a)
		{
			fixed (FVector4* ptr2 = &b)
			{
				return Internal_Xor(in a, in b);
			}
		}
	}

	public unsafe static float Dot3(in FVector4 a, in FVector4 b)
	{
		fixed (FVector4* ptr = &a)
		{
			fixed (FVector4* ptr2 = &b)
			{
				return Internal_Dot3(in a, in b);
			}
		}
	}

	public unsafe static float Dot4(in FVector4 a, in FVector4 b)
	{
		fixed (FVector4* ptr = &a)
		{
			fixed (FVector4* ptr2 = &b)
			{
				return Internal_Dot4(in a, in b);
			}
		}
	}

	public unsafe readonly bool Equals(in FVector4 b, float tolerance = 0.0001f)
	{
		fixed (FVector4* ptr = &this)
		{
			fixed (FVector4* ptr2 = &b)
			{
				return Internal_Equals(this, in b, tolerance);
			}
		}
	}

	public unsafe readonly bool IsUnit3(float tolerance = 0.0001f)
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_IsUnit3(this, tolerance);
		}
	}

	public unsafe void Set(float x, float y, float z, float w)
	{
		fixed (FVector4* ptr = &this)
		{
			Internal_Set(ref this, x, y, z, w);
		}
	}

	public unsafe readonly float Size()
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_Size(this);
		}
	}

	public unsafe readonly float Size3()
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_Size3(this);
		}
	}

	public unsafe readonly float SizeSquared()
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_SizeSquared(this);
		}
	}

	public unsafe readonly float SizeSquared3()
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_SizeSquared3(this);
		}
	}

	public unsafe readonly FVector4 GetUnsafeNormal3()
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_GetUnsafeNormal3(this);
		}
	}

	public unsafe readonly FVector4 GetSafeNormal(float tolerance = 1E-08f)
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_GetSafeNormal(this, tolerance);
		}
	}

	public unsafe readonly FRotator ToOrientationRotator()
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_ToOrientationRotator(this);
		}
	}

	public unsafe readonly FQuat ToOrientationQuat()
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_ToOrientationQuat(this);
		}
	}

	public unsafe readonly FRotator Rotation()
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_Rotation(this);
		}
	}

	public unsafe readonly bool IsNearlyZero3(float tolerance = 0.0001f)
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_IsNearlyZero3(this, tolerance);
		}
	}

	public unsafe readonly FVector4 Reflect3(in FVector4 normal)
	{
		fixed (FVector4* ptr = &this)
		{
			fixed (FVector4* ptr2 = &normal)
			{
				return Internal_Reflect3(this, in normal);
			}
		}
	}

	public unsafe readonly void FindBestAxisVectors3(out FVector4 outAxis1, out FVector4 outAxis2)
	{
		fixed (FVector4* ptr = &this)
		{
			fixed (FVector4* ptr2 = &outAxis1)
			{
				fixed (FVector4* ptr3 = &outAxis2)
				{
					Internal_FindBestAxisVectors3(this, out outAxis1, out outAxis2);
				}
			}
		}
	}

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FVector4* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public unsafe void InitFromString(string? str)
	{
		if (str == null || str.Length == 0)
		{
			X = (Y = (Z = 0f));
			return;
		}
		fixed (FVector4* ptr = &this)
		{
			fixed (char* ptr2 = str)
			{
				Internal_InitFromString(ref this, new FCSharpStringView(ptr2, str.Length));
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Vector4", ref _ScriptStructPtr);
	}
}
