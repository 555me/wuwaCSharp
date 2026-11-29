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
[UnrealObjectPath("/Script/CoreUObject.Quat")]
public struct FQuat : IEquatable<FQuat>, IEqualityOperators<FQuat, FQuat, bool>, IQuat, IUnrealScriptStruct
{
	public static readonly FQuat Identity = new FQuat(0f, 0f, 0f, 1f);

	[FieldOffset(0)]
	public float X;

	[FieldOffset(4)]
	public float Y;

	[FieldOffset(8)]
	public float Z;

	[FieldOffset(12)]
	public float W;

	public const string __ObjectPath = "/Script/CoreUObject.Quat";

	private static nint _ScriptStructPtr;

	double IQuat.X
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

	double IQuat.Y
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

	double IQuat.Z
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

	double IQuat.W
	{
		get
		{
			return W;
		}
		set
		{
			W = (float)value;
		}
	}

	[Conditional("ENABLE_NAN_DIAGNOSTIC")]
	public void DiagnosticCheckNaN()
	{
		if (!SharpherealAssert.Ensure(!ContainsNaN(), "FQuat contains NaN: {0}", this))
		{
			this = Identity;
		}
	}

	public FQuat()
	{
		X = 0f;
		Y = 0f;
		Z = 0f;
		W = 0f;
	}

	public static bool operator ==(FQuat a, FQuat b)
	{
		if (a.X == b.X && a.Y == b.Y && a.Z == b.Z)
		{
			return a.W == b.W;
		}
		return false;
	}

	public static bool operator !=(FQuat a, FQuat b)
	{
		if (a.X == b.X && a.Y == b.Y && a.Z == b.Z)
		{
			return a.W != b.W;
		}
		return true;
	}

