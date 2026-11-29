using System;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 16, Size = 64)]
[HasGetTypeHash]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(64, 16, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 64)]
[UnrealObjectPath("/Script/CoreUObject.Matrix")]
public struct FMatrix : IEquatable<FMatrix>, IEqualityOperators<FMatrix, FMatrix, bool>, IUnrealScriptStruct
{
	[FieldOffset(0)]
	public FVector4 Row0;

	[FieldOffset(16)]
	public FVector4 Row1;

	[FieldOffset(32)]
	public FVector4 Row2;

	[FieldOffset(48)]
	public FVector4 Row3;

	public static readonly FMatrix Identity = new FMatrix(1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 0f, 1f);

	public const string __ObjectPath = "/Script/CoreUObject.Matrix";

	private static nint _ScriptStructPtr;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public readonly ref FMatrixView View => ref Unsafe.As<FMatrix, FMatrixView>(ref Unsafe.AsRef<FMatrix>(this));

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	public ref FMatrixView RwView => ref Unsafe.As<FMatrix, FMatrixView>(ref Unsafe.AsRef<FMatrix>(this));

	public unsafe float this[int row, int column]
	{
		readonly get
		{
			return View.Arr[row * 4 + column];
		}
		set
		{
			RwView.Arr[row * 4 + column] = value;
		}
	}

	public FMatrix(in FPlane x, in FPlane y, in FPlane z, in FPlane w)
	{
		Row0 = new FVector4(x.X, x.Y, x.Z, x.W);
		Row1 = new FVector4(y.X, y.Y, y.Z, y.W);
		Row2 = new FVector4(z.X, z.Y, z.Z, z.W);
		Row3 = new FVector4(w.X, w.Y, w.Z, w.W);
	}

	public FMatrix(in FVector x, in FVector y, in FVector z, in FVector w)
	{
		Row0 = new FVector4(in x, 0f);
		Row1 = new FVector4(in y, 0f);
		Row2 = new FVector4(in z, 0f);
		Row3 = new FVector4(in w);
	}

	public unsafe FMatrix(float m00, float m01, float m02, float m03, float m10, float m11, float m12, float m13, float m20, float m21, float m22, float m23, float m30, float m31, float m32, float m33)
	{
		Row0 = default;
		Row1 = default;
		Row2 = default;
		Row3 = default;
		ref FMatrixView reference = ref Unsafe.As<FMatrix, FMatrixView>(ref this);
		reference.Arr[0] = m00;
		reference.Arr[1] = m01;
		reference.Arr[2] = m02;
		reference.Arr[3] = m03;
		reference.Arr[4] = m10;
		reference.Arr[5] = m11;
		reference.Arr[6] = m12;
		reference.Arr[7] = m13;
		reference.Arr[8] = m20;
		reference.Arr[9] = m21;
		reference.Arr[10] = m22;
		reference.Arr[11] = m23;
		reference.Arr[12] = m30;
		reference.Arr[13] = m31;
		reference.Arr[14] = m32;
		reference.Arr[15] = m33;
	}

	public unsafe readonly ReadOnlySpan<float> AsReadOnlySpan()
	{
		fixed (float* arr = View.Arr)
		{
			return new Span<float>(arr, 16);
		}
	}

	public unsafe Span<float> AsSpan()
	{
		fixed (float* arr = RwView.Arr)
		{
			return new Span<float>(arr, 16);
		}
	}

	public void SetIdentity()
	{
		this = Identity;
	}

