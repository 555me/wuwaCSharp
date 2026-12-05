using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[StructLayout(LayoutKind.Explicit, Pack = 16, Size = 64)]
[UnrealBlittableStruct(UnrealReflectionPropertyTypeCode.UnrealBlittableStruct)]
[UnrealStructLayout(64, 16, UnrealReflectionPropertyTypeCode.UnrealBlittableStruct, PropertiesSize = 64)]
[UnrealObjectPath("/Script/CoreUObject.TransformDouble")]
public struct FTransformDouble : IEquatable<FTransformDouble>, IEqualityOperators<FTransformDouble, FTransformDouble, bool>, ITransform, IUnrealScriptStruct
{
	public static readonly FTransformDouble Identity = new FTransformDouble();

	[FieldOffset(0)]
	public FQuat Rotation;

	[FieldOffset(16)]
	public FVectorDouble Translation;

	[FieldOffset(40)]
	public FVector Scale3D;

	public const string __ObjectPath = "/Script/CoreUObject.TransformDouble";

	private static nint _ScriptStructPtr;

	public static bool operator ==(FTransformDouble left, FTransformDouble right)
	{
		if (left.Translation.Equals(right.Translation) && left.Rotation.Equals(right.Rotation))
		{
			return left.Scale3D.Equals(right.Scale3D);
		}
		return false;
	}

	public static bool operator !=(FTransformDouble left, FTransformDouble right)
	{
		if (!(left.Translation != right.Translation) && !(left.Rotation != right.Rotation))
		{
			return left.Scale3D != right.Scale3D;
		}
		return true;
	}

	public override readonly string ToString()
	{
		FRotator fRotator = new FRotator(Rotation);
		return $"{Translation.X},{Translation.Y},{Translation.Z}|{fRotator.Pitch},{fRotator.Yaw},{fRotator.Roll}|{Scale3D.X},{Scale3D.Y},{Scale3D.Z}";
	}

	public readonly bool Equals(FTransformDouble other)
	{
		return this == other;
	}

	public override readonly bool Equals(object? obj)
	{
		if (obj is FTransformDouble fTransformDouble)
		{
			return this == fTransformDouble;
		}
		return false;
	}

	public override readonly int GetHashCode()
	{
		return HashCode.Combine(Rotation, Translation, Scale3D);
	}

	public void SetScale3D(in FVectorDouble Scale)
	{
		SetScale3D((FVector)Scale);
	}