	public readonly bool Equals(FQuat other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FQuat fQuat)
		{
			return this == fQuat;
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

	public readonly FQuat Inverse()
	{
		return new FQuat(0f - X, 0f - Y, 0f - Z, W);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Ctor_XYZW(float x, float y, float z, float w);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Ctor_FRotator(in FRotator rotator);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Ctor_FMatrix(in FMatrix matrix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Ctor_FVector_float(in FVector axis, float angleRad);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_MakeFromEuler(in FVector euler);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_FindBetween(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_FindBetweenNormals(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_FindBetweenVectors(in FVector a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Add(in FQuat a, in FQuat b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Sub(in FQuat a, in FQuat b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Mul(in FQuat a, in FQuat b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_MulFloat(in FQuat a, float scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_MulFVector(in FQuat a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_MulFVectorDouble(in FQuat a, in FVectorDouble v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_MulFMatrix(in FQuat a, in FMatrix m);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_DivFloat(in FQuat a, float scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Or(in FQuat a, in FQuat b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FQuat a, in FQuat b, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Identical(in FQuat a, in FQuat b, uint portFlags);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsIdentity(in FQuat a, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Euler(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Normalize(ref FQuat a, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_GetNormalized(in FQuat a, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsNormalized(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Size(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_SizeSquared(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetAngle(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_ToAxisAndAngle(in FQuat a, out FVector axis, out float angle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_ToSwingTwist(in FQuat a, in FVector inTwistAxis, out FQuat outSwing, out FQuat outTwist);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetTwistAngle(in FQuat a, in FVector twistAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_RotateVector(in FQuat a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_RotateVectorDouble(in FQuat a, in FVectorDouble v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_UnrotateVector(in FQuat a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_UnrotateVectorDouble(in FQuat a, in FVectorDouble v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Log(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Exp(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_EnforceShortestArcWith(ref FQuat a, in FQuat b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetAxisX(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetAxisY(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetAxisZ(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetForwardVector(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetRightVector(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetUpVector(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Vector(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_Rotator(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetRotationAxis(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_AngularDistance(in FQuat a, in FQuat b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FQuat a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Error(in FQuat a, in FQuat b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_ErrorAutoNormalize(in FQuat a, in FQuat b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_FastLerp(in FQuat a, in FQuat b, float alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_FastBilerp(in FQuat p00, in FQuat p10, in FQuat p01, in FQuat p11, float fracX, float fracY);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Slerp(in FQuat a, in FQuat b, float slerp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Slerp_NotNormalized(in FQuat a, in FQuat b, float slerp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_SlerpFullPath_NotNormalized(in FQuat a, in FQuat b, float alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_SlerpFullPath(in FQuat a, in FQuat b, float alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Squad(in FQuat quat1, in FQuat tang1, in FQuat quat2, in FQuat tang2, float alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_SquadFullPath(in FQuat quat1, in FQuat tang1, in FQuat quat2, in FQuat tang2, float alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_CalcTangents(in FQuat prevP, in FQuat p, in FQuat nextP, float tension, out FQuat outTan);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_InitFromString(ref FQuat a, in FCSharpStringView str);

	public FQuat(float x, float y, float z, float w)
	{
		X = x;
		Y = y;
		Z = z;
		W = w;
	}

	public FQuat(in FRotator rotator)
	{
		this = rotator.Quaternion();
	}

	public unsafe FQuat(in FMatrix matrix)
	{
		fixed (FMatrix* ptr = &matrix)
		{
			fixed (FQuat* ptr2 = &this)
			{
				this = Internal_Ctor_FMatrix(in matrix);
			}
		}
	}

	public unsafe FQuat(in FVector axis, float angleRad)
	{
		fixed (FVector* ptr = &axis)
		{
			fixed (FQuat* ptr2 = &this)
			{
				this = Internal_Ctor_FVector_float(in axis, angleRad);
			}
		}
	}

	public unsafe static FQuat MakeFromEuler(in FVector euler)
	{
		fixed (FVector* ptr = &euler)
		{
			return Internal_MakeFromEuler(in euler);
		}
	}

	public unsafe static FQuat FindBetween(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_FindBetween(in a, in b);
			}
		}
	}

	public unsafe static FQuat FindBetweenNormals(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_FindBetweenNormals(in a, in b);
			}
		}
	}

	public unsafe static FQuat FindBetweenVectors(in FVector a, in FVector b)
	{
		fixed (FVector* ptr = &a)
		{
			fixed (FVector* ptr2 = &b)
			{
				return Internal_FindBetweenVectors(in a, in b);
			}
		}
	}

	public unsafe static FQuat operator +(in FQuat a, in FQuat b)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FQuat* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FQuat operator -(in FQuat a, in FQuat b)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FQuat* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FQuat operator *(in FQuat a, in FQuat b)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FQuat* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FQuat operator *(in FQuat a, float scale)
	{
		fixed (FQuat* ptr = &a)
		{
			return Internal_MulFloat(in a, scale);
		}
	}

	public unsafe static FVector operator *(in FQuat a, in FVector v)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_MulFVector(in a, in v);
			}
		}
	}

	public unsafe static FVectorDouble operator *(in FQuat a, in FVectorDouble v)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FVectorDouble* ptr2 = &v)
			{
				return Internal_MulFVectorDouble(in a, in v);
			}
		}
	}

	public unsafe static FMatrix operator *(in FQuat a, in FMatrix m)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FMatrix* ptr2 = &m)
			{
				return Internal_MulFMatrix(in a, in m);
			}
		}
	}

	public unsafe static FQuat operator /(in FQuat a, float scale)
	{
		fixed (FQuat* ptr = &a)
		{
			return Internal_DivFloat(in a, scale);
		}
	}

	public unsafe static float operator |(in FQuat a, in FQuat b)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FQuat* ptr2 = &b)
			{
				return Internal_Or(in a, in b);
			}
		}
	}

	public unsafe readonly bool Equals(in FQuat other, float tolerance = 0.0001f)
	{
		fixed (FQuat* ptr = &this)
		{
			fixed (FQuat* ptr2 = &other)
			{
				return Internal_Equals(this, in other, tolerance);
			}
		}
	}

	public unsafe readonly bool Identical(in FQuat other, uint portFlags = 0u)
	{
		fixed (FQuat* ptr = &this)
		{
			fixed (FQuat* ptr2 = &other)
			{
				return Internal_Identical(this, in other, portFlags);
			}
		}
	}

	public unsafe readonly bool IsIdentity(float tolerance = 1E-08f)
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_IsIdentity(this, tolerance);
		}
	}

	public unsafe readonly FVector Euler()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_Euler(this);
		}
	}

	public unsafe void Normalize(float tolerance = 1E-08f)
	{
		fixed (FQuat* ptr = &this)
		{
			Internal_Normalize(ref this, tolerance);
		}
	}

	public unsafe readonly FQuat GetNormalized(float tolerance = 1E-08f)
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_GetNormalized(this, tolerance);
		}
	}

	public unsafe readonly bool IsNormalized()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_IsNormalized(this);
		}
	}

	public unsafe readonly float Size()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_Size(this);
		}
	}

	public unsafe readonly float SizeSquared()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_SizeSquared(this);
		}
	}

	public unsafe readonly float GetAngle()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_GetAngle(this);
		}
	}

	public unsafe readonly void ToAxisAndAngle(out FVector axis, out float angle)
	{
		fixed (FQuat* ptr = &this)
		{
			fixed (FVector* ptr2 = &axis)
			{
				fixed (float* ptr3 = &angle)
				{
					Internal_ToAxisAndAngle(this, out axis, out angle);
				}
			}
		}
	}

	public unsafe readonly void ToSwingTwist(in FVector inTwistAxis, out FQuat outSwing, out FQuat outTwist)
	{
		fixed (FQuat* ptr = &this)
		{
			fixed (FVector* ptr2 = &inTwistAxis)
			{
				fixed (FQuat* ptr3 = &outSwing)
				{
					fixed (FQuat* ptr4 = &outTwist)
					{
						Internal_ToSwingTwist(this, in inTwistAxis, out outSwing, out outTwist);
					}
				}
			}
		}
	}

	public unsafe readonly float GetTwistAngle(in FVector twistAxis)
	{
		fixed (FQuat* ptr = &this)
		{
			fixed (FVector* ptr2 = &twistAxis)
			{
				return Internal_GetTwistAngle(this, in twistAxis);
			}
		}
	}

	public unsafe readonly FVector RotateVector(in FVector v)
	{
		fixed (FQuat* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_RotateVector(this, in v);
			}
		}
	}

	public unsafe readonly FVectorDouble RotateVectorDouble(in FVectorDouble v)
	{
		fixed (FQuat* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &v)
			{
				return Internal_RotateVectorDouble(this, in v);
			}
		}
	}

	public unsafe readonly FVector UnrotateVector(in FVector v)
	{
		fixed (FQuat* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_UnrotateVector(this, in v);
			}
		}
	}

	public unsafe readonly FVectorDouble UnrotateVectorDouble(in FVectorDouble v)
	{
		fixed (FQuat* ptr = &this)
		{
			fixed (FVectorDouble* ptr2 = &v)
			{
				return Internal_UnrotateVectorDouble(this, in v);
			}
		}
	}

	public unsafe readonly FQuat Log()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_Log(this);
		}
	}

	public unsafe readonly FQuat Exp()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_Exp(this);
		}
	}

	public unsafe void EnforceShortestArcWith(in FQuat b)
	{
		fixed (FQuat* ptr = &this)
		{
			fixed (FQuat* ptr2 = &b)
			{
				Internal_EnforceShortestArcWith(ref this, in b);
			}
		}
	}

	public unsafe readonly FVector GetAxisX()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_GetAxisX(this);
		}
	}

	public unsafe readonly FVector GetAxisY()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_GetAxisY(this);
		}
	}

	public unsafe readonly FVector GetAxisZ()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_GetAxisZ(this);
		}
	}

	public unsafe readonly FVector GetForwardVector()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_GetForwardVector(this);
		}
	}

	public unsafe readonly FVector GetRightVector()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_GetRightVector(this);
		}
	}

	public unsafe readonly FVector GetUpVector()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_GetUpVector(this);
		}
	}

	public unsafe readonly FVector Vector()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_Vector(this);
		}
	}

	public unsafe readonly FRotator Rotator()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_Rotator(this);
		}
	}

	public unsafe readonly FVector GetRotationAxis()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_GetRotationAxis(this);
		}
	}

	public unsafe readonly float AngularDistance(in FQuat other)
	{
		fixed (FQuat* ptr = &this)
		{
			fixed (FQuat* ptr2 = &other)
			{
				return Internal_AngularDistance(this, in other);
			}
		}
	}

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FQuat* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public unsafe static float Error(in FQuat a, in FQuat b)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FQuat* ptr2 = &b)
			{
				return Internal_Error(in a, in b);
			}
		}
	}

	public unsafe static float ErrorAutoNormalize(in FQuat a, in FQuat b)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FQuat* ptr2 = &b)
			{
				return Internal_ErrorAutoNormalize(in a, in b);
			}
		}
	}

	public unsafe static FQuat FastLerp(in FQuat a, in FQuat b, float alpha)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FQuat* ptr2 = &b)
			{
				return Internal_FastLerp(in a, in b, alpha);
			}
		}
	}

	public unsafe static FQuat FastBilerp(in FQuat p00, in FQuat p10, in FQuat p01, in FQuat p11, float fracX, float fracY)
	{
		fixed (FQuat* ptr = &p00)
		{
			fixed (FQuat* ptr2 = &p10)
			{
				fixed (FQuat* ptr3 = &p01)
				{
					fixed (FQuat* ptr4 = &p11)
					{
						return Internal_FastBilerp(in p00, in p10, in p01, in p11, fracX, fracY);
					}
				}
			}
		}
	}

	public unsafe static FQuat Slerp(in FQuat a, in FQuat b, float slerp)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FQuat* ptr2 = &b)
			{
				return Internal_Slerp(in a, in b, slerp);
			}
		}
	}

	public unsafe static FQuat Slerp_NotNormalized(in FQuat a, in FQuat b, float slerp)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FQuat* ptr2 = &b)
			{
				return Internal_Slerp_NotNormalized(in a, in b, slerp);
			}
		}
	}

	public unsafe static FQuat SlerpFullPath_NotNormalized(in FQuat a, in FQuat b, float alpha)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FQuat* ptr2 = &b)
			{
				return Internal_SlerpFullPath_NotNormalized(in a, in b, alpha);
			}
		}
	}

	public unsafe static FQuat SlerpFullPath(in FQuat a, in FQuat b, float alpha)
	{
		fixed (FQuat* ptr = &a)
		{
			fixed (FQuat* ptr2 = &b)
			{
				return Internal_SlerpFullPath(in a, in b, alpha);
			}
		}
	}

	public unsafe static FQuat Squad(in FQuat quat1, in FQuat tang1, in FQuat quat2, in FQuat tang2, float alpha)
	{
		fixed (FQuat* ptr = &quat1)
		{
			fixed (FQuat* ptr2 = &tang1)
			{
				fixed (FQuat* ptr3 = &quat2)
				{
					fixed (FQuat* ptr4 = &tang2)
					{
						return Internal_Squad(in quat1, in tang1, in quat2, in tang2, alpha);
					}
				}
			}
		}
	}

	public unsafe static FQuat SquadFullPath(in FQuat quat1, in FQuat tang1, in FQuat quat2, in FQuat tang2, float alpha)
	{
		fixed (FQuat* ptr = &quat1)
		{
			fixed (FQuat* ptr2 = &tang1)
			{
				fixed (FQuat* ptr3 = &quat2)
				{
					fixed (FQuat* ptr4 = &tang2)
					{
						return Internal_SquadFullPath(in quat1, in tang1, in quat2, in tang2, alpha);
					}
				}
			}
		}
	}

	public unsafe static void CalcTangents(in FQuat prevP, in FQuat p, in FQuat nextP, float tension, out FQuat outTan)
	{
		fixed (FQuat* ptr = &prevP)
		{
			fixed (FQuat* ptr2 = &p)
			{
				fixed (FQuat* ptr3 = &nextP)
				{
					fixed (FQuat* ptr4 = &outTan)
					{
						Internal_CalcTangents(in prevP, in p, in nextP, tension, out outTan);
					}
				}
			}
		}
	}

	public unsafe bool InitFromString(string? str)
	{
		if (str == null || str.Length == 0)
		{
			X = (Y = (Z = 0f));
			W = 1f;
			return false;
		}
		fixed (FQuat* ptr = &this)
		{
			fixed (char* ptr2 = str)
			{
				return Internal_InitFromString(ref this, new FCSharpStringView(ptr2, str.Length));
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Quat", ref _ScriptStructPtr);
	}
}
