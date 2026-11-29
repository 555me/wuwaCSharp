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
[UnrealObjectPath("/Script/CoreUObject.Rotator")]
public struct FRotator : IEquatable<FRotator>, IEqualityOperators<FRotator, FRotator, bool>, IRotator, IUnrealScriptStruct
{
	public static readonly FRotator ZeroRotator = new FRotator(0f, 0f, 0f);

	[FieldOffset(0)]
	public float Pitch;

	[FieldOffset(4)]
	public float Yaw;

	[FieldOffset(8)]
	public float Roll;

	public const string __ObjectPath = "/Script/CoreUObject.Rotator";

	private static nint _ScriptStructPtr;

	float IRotator.Pitch
	{
		get
		{
			return Pitch;
		}
		set
		{
			Pitch = value;
		}
	}

	float IRotator.Yaw
	{
		get
		{
			return Yaw;
		}
		set
		{
			Yaw = value;
		}
	}

	float IRotator.Roll
	{
		get
		{
			return Roll;
		}
		set
		{
			Roll = value;
		}
	}

	[Conditional("ENABLE_NAN_DIAGNOSTIC")]
	public void DiagnosticCheckNaN()
	{
		if (!SharpherealAssert.Ensure(!ContainsNaN(), "FRotator contains NaN: {0}", this))
		{
			this = ZeroRotator;
		}
	}

	public FRotator()
	{
		Pitch = 0f;
		Yaw = 0f;
		Roll = 0f;
	}

	public FRotator(float value)
	{
		Pitch = value;
		Yaw = value;
		Roll = value;
	}

	public FRotator(float inPitch, float inYaw, float inRoll)
	{
		Pitch = inPitch;
		Yaw = inYaw;
		Roll = inRoll;
	}

	public FRotator(FQuat quat)
	{
		this = quat.Rotator();
	}

	public static bool operator ==(FRotator a, FRotator b)
	{
		if (a.Pitch == b.Pitch && a.Yaw == b.Yaw)
		{
			return a.Roll == b.Roll;
		}
		return false;
	}

	public static bool operator !=(FRotator a, FRotator b)
	{
		if (a.Pitch == b.Pitch && a.Yaw == b.Yaw)
		{
			return a.Roll != b.Roll;
		}
		return true;
	}

	public readonly bool Equals(FRotator other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FRotator fRotator)
		{
			return this == fRotator;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(Pitch, Yaw, Roll);
	}

	public override readonly string ToString()
	{
		return $"P={Pitch} Y={Yaw} R={Roll}";
	}

	public static FRotator operator *(float scale, in FRotator r)
	{
		return r * scale;
	}

	public readonly FVectorDouble VectorDouble()
	{
		return Vector();
	}

