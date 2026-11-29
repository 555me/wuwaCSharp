#define SHARPHEREAL_ASSERT_ENABLED
using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 4, Size = 12)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(12, 4, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 12)]
[UnrealObjectPath("/Script/CoreUObject.Vector")]
public struct FVector : IEquatable<FVector>, IEqualityOperators<FVector, FVector, bool>, IVector, IVector2D, IUnrealScriptStruct
{
	public static readonly FVector ZeroVector = new FVector(0f, 0f, 0f);

	public static readonly FVector OneVector = new FVector(1f, 1f, 1f);

	public static readonly FVector UpVector = new FVector(0f, 0f, 1f);

	public static readonly FVector DownVector = new FVector(0f, 0f, -1f);

	public static readonly FVector ForwardVector = new FVector(1f, 0f, 0f);

	public static readonly FVector BackwardVector = new FVector(-1f, 0f, 0f);

	public static readonly FVector RightVector = new FVector(0f, 1f, 0f);

	public static readonly FVector LeftVector = new FVector(0f, -1f, 0f);

	public static readonly FVector XAxisVector = new FVector(1f, 0f, 0f);

	public static readonly FVector YAxisVector = new FVector(0f, 1f, 0f);

	public static readonly FVector ZAxisVector = new FVector(0f, 0f, 1f);

	[FieldOffset(0)]
	public float X;

	[FieldOffset(4)]
	public float Y;

	[FieldOffset(8)]
	public float Z;

