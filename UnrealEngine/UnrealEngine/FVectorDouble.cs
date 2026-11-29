using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 8, Size = 24)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 24)]
[UnrealObjectPath("/Script/CoreUObject.VectorDouble")]
public struct FVectorDouble : IEquatable<FVectorDouble>, IEqualityOperators<FVectorDouble, FVectorDouble, bool>, IVector, IVector2D, IUnrealScriptStruct
{
	public static readonly FVectorDouble ZeroVector = new FVectorDouble(0.0, 0.0, 0.0);

	public static readonly FVectorDouble OneVector = new FVectorDouble(1.0, 1.0, 1.0);

	public static readonly FVectorDouble UpVector = new FVectorDouble(0.0, 0.0, 1.0);

	public static readonly FVectorDouble DownVector = new FVectorDouble(0.0, 0.0, -1.0);

	public static readonly FVectorDouble ForwardVector = new FVectorDouble(1.0, 0.0, 0.0);

	public static readonly FVectorDouble BackwardVector = new FVectorDouble(-1.0, 0.0, 0.0);

	public static readonly FVectorDouble RightVector = new FVectorDouble(0.0, 1.0, 0.0);

	public static readonly FVectorDouble LeftVector = new FVectorDouble(0.0, -1.0, 0.0);

	public static readonly FVectorDouble XAxisVector = new FVectorDouble(1.0, 0.0, 0.0);

	public static readonly FVectorDouble YAxisVector = new FVectorDouble(0.0, 1.0, 0.0);

	public static readonly FVectorDouble ZAxisVector = new FVectorDouble(0.0, 0.0, 1.0);

	[FieldOffset(0)]
	public double X;

	[FieldOffset(8)]
	public double Y;

	[FieldOffset(16)]
	public double Z;

	public const string __ObjectPath = "/Script/CoreUObject.VectorDouble";

	private static nint _ScriptStructPtr;

	public double this[int index]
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

	double IVector.Z
	{
		get
		{
			return Z;
		}
		set
		{
			Z = (float)value;
		}
	}

	[Conditional("ENABLE_NAN_DIAGNOSTIC")]
	public void DiagnosticCheckNaN()
	{
		if (!SharpherealAssert.Ensure(!ContainsNaN(), "FVectorDouble contains NaN: {0}", this))
		{
			this = ZeroVector;
		}
	}

	public FVectorDouble()
	{
		X = 0.0;
		Y = 0.0;
		Z = 0.0;
	}

	public FVectorDouble(double inF)
		: this(inF, inF, inF)
	{
	}

	public FVectorDouble(in FVector2D v, double inZ)
		: this(v.X, v.Y, inZ)
	{
	}

	public FVectorDouble(in FVector v)
		: this(v.X, v.Y, v.Z)
	{
	}

	public FVectorDouble(in FLinearColor c)
		: this(c.R, c.G, c.B)
	{
	}

	public FVectorDouble(in FIntPoint a)
		: this(a.X, a.Y, 0.0)
	{
	}

	public FVectorDouble(in FIntVector a)
		: this(a.X, a.Y, 0.0)
	{
	}

	public FVectorDouble(in FVector v, FIntVector offset)
		: this(v.X + (float)offset.X, v.Y + (float)offset.Y, v.Z + (float)offset.Z)
	{
	}

	public static implicit operator FVector(in FVectorDouble a)
	{
		return new FVector((float)a.X, (float)a.Y, (float)a.Z);
	}

	public static implicit operator FVectorDouble(in FVector a)
	{
		return new FVectorDouble(a.X, a.Y, a.Z);
	}

	public static FVectorDouble operator -(in FVectorDouble v)
	{
		return new FVectorDouble(0.0 - v.X, 0.0 - v.Y, 0.0 - v.Z);
	}

	public static FVectorDouble operator *(double scale, in FVectorDouble v)
	{
		return v * scale;
	}

	public static bool operator ==(FVectorDouble a, FVectorDouble b)
	{
		if (a.X == b.X && a.Y == b.Y)
		{
			return a.Z == b.Z;
		}
		return false;
	}

	public static bool operator !=(FVectorDouble a, FVectorDouble b)
	{
		if (a.X == b.X && a.Y == b.Y)
		{
			return a.Z != b.Z;
		}
		return true;
	}

