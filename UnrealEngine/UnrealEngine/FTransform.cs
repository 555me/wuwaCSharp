using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 16, Size = 48)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(48, 16, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 48)]
[UnrealObjectPath("/Script/CoreUObject.Transform")]
public struct FTransform : IEquatable<FTransform>, IEqualityOperators<FTransform, FTransform, bool>, ITransform, IUnrealScriptStruct
{
	public static readonly FTransform Identity = new FTransform();

	[FieldOffset(0)]
	public FQuat Rotation;

	[FieldOffset(16)]
	public FVector Translation;

	[FieldOffset(28)]
	public float _Unused0;

	[FieldOffset(32)]
	public FVector Scale3D;

	[FieldOffset(44)]
	public float _Unused1;

	public const string __ObjectPath = "/Script/CoreUObject.Transform";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FTransform a, FTransform b)
	{
		if (a.Rotation == b.Rotation && a.Translation == b.Translation)
		{
			return a.Scale3D == b.Scale3D;
		}
		return false;
	}

	public static bool operator !=(FTransform a, FTransform b)
	{
		if (!(a.Rotation != b.Rotation) && !(a.Translation != b.Translation))
		{
			return a.Scale3D != b.Scale3D;
		}
		return true;
	}

	public readonly bool Equals(FTransform other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FTransform fTransform)
		{
			return this == fTransform;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(Rotation, Translation, Scale3D);
	}

	public override readonly string ToString()
	{
		FRotator fRotator = new FRotator(Rotation);
		return $"{Translation.X},{Translation.Y},{Translation.Z}|{fRotator.Pitch},{fRotator.Yaw},{fRotator.Roll}|{Scale3D.X},{Scale3D.Y},{Scale3D.Z}";
	}

	public FTransform()
	{
		Rotation = default;
		Translation = default;
		_Unused0 = 0f;
		_Unused1 = 0f;
		Rotation.W = 1f;
		Scale3D.X = 1f;
		Scale3D.Y = 1f;
		Scale3D.Z = 1f;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Ctor_FVector(in FVector inTranslation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Ctor_FQuat(in FQuat inRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Ctor_FRotator(in FRotator inRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Ctor_FQuat_FVector(in FQuat inRotation, in FVector inTranslation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Ctor_FQuat_FVector_FVector(in FQuat inRotation, in FVector inTranslation, in FVector inScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Ctor_FRotator_FVector(in FRotator inRotation, in FVector inTranslation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Ctor_FRotator_FVector_FVector(in FRotator inRotation, in FVector inTranslation, in FVector inScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Ctor_FMatrix(in FMatrix inMatrix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Ctor_FVector_FVector_FVector_FVector(in FVector x, in FVector y, in FVector z, in FVector inTranslation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_AnyHasNegativeScale(in FVector inScale3D, in FVector inOtherScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Multiply(out FTransform outTransform, in FTransform a, in FTransform b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_BlendFromIdentityAndAccumulate(ref FTransform finalAtom, ref FTransform sourceAtom, float blendWeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_AreRotationsEqual(in FTransform a, in FTransform b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_AreTranslationsEqual(in FTransform a, in FTransform b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_AreScale3DsEqual(in FTransform a, in FTransform b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetSafeScaleReciprocal(in FVector scale, float tolerance = 1E-08f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Add(in FTransform a, in FTransform b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Mul(in FTransform a, in FTransform b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_MulFloat(in FTransform a, float f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_MulFQuat(in FTransform a, in FQuat q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FTransform a, in FTransform b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Identical(in FTransform a, in FTransform b, uint portFlags = 0u);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_EqualsNoScale(in FTransform a, in FTransform b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_ScaleTranslation_FVector(ref FTransform a, in FVector inScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_ScaleTranslation_float(ref FTransform a, float inScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_RemoveScaling(ref FTransform a, float tolerance = 1E-08f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetMaximumAxisScale(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetMinimumAxisScale(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_GetRelativeTransform(in FTransform a, in FTransform b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_GetRelativeTransformReverse(in FTransform a, in FTransform b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetToRelativeTransform(ref FTransform a, in FTransform parentTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_TransformFVector4(in FTransform a, in FVector4 v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 Internal_TransformFVector4NoScale(in FTransform a, in FVector4 v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_TransformPosition(in FTransform a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_TransformPositionNoScale(in FTransform a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_InverseTransformPosition(in FTransform a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_InverseTransformPositionNoScale(in FTransform a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_TransformVector(in FTransform a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_TransformVectorNoScale(in FTransform a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_InverseTransformVector(in FTransform a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_InverseTransformVectorNoScale(in FTransform a, in FVector v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_TransformRotation(in FTransform a, in FQuat q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_InverseTransformRotation(in FTransform a, in FQuat q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_GetScaled_Float(in FTransform a, float scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_GetScaled_FVector(in FTransform a, in FVector scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetScaledAxis(in FTransform a, EAxis axis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetUnitAxis(in FTransform a, EAxis axis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Mirror(ref FTransform a, EAxis mirrorAxis, EAxis flipAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetLocation(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetLocation(ref FTransform a, in FVector origin);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_Rotator(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float Internal_GetDeterminant(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsNonUniformScale(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsValid(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetComponents(ref FTransform a, in FQuat inRotation, in FVector inTranslation, in FVector inScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetIdentity(ref FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_MultiplyScale3D(ref FTransform a, in FVector scale3DMultiplier);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetTranslation(ref FTransform a, in FVector newTranslation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_CopyTranslation(ref FTransform a, in FTransform b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_ConcatenateRotation(ref FTransform a, in FQuat deltaRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_AddToTranslation(ref FTransform a, in FVector deltaTranslation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_AddTranslations(in FTransform a, in FTransform b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_SubtractTranslations(in FTransform a, in FTransform b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetRotation(ref FTransform a, in FQuat newRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_CopyRotation(ref FTransform a, in FTransform b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetScale3D(ref FTransform a, in FVector newScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_CopyScale3D(ref FTransform a, in FTransform b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetTranslationAndScale3D(ref FTransform a, in FVector newTranslation, in FVector newScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Accumulate_FTransform(ref FTransform a, in FTransform sourceAtom);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Accumulate_FTransform_float(ref FTransform a, in FTransform atom, float blendWeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_AccumulateWithShortestRotation(ref FTransform a, in FTransform deltaAtom, float blendWeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_AccumulateWithAdditiveScale(ref FTransform a, in FTransform atom, float blendWeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_LerpTranslationScale3D(ref FTransform a, in FTransform sourceAtom1, in FTransform sourceAtom2, float alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_NormalizeRotation(ref FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsRotationNormalized(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_GetRotation(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetTranslation(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetScale3D(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_CopyRotationPart(ref FTransform a, in FTransform srcBa);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_CopyTranslationAndScale3D(ref FTransform a, in FTransform srcBa);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetFromMatrix(ref FTransform a, in FMatrix inMatrix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_ToMatrixWithScale(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_ToInverseMatrixWithScale(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_ToMatrixWithScaleAndShear(in FTransform a, in FVector inShear);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_ToInverseMatrixWithScaleAndShear(in FTransform a, in FVector inShear);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_Inverse(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_ToMatrixNoScale(in FTransform a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Blend(ref FTransform a, in FTransform atom1, in FTransform atom2, float alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_BlendWith(ref FTransform a, in FTransform otherAtom, float alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_RotationEquals(in FTransform a, in FTransform b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_TranslationEquals(in FTransform a, in FTransform b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Scale3DEquals(in FTransform a, in FTransform b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_InitFromString(ref FTransform a, in FCSharpStringView inSourceString);

	public unsafe FTransform(in FVector inTranslation)
	{
		fixed (FVector* ptr = &inTranslation)
		{
			fixed (FTransform* ptr2 = &this)
			{
				this = Internal_Ctor_FVector(in inTranslation);
			}
		}
	}

	public unsafe FTransform(in FQuat inRotation)
	{
		fixed (FQuat* ptr = &inRotation)
		{
			fixed (FTransform* ptr2 = &this)
			{
				this = Internal_Ctor_FQuat(in inRotation);
			}
		}
	}

	public unsafe FTransform(in FRotator inRotation)
	{
		fixed (FRotator* ptr = &inRotation)
		{
			fixed (FTransform* ptr2 = &this)
			{
				this = Internal_Ctor_FRotator(in inRotation);
			}
		}
	}

	public unsafe FTransform(in FQuat inRotation, in FVector inTranslation)
	{
		fixed (FQuat* ptr = &inRotation)
		{
			fixed (FVector* ptr2 = &inTranslation)
			{
				fixed (FTransform* ptr3 = &this)
				{
					this = Internal_Ctor_FQuat_FVector(in inRotation, in inTranslation);
				}
			}
		}
	}

	public unsafe FTransform(in FQuat inRotation, in FVector inTranslation, in FVector inScale3D)
	{
		fixed (FQuat* ptr = &inRotation)
		{
			fixed (FVector* ptr2 = &inTranslation)
			{
				fixed (FVector* ptr3 = &inScale3D)
				{
					fixed (FTransform* ptr4 = &this)
					{
						this = Internal_Ctor_FQuat_FVector_FVector(in inRotation, in inTranslation, in inScale3D);
					}
				}
			}
		}
	}

	public unsafe FTransform(in FRotator inRotation, in FVector inTranslation)
	{
		fixed (FRotator* ptr = &inRotation)
		{
			fixed (FVector* ptr2 = &inTranslation)
			{
				fixed (FTransform* ptr3 = &this)
				{
					this = Internal_Ctor_FRotator_FVector(in inRotation, in inTranslation);
				}
			}
		}
	}

	public unsafe FTransform(in FRotator inRotation, in FVector inTranslation, in FVector inScale3D)
	{
		fixed (FRotator* ptr = &inRotation)
		{
			fixed (FVector* ptr2 = &inTranslation)
			{
				fixed (FVector* ptr3 = &inScale3D)
				{
					fixed (FTransform* ptr4 = &this)
					{
						this = Internal_Ctor_FRotator_FVector_FVector(in inRotation, in inTranslation, in inScale3D);
					}
				}
			}
		}
	}

	public unsafe FTransform(in FMatrix inMatrix)
	{
		fixed (FMatrix* ptr = &inMatrix)
		{
			fixed (FTransform* ptr2 = &this)
			{
				this = Internal_Ctor_FMatrix(in inMatrix);
			}
		}
	}

	public unsafe FTransform(in FVector x, in FVector y, in FVector z, in FVector inTranslation)
	{
		fixed (FVector* ptr = &x)
		{
			fixed (FVector* ptr2 = &y)
			{
				fixed (FVector* ptr3 = &z)
				{
					fixed (FVector* ptr4 = &inTranslation)
					{
						fixed (FTransform* ptr5 = &this)
						{
							this = Internal_Ctor_FVector_FVector_FVector_FVector(in x, in y, in z, in inTranslation);
						}
					}
				}
			}
		}
	}

	public unsafe static bool AnyHasNegativeScale(in FVector inScale3D, in FVector inOtherScale3D)
	{
		fixed (FVector* ptr = &inScale3D)
		{
			fixed (FVector* ptr2 = &inOtherScale3D)
			{
				return Internal_AnyHasNegativeScale(in inScale3D, in inOtherScale3D);
			}
		}
	}

	public unsafe static void Multiply(out FTransform outTransform, in FTransform a, in FTransform b)
	{
		fixed (FTransform* ptr = &outTransform)
		{
			fixed (FTransform* ptr2 = &a)
			{
				fixed (FTransform* ptr3 = &b)
				{
					Internal_Multiply(out outTransform, in a, in b);
				}
			}
		}
	}

	public unsafe static void BlendFromIdentityAndAccumulate(ref FTransform finalAtom, ref FTransform sourceAtom, float blendWeight)
	{
		fixed (FTransform* ptr = &finalAtom)
		{
			fixed (FTransform* ptr2 = &sourceAtom)
			{
				Internal_BlendFromIdentityAndAccumulate(ref finalAtom, ref sourceAtom, blendWeight);
			}
		}
	}

	public unsafe static bool AreRotationsEqual(in FTransform a, in FTransform b, float tolerance = 0.0001f)
	{
		fixed (FTransform* ptr = &a)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_AreRotationsEqual(in a, in b, tolerance);
			}
		}
	}

	public unsafe static bool AreTranslationsEqual(in FTransform a, in FTransform b, float tolerance = 0.0001f)
	{
		fixed (FTransform* ptr = &a)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_AreTranslationsEqual(in a, in b, tolerance);
			}
		}
	}

	public unsafe static bool AreScale3DsEqual(in FTransform a, in FTransform b, float tolerance = 0.0001f)
	{
		fixed (FTransform* ptr = &a)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_AreScale3DsEqual(in a, in b, tolerance);
			}
		}
	}

	public unsafe static FVector GetSafeScaleReciprocal(in FVector scale, float tolerance = 1E-08f)
	{
		fixed (FVector* ptr = &scale)
		{
			return Internal_GetSafeScaleReciprocal(in scale, tolerance);
		}
	}

	public unsafe static FTransform operator +(in FTransform a, in FTransform b)
	{
		fixed (FTransform* ptr = &a)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_Add(in a, in b);
			}
		}
	}

	public unsafe static FTransform operator *(in FTransform a, in FTransform b)
	{
		fixed (FTransform* ptr = &a)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FTransform operator *(in FTransform a, float f)
	{
		fixed (FTransform* ptr = &a)
		{
			return Internal_MulFloat(in a, f);
		}
	}

	public unsafe static FTransform operator *(in FTransform a, in FQuat q)
	{
		fixed (FTransform* ptr = &a)
		{
			fixed (FQuat* ptr2 = &q)
			{
				return Internal_MulFQuat(in a, in q);
			}
		}
	}

	public unsafe readonly bool Equals(in FTransform b, float tolerance = 0.0001f)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_Equals(this, in b, tolerance);
			}
		}
	}

	public unsafe readonly bool Identical(in FTransform b, uint portFlags = 0u)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_Identical(this, in b, portFlags);
			}
		}
	}

	public unsafe readonly bool EqualsNoScale(in FTransform b, float tolerance = 0.0001f)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_EqualsNoScale(this, in b, tolerance);
			}
		}
	}

	public unsafe void ScaleTranslation(in FVector inScale3D)
	{
		fixed (FVector* ptr = &inScale3D)
		{
			fixed (FTransform* ptr2 = &this)
			{
				Internal_ScaleTranslation_FVector(ref this, in inScale3D);
			}
		}
	}

	public unsafe void ScaleTranslation(float inScale)
	{
		fixed (FTransform* ptr = &this)
		{
			Internal_ScaleTranslation_float(ref this, inScale);
		}
	}

	public unsafe void RemoveScaling(float tolerance = 1E-08f)
	{
		fixed (FTransform* ptr = &this)
		{
			Internal_RemoveScaling(ref this, tolerance);
		}
	}

	public unsafe readonly float GetMaximumAxisScale()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_GetMaximumAxisScale(this);
		}
	}

	public unsafe readonly float GetMinimumAxisScale()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_GetMinimumAxisScale(this);
		}
	}

	public unsafe readonly FTransform GetRelativeTransform(in FTransform b)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_GetRelativeTransform(this, in b);
			}
		}
	}

	public unsafe readonly FTransform GetRelativeTransformReverse(in FTransform b)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_GetRelativeTransformReverse(this, in b);
			}
		}
	}

	public unsafe void SetToRelativeTransform(in FTransform parentTransform)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &parentTransform)
			{
				Internal_SetToRelativeTransform(ref this, in parentTransform);
			}
		}
	}

	public unsafe readonly FVector4 TransformFVector4(in FVector4 v)
	{
		fixed (FVector4* ptr = &v)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_TransformFVector4(this, in v);
			}
		}
	}

	public unsafe readonly FVector4 TransformFVector4NoScale(in FVector4 v)
	{
		fixed (FVector4* ptr = &v)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_TransformFVector4NoScale(this, in v);
			}
		}
	}

	public unsafe readonly FVector TransformPosition(in FVector v)
	{
		fixed (FVector* ptr = &v)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_TransformPosition(this, in v);
			}
		}
	}

	public unsafe readonly FVector TransformPositionNoScale(in FVector v)
	{
		fixed (FVector* ptr = &v)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_TransformPositionNoScale(this, in v);
			}
		}
	}

	public unsafe readonly FVector InverseTransformPosition(in FVector v)
	{
		fixed (FVector* ptr = &v)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_InverseTransformPosition(this, in v);
			}
		}
	}

	public unsafe readonly FVector InverseTransformPositionNoScale(in FVector v)
	{
		fixed (FVector* ptr = &v)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_InverseTransformPositionNoScale(this, in v);
			}
		}
	}

	public unsafe readonly FVector TransformVector(in FVector v)
	{
		fixed (FVector* ptr = &v)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_TransformVector(this, in v);
			}
		}
	}

	public unsafe readonly FVector TransformVectorNoScale(in FVector v)
	{
		fixed (FVector* ptr = &v)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_TransformVectorNoScale(this, in v);
			}
		}
	}

	public unsafe readonly FVector InverseTransformVector(in FVector v)
	{
		fixed (FVector* ptr = &v)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_InverseTransformVector(this, in v);
			}
		}
	}

	public unsafe readonly FVector InverseTransformVectorNoScale(in FVector v)
	{
		fixed (FVector* ptr = &v)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_InverseTransformVectorNoScale(this, in v);
			}
		}
	}

	public unsafe readonly FQuat TransformRotation(in FQuat q)
	{
		fixed (FQuat* ptr = &q)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_TransformRotation(this, in q);
			}
		}
	}

	public unsafe readonly FQuat InverseTransformRotation(in FQuat q)
	{
		fixed (FQuat* ptr = &q)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_InverseTransformRotation(this, in q);
			}
		}
	}

	public unsafe readonly FTransform GetScaled(float scale)
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_GetScaled_Float(this, scale);
		}
	}

	public unsafe readonly FTransform GetScaled(in FVector scale)
	{
		fixed (FVector* ptr = &scale)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_GetScaled_FVector(this, in scale);
			}
		}
	}

	public unsafe readonly FVector GetScaledAxis(EAxis axis)
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_GetScaledAxis(this, axis);
		}
	}

	public unsafe readonly FVector GetUnitAxis(EAxis axis)
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_GetUnitAxis(this, axis);
		}
	}

	public unsafe void Mirror(EAxis mirrorAxis, EAxis flipAxis)
	{
		fixed (FTransform* ptr = &this)
		{
			Internal_Mirror(ref this, mirrorAxis, flipAxis);
		}
	}

	public unsafe readonly FVector GetLocation()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_GetLocation(this);
		}
	}

	public unsafe void SetLocation(in FVector origin)
	{
		fixed (FVector* ptr = &origin)
		{
			fixed (FTransform* ptr2 = &this)
			{
				Internal_SetLocation(ref this, in origin);
			}
		}
	}

	public unsafe readonly FRotator Rotator()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_Rotator(this);
		}
	}

	public unsafe readonly float GetDeterminant()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_GetDeterminant(this);
		}
	}

	public unsafe readonly bool IsNonUniformScale()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_IsNonUniformScale(this);
		}
	}

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public unsafe readonly bool IsValid()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_IsValid(this);
		}
	}

	public unsafe void SetComponents(in FQuat inRotation, in FVector inTranslation, in FVector inScale3D)
	{
		fixed (FQuat* ptr = &inRotation)
		{
			fixed (FVector* ptr2 = &inTranslation)
			{
				fixed (FVector* ptr3 = &inScale3D)
				{
					fixed (FTransform* ptr4 = &this)
					{
						Internal_SetComponents(ref this, in inRotation, in inTranslation, in inScale3D);
					}
				}
			}
		}
	}

	public unsafe void SetIdentity()
	{
		fixed (FTransform* ptr = &this)
		{
			Internal_SetIdentity(ref this);
		}
	}

	public unsafe void MultiplyScale3D(in FVector scale3DMultiplier)
	{
		fixed (FVector* ptr = &scale3DMultiplier)
		{
			fixed (FTransform* ptr2 = &this)
			{
				Internal_MultiplyScale3D(ref this, in scale3DMultiplier);
			}
		}
	}

	public unsafe void SetTranslation(in FVector newTranslation)
	{
		fixed (FVector* ptr = &newTranslation)
		{
			fixed (FTransform* ptr2 = &this)
			{
				Internal_SetTranslation(ref this, in newTranslation);
			}
		}
	}

	public unsafe void CopyTranslation(in FTransform b)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &b)
			{
				Internal_CopyTranslation(ref this, in b);
			}
		}
	}

	public unsafe void ConcatenateRotation(in FQuat deltaRotation)
	{
		fixed (FQuat* ptr = &deltaRotation)
		{
			fixed (FTransform* ptr2 = &this)
			{
				Internal_ConcatenateRotation(ref this, in deltaRotation);
			}
		}
	}

	public unsafe void AddToTranslation(in FVector deltaTranslation)
	{
		fixed (FVector* ptr = &deltaTranslation)
		{
			fixed (FTransform* ptr2 = &this)
			{
				Internal_AddToTranslation(ref this, in deltaTranslation);
			}
		}
	}

	public unsafe static FVector AddTranslations(in FTransform a, in FTransform b)
	{
		fixed (FTransform* ptr = &a)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_AddTranslations(in a, in b);
			}
		}
	}

	public unsafe static FVector SubtractTranslations(in FTransform a, in FTransform b)
	{
		fixed (FTransform* ptr = &a)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_SubtractTranslations(in a, in b);
			}
		}
	}

	public unsafe void SetRotation(in FQuat newRotation)
	{
		fixed (FQuat* ptr = &newRotation)
		{
			fixed (FTransform* ptr2 = &this)
			{
				Internal_SetRotation(ref this, in newRotation);
			}
		}
	}

	public unsafe void CopyRotation(in FTransform b)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &b)
			{
				Internal_CopyRotation(ref this, in b);
			}
		}
	}

	public unsafe void SetScale3D(in FVector newScale3D)
	{
		fixed (FVector* ptr = &newScale3D)
		{
			fixed (FTransform* ptr2 = &this)
			{
				Internal_SetScale3D(ref this, in newScale3D);
			}
		}
	}

	public unsafe void CopyScale3D(in FTransform b)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &b)
			{
				Internal_CopyScale3D(ref this, in b);
			}
		}
	}

	public unsafe void SetTranslationAndScale3D(in FVector newTranslation, in FVector newScale3D)
	{
		fixed (FVector* ptr = &newTranslation)
		{
			fixed (FVector* ptr2 = &newScale3D)
			{
				fixed (FTransform* ptr3 = &this)
				{
					Internal_SetTranslationAndScale3D(ref this, in newTranslation, in newScale3D);
				}
			}
		}
	}

	public unsafe void Accumulate(in FTransform sourceAtom)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &sourceAtom)
			{
				Internal_Accumulate_FTransform(ref this, in sourceAtom);
			}
		}
	}

	public unsafe void Accumulate(in FTransform atom, float blendWeight)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &atom)
			{
				Internal_Accumulate_FTransform_float(ref this, in atom, blendWeight);
			}
		}
	}

	public unsafe void AccumulateWithShortestRotation(in FTransform deltaAtom, float blendWeight)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &deltaAtom)
			{
				Internal_AccumulateWithShortestRotation(ref this, in deltaAtom, blendWeight);
			}
		}
	}

	public unsafe void AccumulateWithAdditiveScale(in FTransform atom, float blendWeight)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &atom)
			{
				Internal_AccumulateWithAdditiveScale(ref this, in atom, blendWeight);
			}
		}
	}

	public unsafe void LerpTranslationScale3D(in FTransform sourceAtom1, in FTransform sourceAtom2, float alpha)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &sourceAtom1)
			{
				fixed (FTransform* ptr3 = &sourceAtom2)
				{
					Internal_LerpTranslationScale3D(ref this, in sourceAtom1, in sourceAtom2, alpha);
				}
			}
		}
	}

	public unsafe void NormalizeRotation()
	{
		fixed (FTransform* ptr = &this)
		{
			Internal_NormalizeRotation(ref this);
		}
	}

	public unsafe readonly bool IsRotationNormalized()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_IsRotationNormalized(this);
		}
	}

	public unsafe readonly FQuat GetRotation()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_GetRotation(this);
		}
	}

	public unsafe readonly FVector GetTranslation()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_GetTranslation(this);
		}
	}

	public unsafe readonly FVector GetScale3D()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_GetScale3D(this);
		}
	}

	public unsafe void CopyRotationPart(in FTransform srcBa)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &srcBa)
			{
				Internal_CopyRotationPart(ref this, in srcBa);
			}
		}
	}

	public unsafe void CopyTranslationAndScale3D(in FTransform srcBa)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &srcBa)
			{
				Internal_CopyTranslationAndScale3D(ref this, in srcBa);
			}
		}
	}

	public unsafe void SetFromMatrix(in FMatrix inMatrix)
	{
		fixed (FMatrix* ptr = &inMatrix)
		{
			fixed (FTransform* ptr2 = &this)
			{
				Internal_SetFromMatrix(ref this, in inMatrix);
			}
		}
	}

	public unsafe readonly FMatrix ToMatrixWithScale()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_ToMatrixWithScale(this);
		}
	}

	public unsafe readonly FMatrix ToInverseMatrixWithScale()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_ToInverseMatrixWithScale(this);
		}
	}

	public unsafe readonly FMatrix ToMatrixWithScaleAndShear(in FVector inShear)
	{
		fixed (FVector* ptr = &inShear)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_ToMatrixWithScaleAndShear(this, in inShear);
			}
		}
	}

	public unsafe readonly FMatrix ToInverseMatrixWithScaleAndShear(in FVector inShear)
	{
		fixed (FVector* ptr = &inShear)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_ToInverseMatrixWithScaleAndShear(this, in inShear);
			}
		}
	}

	public unsafe readonly FTransform Inverse()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_Inverse(this);
		}
	}

	public unsafe readonly FMatrix ToMatrixNoScale()
	{
		fixed (FTransform* ptr = &this)
		{
			return Internal_ToMatrixNoScale(this);
		}
	}

	public unsafe void Blend(in FTransform atom1, in FTransform atom2, float alpha)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &atom1)
			{
				fixed (FTransform* ptr3 = &atom2)
				{
					Internal_Blend(ref this, in atom1, in atom2, alpha);
				}
			}
		}
	}

	public unsafe void BlendWith(in FTransform otherAtom, float alpha)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &otherAtom)
			{
				Internal_BlendWith(ref this, in otherAtom, alpha);
			}
		}
	}

	public unsafe readonly bool RotationEquals(in FTransform b, float tolerance = 0.0001f)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_RotationEquals(this, in b, tolerance);
			}
		}
	}

	public unsafe readonly bool TranslationEquals(in FTransform b, float tolerance = 0.0001f)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_TranslationEquals(this, in b, tolerance);
			}
		}
	}

	public unsafe readonly bool Scale3DEquals(in FTransform b, float tolerance = 0.0001f)
	{
		fixed (FTransform* ptr = &this)
		{
			fixed (FTransform* ptr2 = &b)
			{
				return Internal_Scale3DEquals(this, in b, tolerance);
			}
		}
	}

	public unsafe bool InitFromString(string? inSourceString)
	{
		if (inSourceString == null || inSourceString.Length == 0)
		{
			return false;
		}
		fixed (char* ptr = inSourceString)
		{
			fixed (FTransform* ptr2 = &this)
			{
				return Internal_InitFromString(ref this, new FCSharpStringView(ptr, inSourceString.Length));
			}
		}
	}

	IVector ITransform.GetLocation()
	{
		return Translation;
	}

	void ITransform.SetLocation(IVector value)
	{
		Translation.X = (float)value.X;
		Translation.Y = (float)value.Y;
		Translation.Z = (float)value.Z;
	}

	IQuat ITransform.GetRotation()
	{
		return Rotation;
	}

	void ITransform.SetRotation(IQuat value)
	{
		Rotation.X = (float)value.X;
		Rotation.Y = (float)value.Y;
		Rotation.Z = (float)value.Z;
		Rotation.W = (float)value.W;
	}

	IVector ITransform.GetScale3D()
	{
		return Scale3D;
	}

	void ITransform.SetScale3D(IVector value)
	{
		Scale3D.X = (float)value.X;
		Scale3D.Y = (float)value.Y;
		Scale3D.Z = (float)value.Z;
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.Transform", ref _ScriptStructPtr);
	}
}
