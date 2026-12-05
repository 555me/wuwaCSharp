using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 12)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(12, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 12)]
[UnrealObjectPath("/Script/CoreUObject.IntVector")]
public struct FIntVector : IEquatable<FIntVector>, IEqualityOperators<FIntVector, FIntVector, bool>, IUnrealScriptStruct
{
	public static readonly FIntVector ZeroValue = new FIntVector(0, 0, 0);

	public static readonly FIntVector NoneValue = new FIntVector(-1, -1, -1);

	[FieldOffset(0)]
	public int X;

	[FieldOffset(4)]
	public int Y;

	[FieldOffset(8)]
	public int Z;

	public const string __ObjectPath = "/Script/CoreUObject.IntVector";

	private static nint _ScriptStructPtr;

	public int this[int index]
	{
		readonly get
		{
			return index switch
			{
				0 => X, 
				1 => Y, 
				2 => Z, 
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
			default:
				throw new IndexOutOfRangeException();
			}
		}
	}

	public FIntVector()
	{
		X = 0;
		Y = 0;
		Z = 0;
	}

	public FIntVector(int x, int y, int z)
	{
		X = x;
		Y = y;
		Z = z;
	}

	public FIntVector(int value)
	{
		X = value;
		Y = value;
		Z = value;
	}

	public FIntVector(in FVector v)
	{
		X = (int)v.X;
		Y = (int)v.Y;
		Z = (int)v.Z;
	}

	public static bool operator ==(FIntVector a, FIntVector b)
	{
		if (a.X == b.X && a.Y == b.Y)
		{
			return a.Z == b.Z;
		}
		return false;
	}

	public static bool operator !=(FIntVector a, FIntVector b)
	{
		if (a.X == b.X && a.Y == b.Y)
		{
			return a.Z != b.Z;
		}
		return true;
	}

	public readonly bool Equals(FIntVector other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FIntVector fIntVector)
		{
			return this == fIntVector;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z);
	}

	public override readonly string ToString()
	{
		return $"X={X} Y={Y} Z={Z}";
	}

	public static int Num()
	{
		return 3;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector Internal_Add(in FIntVector a, in FIntVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector Internal_Sub(in FIntVector a, in FIntVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector Internal_Mul(in FIntVector a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector Internal_Div(in FIntVector a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector Internal_LShift(in FIntVector a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector Internal_RShift(in FIntVector a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector Internal_And(in FIntVector a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector Internal_Or(in FIntVector a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector Internal_Xor(in FIntVector a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsZero(in FIntVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int Internal_GetMax(in FIntVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int Internal_GetMin(in FIntVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int Internal_Size(in FIntVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector Internal_DivideAndRoundUp_Int(in FIntVector a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntVector Internal_DivideAndRoundUp(in FIntVector a, in FIntVector b);

	public unsafe static FIntVector operator +(in FIntVector a, in FIntVector b)
	{
		fixed (FIntVector* ptr = &a)
		{
			fixed (FIntVector* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FIntVector operator -(in FIntVector a, in FIntVector b)
	{
		fixed (FIntVector* ptr = &a)
		{
			fixed (FIntVector* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FIntVector operator *(in FIntVector a, int b)
	{
		fixed (FIntVector* ptr = &a)
		{
			return Internal_Mul(in a, b);
		}
	}

	public unsafe static FIntVector operator /(in FIntVector a, int b)
	{
		fixed (FIntVector* ptr = &a)
		{
			return Internal_Div(in a, b);
		}
	}

	public unsafe static FIntVector operator <<(in FIntVector a, int b)
	{
		fixed (FIntVector* ptr = &a)
		{
			return Internal_LShift(in a, b);
		}
	}

	public unsafe static FIntVector operator >>(in FIntVector a, int b)
	{
		fixed (FIntVector* ptr = &a)
		{
			return Internal_RShift(in a, b);
		}
	}

	public unsafe static FIntVector operator &(in FIntVector a, int b)
	{
		fixed (FIntVector* ptr = &a)
		{
			return Internal_And(in a, b);
		}
	}

	public unsafe static FIntVector operator |(in FIntVector a, int b)
	{
		fixed (FIntVector* ptr = &a)
		{
			return Internal_Or(in a, b);
		}
	}

	public unsafe static FIntVector operator ^(in FIntVector a, int b)
	{
		fixed (FIntVector* ptr = &a)
		{
			return Internal_Xor(in a, b);
		}
	}

	public unsafe readonly bool IsZero()
	{
		fixed (FIntVector* ptr = &this)
		{
			return Internal_IsZero(this);
		}
	}

	public unsafe readonly int GetMax()
	{
		fixed (FIntVector* ptr = &this)
		{
			return Internal_GetMax(this);
		}
	}

	public unsafe readonly int GetMin()
	{
		fixed (FIntVector* ptr = &this)
		{
			return Internal_GetMin(this);
		}
	}

	public unsafe readonly int Size()
	{
		fixed (FIntVector* ptr = &this)
		{
			return Internal_Size(this);
		}
	}

	public unsafe static FIntVector DivideAndRoundUp(in FIntVector a, int b)
	{
		fixed (FIntVector* ptr = &a)
		{
			return Internal_DivideAndRoundUp_Int(in a, b);
		}
	}

	public unsafe static FIntVector DivideAndRoundUp(in FIntVector a, in FIntVector b)
	{
		fixed (FIntVector* ptr = &a)
		{
			fixed (FIntVector* ptr2 = &b)
			{
				return Internal_DivideAndRoundUp(in a, in b);
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.IntVector", ref _ScriptStructPtr);
	}
}