	public readonly bool Equals(FVectorDouble other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FVectorDouble fVectorDouble)
		{
			return this == fVectorDouble;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z);
	}

	public readonly double Component(int index)
	{
		return this[index];
	}

	public readonly FVector ToVector()
	{
		return new FVector((float)X, (float)Y, (float)Z);
	}

	public override readonly string ToString()
	{
		return $"X={X} Y={Y} Z={Z}";
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_Ctor(double x, double y, double z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_Add(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_AddFIntVector(in FVectorDouble a, in FIntVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_AddDouble(in FVectorDouble a, double bias);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_Sub(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_SubFIntVector(in FVectorDouble a, in FIntVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_SubDouble(in FVectorDouble a, double bias);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_Mul(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_MulDouble(in FVectorDouble a, double scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_Div(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_DivDouble(in FVectorDouble a, double scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_Or(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_Xor(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_DotProduct(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_CrossProduct(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_CreateOrthonormalBasis(ref FVectorDouble a, ref FVectorDouble b, ref FVectorDouble c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_PointsAreSame(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_PointsAreNear(in FVectorDouble a, in FVectorDouble b, double dist);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_PointPlaneDist(in FVectorDouble point, in FVectorDouble planeBase, in FVectorDouble planeNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_PointPlaneProject_Plane(in FVectorDouble point, in FPlane plane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_PointPlaneProject_abc(in FVectorDouble point, in FVectorDouble a, in FVectorDouble b, in FVectorDouble c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_PointPlaneProject_base_normal(in FVectorDouble point, in FVectorDouble planeBase, in FVectorDouble planeNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_VectorPlaneProject(in FVectorDouble v, in FVectorDouble planeNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_Dist(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_Distance(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_DistXY(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_Dist2D(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_DistSquared(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_DistSquaredXY(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_DistSquared2D(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_BoxPushOut(in FVectorDouble normal, in FVectorDouble size);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Parallel(in FVectorDouble normal1, in FVectorDouble normal2, double parallelCosineThreshold = 0.999845027923584);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Coincident(in FVectorDouble normal1, in FVectorDouble normal2, double parallelCosineThreshold = 0.999845027923584);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Orthogonal(in FVectorDouble normal1, in FVectorDouble normal2, double parallelCosineThreshold = 0.999845027923584);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Coplanar(in FVectorDouble base1, in FVectorDouble normal1, in FVectorDouble base2, in FVectorDouble normal2, double parallelCosineThreshold = 0.999845027923584);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_Triple(in FVectorDouble x, in FVectorDouble y, in FVectorDouble z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_RadiansToDegrees(in FVectorDouble radVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_DegreesToRadians(in FVectorDouble degVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_ComputeSquaredDistanceFromBoxToPoint(in FVectorDouble mins, in FVectorDouble maxs, in FVectorDouble point);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_ClampVector(in FVectorDouble v, in FVectorDouble min, in FVectorDouble max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FVectorDouble a, in FVectorDouble b, double tolerance = 9.999999747378752E-05);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_AllComponentsEqual(in FVectorDouble a, double tolerance = 9.999999747378752E-05);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_GetComponentForAxis(in FVectorDouble a, EAxis axis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetComponentForAxis(ref FVectorDouble a, EAxis axis, double component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Set(ref FVectorDouble a, double x, double y, double z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_GetMax(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_GetAbsMax(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_GetMin(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_GetAbsMin(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_ComponentMin(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_ComponentMax(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetAbs(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_Size(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_SizeSquared(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_Size2D(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_SizeSquared2D(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsNearlyZero(in FVectorDouble a, double tolerance = 9.999999747378752E-05);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsZero(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsUnit(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsNormalized(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Normalize(ref FVectorDouble a, double tolerance = 9.99999993922529E-09);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetUnsafeNormal(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetSafeNormal(in FVectorDouble a, double tolerance = 9.99999993922529E-09);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetSafeNormal2D(in FVectorDouble a, double tolerance = 9.99999993922529E-09);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_ToDirectionAndLength(in FVectorDouble a, out FVectorDouble outDirection, out double outLength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetSignVector(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_Projection(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetUnsafeNormal2D(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GridSnap(in FVectorDouble a, double gridSz);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_BoundToCube(in FVectorDouble a, double radius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_BoundToBox(in FVectorDouble a, in FVectorDouble min, in FVectorDouble max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetClampedToSize(in FVectorDouble a, double min, double max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetClampedToSize2D(in FVectorDouble a, double min, double max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetClampedToMaxSize(in FVectorDouble a, double maxSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetClampedToMaxSize2D(in FVectorDouble a, double maxSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_AddBounded(ref FVectorDouble a, in FVectorDouble v, double radius = 32767.0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_Reciprocal(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsUniform(in FVectorDouble a, double tolerance = 9.999999747378752E-05);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_MirrorByVector(in FVectorDouble a, in FVectorDouble mirrorNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_MirrorByPlane(in FVectorDouble a, in FPlane plane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_RotateAngleAxis(in FVectorDouble a, double angleDeg, in FVectorDouble axis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_CosineAngle2D(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_ProjectOnTo(in FVectorDouble a, in FVectorDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_ProjectOnToNormal(in FVectorDouble a, in FVectorDouble normal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_ToOrientationRotator(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_ToOrientationQuat(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_ToLocalVector(in FVectorDouble a, in FIntVector offset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_Rotation(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_FindBestAxisVectors(in FVectorDouble a, out FVectorDouble outAxis1, out FVectorDouble outAxis2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_UnwindEuler(ref FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_UnitCartesianToSpherical(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double Internal_HeadingAngle(in FVectorDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_InitFromString(ref FVectorDouble a, in FCSharpStringView str);

	public FVectorDouble(double inX, double inY, double inZ)
	{
		X = inX;
		Y = inY;
		Z = inZ;
	}

	public unsafe static FVectorDouble operator +(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FVectorDouble operator +(in FVectorDouble a, in FIntVector b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FIntVector* ptr2 = &b)
			{
				return Internal_AddFIntVector(in a, in b);
			}
		}
	}

	public unsafe static FVectorDouble operator +(in FVectorDouble a, double bias)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			return Internal_AddDouble(in a, bias);
		}
	}

	public unsafe static FVectorDouble operator -(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FVectorDouble operator -(in FVectorDouble a, in FIntVector b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FIntVector* ptr2 = &b)
			{
				return Internal_SubFIntVector(in a, in b);
			}
		}
	}

	public unsafe static FVectorDouble operator -(in FVectorDouble a, double bias)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			return Internal_SubDouble(in a, bias);
		}
	}

	public unsafe static FVectorDouble operator *(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FVectorDouble operator *(in FVectorDouble a, double scale)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			return Internal_MulDouble(in a, scale);
		}
	}

	public unsafe static FVectorDouble operator /(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_Div(in a, in b);
			}
		}
	}

	public unsafe static FVectorDouble operator /(in FVectorDouble a, double scale)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			return Internal_DivDouble(in a, scale);
		}
	}

	public unsafe static double operator |(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_Or(in a, in b);
			}
		}
	}

	public unsafe static FVectorDouble operator ^(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_Xor(in a, in b);
			}
		}
	}

	public unsafe static double DotProduct(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_DotProduct(in a, in b);
			}
		}
	}

	public unsafe static FVectorDouble CrossProduct(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_CrossProduct(in a, in b);
			}
		}
	}

	public unsafe static void CreateOrthonormalBasis(ref FVectorDouble a, ref FVectorDouble b, ref FVectorDouble c)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				fixed (FVectorDouble* ptr3 = &c)
				{
					Internal_CreateOrthonormalBasis(ref a, ref b, ref c);
				}
			}
		}
	}

	public unsafe static bool PointsAreSame(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_PointsAreSame(in a, in b);
			}
		}
	}

	public unsafe static bool PointsAreNear(in FVectorDouble a, in FVectorDouble b, double dist)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_PointsAreNear(in a, in b, dist);
			}
		}
	}

	public unsafe static double PointPlaneDist(in FVectorDouble point, in FVectorDouble planeBase, in FVectorDouble planeNormal)
	{
		fixed (FVectorDouble* ptr = &point)
		{
			fixed (FVectorDouble* ptr2 = &planeBase)
			{
				fixed (FVectorDouble* ptr3 = &planeNormal)
				{
					return Internal_PointPlaneDist(in point, in planeBase, in planeNormal);
				}
			}
		}
	}

	public unsafe static FVectorDouble PointPlaneProject(in FVectorDouble point, in FPlane plane)
	{
		fixed (FVectorDouble* ptr = &point)
		{
			fixed (FPlane* ptr2 = &plane)
			{
				return Internal_PointPlaneProject_Plane(in point, in plane);
			}
		}
	}

	public unsafe static FVectorDouble PointPlaneProject(in FVectorDouble point, in FVectorDouble a, in FVectorDouble b, in FVectorDouble c)
	{
		fixed (FVectorDouble* ptr = &point)
		{
			fixed (FVectorDouble* ptr2 = &a)
			{
				fixed (FVectorDouble* ptr3 = &b)
				{
					fixed (FVectorDouble* ptr4 = &c)
					{
						return Internal_PointPlaneProject_abc(in point, in a, in b, in c);
					}
				}
			}
		}
	}

	public unsafe static FVectorDouble PointPlaneProject(in FVectorDouble point, in FVectorDouble planeBase, in FVectorDouble planeNormal)
	{
		fixed (FVectorDouble* ptr = &point)
		{
			fixed (FVectorDouble* ptr2 = &planeBase)
			{
				fixed (FVectorDouble* ptr3 = &planeNormal)
				{
					return Internal_PointPlaneProject_base_normal(in point, in planeBase, in planeNormal);
				}
			}
		}
	}

	public unsafe static FVectorDouble VectorPlaneProject(in FVectorDouble v, in FVectorDouble planeNormal)
	{
		fixed (FVectorDouble* ptr = &v)
		{
			fixed (FVectorDouble* ptr2 = &planeNormal)
			{
				return Internal_VectorPlaneProject(in v, in planeNormal);
			}
		}
	}

	public unsafe static double Dist(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_Dist(in a, in b);
			}
		}
	}

	public unsafe static double Distance(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_Distance(in a, in b);
			}
		}
	}

	public unsafe static double DistXY(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_DistXY(in a, in b);
			}
		}
	}

	public unsafe static double Dist2D(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_Dist2D(in a, in b);
			}
		}
	}

	public unsafe static double DistSquared(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_DistSquared(in a, in b);
			}
		}
	}

	public unsafe static double DistSquaredXY(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_DistSquaredXY(in a, in b);
			}
		}
	}

	public unsafe static double DistSquared2D(in FVectorDouble a, in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_DistSquared2D(in a, in b);
			}
		}
	}

	public unsafe static double BoxPushOut(in FVectorDouble normal, in FVectorDouble size)
	{
		fixed (FVectorDouble* ptr = &normal)
		{
			fixed (FVectorDouble* ptr2 = &size)
			{
				return Internal_BoxPushOut(in normal, in size);
			}
		}
	}

	public unsafe static bool Parallel(in FVectorDouble normal1, in FVectorDouble normal2, double parallelCosineThreshold = 0.999845027923584)
	{
		fixed (FVectorDouble* ptr = &normal1)
		{
			fixed (FVectorDouble* ptr2 = &normal2)
			{
				return Internal_Parallel(in normal1, in normal2, parallelCosineThreshold);
			}
		}
	}

	public unsafe static bool Coincident(in FVectorDouble normal1, in FVectorDouble normal2, double parallelCosineThreshold = 0.999845027923584)
	{
		fixed (FVectorDouble* ptr = &normal1)
		{
			fixed (FVectorDouble* ptr2 = &normal2)
			{
				return Internal_Coincident(in normal1, in normal2, parallelCosineThreshold);
			}
		}
	}

	public unsafe static bool Orthogonal(in FVectorDouble normal1, in FVectorDouble normal2, double parallelCosineThreshold = 0.999845027923584)
	{
		fixed (FVectorDouble* ptr = &normal1)
		{
			fixed (FVectorDouble* ptr2 = &normal2)
			{
				return Internal_Orthogonal(in normal1, in normal2, parallelCosineThreshold);
			}
		}
	}

	public unsafe static bool Coplanar(in FVectorDouble base1, in FVectorDouble normal1, in FVectorDouble base2, in FVectorDouble normal2, double parallelCosineThreshold = 0.999845027923584)
	{
		fixed (FVectorDouble* ptr = &base1)
		{
			fixed (FVectorDouble* ptr2 = &normal1)
			{
				fixed (FVectorDouble* ptr3 = &base2)
				{
					fixed (FVectorDouble* ptr4 = &normal2)
					{
						return Internal_Coplanar(in base1, in normal1, in base2, in normal2, parallelCosineThreshold);
					}
				}
			}
		}
	}

	public unsafe static double Triple(in FVectorDouble x, in FVectorDouble y, in FVectorDouble z)
	{
		fixed (FVectorDouble* ptr = &x)
		{
			fixed (FVectorDouble* ptr2 = &y)
			{
				fixed (FVectorDouble* ptr3 = &z)
				{
					return Internal_Triple(in x, in y, in z);
				}
			}
		}
	}

	public unsafe static FVectorDouble RadiansToDegrees(in FVectorDouble radVector)
	{
		fixed (FVectorDouble* ptr = &radVector)
		{
			return Internal_RadiansToDegrees(in radVector);
		}
	}

	public unsafe static FVectorDouble DegreesToRadians(in FVectorDouble degVector)
	{
		fixed (FVectorDouble* ptr = &degVector)
		{
			return Internal_DegreesToRadians(in degVector);
		}
	}

	public unsafe static double ComputeSquaredDistanceFromBoxToPoint(in FVectorDouble mins, in FVectorDouble maxs, in FVectorDouble point)
	{
		fixed (FVectorDouble* ptr = &mins)
		{
			fixed (FVectorDouble* ptr2 = &maxs)
			{
				fixed (FVectorDouble* ptr3 = &point)
				{
					return Internal_ComputeSquaredDistanceFromBoxToPoint(in mins, in maxs, in point);
				}
			}
		}
	}

	public unsafe static FVectorDouble ClampVector(in FVectorDouble v, in FVectorDouble min, in FVectorDouble max)
	{
		fixed (FVectorDouble* ptr = &v)
		{
			fixed (FVectorDouble* ptr2 = &min)
			{
				fixed (FVectorDouble* ptr3 = &max)
				{
					return Internal_ClampVector(in v, in min, in max);
				}
			}
		}
	}

	public unsafe readonly bool Equals(in FVectorDouble b, double tolerance = 9.999999747378752E-05)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_Equals(this, in b, tolerance);
			}
		}
	}

	public unsafe readonly bool AllComponentsEqual(double tolerance = 9.999999747378752E-05)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_AllComponentsEqual(this, tolerance);
		}
	}

	public unsafe readonly double GetComponentForAxis(EAxis axis)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetComponentForAxis(this, axis);
		}
	}

	public unsafe void SetComponentForAxis(EAxis axis, double component)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			Internal_SetComponentForAxis(ref this, axis, component);
		}
	}

	public unsafe void Set(double x, double y, double z)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			Internal_Set(ref this, x, y, z);
		}
	}

	public unsafe readonly double GetMax()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetMax(this);
		}
	}

	public unsafe readonly double GetAbsMax()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetAbsMax(this);
		}
	}

	public unsafe readonly double GetMin()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetMin(this);
		}
	}

	public unsafe readonly double GetAbsMin()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetAbsMin(this);
		}
	}

	public unsafe readonly FVectorDouble ComponentMin(in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_ComponentMin(this, in b);
			}
		}
	}

	public unsafe readonly FVectorDouble ComponentMax(in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_ComponentMax(this, in b);
			}
		}
	}

	public unsafe readonly FVectorDouble GetAbs()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetAbs(this);
		}
	}

	public unsafe readonly double Size()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_Size(this);
		}
	}

	public unsafe readonly double SizeSquared()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_SizeSquared(this);
		}
	}

	public unsafe readonly double Size2D()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_Size2D(this);
		}
	}

	public unsafe readonly double SizeSquared2D()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_SizeSquared2D(this);
		}
	}

	public unsafe readonly bool IsNearlyZero(double tolerance = 9.999999747378752E-05)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_IsNearlyZero(this, tolerance);
		}
	}

	public unsafe readonly bool IsZero()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_IsZero(this);
		}
	}

	public unsafe readonly bool IsUnit()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_IsUnit(this);
		}
	}

	public unsafe readonly bool IsNormalized()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_IsNormalized(this);
		}
	}

	public unsafe void Normalize(double tolerance = 9.99999993922529E-09)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			Internal_Normalize(ref this, tolerance);
		}
	}

	public unsafe readonly FVectorDouble GetUnsafeNormal()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetUnsafeNormal(this);
		}
	}

	public unsafe readonly FVectorDouble GetSafeNormal(double tolerance = 9.99999993922529E-09)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetSafeNormal(this, tolerance);
		}
	}

	public unsafe readonly FVectorDouble GetSafeNormal2D(double tolerance = 9.99999993922529E-09)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetSafeNormal2D(this, tolerance);
		}
	}

	public unsafe readonly void ToDirectionAndLength(out FVectorDouble outDirection, out double outLength)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &outDirection)
			{
				fixed (double* ptr3 = &outLength)
				{
					Internal_ToDirectionAndLength(this, out outDirection, out outLength);
				}
			}
		}
	}

	public unsafe readonly FVectorDouble GetSignVector()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetSignVector(this);
		}
	}

	public unsafe readonly FVectorDouble Projection()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_Projection(this);
		}
	}

	public unsafe readonly FVectorDouble GetUnsafeNormal2D()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetUnsafeNormal2D(this);
		}
	}

	public unsafe readonly FVectorDouble GridSnap(double gridSz)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GridSnap(this, gridSz);
		}
	}

	public unsafe readonly FVectorDouble BoundToCube(double radius)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_BoundToCube(this, radius);
		}
	}

	public unsafe readonly FVectorDouble BoundToBox(in FVectorDouble min, in FVectorDouble max)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &min)
			{
				fixed (FVectorDouble* ptr3 = &max)
				{
					return Internal_BoundToBox(this, in min, in max);
				}
			}
		}
	}

	public unsafe readonly FVectorDouble GetClampedToSize(double min, double max)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetClampedToSize(this, min, max);
		}
	}

	public unsafe readonly FVectorDouble GetClampedToSize2D(double min, double max)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetClampedToSize2D(this, min, max);
		}
	}

	public unsafe readonly FVectorDouble GetClampedToMaxSize(double maxSize)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetClampedToMaxSize(this, maxSize);
		}
	}

	public unsafe readonly FVectorDouble GetClampedToMaxSize2D(double maxSize)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_GetClampedToMaxSize2D(this, maxSize);
		}
	}

	public unsafe void AddBounded(in FVectorDouble v, double radius = 32767.0)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &v)
			{
				Internal_AddBounded(ref this, in v, radius);
			}
		}
	}

	public unsafe readonly FVectorDouble Reciprocal()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_Reciprocal(this);
		}
	}

	public unsafe readonly bool IsUniform(double tolerance = 9.999999747378752E-05)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_IsUniform(this, tolerance);
		}
	}

	public unsafe readonly FVectorDouble MirrorByVector(in FVectorDouble mirrorNormal)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &mirrorNormal)
			{
				return Internal_MirrorByVector(this, in mirrorNormal);
			}
		}
	}

	public unsafe readonly FVectorDouble MirrorByPlane(in FPlane plane)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FPlane* ptr2 = &plane)
			{
				return Internal_MirrorByPlane(this, in plane);
			}
		}
	}

	public unsafe readonly FVectorDouble RotateAngleAxis(double angleDeg, in FVectorDouble axis)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &axis)
			{
				return Internal_RotateAngleAxis(this, angleDeg, in axis);
			}
		}
	}

	public unsafe readonly double CosineAngle2D(in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_CosineAngle2D(this, in b);
			}
		}
	}

	public unsafe readonly FVectorDouble ProjectOnTo(in FVectorDouble b)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &b)
			{
				return Internal_ProjectOnTo(this, in b);
			}
		}
	}

	public unsafe readonly FVectorDouble ProjectOnToNormal(in FVectorDouble normal)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &normal)
			{
				return Internal_ProjectOnToNormal(this, in normal);
			}
		}
	}

	public unsafe readonly FRotator ToOrientationRotator()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_ToOrientationRotator(this);
		}
	}

	public unsafe readonly FQuat ToOrientationQuat()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_ToOrientationQuat(this);
		}
	}

	public unsafe readonly FVector ToLocalVector(in FIntVector offset)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FIntVector* ptr2 = &offset)
			{
				return Internal_ToLocalVector(this, in offset);
			}
		}
	}

	public unsafe readonly FRotator Rotation()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_Rotation(this);
		}
	}

	public unsafe readonly void FindBestAxisVectors(out FVectorDouble outAxis1, out FVectorDouble outAxis2)
	{
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &outAxis1)
			{
				fixed (FVectorDouble* ptr3 = &outAxis2)
				{
					Internal_FindBestAxisVectors(this, out outAxis1, out outAxis2);
				}
			}
		}
	}

	public unsafe void UnwindEuler()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			Internal_UnwindEuler(ref this);
		}
	}

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public unsafe readonly FVector2D UnitCartesianToSpherical()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_UnitCartesianToSpherical(this);
		}
	}

	public unsafe readonly double HeadingAngle()
	{
		fixed (FVectorDouble* ptr = &this)
		{
			return Internal_HeadingAngle(this);
		}
	}

	public unsafe void InitFromString(string? str)
	{
		if (str == null || str.Length == 0)
		{
			X = (Y = (Z = 0.0));
			return;
		}
		fixed (FVectorDouble* ptr = &this)
		{
			fixed (char* ptr2 = str)
			{
				Internal_InitFromString(ref this, new FCSharpStringView(ptr2, str.Length));
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.VectorDouble", ref _ScriptStructPtr);
	}
}