	public readonly FVectorDouble RotateVectorDouble(in FVectorDouble vector)
	{
		return RotateVector((FVector)vector);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Internal_ClampAxis(float angle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Internal_NormalizeAxis(float angle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte Internal_CompressAxisToByte(float angle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Internal_DecompressAxisFromByte(byte compressed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern ushort Internal_CompressAxisToShort(float angle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Internal_DecompressAxisFromShort(ushort compressed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator Internal_MakeFromEuler(in FVector euler);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_Add(in FRotator a, in FRotator b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_Sub(in FRotator a, in FRotator b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_Mul(in FRotator a, float scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FRotator a, in FRotator other, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsNearlyZero(in FRotator a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsZero(in FRotator a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Add_float_float_float(ref FRotator a, float pitch, float yaw, float roll);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_GetInverse(in FRotator a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_GridSnap(in FRotator a, in FRotator grid);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Vector(in FRotator a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_Quaternion(in FRotator a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_Euler(in FRotator a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_RotateVector(in FRotator a, in FVector vector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_UnrotateVector(in FRotator a, in FVector vector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_Clamp(in FRotator a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_GetNormalized(in FRotator a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_GetDenormalized(in FRotator a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Normalize(ref FRotator a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetComponentForAxis(in FRotator a, EAxis axis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetComponentForAxis(ref FRotator a, EAxis axis, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_GetWindingAndRemainder(in FRotator a, out FRotator winding, out FRotator remainder);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetManhattanDistance(in FRotator a, in FRotator other);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_GetEquivalentRotator(in FRotator a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetClosestToMe(in FRotator a, ref FRotator other);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FRotator a);

	public static float ClampAxis(float angle)
	{
		return Internal_ClampAxis(angle);
	}

	public static float NormalizeAxis(float angle)
	{
		return Internal_NormalizeAxis(angle);
	}

	public static byte CompressAxisToByte(float angle)
	{
		return Internal_CompressAxisToByte(angle);
	}

	public static float DecompressAxisFromByte(byte compressed)
	{
		return Internal_DecompressAxisFromByte(compressed);
	}

	public static ushort CompressAxisToShort(float angle)
	{
		return Internal_CompressAxisToShort(angle);
	}

	public static float DecompressAxisFromShort(ushort compressed)
	{
		return Internal_DecompressAxisFromShort(compressed);
	}

	public unsafe static FRotator MakeFromEuler(in FVector euler)
	{
		fixed (FVector* ptr = &euler)
		{
			return Internal_MakeFromEuler(in euler);
		}
	}

	public unsafe static FRotator operator +(in FRotator a, in FRotator b)
	{
		fixed (FRotator* ptr = &a)
		{
			fixed (FRotator* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FRotator operator -(in FRotator a, in FRotator b)
	{
		fixed (FRotator* ptr = &a)
		{
			fixed (FRotator* ptr2 = &b)
			{
				return Internal_Sub(in a, in b);
			}
		}
	}

	public unsafe static FRotator operator *(in FRotator a, float scale)
	{
		fixed (FRotator* ptr = &a)
		{
			return Internal_Mul(in a, scale);
		}
	}

	public unsafe readonly bool Equals(in FRotator other, float tolerance = 0.0001f)
	{
		fixed (FRotator* ptr = &other)
		{
			fixed (FRotator* ptr2 = &this)
			{
				return Internal_Equals(this, in other, tolerance);
			}
		}
	}

	public unsafe readonly bool IsNearlyZero()
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_IsNearlyZero(this);
		}
	}

	public unsafe readonly bool IsZero()
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_IsZero(this);
		}
	}

	public unsafe FRotator Add(float pitch, float yaw, float roll)
	{
		fixed (FRotator* ptr = &this)
		{
			Internal_Add_float_float_float(ref this, pitch, yaw, roll);
		}
		return this;
	}

	public unsafe readonly FRotator GetInverse()
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_GetInverse(this);
		}
	}

	public unsafe readonly FRotator GridSnap(in FRotator grid)
	{
		fixed (FRotator* ptr = &this)
		{
			fixed (FRotator* ptr2 = &grid)
			{
				return Internal_GridSnap(this, in grid);
			}
		}
	}

	public unsafe readonly FVector Vector()
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_Vector(this);
		}
	}

	public unsafe readonly FQuat Quaternion()
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_Quaternion(this);
		}
	}

	public unsafe readonly FVector Euler()
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_Euler(this);
		}
	}

	public unsafe readonly FVector RotateVector(in FVector vector)
	{
		fixed (FRotator* ptr = &this)
		{
			fixed (FVector* ptr2 = &vector)
			{
				return Internal_RotateVector(this, in vector);
			}
		}
	}

	public unsafe readonly FVector UnrotateVector(in FVector vector)
	{
		fixed (FRotator* ptr = &this)
		{
			fixed (FVector* ptr2 = &vector)
			{
				return Internal_UnrotateVector(this, in vector);
			}
		}
	}

	public unsafe readonly FRotator Clamp()
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_Clamp(this);
		}
	}

	public unsafe readonly FRotator GetNormalized()
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_GetNormalized(this);
		}
	}

	public unsafe readonly FRotator GetDenormalized()
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_GetDenormalized(this);
		}
	}

	public unsafe void Normalize()
	{
		fixed (FRotator* ptr = &this)
		{
			Internal_Normalize(ref this);
		}
	}

	public unsafe readonly float GetComponentForAxis(EAxis axis)
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_GetComponentForAxis(this, axis);
		}
	}

	public unsafe void SetComponentForAxis(EAxis axis, float value)
	{
		fixed (FRotator* ptr = &this)
		{
			Internal_SetComponentForAxis(ref this, axis, value);
		}
	}

	public unsafe readonly void GetWindingAndRemainder(out FRotator winding, out FRotator remainder)
	{
		fixed (FRotator* ptr = &this)
		{
			fixed (FRotator* ptr2 = &winding)
			{
				fixed (FRotator* ptr3 = &remainder)
				{
					Internal_GetWindingAndRemainder(this, out winding, out remainder);
				}
			}
		}
	}

	public unsafe readonly float GetManhattanDistance(in FRotator other)
	{
		fixed (FRotator* ptr = &this)
		{
			fixed (FRotator* ptr2 = &other)
			{
				return Internal_GetManhattanDistance(this, in other);
			}
		}
	}

	public unsafe readonly FRotator GetEquivalentRotator()
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_GetEquivalentRotator(this);
		}
	}

	public unsafe readonly void SetClosestToMe(ref FRotator other)
	{
		fixed (FRotator* ptr = &this)
		{
			fixed (FRotator* ptr2 = &other)
			{
				Internal_SetClosestToMe(this, ref other);
			}
		}
	}

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FRotator* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Rotator", ref _ScriptStructPtr);
	}
}