	public readonly bool Equals(FMatrix other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FMatrix fMatrix)
		{
			return this == fMatrix;
		}
		return false;
	}

	public unsafe override readonly string ToString()
	{
		ref FMatrixView view = ref View;
		return $"[{view.Arr[0]}, {view.Arr[1]}, {view.Arr[2]}, {view.Arr[3]}]\r\n[{view.Arr[4]}, {view.Arr[5]}, {view.Arr[6]}, {view.Arr[7]}]\r\n[{view.Arr[8]}, {view.Arr[9]}, {view.Arr[10]}, {view.Arr[11]}]\r\n[{view.Arr[12]}, {view.Arr[13]}, {view.Arr[14]}, {view.Arr[15]}]";
	}

	public unsafe override readonly int GetHashCode()
	{
		int num = 17;
		ref FMatrixView view = ref View;
		for (int i = 0; i < 16; i++)
		{
			num = num * 31 + view.Arr[i].GetHashCode();
		}
		return num;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Eq(in FMatrix a, in FMatrix b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FMatrix a, in FMatrix b, float tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_Add(in FMatrix a, in FMatrix b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_Mul(in FMatrix a, in FMatrix b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_MulFloat(in FMatrix a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_TransformFVector4(in FMatrix a, in FVector4 b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_TransformPosition(in FMatrix a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_InverseTransformPosition(in FMatrix a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_TransformVector(in FMatrix a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_InverseTransformVector(in FMatrix a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_GetTransposed(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_Determinant(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_RotDeterminant(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_InverseFast(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_Inverse(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_TransposeAdjoint(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_RemoveScaling(ref FMatrix a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_GetMatrixWithoutScale(in FMatrix a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetScaleVector(in FMatrix a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_ExtractScaling(ref FMatrix a, float b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_RemoveTranslation(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_ConcatTranslation(in FMatrix a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetMaximumAxisScale(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_ScaleTranslation(ref FMatrix a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetOrigin(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetScaledAxis(in FMatrix a, EAxis b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_GetScaledAxes(in FMatrix a, out FVector b, out FVector c, out FVector d);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetUnitAxis(in FMatrix a, EAxis b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_GetUnitAxes(in FMatrix a, out FVector b, out FVector c, out FVector d);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetAxis(ref FMatrix a, int b, in FVector c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetOrigin(ref FMatrix a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void Internal_SetAxes(ref FMatrix a, FVector* b, FVector* c, FVector* d, FVector* e);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetColumn(in FMatrix a, int b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetColumn(ref FMatrix a, int b, in FVector c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_Rotator(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_ToQuat(in FMatrix a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_GetFrustumNearPlane(in FMatrix a, out FPlane b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_GetFrustumFarPlane(in FMatrix a, out FPlane b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_GetFrustumLeftPlane(in FMatrix a, out FPlane b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_GetFrustumRightPlane(in FMatrix a, out FPlane b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_GetFrustumTopPlane(in FMatrix a, out FPlane b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_GetFrustumBottomPlane(in FMatrix a, out FPlane b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Mirror(ref FMatrix a, EAxis b, EAxis c);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern void Internal_To3x4MatrixTranspose(in FMatrix a, float* @out);

	public static bool operator ==(FMatrix a, FMatrix b)
	{
		return Internal_Eq(in a, in b);
	}

	public static bool operator !=(FMatrix a, FMatrix b)
	{
		return !Internal_Eq(in a, in b);
	}

	public unsafe bool Equals(in FMatrix b, float tolerance = 0.0001f)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FMatrix* ptr2 = &b)
			{
				return Internal_Equals(this, in b, tolerance);
			}
		}
	}

	public unsafe static FMatrix operator +(in FMatrix a, in FMatrix b)
	{
		fixed (FMatrix* ptr = &a)
		{
			fixed (FMatrix* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FMatrix operator *(in FMatrix a, in FMatrix b)
	{
		fixed (FMatrix* ptr = &a)
		{
			fixed (FMatrix* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FMatrix operator *(in FMatrix m, float scale)
	{
		fixed (FMatrix* ptr = &m)
		{
			return Internal_MulFloat(in m, scale);
		}
	}

	public unsafe readonly FVector4 TransformFVector4(in FVector4 v)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FVector4* ptr2 = &v)
			{
				return Internal_TransformFVector4(this, in v);
			}
		}
	}

	public unsafe readonly FVector4 TransformPosition(in FVector v)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_TransformPosition(this, in v);
			}
		}
	}

	public unsafe readonly FVector InverseTransformPosition(in FVector v)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_InverseTransformPosition(this, in v);
			}
		}
	}

	public unsafe readonly FVector4 TransformVector(in FVector v)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_TransformVector(this, in v);
			}
		}
	}

	public unsafe readonly FVector InverseTransformVector(in FVector v)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FVector* ptr2 = &v)
			{
				return Internal_InverseTransformVector(this, in v);
			}
		}
	}

	public unsafe readonly FMatrix GetTransposed()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_GetTransposed(this);
		}
	}

	public unsafe readonly float Determinant()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_Determinant(this);
		}
	}

	public unsafe readonly float RotDeterminant()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_RotDeterminant(this);
		}
	}

	public unsafe readonly FMatrix InverseFast()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_InverseFast(this);
		}
	}

	public unsafe readonly FMatrix Inverse()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_Inverse(this);
		}
	}

	public unsafe readonly FMatrix TransposeAdjoint()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_TransposeAdjoint(this);
		}
	}

	public unsafe void RemoveScaling(float tolerance = 1E-08f)
	{
		fixed (FMatrix* ptr = &this)
		{
			Internal_RemoveScaling(ref this, tolerance);
		}
	}

	public unsafe readonly FMatrix GetMatrixWithoutScale(float tolerance = 1E-08f)
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_GetMatrixWithoutScale(this, tolerance);
		}
	}

	public unsafe readonly FVector GetScaleVector(float tolerance = 1E-08f)
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_GetScaleVector(this, tolerance);
		}
	}

	public unsafe FVector ExtractScaling(float tolerance = 1E-08f)
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_ExtractScaling(ref this, tolerance);
		}
	}

	public unsafe readonly FMatrix RemoveTranslation()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_RemoveTranslation(this);
		}
	}

	public unsafe readonly FMatrix ConcatTranslation(in FVector translation)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FVector* ptr2 = &translation)
			{
				return Internal_ConcatTranslation(this, in translation);
			}
		}
	}

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public unsafe readonly float GetMaximumAxisScale()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_GetMaximumAxisScale(this);
		}
	}

	public unsafe void ScaleTranslation(in FVector scale)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FVector* ptr2 = &scale)
			{
				Internal_ScaleTranslation(ref this, in scale);
			}
		}
	}

	public unsafe readonly FVector GetOrigin()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_GetOrigin(this);
		}
	}

	public unsafe readonly FVector GetScaledAxis(EAxis axis)
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_GetScaledAxis(this, axis);
		}
	}

	public unsafe readonly void GetScaledAxes(out FVector x, out FVector y, out FVector z)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FVector* ptr2 = &x)
			{
				fixed (FVector* ptr3 = &y)
				{
					fixed (FVector* ptr4 = &z)
					{
						Internal_GetScaledAxes(this, out x, out y, out z);
					}
				}
			}
		}
	}

	public unsafe readonly FVector GetUnitAxis(EAxis axis)
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_GetUnitAxis(this, axis);
		}
	}

	public unsafe readonly void GetUnitAxes(out FVector x, out FVector y, out FVector z)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FVector* ptr2 = &x)
			{
				fixed (FVector* ptr3 = &y)
				{
					fixed (FVector* ptr4 = &z)
					{
						Internal_GetUnitAxes(this, out x, out y, out z);
					}
				}
			}
		}
	}

	public unsafe void SetAxis(int i, in FVector axis)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FVector* ptr2 = &axis)
			{
				Internal_SetAxis(ref this, i, in axis);
			}
		}
	}

	public unsafe void SetOrigin(in FVector origin)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FVector* ptr2 = &origin)
			{
				Internal_SetOrigin(ref this, in origin);
			}
		}
	}

	public unsafe void SetAxes(FVector? x = null, FVector? y = null, FVector? z = null, FVector? w = null)
	{
		fixed (FMatrix* ptr = &this)
		{
			Internal_SetAxes(ref this, (FVector*)(x.HasValue ? Unsafe.AsPointer(ref Unsafe.AsRef(in Nullable.GetValueRefOrDefaultRef(in x))) : null), (FVector*)(y.HasValue ? Unsafe.AsPointer(ref Unsafe.AsRef(in Nullable.GetValueRefOrDefaultRef(in y))) : null), (FVector*)(z.HasValue ? Unsafe.AsPointer(ref Unsafe.AsRef(in Nullable.GetValueRefOrDefaultRef(in z))) : null), (FVector*)(w.HasValue ? Unsafe.AsPointer(ref Unsafe.AsRef(in Nullable.GetValueRefOrDefaultRef(in w))) : null));
		}
	}

	public unsafe readonly FVector GetColumn(int i)
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_GetColumn(this, i);
		}
	}

	public unsafe void SetColumn(int i, in FVector value)
	{
		fixed (FMatrix* ptr = &this)
		{
			Internal_SetColumn(ref this, i, in value);
		}
	}

	public unsafe readonly FRotator Rotator()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_Rotator(this);
		}
	}

	public unsafe readonly FQuat ToQuat()
	{
		fixed (FMatrix* ptr = &this)
		{
			return Internal_ToQuat(this);
		}
	}

	public unsafe readonly bool GetFrustumNearPlane(out FPlane plane)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FPlane* ptr2 = &plane)
			{
				return Internal_GetFrustumNearPlane(this, out plane);
			}
		}
	}

	public unsafe readonly bool GetFrustumFarPlane(out FPlane plane)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FPlane* ptr2 = &plane)
			{
				return Internal_GetFrustumFarPlane(this, out plane);
			}
		}
	}

	public unsafe readonly bool GetFrustumLeftPlane(out FPlane plane)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FPlane* ptr2 = &plane)
			{
				return Internal_GetFrustumLeftPlane(this, out plane);
			}
		}
	}

	public unsafe readonly bool GetFrustumRightPlane(out FPlane plane)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FPlane* ptr2 = &plane)
			{
				return Internal_GetFrustumRightPlane(this, out plane);
			}
		}
	}

	public unsafe readonly bool GetFrustumTopPlane(out FPlane plane)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FPlane* ptr2 = &plane)
			{
				return Internal_GetFrustumTopPlane(this, out plane);
			}
		}
	}

	public unsafe readonly bool GetFrustumBottomPlane(out FPlane plane)
	{
		fixed (FMatrix* ptr = &this)
		{
			fixed (FPlane* ptr2 = &plane)
			{
				return Internal_GetFrustumBottomPlane(this, out plane);
			}
		}
	}

	public unsafe void Mirror(EAxis mirrorAxis, EAxis flipAxis)
	{
		fixed (FMatrix* ptr = &this)
		{
			Internal_Mirror(ref this, mirrorAxis, flipAxis);
		}
	}

	public unsafe readonly void To3x4MatrixTranspose(Span<float> result)
	{
		if (result.Length < 12)
		{
			throw new IndexOutOfRangeException();
		}
		fixed (FMatrix* ptr = &this)
		{
			fixed (float* ptr2 = result)
			{
				Internal_To3x4MatrixTranspose(this, ptr2);
			}
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Matrix", ref _ScriptStructPtr);
	}
}
