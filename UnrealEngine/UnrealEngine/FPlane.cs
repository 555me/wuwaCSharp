using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 16, Size = 16)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(16, 16, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 16)]
[UnrealObjectPath("/Script/CoreUObject.Plane")]
public struct FPlane : IEquatable<FPlane>, IEqualityOperators<FPlane, FPlane, bool>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public float X;

	[FieldOffset(4)]
	public float Y;

	[FieldOffset(8)]
	public float Z;

	[FieldOffset(12)]
	public float W;

	public const string __ObjectPath = "/Script/CoreUObject.Plane";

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

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public readonly ref FPlaneView View => ref Unsafe.As<FPlane, FPlaneView>(ref Unsafe.AsRef<FPlane>(this));

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public ref FPlaneView RwView => ref Unsafe.As<FPlane, FPlaneView>(ref Unsafe.AsRef<FPlane>(this));

	public FPlane()
	{
		X = 0f;
		Y = 0f;
		Z = 0f;
		W = 0f;
	}

	public FPlane(float x, float y, float z, float w)
	{
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	public FPlane(in FVector4 v)
	{
		X = v.X;
		Y = v.Y;
		Z = v.Z;
		W = v.W;
	}

	public FPlane(in FVector normal, float w)
	{
		X = normal.X;
		Y = normal.Y;
		Z = normal.Z;
		W = w;
	}

	public static bool operator ==(FPlane a, FPlane b)
	{
		if (a.X == b.X && a.Y == b.Y && a.Z == b.Z)
		{
			return a.W == b.W;
		}
		return false;
	}

	public static bool operator !=(FPlane a, FPlane b)
	{
		if (a.X == b.X && a.Y == b.Y && a.Z == b.Z)
		{
			return a.W != b.W;
		}
		return true;
	}

	public readonly bool Equals(FPlane other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FPlane fPlane)
		{
			return this == fPlane;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z, W);
	}

	public static FPlane operator *(float scale, in FPlane p)
	{
		return p * scale;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FPlane Internal_Ctor_FVector_FVector(in FVector @base, in FVector normal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FPlane Internal_Ctor_FVector_FVector_FVector(in FVector a, in FVector b, in FVector c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FPlane a, in FPlane b, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsValid(in FPlane plane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetOrigin(in FPlane plane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetNormal(in FPlane plane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_PlaneDot(in FPlane plane, in FVector p);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Normalize(ref FPlane plane, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FPlane Internal_Flip(in FPlane plane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FPlane Internal_TransformBy(in FPlane plane, in FMatrix m);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FPlane Internal_TransformByUsingAdjointT(in FPlane plane, in FMatrix m, float detM, in FMatrix ta);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FPlane Internal_Add(in FPlane a, in FPlane b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FPlane Internal_Sub(in FPlane a, in FPlane b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FPlane Internal_Mul(in FPlane a, in FPlane b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FPlane Internal_MulFloat(in FPlane plane, float scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FPlane Internal_DivFloat(in FPlane plane, float scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Or(in FPlane a, in FPlane b);

	public unsafe FPlane(in FVector @base, in FVector normal)
	{
		fixed (FVector* ptr = &@base)
		{
			fixed (FVector* ptr2 = &normal)
			{
				fixed (FPlane* ptr3 = &this)
				{
					this = Internal_Ctor_FVector_FVector(in @base, in normal);
				}
			}
		}
	}

	public unsafe FPlane(in FVector a, in FVector b, in FVector c)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				fixed (FVector* ptr3 = &c)
				{
					fixed (FPlane* ptr4 = &this)
					{
						this = Internal_Ctor_FVector_FVector_FVector(in a, in b, in c);
					}
				}
			}
		}
	}

	public unsafe static FPlane operator +(in FPlane a, in FPlane b)
	{
		fixed (FPlane* ptr = &a)
		{
			fixed (FPlane* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FPlane operator -(in FPlane a, in FPlane b)
	{
		fixed (FPlane* ptr = &a)
		{
			fixed (FPlane* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FPlane operator *(in FPlane a, in FPlane b)
	{
		fixed (FPlane* ptr = &a)
		{
			fixed (FPlane* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FPlane operator *(in FPlane plane, float scale)
	{
		fixed (FPlane* ptr = &plane)
		{
			return Internal_MulFloat(in plane, scale);
		}
	}

	public unsafe static FPlane operator /(in FPlane plane, float scale)
	{
		fixed (FPlane* ptr = &plane)
		{
			return Internal_DivFloat(in plane, scale);
		}
	}

	public unsafe static float operator |(in FPlane a, in FPlane b)
	{
		fixed (FPlane* ptr = &a)
		{
			fixed (FPlane* ptr2 = &b)
			{
				return Internal_Or(in a, in b);
			}
		}
	}

	public unsafe readonly bool Equals(in FPlane other, float tolerance = 0.0001f)
	{
		fixed (FPlane* ptr = &this)
		{
			fixed (FPlane* ptr2 = &other)
			{
				return Internal_Equals(this, in other, tolerance);
			}
		}
	}

	public unsafe readonly bool IsValid()
	{
		fixed (FPlane* ptr = &this)
		{
			return Internal_IsValid(this);
		}
	}

	public unsafe readonly FVector GetOrigin()
	{
		fixed (FPlane* ptr = &this)
		{
			return Internal_GetOrigin(this);
		}
	}

	public unsafe readonly FVector GetNormal()
	{
		fixed (FPlane* ptr = &this)
		{
			return Internal_GetNormal(this);
		}
	}

	public unsafe readonly float PlaneDot(in FVector p)
	{
		fixed (FPlane* ptr = &this)
		{
			fixed (FVector* ptr2 = &p)
			{
				return Internal_PlaneDot(this, in p);
			}
		}
	}

	public unsafe bool Normalize(float tolerance = 1E-08f)
	{
		fixed (FPlane* ptr = &this)
		{
			return Internal_Normalize(ref this, tolerance);
		}
	}

	public unsafe readonly FPlane Flip()
	{
		fixed (FPlane* ptr = &this)
		{
			return Internal_Flip(this);
		}
	}

	public unsafe readonly FPlane TransformBy(in FMatrix m)
	{
		fixed (FPlane* ptr = &this)
		{
			fixed (FMatrix* ptr2 = &m)
			{
				return Internal_TransformBy(this, in m);
			}
		}
	}

	public unsafe readonly FPlane TransformByUsingAdjointT(in FMatrix m, float detM, in FMatrix ta)
	{
		fixed (FPlane* ptr = &this)
		{
			fixed (FMatrix* ptr2 = &m)
			{
				fixed (FMatrix* ptr3 = &ta)
				{
					return Internal_TransformByUsingAdjointT(this, in m, detM, in ta);
				}
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Plane", ref _ScriptStructPtr);
	}
}