	public FTransformDouble()
	{
		Rotation = default;
		Translation = default;
		Rotation.W = 1f;
		Scale3D.X = 1f;
		Scale3D.Y = 1f;
		Scale3D.Z = 1f;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_Ctor_FVectorDouble(in FVectorDouble inTranslation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_Ctor_FQuat(in FQuat inRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_Ctor_FRotator(in FRotator inRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_Ctor_FTransform(in FTransform inTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_Ctor_FQuat_FVectorDouble(in FQuat inRotation, in FVectorDouble inTranslation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_Ctor_FQuat_FVectorDouble_FVector(in FQuat inRotation, in FVectorDouble inTranslation, in FVector inScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_Ctor_FRotator_FVectorDouble(in FRotator inRotation, in FVectorDouble inTranslation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_Ctor_FRotator_FVectorDouble_FVector(in FRotator inRotation, in FVectorDouble inTranslation, in FVector inScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_Ctor_FTransform_FIntVector(in FTransform inTransform, in FIntVector offset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Multiply(out FTransformDouble result, in FTransformDouble a, in FTransformDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_Mul(in FTransformDouble a, in FTransformDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_MulFQuat(in FTransformDouble a, in FQuat q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Equals(in FTransformDouble a, in FTransformDouble b, float tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_Identical(in FTransformDouble a, in FTransformDouble b, uint portFlags = 0u);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_GetRelativeTransform(in FTransformDouble a, in FTransformDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_GetRelativeTransformReverse(in FTransformDouble a, in FTransformDouble b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_TransformPosition(in FTransformDouble a, in FVectorDouble v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_TransformPositionNoScale(in FTransformDouble a, in FVectorDouble v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_InverseTransformPosition(in FTransformDouble a, in FVectorDouble v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_InverseTransformPositionNoScale(in FTransformDouble a, in FVectorDouble v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_TransformVector(in FTransformDouble a, in FVectorDouble v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_TransformVectorNoScale(in FTransformDouble a, in FVectorDouble v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_InverseTransformVector(in FTransformDouble a, in FVectorDouble v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_InverseTransformVectorNoScale(in FTransformDouble a, in FVectorDouble v);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_TransformRotation(in FTransformDouble a, in FQuat q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_InverseTransformRotation(in FTransformDouble a, in FQuat q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetLocation(in FTransformDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetLocation(ref FTransformDouble a, in FVectorDouble origin);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator Internal_Rotator(in FTransformDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_ContainsNaN(in FTransformDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsValid(in FTransformDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetComponents(ref FTransformDouble a, in FQuat inRotation, in FVectorDouble inTranslation, in FVector inScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetTranslation(ref FTransformDouble a, in FVectorDouble newTranslation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_ConcatenateRotation(ref FTransformDouble a, in FQuat deltaRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_ToTransform(in FTransformDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform Internal_ToLocalTransform(in FTransformDouble a, in FIntVector worldOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_AddToTranslation(ref FTransformDouble a, in FVectorDouble deltaTranslation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetRotation(ref FTransformDouble a, in FQuat newRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_SetScale3D(ref FTransformDouble a, in FVector newScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_NormalizeRotation(ref FTransformDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_IsRotationNormalized(in FTransformDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat Internal_GetRotation(in FTransformDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble Internal_GetTranslation(in FTransformDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector Internal_GetScale3D(in FTransformDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble Internal_Inverse(in FTransformDouble a);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Internal_Blend(ref FTransformDouble a, in FTransformDouble atom1, in FTransformDouble atom2, float alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Internal_InitFromString(ref FTransformDouble a, in FCSharpStringView inSourceString);

	public unsafe FTransformDouble(in FVectorDouble inTranslation)
	{
		fixed (FVectorDouble* ptr = &inTranslation)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				this = Internal_Ctor_FVectorDouble(in inTranslation);
			}
		}
	}

	public unsafe FTransformDouble(in FQuat inRotation)
	{
		fixed (FQuat* ptr = &inRotation)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				this = Internal_Ctor_FQuat(in inRotation);
			}
		}
	}

	public unsafe FTransformDouble(in FRotator inRotation)
	{
		fixed (FRotator* ptr = &inRotation)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				this = Internal_Ctor_FRotator(in inRotation);
			}
		}
	}

	public unsafe FTransformDouble(in FTransform inTransform)
	{
		fixed (FTransform* ptr = &inTransform)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				this = Internal_Ctor_FTransform(in inTransform);
			}
		}
	}

	public unsafe FTransformDouble(in FQuat inRotation, in FVectorDouble inTranslation)
	{
		fixed (FQuat* ptr = &inRotation)
		{
			fixed (FVectorDouble* ptr2 = &inTranslation)
			{
				fixed (FTransformDouble* ptr3 = &this)
				{
					this = Internal_Ctor_FQuat_FVectorDouble(in inRotation, in inTranslation);
				}
			}
		}
	}

	public unsafe FTransformDouble(in FQuat inRotation, in FVectorDouble inTranslation, in FVector inScale3D)
	{
		fixed (FQuat* ptr = &inRotation)
		{
			fixed (FVectorDouble* ptr2 = &inTranslation)
			{
				fixed (FVector* ptr3 = &inScale3D)
				{
					fixed (FTransformDouble* ptr4 = &this)
					{
						this = Internal_Ctor_FQuat_FVectorDouble_FVector(in inRotation, in inTranslation, in inScale3D);
					}
				}
			}
		}
	}

	public unsafe FTransformDouble(in FRotator inRotation, in FVectorDouble inTranslation)
	{
		fixed (FRotator* ptr = &inRotation)
		{
			fixed (FVectorDouble* ptr2 = &inTranslation)
			{
				fixed (FTransformDouble* ptr3 = &this)
				{
					this = Internal_Ctor_FRotator_FVectorDouble(in inRotation, in inTranslation);
				}
			}
		}
	}

	public unsafe FTransformDouble(in FRotator inRotation, in FVectorDouble inTranslation, in FVector inScale3D)
	{
		fixed (FRotator* ptr = &inRotation)
		{
			fixed (FVectorDouble* ptr2 = &inTranslation)
			{
				fixed (FVector* ptr3 = &inScale3D)
				{
					fixed (FTransformDouble* ptr4 = &this)
					{
						this = Internal_Ctor_FRotator_FVectorDouble_FVector(in inRotation, in inTranslation, in inScale3D);
					}
				}
			}
		}
	}

	public unsafe FTransformDouble(in FTransform inTransform, in FIntVector inOffset)
	{
		fixed (FTransform* ptr = &inTransform)
		{
			fixed (FIntVector* ptr2 = &inOffset)
			{
				fixed (FTransformDouble* ptr3 = &this)
				{
					this = Internal_Ctor_FTransform_FIntVector(in inTransform, in inOffset);
				}
			}
		}
	}

	public unsafe static void Multiply(out FTransformDouble outTransform, in FTransformDouble a, in FTransformDouble b)
	{
		fixed (FTransformDouble* ptr = &outTransform)
		{
			fixed (FTransformDouble* ptr2 = &a)
			{
				fixed (FTransformDouble* ptr3 = &b)
				{
					Internal_Multiply(out outTransform, in a, in b);
				}
			}
		}
	}

	public unsafe static FTransformDouble operator *(in FTransformDouble a, in FTransformDouble b)
	{
		fixed (FTransformDouble* ptr = &a)
		{
			fixed (FTransformDouble* ptr2 = &b)
			{
				return Internal_Mul(in a, in b);
			}
		}
	}

	public unsafe static FTransformDouble operator *(in FTransformDouble a, in FQuat q)
	{
		fixed (FTransformDouble* ptr = &a)
		{
			fixed (FQuat* ptr2 = &q)
			{
				return Internal_MulFQuat(in a, in q);
			}
		}
	}

	public unsafe readonly bool Equals(in FTransformDouble b, float tolerance = 0.0001f)
	{
		fixed (FTransformDouble* ptr = &this)
		{
			fixed (FTransformDouble* ptr2 = &b)
			{
				return Internal_Equals(this, in b, tolerance);
			}
		}
	}

	public unsafe readonly bool Identical(in FTransformDouble b, uint portFlags = 0u)
	{
		fixed (FTransformDouble* ptr = &this)
		{
			fixed (FTransformDouble* ptr2 = &b)
			{
				return Internal_Identical(this, in b, portFlags);
			}
		}
	}

	public unsafe readonly FTransformDouble GetRelativeTransform(in FTransformDouble b)
	{
		fixed (FTransformDouble* ptr = &this)
		{
			fixed (FTransformDouble* ptr2 = &b)
			{
				return Internal_GetRelativeTransform(this, in b);
			}
		}
	}

	public unsafe readonly FTransformDouble GetRelativeTransformReverse(in FTransformDouble b)
	{
		fixed (FTransformDouble* ptr = &this)
		{
			fixed (FTransformDouble* ptr2 = &b)
			{
				return Internal_GetRelativeTransformReverse(this, in b);
			}
		}
	}

	public unsafe readonly FVectorDouble TransformPosition(in FVectorDouble v)
	{
		fixed (FVectorDouble* ptr = &v)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				return Internal_TransformPosition(this, in v);
			}
		}
	}

	public unsafe readonly FVectorDouble TransformPositionNoScale(in FVectorDouble v)
	{
		fixed (FVectorDouble* ptr = &v)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				return Internal_TransformPositionNoScale(this, in v);
			}
		}
	}

	public unsafe readonly FVectorDouble InverseTransformPosition(in FVectorDouble v)
	{
		fixed (FVectorDouble* ptr = &v)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				return Internal_InverseTransformPosition(this, in v);
			}
		}
	}

	public unsafe readonly FVectorDouble InverseTransformPositionNoScale(in FVectorDouble v)
	{
		fixed (FVectorDouble* ptr = &v)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				return Internal_InverseTransformPositionNoScale(this, in v);
			}
		}
	}

	public unsafe readonly FVectorDouble TransformVector(in FVectorDouble v)
	{
		fixed (FVectorDouble* ptr = &v)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				return Internal_TransformVector(this, in v);
			}
		}
	}

	public unsafe readonly FVectorDouble TransformVectorNoScale(in FVectorDouble v)
	{
		fixed (FVectorDouble* ptr = &v)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				return Internal_TransformVectorNoScale(this, in v);
			}
		}
	}

	public unsafe readonly FVectorDouble InverseTransformVector(in FVectorDouble v)
	{
		fixed (FVectorDouble* ptr = &v)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				return Internal_InverseTransformVector(this, in v);
			}
		}
	}

	public unsafe readonly FVectorDouble InverseTransformVectorNoScale(in FVectorDouble v)
	{
		fixed (FVectorDouble* ptr = &v)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				return Internal_InverseTransformVectorNoScale(this, in v);
			}
		}
	}

	public unsafe readonly FQuat TransformRotation(in FQuat q)
	{
		fixed (FQuat* ptr = &q)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				return Internal_TransformRotation(this, in q);
			}
		}
	}

	public unsafe readonly FQuat InverseTransformRotation(in FQuat q)
	{
		fixed (FQuat* ptr = &q)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				return Internal_InverseTransformRotation(this, in q);
			}
		}
	}

	public unsafe readonly FVectorDouble GetLocation()
	{
		fixed (FTransformDouble* ptr = &this)
		{
			return Internal_GetLocation(this);
		}
	}

	public unsafe void SetLocation(in FVectorDouble origin)
	{
		fixed (FVectorDouble* ptr = &origin)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				Internal_SetLocation(ref this, in origin);
			}
		}
	}

	public unsafe readonly FRotator Rotator()
	{
		fixed (FTransformDouble* ptr = &this)
		{
			return Internal_Rotator(this);
		}
	}

	public unsafe readonly bool ContainsNaN()
	{
		fixed (FTransformDouble* ptr = &this)
		{
			return Internal_ContainsNaN(this);
		}
	}

	public unsafe readonly bool IsValid()
	{
		fixed (FTransformDouble* ptr = &this)
		{
			return Internal_IsValid(this);
		}
	}

	public unsafe void SetComponents(in FQuat inRotation, in FVectorDouble inTranslation, in FVector inScale3D)
	{
		fixed (FQuat* ptr = &inRotation)
		{
			fixed (FVectorDouble* ptr2 = &inTranslation)
			{
				fixed (FVector* ptr3 = &inScale3D)
				{
					fixed (FTransformDouble* ptr4 = &this)
					{
						Internal_SetComponents(ref this, in inRotation, in inTranslation, in inScale3D);
					}
				}
			}
		}
	}

	public unsafe void SetTranslation(in FVectorDouble newTranslation)
	{
		fixed (FVectorDouble* ptr = &newTranslation)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				Internal_SetTranslation(ref this, in newTranslation);
			}
		}
	}

	public unsafe void ConcatenateRotation(in FQuat deltaRotation)
	{
		fixed (FQuat* ptr = &deltaRotation)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				Internal_ConcatenateRotation(ref this, in deltaRotation);
			}
		}
	}

	public unsafe readonly FTransform ToTransform()
	{
		fixed (FTransformDouble* ptr = &this)
		{
			return Internal_ToTransform(this);
		}
	}

	public unsafe readonly FTransform ToLocalTransform(in FIntVector worldOffset)
	{
		fixed (FIntVector* ptr = &worldOffset)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				return Internal_ToLocalTransform(this, in worldOffset);
			}
		}
	}

	public unsafe void AddToTranslation(in FVectorDouble deltaTranslation)
	{
		fixed (FVectorDouble* ptr = &deltaTranslation)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				Internal_AddToTranslation(ref this, in deltaTranslation);
			}
		}
	}

	public unsafe void SetRotation(in FQuat newRotation)
	{
		fixed (FQuat* ptr = &newRotation)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				Internal_SetRotation(ref this, in newRotation);
			}
		}
	}

	public unsafe void SetScale3D(in FVector newScale3D)
	{
		fixed (FVector* ptr = &newScale3D)
		{
			fixed (FTransformDouble* ptr2 = &this)
			{
				Internal_SetScale3D(ref this, in newScale3D);
			}
		}
	}

	public unsafe void NormalizeRotation()
	{
		fixed (FTransformDouble* ptr = &this)
		{
			Internal_NormalizeRotation(ref this);
		}
	}

	public unsafe readonly bool IsRotationNormalized()
	{
		fixed (FTransformDouble* ptr = &this)
		{
			return Internal_IsRotationNormalized(this);
		}
	}

	public unsafe readonly FQuat GetRotation()
	{
		fixed (FTransformDouble* ptr = &this)
		{
			return Internal_GetRotation(this);
		}
	}

	public unsafe readonly FVectorDouble GetTranslation()
	{
		fixed (FTransformDouble* ptr = &this)
		{
			return Internal_GetTranslation(this);
		}
	}

	public unsafe readonly FVector GetScale3D()
	{
		fixed (FTransformDouble* ptr = &this)
		{
			return Internal_GetScale3D(this);
		}
	}

	public unsafe readonly FTransformDouble Inverse()
	{
		fixed (FTransformDouble* ptr = &this)
		{
			return Internal_Inverse(this);
		}
	}

	public unsafe void Blend(in FTransformDouble atom1, in FTransformDouble atom2, float alpha)
	{
		fixed (FTransformDouble* ptr = &this)
		{
			fixed (FTransformDouble* ptr2 = &atom1)
			{
				fixed (FTransformDouble* ptr3 = &atom2)
				{
					Internal_Blend(ref this, in atom1, in atom2, alpha);
				}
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
			fixed (FTransformDouble* ptr2 = &this)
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
		Translation.X = value.X;
		Translation.Y = value.Y;
		Translation.Z = value.Z;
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
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.TransformDouble", ref _ScriptStructPtr);
	}
}