	public const string __ObjectPath = "/Script/CoreUObject.Vector";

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
		if (!SharpherealAssert.Ensure(!ContainsNaN(), "FVector contains NaN: {0}", this))
		{
			this = ZeroVector;
		}
	}

	public FVector()
	{
		X = 0f;
		Y = 0f;
		Z = 0f;
	}

	public FVector(float inF)
		: this(inF, inF, inF)
	{
	}

	public FVector(float inX, float inY)
		: this(inX, inY, 0f)
	{
	}

	public FVector(in FVector2D v, float inZ = 0f)
		: this(v.X, v.Y, inZ)
	{
	}

	public FVector(in FVector4 v)
		: this(v.X, v.Y, v.Z)
	{
	}

	public FVector(in FLinearColor v)
		: this(v.R, v.G, v.B)
	{
	}

	public FVector(in FIntVector v)
		: this(v.X, v.Y, v.Z)
	{
	}

	public FVector(in FIntPoint v)
		: this(v.X, v.Y, 0f)
	{
	}

	public unsafe Span<float> AsSpan()
	{
		return new Span<float>(Unsafe.AsPointer(ref this), sizeof(FVector) / 4);
	}

	public static implicit operator FVector(in FVector4 a)
	{
		return new FVector(a.X, a.Y, a.Z);
	}

	public static implicit operator FVector(in FVector2D a)
	{
		return new FVector(a.X, a.Y, 0f);
	}

	public static implicit operator FVector(in FPlane a)
	{
		return new FVector(a.X, a.Y, a.Z);
	}

	public static FVector operator *(float scale, in FVector v)
	{
		return v * scale;
	}

	public static FVector operator -(in FVector v)
	{
		return new FVector(0f - v.X, 0f - v.Y, 0f - v.Z);
	}

	public static bool operator ==(FVector a, FVector b)
	{
		if (a.X == b.X && a.Y == b.Y)
		{
			return a.Z == b.Z;
		}
		return false;
	}

	public static bool operator !=(FVector a, FVector b)
	{
		if (a.X == b.X && a.Y == b.Y)
		{
			return a.Z != b.Z;
		}
		return true;
	}

	public readonly bool Equals(FVector other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FVector fVector)
		{
			return this == fVector;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(X, Y, Z);
	}

	public readonly float Component(int index)
	{
		return this[index];
	}

	public override readonly string ToString()
	{
		return $"X={X} Y={Y} Z={Z}";
	}

	public readonly FText ToText()
	{
		return new FText(ToString());
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Ctor(float x, float y, float z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Add(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_AddFloat(in FVector a, float bias);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Sub(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_SubFloat(in FVector a, float bias);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Mul(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_MulFloat(in FVector a, float scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Div(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_DivFloat(in FVector a, float scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Or(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Xor(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Min(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Max(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Min3(in FVector a, in FVector b, in FVector c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Max3(in FVector a, in FVector b, in FVector c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_DotProduct(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_CrossProduct(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_CreateOrthonormalBasis(ref FVector a, ref FVector b, ref FVector c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_PointsAreSame(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_PointsAreNear(in FVector a, in FVector b, float dist);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_PointPlaneDist(in FVector point, in FVector planeBase, in FVector planeNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_PointPlaneProject_Plane(in FVector point, in FPlane plane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_PointPlaneProject_abc(in FVector point, in FVector a, in FVector b, in FVector c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_PointPlaneProject_base_normal(in FVector point, in FVector planeBase, in FVector planeNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_VectorPlaneProject(in FVector v, in FVector planeNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Dist(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Distance(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_DistXY(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Dist2D(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_DistSquared(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_DistSquaredXY(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_DistSquared2D(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_BoxPushOut(in FVector normal, in FVector size);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Parallel(in FVector normal1, in FVector normal2, float parallelCosineThreshold = 0.999845f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Coincident(in FVector normal1, in FVector normal2, float parallelCosineThreshold = 0.999845f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Orthogonal(in FVector normal1, in FVector normal2, float parallelCosineThreshold = 0.999845f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Coplanar(in FVector base1, in FVector normal1, in FVector base2, in FVector normal2, float parallelCosineThreshold = 0.999845f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Triple(in FVector x, in FVector y, in FVector z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern float Internal_EvaluateBezier(FVector* controlPoints, int controlPointsCount, nint outPoints);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_RadiansToDegrees(in FVector radVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_DegreesToRadians(in FVector degVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_ComputeSquaredDistanceFromBoxToPoint(in FVector mins, in FVector maxs, in FVector point);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_ClampVector(in FVector v, in FVector min, in FVector max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FVector a, in FVector b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_AllComponentsEqual(in FVector a, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetComponentForAxis(in FVector a, EAxis axis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetComponentForAxis(ref FVector a, EAxis axis, float component);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Set(ref FVector a, float x, float y, float z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetMax(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetAbsMax(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetMin(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetAbsMin(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_ComponentMin(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_ComponentMax(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetAbs(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Size(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_SizeSquared(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Size2D(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_SizeSquared2D(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsNearlyZero(in FVector a, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsZero(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsUnit(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsNormalized(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Normalize(ref FVector a, float tolerance = 1E-08f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetUnsafeNormal(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetSafeNormal(in FVector a, float tolerance = 1E-08f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetSafeNormal2D(in FVector a, float tolerance = 1E-08f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_ToDirectionAndLength(in FVector a, out FVector outDirection, out float outLength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetSignVector(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Projection(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetUnsafeNormal2D(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GridSnap(in FVector a, float gridSz);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_BoundToCube(in FVector a, float radius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_BoundToBox(in FVector a, in FVector min, in FVector max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetClampedToSize(in FVector a, float min, float max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetClampedToSize2D(in FVector a, float min, float max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetClampedToMaxSize(in FVector a, float maxSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetClampedToMaxSize2D(in FVector a, float maxSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_AddBounded(ref FVector a, in FVector v, float radius = 32767f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Reciprocal(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsUniform(in FVector a, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_MirrorByVector(in FVector a, in FVector mirrorNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_MirrorByPlane(in FVector a, in FPlane plane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_RotateAngleAxis(in FVector a, float angleDeg, in FVector axis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_CosineAngle2D(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_ProjectOnTo(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_ProjectOnToNormal(in FVector a, in FVector normal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_ToOrientationRotator(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_ToOrientationQuat(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_Rotation(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_FindBestAxisVectors(in FVector a, out FVector outAxis1, out FVector outAxis2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_UnwindEuler(ref FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D Internal_UnitCartesianToSpherical(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_HeadingAngle(in FVector a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_InitFromString(ref FVector a, in FCSharpStringView str);

	public FVector(float inX, float inY, float inZ)
	{
		X = inX;
		Y = inY;
		Z = inZ;
	}

	public unsafe static FVector operator +(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FVector operator +(in FVector a, float bias)
	{
		fixed (FVector* ptr = &a)
		{
			return Internal_AddFloat(in a, bias);
		}
	}

	public unsafe static FVector operator -(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FVector operator -(in FVector a, float bias)
	{
		fixed (FVector* ptr = &a)
		{
			return Internal_SubFloat(in a, bias);
		}
	}

	public unsafe static FVector operator *(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FVector operator *(in FVector a, float scale)
	{
		fixed (FVector* ptr = &a)
		{
			return Internal_MulFloat(in a, scale);
		}
	}

	public unsafe static FVector operator /(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Div(in a, in b);
			}
		}
	}

	public unsafe static FVector operator /(in FVector a, float scale)
	{
		fixed (FVector* ptr = &a)
		{
			return Internal_DivFloat(in a, scale);
		}
	}

	public unsafe static float operator |(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Or(in a, in b);
			}
		}
	}

	public unsafe static FVector operator ^(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Xor(in a, in b);
			}
		}
	}

	public unsafe static FVector Min(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Min(in a, in b);
			}
		}
	}

	public unsafe static FVector Max(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Max(in a, in b);
			}
		}
	}

	public unsafe static FVector Min3(in FVector a, in FVector b, in FVector c)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				fixed (FVector* ptr3 = &c)
				{
					return Internal_Min3(in a, in b, in c);
				}
			}
		}
	}

	public unsafe static FVector Max3(in FVector a, in FVector b, in FVector c)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				fixed (FVector* ptr3 = &c)
				{
					return Internal_Max3(in a, in b, in c);
				}
			}
		}
	}

	public unsafe static float DotProduct(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_DotProduct(in a, in b);
			}
		}
	}

	public unsafe static FVector CrossProduct(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_CrossProduct(in a, in b);
			}
		}
	}

	public unsafe static void CreateOrthonormalBasis(ref FVector a, ref FVector b, ref FVector c)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				fixed (FVector* ptr3 = &c)
				{
					Internal_CreateOrthonormalBasis(ref a, ref b, ref c);
				}
			}
		}
	}

	public unsafe static bool PointsAreSame(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_PointsAreSame(in a, in b);
			}
		}
	}

	public unsafe static bool PointsAreNear(in FVector a, in FVector b, float dist)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_PointsAreNear(in a, in b, dist);
			}
		}
	}

	public unsafe static float PointPlaneDist(in FVector point, in FVector planeBase, in FVector planeNormal)
	{
		fixed (FVector* ptr = &point)
		{
			fixed (FVector* ptr2 = &planeBase)
			{
				fixed (FVector* ptr3 = &planeNormal)
				{
					return Internal_PointPlaneDist(in point, in planeBase, in planeNormal);
				}
			}
		}
	}

	public unsafe static FVector PointPlaneProject(in FVector point, in FPlane plane)
	{
		fixed (FVector* ptr = &point)
		{
			fixed (FPlane* ptr2 = &plane)
			{
				return Internal_PointPlaneProject_Plane(in point, in plane);
			}
		}
	}

	public unsafe static FVector PointPlaneProject(in FVector point, in FVector a, in FVector b, in FVector c)
	{
		fixed (FVector* ptr = &point)
		{
			fixed (FVector* ptr2 = &a)
			{
				fixed (FVector* ptr3 = &b)
				{
					fixed (FVector* ptr4 = &c)
					{
						return Internal_PointPlaneProject_abc(in point, in a, in b, in c);
					}
				}
			}
		}
	}

	public unsafe static FVector PointPlaneProject(in FVector point, in FVector planeBase, in FVector planeNormal)
	{
		fixed (FVector* ptr = &point)
		{
			fixed (FVector* ptr2 = &planeBase)
			{
				fixed (FVector* ptr3 = &planeNormal)
				{
					return Internal_PointPlaneProject_base_normal(in point, in planeBase, in planeNormal);
				}
			}
		}
	}

	public unsafe static FVector VectorPlaneProject(in FVector v, in FVector planeNormal)
	{
		fixed (FVector* ptr = &v)
		{
			fixed (FVector* ptr2 = &planeNormal)
			{
				return Internal_VectorPlaneProject(in v, in planeNormal);
			}
		}
	}

	public unsafe static float Dist(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Dist(in a, in b);
			}
		}
	}

	public unsafe static float Distance(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Distance(in a, in b);
			}
		}
	}

	public unsafe static float DistXY(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_DistXY(in a, in b);
			}
		}
	}

	public unsafe static float Dist2D(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Dist2D(in a, in b);
			}
		}
	}

	public unsafe static float DistSquared(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_DistSquared(in a, in b);
			}
		}
	}

	public unsafe static float DistSquaredXY(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_DistSquaredXY(in a, in b);
			}
		}
	}

	public unsafe static float DistSquared2D(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_DistSquared2D(in a, in b);
			}
		}
	}

	public unsafe static float BoxPushOut(in FVector normal, in FVector size)
	{
		fixed (FVector* ptr = &normal)
		{
			fixed (FVector* ptr2 = &size)
			{
				return Internal_BoxPushOut(in normal, in size);
			}
		}
	}

	public unsafe static bool Parallel(in FVector normal1, in FVector normal2, float parallelCosineThreshold = 0.999845f)
	{
		fixed (FVector* ptr = &normal1)
		{
			fixed (FVector* ptr2 = &normal2)
			{
				return Internal_Parallel(in normal1, in normal2, parallelCosineThreshold);
			}
		}
	}

	public unsafe static bool Coincident(in FVector normal1, in FVector normal2, float parallelCosineThreshold = 0.999845f)
	{
		fixed (FVector* ptr = &normal1)
		{
			fixed (FVector* ptr2 = &normal2)
			{
				return Internal_Coincident(in normal1, in normal2, parallelCosineThreshold);
			}
		}
	}

	public unsafe static bool Orthogonal(in FVector normal1, in FVector normal2, float parallelCosineThreshold = 0.999845f)
	{
		fixed (FVector* ptr = &normal1)
		{
			fixed (FVector* ptr2 = &normal2)
			{
				return Internal_Orthogonal(in normal1, in normal2, parallelCosineThreshold);
			}
		}
	}

	public unsafe static bool Coplanar(in FVector base1, in FVector normal1, in FVector base2, in FVector normal2, float parallelCosineThreshold = 0.999845f)
	{
		fixed (FVector* ptr = &base1)
		{
			fixed (FVector* ptr2 = &normal1)
			{
				fixed (FVector* ptr3 = &base2)
				{
					fixed (FVector* ptr4 = &normal2)
					{
						return Internal_Coplanar(in base1, in normal1, in base2, in normal2, parallelCosineThreshold);
					}
				}
			}
		}
	}

	public unsafe static float Triple(in FVector x, in FVector y, in FVector z)
	{
		fixed (FVector* ptr = &x)
		{
			fixed (FVector* ptr2 = &y)
			{
				fixed (FVector* ptr3 = &z)
				{
					return Internal_Triple(in x, in y, in z);
				}
			}
		}
	}

	public unsafe static float EvaluateBezier(Span<FVector> controlPoints, out TArray<FVector> outPoints)
	{
		SharpherealAssert.Assert(controlPoints.Length >= 2, "EvaluateBezier");
		outPoints = new TArray<FVector>();
		fixed (FVector* controlPoints2 = controlPoints)
		{
			return Internal_EvaluateBezier(controlPoints2, controlPoints.Length, outPoints._NativePtr);
		}
	}

	public unsafe static FVector RadiansToDegrees(in FVector radVector)
	{
		fixed (FVector* ptr = &radVector)
		{
			return Internal_RadiansToDegrees(in radVector);
		}
	}

	public unsafe static FVector DegreesToRadians(in FVector degVector)
	{
		fixed (FVector* ptr = &degVector)
		{
			return Internal_DegreesToRadians(in degVector);
		}
	}

	public unsafe static float ComputeSquaredDistanceFromBoxToPoint(in FVector mins, in FVector maxs, in FVector point)
	{
		fixed (FVector* ptr = &mins)
		{
			fixed (FVector* ptr2 = &maxs)
			{
				fixed (FVector* ptr3 = &point)
				{
					return Internal_ComputeSquaredDistanceFromBoxToPoint(in mins, in maxs, in point);
				}
			}
		}
	}

	public unsafe static FVector ClampVector(in FVector v, in FVector min, in FVector max)
	{
		fixed (FVector* ptr = &v)
		{
			fixed (FVector* ptr2 = &min)
			{
				fixed (FVector* ptr3 = &max)
				{
					return Internal_ClampVector(in v, in min, in max);
				}
			}
		}
	}

	public unsafe readonly bool Equals(in FVector b, float tolerance = 0.0001f)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_Equals(this, in b, tolerance);
			}
		}
	}

	public unsafe readonly bool AllComponentsEqual(float tolerance = 0.0001f)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_AllComponentsEqual(this, tolerance);
		}
	}

	public unsafe readonly float GetComponentForAxis(EAxis axis)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetComponentForAxis(this, axis);
		}
	}

	public unsafe void SetComponentForAxis(EAxis axis, float component)
	{
		fixed (FVector* ptr = &this)
		{
			Internal_SetComponentForAxis(ref this, axis, component);
		}
	}

	public unsafe void Set(float x, float y, float z)
	{
		fixed (FVector* ptr = &this)
		{
			Internal_Set(ref this, x, y, z);
		}
	}

	public unsafe readonly float GetMax()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetMax(this);
		}
	}

	public unsafe readonly float GetAbsMax()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetAbsMax(this);
		}
	}

	public unsafe readonly float GetMin()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetMin(this);
		}
	}

	public unsafe readonly float GetAbsMin()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetAbsMin(this);
		}
	}

	public unsafe readonly FVector ComponentMin(in FVector b)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_ComponentMin(this, in b);
			}
		}
	}

	public unsafe readonly FVector ComponentMax(in FVector b)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_ComponentMax(this, in b);
			}
		}
	}

	public unsafe readonly FVector GetAbs()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetAbs(this);
		}
	}

	public unsafe readonly float Size()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_Size(this);
		}
	}

	public unsafe readonly float SizeSquared()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_SizeSquared(this);
		}
	}

	public unsafe readonly float Size2D()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_Size2D(this);
		}
	}

	public unsafe readonly float SizeSquared2D()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_SizeSquared2D(this);
		}
	}

	public unsafe readonly bool IsNearlyZero(float tolerance = 0.0001f)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_IsNearlyZero(this, tolerance);
		}
	}

	public unsafe readonly bool IsZero()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_IsZero(this);
		}
	}

	public unsafe readonly bool IsUnit()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_IsUnit(this);
		}
	}

	public unsafe readonly bool IsNormalized()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_IsNormalized(this);
		}
	}

	public unsafe void Normalize(float tolerance = 1E-08f)
	{
		fixed (FVector* ptr = &this)
		{
			Internal_Normalize(ref this, tolerance);
		}
	}

	public unsafe readonly FVector GetUnsafeNormal()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetUnsafeNormal(this);
		}
	}

	public unsafe readonly FVector GetSafeNormal(float tolerance = 1E-08f)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetSafeNormal(this, tolerance);
		}
	}

	public unsafe readonly FVector GetSafeNormal2D(float tolerance = 1E-08f)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetSafeNormal2D(this, tolerance);
		}
	}

	public unsafe readonly void ToDirectionAndLength(out FVector outDirection, out float outLength)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &outDirection)
			{
				fixed (float* ptr3 = &outLength)
				{
					Internal_ToDirectionAndLength(this, out outDirection, out outLength);
				}
			}
		}
	}

	public unsafe readonly FVector GetSignVector()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetSignVector(this);
		}
	}

	public unsafe readonly FVector Projection()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_Projection(this);
		}
	}

	public unsafe readonly FVector GetUnsafeNormal2D()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetUnsafeNormal2D(this);
		}
	}

	public unsafe readonly FVector GridSnap(float gridSz)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GridSnap(this, gridSz);
		}
	}

	public unsafe readonly FVector BoundToCube(float radius)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_BoundToCube(this, radius);
		}
	}

	public unsafe readonly FVector BoundToBox(in FVector min, in FVector max)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &min)
			{
				fixed (FVector* ptr3 = &max)
				{
					return Internal_BoundToBox(this, in min, in max);
				}
			}
		}
	}

	public unsafe readonly FVector GetClampedToSize(float min, float max)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetClampedToSize(this, min, max);
		}
	}

	public unsafe readonly FVector GetClampedToSize2D(float min, float max)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetClampedToSize2D(this, min, max);
		}
	}

	public unsafe readonly FVector GetClampedToMaxSize(float maxSize)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetClampedToMaxSize(this, maxSize);
		}
	}

	public unsafe readonly FVector GetClampedToMaxSize2D(float maxSize)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_GetClampedToMaxSize2D(this, maxSize);
		}
	}

	public unsafe void AddBounded(in FVector v, float radius = 32767f)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				Internal_AddBounded(ref this, in v, radius);
			}
		}
	}

	public unsafe readonly FVector Reciprocal()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_Reciprocal(this);
		}
	}

	public unsafe readonly bool IsUniform(float tolerance = 0.0001f)
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_IsUniform(this, tolerance);
		}
	}

	public unsafe readonly FVector MirrorByVector(in FVector mirrorNormal)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &mirrorNormal)
			{
				return Internal_MirrorByVector(this, in mirrorNormal);
			}
		}
	}

	public unsafe readonly FVector MirrorByPlane(in FPlane plane)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FPlane* ptr2 = &plane)
			{
				return Internal_MirrorByPlane(this, in plane);
			}
		}
	}

	public unsafe readonly FVector RotateAngleAxis(float angleDeg, in FVector axis)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &axis)
			{
				return Internal_RotateAngleAxis(this, angleDeg, in axis);
			}
		}
	}

	public unsafe readonly float CosineAngle2D(in FVector b)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_CosineAngle2D(this, in b);
			}
		}
	}

	public unsafe readonly FVector ProjectOnTo(in FVector b)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_ProjectOnTo(this, in b);
			}
		}
	}

	public unsafe readonly FVector ProjectOnToNormal(in FVector normal)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &normal)
			{
				return Internal_ProjectOnToNormal(this, in normal);
			}
		}
	}

	public unsafe readonly FRotator ToOrientationRotator()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_ToOrientationRotator(this);
		}
	}

	public unsafe readonly FQuat ToOrientationQuat()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_ToOrientationQuat(this);
		}
	}

	public unsafe readonly FRotator Rotation()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_Rotation(this);
		}
	}

	public unsafe readonly void FindBestAxisVectors(out FVector outAxis1, out FVector outAxis2)
	{
		fixed (FVector* ptr = &this)
		{
			fixed (FVector* ptr2 = &outAxis1)
			{
				fixed (FVector* ptr3 = &outAxis2)
				{
					Internal_FindBestAxisVectors(this, out outAxis1, out outAxis2);
				}
			}
		}
	}

	public unsafe void UnwindEuler()
	{
		fixed (FVector* ptr = &this)
		{
			Internal_UnwindEuler(ref this);
		}
	}

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public unsafe readonly FVector2D UnitCartesianToSpherical()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_UnitCartesianToSpherical(this);
		}
	}

	public unsafe readonly float HeadingAngle()
	{
		fixed (FVector* ptr = &this)
		{
			return Internal_HeadingAngle(this);
		}
	}

	public unsafe void InitFromString(string? str)
	{
		if (str == null || str.Length == 0)
		{
			X = (Y = (Z = 0f));
			return;
		}
		fixed (FVector* ptr = &this)
		{
			fixed (char* ptr2 = str)
			{
				Internal_InitFromString(ref this, new FCSharpStringView(ptr2, str.Length));
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Vector", ref _ScriptStructPtr);
	}
}
