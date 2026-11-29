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
[UnrealObjectPath("/Script/CoreUObject.IntPoint")]
public struct FIntPoint : IEquatable<FIntPoint>, IEqualityOperators<FIntPoint, FIntPoint, bool>, IUnrealScriptStruct
{
	public static readonly FIntPoint ZeroValue = new FIntPoint(0, 0);

	public static readonly FIntPoint NoneValue = new FIntPoint(-1, -1);

	[FieldOffset(0)]
	public int X;

	[FieldOffset(4)]
	public int Y;

	public const string __ObjectPath = "/Script/CoreUObject.IntPoint";

	private static nint _ScriptStructPtr;

	public int this[int index]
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

	public FIntPoint()
	{
		X = 0;
		Y = 0;
	}

	public FIntPoint(int inX, int inY)
	{
		X = inX;
		Y = inY;
	}

	public FIntPoint(int inXy)
	{
		X = inXy;
		Y = inXy;
	}

	public override readonly string ToString()
	{
		return $"X={X} Y={Y}";
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FIntPoint fIntPoint)
		{
			return this == fIntPoint;
		}
		return false;
	}

	public readonly bool Equals(FIntPoint other)
	{
		return this == other;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(X, Y);
	}

	public static bool operator ==(FIntPoint a, FIntPoint b)
	{
		if (a.X == b.X)
		{
			return a.Y == b.Y;
		}
		return false;
	}

	public static bool operator !=(FIntPoint a, FIntPoint b)
	{
		if (a.X == b.X)
		{
			return a.Y != b.Y;
		}
		return true;
	}

	public static int Num()
	{
		return 2;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_Add(in FIntPoint a, in FIntPoint b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_Sub(in FIntPoint a, in FIntPoint b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_Mul(in FIntPoint a, in FIntPoint b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_MulInt(in FIntPoint a, int I);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_Div(in FIntPoint a, in FIntPoint b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_DivInt(in FIntPoint a, int I);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_ComponentMin(in FIntPoint a, in FIntPoint b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_ComponentMax(in FIntPoint a, in FIntPoint b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int Internal_GetMax(in FIntPoint a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int Internal_GetMin(in FIntPoint a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int Internal_Size(in FIntPoint a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int Internal_SizeSquared(in FIntPoint a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_DivideAndRoundUp_Int(in FIntPoint a, int I);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_DivideAndRoundUp(in FIntPoint a, in FIntPoint b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint Internal_DivideAndRoundDown(in FIntPoint a, int I);

	public unsafe static FIntPoint operator +(in FIntPoint a, in FIntPoint b)
	{
		fixed (FIntPoint* ptr = &a)
		{
			fixed (FIntPoint* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FIntPoint operator -(in FIntPoint a, in FIntPoint b)
	{
		fixed (FIntPoint* ptr = &a)
		{
			fixed (FIntPoint* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FIntPoint operator *(in FIntPoint a, in FIntPoint b)
	{
		fixed (FIntPoint* ptr = &a)
		{
			fixed (FIntPoint* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FIntPoint operator *(in FIntPoint a, int scale)
	{
		fixed (FIntPoint* ptr = &a)
		{
			return Internal_MulInt(in a, scale);
		}
	}

	public unsafe static FIntPoint operator /(in FIntPoint a, in FIntPoint b)
	{
		fixed (FIntPoint* ptr = &a)
		{
			fixed (FIntPoint* ptr2 = &b)
			{
				return Internal_Div(in a, in b);
			}
		}
	}

	public unsafe static FIntPoint operator /(in FIntPoint a, int divisor)
	{
		fixed (FIntPoint* ptr = &a)
		{
			return Internal_DivInt(in a, divisor);
		}
	}

	public unsafe readonly FIntPoint ComponentMin(in FIntPoint other)
	{
		fixed (FIntPoint* ptr = &this)
		{
			fixed (FIntPoint* ptr2 = &other)
			{
				return Internal_ComponentMin(this, in other);
			}
		}
	}

	public unsafe readonly FIntPoint ComponentMax(in FIntPoint other)
	{
		fixed (FIntPoint* ptr = &this)
		{
			fixed (FIntPoint* ptr2 = &other)
			{
				return Internal_ComponentMax(this, in other);
			}
		}
	}

	public unsafe readonly int GetMax()
	{
		fixed (FIntPoint* ptr = &this)
		{
			return Internal_GetMax(this);
		}
	}

	public unsafe readonly int GetMin()
	{
		fixed (FIntPoint* ptr = &this)
		{
			return Internal_GetMin(this);
		}
	}

	public unsafe readonly int Size()
	{
		fixed (FIntPoint* ptr = &this)
		{
			return Internal_Size(this);
		}
	}

	public unsafe readonly int SizeSquared()
	{
		fixed (FIntPoint* ptr = &this)
		{
			return Internal_SizeSquared(this);
		}
	}

	public unsafe static FIntPoint DivideAndRoundUp(in FIntPoint a, int divisor)
	{
		fixed (FIntPoint* ptr = &a)
		{
			return Internal_DivideAndRoundUp_Int(in a, divisor);
		}
	}

	public unsafe static FIntPoint DivideAndRoundUp(in FIntPoint a, in FIntPoint divisor)
	{
		fixed (FIntPoint* ptr = &a)
		{
			fixed (FIntPoint* ptr2 = &divisor)
			{
				return Internal_DivideAndRoundUp(in a, in divisor);
			}
		}
	}

	public unsafe static FIntPoint DivideAndRoundDown(in FIntPoint a, int divisor)
	{
		fixed (FIntPoint* ptr = &a)
		{
			return Internal_DivideAndRoundDown(in a, divisor);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.IntPoint", ref _ScriptStructPtr);
	}
}
