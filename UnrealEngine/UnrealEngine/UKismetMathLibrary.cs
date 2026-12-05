using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KismetMathLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKismetMathLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __Percent_FloatFloat_FunctionParams
	{
		[FieldOffset(0)]
		public float A;

		[FieldOffset(4)]
		public float B;

		[FieldOffset(8)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __Divide_FloatFloat_FunctionParams
	{
		[FieldOffset(0)]
		public float A;

		[FieldOffset(4)]
		public float B;

		[FieldOffset(8)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __D_Percent_FloatFloat_FunctionParams
	{
		[FieldOffset(0)]
		public double A;

		[FieldOffset(8)]
		public double B;

		[FieldOffset(16)]
		public double __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __D_Divide_FloatFloat_FunctionParams
	{
		[FieldOffset(0)]
		public double A;

		[FieldOffset(8)]
		public double B;

		[FieldOffset(16)]
		public double __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.KismetMathLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __Percent_FloatFloat_NativeFunctionPtr;

	private static nint __Divide_FloatFloat_NativeFunctionPtr;

	private static nint __D_Percent_FloatFloat_NativeFunctionPtr;

	private static nint __D_Divide_FloatFloat_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKismetMathLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKismetMathLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Xor_IntInt(int A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long Xor_Int64Int64(long A, long B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Wrap(int Value, int Min, int Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector WeightedMovingAverage_FVector(FVector CurrentSample, FVector PreviousSample, float Weight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator WeightedMovingAverage_FRotator(FRotator CurrentSample, FRotator PreviousSample, float Weight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float WeightedMovingAverage_Float(float CurrentSample, float PreviousSample, float Weight);

	public static FVector WD_WorldToLocal(UObject? WorldContextObject, FVectorDouble InVec)
	{
		return __WD_WorldToLocal_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, InVec);
	}

	public unsafe static FTransformDouble WD_TransformToTransformDouble(UObject? WorldContextObject, FTransform InT)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = InT;
		return __WD_TransformToTransformDouble_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in reference);
	}

	public unsafe static FTransform WD_TransformDoubleToTransform(UObject? WorldContextObject, FTransformDouble InT)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = InT;
		return __WD_TransformDoubleToTransform_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in reference);
	}

	public static FVectorDouble WD_LocalToWorld(UObject? WorldContextObject, FVector InVec)
	{
		return __WD_LocalToWorld_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, InVec);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float VSizeXYSquared(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float VSizeXY(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float VSizeSquared(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float VSize2DSquared(FVector2D A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float VSize2D(FVector2D A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float VSize(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector VLerp(FVector A, FVector B, float Alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector VInterpTo_Constant(FVector Current, FVector Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector VInterpTo(FVector Current, FVector Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_Zero();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_Up();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Vector_UnwindEuler(ref FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Vector_UnitCartesianToSpherical(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_ToRadians(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_ToDegrees(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_SnappedToGrid(FVector InVect, float InGridSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Vector_Set(ref FVector A, float X, float Y, float Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_Right();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_Reciprocal(in FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_ProjectOnToNormal(FVector V, FVector InNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_One();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_NormalUnsafe(in FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Vector_Normalize(ref FVector A, float Tolerance = 0f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_Normal2D(FVector A, float Tolerance = 0.0001f);

	public unsafe static FVector Vector_MirrorByPlane(FVector A, in FPlane InPlane)
	{
		ref FPlane reference = ref *(FPlane*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = InPlane;
		return __Vector_MirrorByPlane_Internal(A, in reference);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_Left();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Vector_IsZero(in FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Vector_IsUnit(in FVector A, float SquaredLenthTolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Vector_IsUniform(in FVector A, float Tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Vector_IsNormal(in FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Vector_IsNearlyZero(in FVector A, float Tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Vector_IsNAN(in FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Vector_HeadingAngle(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_GetSignVector(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_GetProjection(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Vector_GetAbsMin(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Vector_GetAbsMax(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_GetAbs(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_Forward();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_Down();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Vector_DistanceSquared(FVector V1, FVector V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Vector_Distance2DSquared(FVector V1, FVector V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Vector_Distance2D(FVector V1, FVector V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Vector_Distance(FVector V1, FVector V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Vector_CosineAngle2D(FVector A, FVector B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_ComponentMin(FVector A, FVector B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_ComponentMax(FVector A, FVector B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_ClampSizeMax2D(FVector A, float Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_ClampSizeMax(FVector A, float Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_ClampSize2D(FVector A, float Min, float Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_BoundedToCube(FVector InVect, float InRadius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_BoundedToBox(FVector InVect, FVector InBoxMin, FVector InBoxMax);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Vector_Backward();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Vector_Assign(ref FVector A, in FVector InVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Vector_AddBounded(ref FVector A, FVector InAddVect, float InRadius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector4 Vector4_Zero();

	public unsafe static float Vector4_SizeSquared3(in FVector4 A)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_SizeSquared3_Internal(in *(FVector4*)num);
	}

	public unsafe static float Vector4_SizeSquared(in FVector4 A)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_SizeSquared_Internal(in *(FVector4*)num);
	}

	public unsafe static float Vector4_Size3(in FVector4 A)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_Size3_Internal(in *(FVector4*)num);
	}

	public unsafe static float Vector4_Size(in FVector4 A)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_Size_Internal(in *(FVector4*)num);
	}

	public unsafe static void Vector4_Set(ref FVector4 A, float X, float Y, float Z, float W)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		__Vector4_Set_Internal(ref reference, X, Y, Z, W);
		A = reference;
	}

	public unsafe static FVector4 Vector4_NormalUnsafe3(in FVector4 A)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_NormalUnsafe3_Internal(in *(FVector4*)num);
	}

	public unsafe static void Vector4_Normalize3(ref FVector4 A, float Tolerance = 0f)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		__Vector4_Normalize3_Internal(ref reference, Tolerance);
		A = reference;
	}

	public unsafe static FVector4 Vector4_Normal3(in FVector4 A, float Tolerance = 0.0001f)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_Normal3_Internal(in *(FVector4*)num, Tolerance);
	}

	public unsafe static FVector4 Vector4_Negated(in FVector4 A)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_Negated_Internal(in *(FVector4*)num);
	}

	public unsafe static FVector4 Vector4_MirrorByVector3(in FVector4 Direction, in FVector4 SurfaceNormal)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = Direction;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = SurfaceNormal;
		return __Vector4_MirrorByVector3_Internal(in reference, in reference2);
	}

	public unsafe static bool Vector4_IsZero(in FVector4 A)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_IsZero_Internal(in *(FVector4*)num);
	}

	public unsafe static bool Vector4_IsUnit3(in FVector4 A, float SquaredLenthTolerance = 0.0001f)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_IsUnit3_Internal(in *(FVector4*)num, SquaredLenthTolerance);
	}

	public unsafe static bool Vector4_IsNormal3(in FVector4 A)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_IsNormal3_Internal(in *(FVector4*)num);
	}

	public unsafe static bool Vector4_IsNearlyZero3(in FVector4 A, float Tolerance = 0.0001f)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_IsNearlyZero3_Internal(in *(FVector4*)num, Tolerance);
	}

	public unsafe static bool Vector4_IsNAN(in FVector4 A)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = A;
		return __Vector4_IsNAN_Internal(in *(FVector4*)num);
	}

	public unsafe static float Vector4_DotProduct3(in FVector4 A, in FVector4 B)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __Vector4_DotProduct3_Internal(in reference, in reference2);
	}

	public unsafe static float Vector4_DotProduct(in FVector4 A, in FVector4 B)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __Vector4_DotProduct_Internal(in reference, in reference2);
	}

	public unsafe static FVector4 Vector4_CrossProduct3(in FVector4 A, in FVector4 B)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __Vector4_CrossProduct3_Internal(in reference, in reference2);
	}

	public unsafe static void Vector4_Assign(ref FVector4 A, in FVector4 InVector)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = InVector;
		__Vector4_Assign_Internal(ref reference, in reference2);
		A = reference;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Vector2DInterpTo_Constant(FVector2D Current, FVector2D Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Vector2DInterpTo(FVector2D Current, FVector2D Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Vector2D_Zero();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Vector2D_Unit45Deg();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Vector2D_One();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector VEase(FVector A, FVector B, float Alpha, EEasingFunc EasingFunc, float BlendExp = 2f, int Steps = 2);

	public static FDateTime UtcNow()
	{
		return new FDateTime(__UtcNow_Internal(), null);
	}

	public unsafe static FVector4 TransformVector4(in FMatrix Matrix, in FVector4 Vec4)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Matrix;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = Vec4;
		return __TransformVector4_Internal(in reference, in reference2);
	}

	public unsafe static FRotator TransformRotation(in FTransform T, FRotator Rotation)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = T;
		return __TransformRotation_Internal(in *(FTransform*)num, Rotation);
	}

	public unsafe static FVector TransformLocation(in FTransform T, FVector Location)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = T;
		return __TransformLocation_Internal(in *(FTransform*)num, Location);
	}

	public unsafe static FVector TransformDirection(in FTransform T, FVector Direction)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = T;
		return __TransformDirection_Internal(in *(FTransform*)num, Direction);
	}

	public unsafe static float Transform_Determinant(in FTransform Transform)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = Transform;
		return __Transform_Determinant_Internal(in *(FTransform*)num);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D ToSign2D(FVector2D A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D ToRounded2D(FVector2D A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ToDirectionAndLength2D(FVector2D A, ref FVector2D OutDir, ref float OutLength);

	public static FDateTime Today()
	{
		return new FDateTime(__Today_Internal(), null);
	}

	public unsafe static FTransform TLerp(in FTransform A, in FTransform B, float Alpha, ELerpInterpolationMode InterpMode = ELerpInterpolationMode.QuatInterp)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = A;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = B;
		return __TLerp_Internal(in reference, in reference2, Alpha, InterpMode);
	}

	public unsafe static FTransform TInterpTo(in FTransform Current, in FTransform Target, float DeltaTime, float InterpSpeed)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = Current;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = Target;
		return __TInterpTo_Internal(in reference, in reference2, DeltaTime, InterpSpeed);
	}

	public static FTimespan TimespanZeroValue()
	{
		return new FTimespan(__TimespanZeroValue_Internal(), null);
	}

	public static float TimespanRatio(FTimespan? A, FTimespan? B)
	{
		return __TimespanRatio_Internal((A ?? new FTimespan()).NativePtr, (B ?? new FTimespan()).NativePtr);
	}

	public static FTimespan TimespanMinValue()
	{
		return new FTimespan(__TimespanMinValue_Internal(), null);
	}

	public static FTimespan TimespanMaxValue()
	{
		return new FTimespan(__TimespanMaxValue_Internal(), null);
	}

	public unsafe static bool TimespanFromString(string TimespanString, ref FTimespan? Result)
	{
		FString TimespanString2 = FString.AllocTemp(TimespanString);
		bool result = __TimespanFromString_Internal(in TimespanString2, (Result ?? new FTimespan()).NativePtr);
		FString.NativeDestruct(&TimespanString2);
		return result;
	}

	public unsafe static FTransform TEase(in FTransform A, in FTransform B, float Alpha, EEasingFunc EasingFunc, float BlendExp = 2f, int Steps = 2)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = A;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = B;
		return __TEase_Internal(in reference, in reference2, Alpha, EasingFunc, BlendExp, Steps);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Tan(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Subtract_VectorVector(FVector A, FVector B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Subtract_VectorInt(FVector A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Subtract_VectorFloat(FVector A, float B);

	public unsafe static FVector4 Subtract_Vector4Vector4(in FVector4 A, in FVector4 B)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __Subtract_Vector4Vector4_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Subtract_Vector2DVector2D(FVector2D A, FVector2D B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Subtract_Vector2DFloat(FVector2D A, float B);

	public static FTimespan Subtract_TimespanTimespan(FTimespan? A, FTimespan? B)
	{
		return new FTimespan(__Subtract_TimespanTimespan_Internal((A ?? new FTimespan()).NativePtr, (B ?? new FTimespan()).NativePtr), null);
	}

	public unsafe static FQuat Subtract_QuatQuat(in FQuat A, in FQuat B)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FQuat reference2 = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __Subtract_QuatQuat_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor Subtract_LinearColorLinearColor(FLinearColor A, FLinearColor B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint Subtract_IntPointIntPoint(FIntPoint A, FIntPoint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint Subtract_IntPointInt(FIntPoint A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Subtract_IntInt(int A, int B = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long Subtract_Int64Int64(long A, long B = 1L);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Subtract_FloatFloat(float A, float B = 1f);

	public static FDateTime Subtract_DateTimeTimespan(FDateTime? A, FTimespan? B)
	{
		return new FDateTime(__Subtract_DateTimeTimespan_Internal((A ?? new FDateTime()).NativePtr, (B ?? new FTimespan()).NativePtr), null);
	}

	public static FTimespan Subtract_DateTimeDateTime(FDateTime? A, FDateTime? B)
	{
		return new FTimespan(__Subtract_DateTimeDateTime_Internal((A ?? new FDateTime()).NativePtr, (B ?? new FDateTime()).NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte Subtract_ByteByte(byte A, byte B = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Square(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Sqrt(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Spherical2DToUnitCartesian(FVector2D A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Sin(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long SignOfInteger64(long A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int SignOfInteger(int A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float SignOfFloat(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetRandomStreamSeed(ref FRandomStream Stream, int NewSeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Set2D(ref FVector2D A, float X, float Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector SelectVector(FVector A, FVector B, bool bPickA);

	public unsafe static FTransform SelectTransform(in FTransform A, in FTransform B, bool bPickA)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = A;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = B;
		return __SelectTransform_Internal(in reference, in reference2, bPickA);
	}

	public unsafe static string SelectString(string A, string B, bool bPickA)
	{
		FString A2 = FString.AllocTemp(A);
		FString B2 = FString.AllocTemp(B);
		string result = FString.ToStringAndDeleteNativePtr(__SelectString_Internal(in A2, in B2, bPickA));
		FString.NativeDestruct(&A2);
		FString.NativeDestruct(&B2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator SelectRotator(FRotator A, FRotator B, bool bPickA);

	public static UObject? SelectObject(UObject? A, UObject? B, bool bSelectA)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__SelectObject_Internal(A?.NativePtr ?? IntPtr.Zero, B?.NativePtr ?? IntPtr.Zero, bSelectA));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int SelectInt(int A, int B, bool bPickA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float SelectFloat(float A, float B, bool bPickA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor SelectColor(FLinearColor A, FLinearColor B, bool bPickA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern UClassStackOnlyPtr SelectClass(UClassStackOnlyPtr A, UClassStackOnlyPtr B, bool bSelectA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SeedRandomStream(ref FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float SafeDivide(float A, float B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long Round64(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Round(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator RotatorFromAxisAndAngle(FVector Axis, float Angle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RotateAngleAxis(FVector InVect, float AngleDeg, FVector Axis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator RLerp(FRotator A, FRotator B, float Alpha, bool bShortestPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator RInterpTo_Constant(FRotator Current, FRotator Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator RInterpTo(FRotator Current, FRotator Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RGBToHSV_Vector(FLinearColor RGB, ref FLinearColor HSV);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RGBToHSV(FLinearColor InColor, ref float H, ref float S, ref float V, ref float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor RGBLinearToHSV(FLinearColor RGB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResetRandomStream(in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator REase(FRotator A, FRotator B, float Alpha, bool bShortestPath, EEasingFunc EasingFunc, float BlendExp = 2f, int Steps = 2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RandomUnitVectorInEllipticalConeInRadiansFromStream(in FVector ConeDir, float MaxYawInRadians, float MaxPitchInRadians, in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RandomUnitVectorInEllipticalConeInRadians(FVector ConeDir, float MaxYawInRadians, float MaxPitchInRadians);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RandomUnitVectorInEllipticalConeInDegreesFromStream(in FVector ConeDir, float MaxYawInDegrees, float MaxPitchInDegrees, in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RandomUnitVectorInEllipticalConeInDegrees(FVector ConeDir, float MaxYawInDegrees, float MaxPitchInDegrees);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RandomUnitVectorInConeInRadiansFromStream(in FVector ConeDir, float ConeHalfAngleInRadians, in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RandomUnitVectorInConeInRadians(FVector ConeDir, float ConeHalfAngleInRadians);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RandomUnitVectorInConeInDegreesFromStream(in FVector ConeDir, float ConeHalfAngleInDegrees, in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RandomUnitVectorInConeInDegrees(FVector ConeDir, float ConeHalfAngleInDegrees);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RandomUnitVectorFromStream(in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RandomUnitVector();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator RandomRotatorFromStream(bool bRoll, in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator RandomRotator(bool bRoll = false);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector RandomPointInBoundingBox(FVector Origin, FVector BoxExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int RandomIntegerInRangeFromStream(int Min, int Max, in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int RandomIntegerInRange(int Min, int Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int RandomIntegerFromStream(int Max, in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long RandomInteger64InRange(long Min, long Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long RandomInteger64(long Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int RandomInteger(int Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float RandomFloatInRangeFromStream(float Min, float Max, in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float RandomFloatInRange(float Min, float Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float RandomFloatFromStream(in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float RandomFloat();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool RandomBoolWithWeightFromStream(float Weight, in FRandomStream RandomStream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool RandomBoolWithWeight(float Weight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool RandomBoolFromStream(in FRandomStream Stream);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool RandomBool();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float RadiansToDegrees(float A);

	public unsafe static FVector Quat_VectorUp(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_VectorUp_Internal(in *(FQuat*)num);
	}

	public unsafe static FVector Quat_VectorRight(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_VectorRight_Internal(in *(FQuat*)num);
	}

	public unsafe static FVector Quat_VectorForward(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_VectorForward_Internal(in *(FQuat*)num);
	}

	public unsafe static FVector Quat_UnrotateVector(in FQuat Q, in FVector V)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_UnrotateVector_Internal(in *(FQuat*)num, in V);
	}

	public unsafe static float Quat_SizeSquared(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_SizeSquared_Internal(in *(FQuat*)num);
	}

	public unsafe static float Quat_Size(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_Size_Internal(in *(FQuat*)num);
	}

	public unsafe static void Quat_SetFromEuler(ref FQuat Q, in FVector Euler)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = Q;
		__Quat_SetFromEuler_Internal(ref reference, in Euler);
		Q = reference;
	}

	public unsafe static void Quat_SetComponents(ref FQuat Q, float X, float Y, float Z, float W)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = Q;
		__Quat_SetComponents_Internal(ref reference, X, Y, Z, W);
		Q = reference;
	}

	public unsafe static FRotator Quat_Rotator(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_Rotator_Internal(in *(FQuat*)num);
	}

	public unsafe static FVector Quat_RotateVector(in FQuat Q, in FVector V)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_RotateVector_Internal(in *(FQuat*)num, in V);
	}

	public unsafe static FQuat Quat_Normalized(in FQuat Q, float Tolerance = 0.0001f)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_Normalized_Internal(in *(FQuat*)num, Tolerance);
	}

	public unsafe static void Quat_Normalize(ref FQuat Q, float Tolerance = 0.0001f)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = Q;
		__Quat_Normalize_Internal(ref reference, Tolerance);
		Q = reference;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FQuat Quat_MakeFromEuler(in FVector Euler);

	public unsafe static FQuat Quat_Log(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_Log_Internal(in *(FQuat*)num);
	}

	public unsafe static bool Quat_IsNormalized(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_IsNormalized_Internal(in *(FQuat*)num);
	}

	public unsafe static bool Quat_IsNonFinite(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_IsNonFinite_Internal(in *(FQuat*)num);
	}

	public unsafe static bool Quat_IsIdentity(in FQuat Q, float Tolerance = 0.0001f)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_IsIdentity_Internal(in *(FQuat*)num, Tolerance);
	}

	public unsafe static bool Quat_IsFinite(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_IsFinite_Internal(in *(FQuat*)num);
	}

	public unsafe static FQuat Quat_Inversed(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_Inversed_Internal(in *(FQuat*)num);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FQuat Quat_Identity();

	public unsafe static FVector Quat_GetRotationAxis(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_GetRotationAxis_Internal(in *(FQuat*)num);
	}

	public unsafe static FVector Quat_GetAxisZ(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_GetAxisZ_Internal(in *(FQuat*)num);
	}

	public unsafe static FVector Quat_GetAxisY(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_GetAxisY_Internal(in *(FQuat*)num);
	}

	public unsafe static FVector Quat_GetAxisX(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_GetAxisX_Internal(in *(FQuat*)num);
	}

	public unsafe static float Quat_GetAngle(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_GetAngle_Internal(in *(FQuat*)num);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FQuat Quat_FindBetween(in FVector V1, in FVector V2);

	public unsafe static FQuat Quat_Exp(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_Exp_Internal(in *(FQuat*)num);
	}

	public unsafe static FVector Quat_Euler(in FQuat Q)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FQuat*)num = Q;
		return __Quat_Euler_Internal(in *(FQuat*)num);
	}

	public unsafe static void Quat_EnforceShortestArcWith(ref FQuat A, in FQuat B)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FQuat reference2 = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		__Quat_EnforceShortestArcWith_Internal(ref reference, in reference2);
		A = reference;
	}

	public unsafe static float Quat_AngularDistance(in FQuat A, in FQuat B)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FQuat reference2 = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __Quat_AngularDistance_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector ProjectVectorOnToVector(FVector V, FVector Target);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector ProjectVectorOnToPlane(FVector V, FVector PlaneNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector ProjectPointOnToPlane(FVector Point, FVector PlaneBase, FVector PlaneNormal);

	public static bool PointsAreCoplanar(in TArray<FVector>? Points, float Tolerance = 0.1f)
	{
		return __PointsAreCoplanar_Internal((Points ?? new TArray<FVector>()).NativePtr, Tolerance);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float PerlinNoise1D(float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Percent_IntInt(int A, int B = 1);

	[SkipLocalsInit]
	public unsafe static float Percent_FloatFloat(float A, float B = 1f)
	{
		__Percent_FloatFloat_FunctionParams* ptr = (__Percent_FloatFloat_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Percent_FloatFloat_NativeFunctionPtr, ptr);
		ptr->A = A;
		ptr->B = B;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Percent_FloatFloat_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte Percent_ByteByte(byte A, byte B = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Or_IntInt(int A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long Or_Int64Int64(long A, long B);

	public static FDateTime Now()
	{
		return new FDateTime(__Now_Internal(), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqualExactly_VectorVector(FVector A, FVector B);

	public unsafe static bool NotEqualExactly_Vector4Vector4(in FVector4 A, in FVector4 B)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __NotEqualExactly_Vector4Vector4_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqualExactly_Vector2DVector2D(FVector2D A, FVector2D B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_VectorVector(FVector A, FVector B, float ErrorTolerance = 0.0001f);

	public unsafe static bool NotEqual_Vector4Vector4(in FVector4 A, in FVector4 B, float ErrorTolerance = 0.0001f)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __NotEqual_Vector4Vector4_Internal(in reference, in reference2, ErrorTolerance);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_Vector2DVector2D(FVector2D A, FVector2D B, float ErrorTolerance = 0.0001f);

	public static bool NotEqual_TimespanTimespan(FTimespan? A, FTimespan? B)
	{
		return __NotEqual_TimespanTimespan_Internal((A ?? new FTimespan()).NativePtr, (B ?? new FTimespan()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_RotatorRotator(FRotator A, FRotator B, float ErrorTolerance = 0.0001f);

	public unsafe static bool NotEqual_QuatQuat(in FQuat A, in FQuat B, float ErrorTolerance = 0.0001f)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FQuat reference2 = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __NotEqual_QuatQuat_Internal(in reference, in reference2, ErrorTolerance);
	}

	public static bool NotEqual_ObjectObject(UObject? A, UObject? B)
	{
		return __NotEqual_ObjectObject_Internal(A?.NativePtr ?? IntPtr.Zero, B?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_NameName(FName A, FName B);

	public unsafe static bool NotEqual_MatrixMatrix(in FMatrix A, in FMatrix B, float Tolerance = 0.0001f)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = A;
		ref FMatrix reference2 = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference2 = B;
		return __NotEqual_MatrixMatrix_Internal(in reference, in reference2, Tolerance);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_LinearColorLinearColor(FLinearColor A, FLinearColor B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_IntPointIntPoint(FIntPoint A, FIntPoint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_IntInt(int A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_Int64Int64(long A, long B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_FloatFloat(float A, float B);

	public static bool NotEqual_DateTimeDateTime(FDateTime? A, FDateTime? B)
	{
		return __NotEqual_DateTimeDateTime_Internal((A ?? new FDateTime()).NativePtr, (B ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_ClassClass(UClassStackOnlyPtr A, UClassStackOnlyPtr B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_ByteByte(byte A, byte B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NotEqual_BoolBool(bool A, bool B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Not_PreBool(bool A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long Not_Int64(long A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Not_Int(int A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D NormalSafe2D(FVector2D A, float Tolerance = 0f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float NormalizeToRange(float Value, float RangeMin, float RangeMax);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator NormalizedDeltaRotator(FRotator A, FRotator B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float NormalizeAxis(float Angle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void Normalize2D(ref FVector2D A, float Tolerance = 0f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Normal2D(FVector2D A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Normal(FVector A, float Tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector NegateVector(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator NegateRotator(FRotator A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Negated2D(in FVector2D A);

	public unsafe static bool NearlyEqual_TransformTransform(in FTransform A, in FTransform B, float LocationTolerance = 0.0001f, float RotationTolerance = 0.0001f, float Scale3DTolerance = 0.0001f)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = A;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = B;
		return __NearlyEqual_TransformTransform_Internal(in reference, in reference2, LocationTolerance, RotationTolerance, Scale3DTolerance);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool NearlyEqual_FloatFloat(float A, float B, float ErrorTolerance = 1E-06f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float MultiplyMultiply_FloatFloat(float Base, float Exp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float MultiplyByPi(float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Multiply_VectorVector(FVector A, FVector B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Multiply_VectorInt(FVector A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Multiply_VectorFloat(FVector A, float B);

	public unsafe static FVector4 Multiply_Vector4Vector4(in FVector4 A, in FVector4 B)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __Multiply_Vector4Vector4_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Multiply_Vector2DVector2D(FVector2D A, FVector2D B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Multiply_Vector2DFloat(FVector2D A, float B);

	public static FTimespan Multiply_TimespanFloat(FTimespan? A, float Scalar)
	{
		return new FTimespan(__Multiply_TimespanFloat_Internal((A ?? new FTimespan()).NativePtr, Scalar), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator Multiply_RotatorInt(FRotator A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator Multiply_RotatorFloat(FRotator A, float B);

	public unsafe static FQuat Multiply_QuatQuat(in FQuat A, in FQuat B)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FQuat reference2 = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __Multiply_QuatQuat_Internal(in reference, in reference2);
	}

	public unsafe static FMatrix Multiply_MatrixMatrix(in FMatrix A, in FMatrix B)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = A;
		ref FMatrix reference2 = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference2 = B;
		return __Multiply_MatrixMatrix_Internal(in reference, in reference2);
	}

	public unsafe static FMatrix Multiply_MatrixFloat(in FMatrix A, float B)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = A;
		return __Multiply_MatrixFloat_Internal(in *(FMatrix*)num, B);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor Multiply_LinearColorLinearColor(FLinearColor A, FLinearColor B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor Multiply_LinearColorFloat(FLinearColor A, float B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint Multiply_IntPointIntPoint(FIntPoint A, FIntPoint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint Multiply_IntPointInt(FIntPoint A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Multiply_IntInt(int A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Multiply_IntFloat(int A, float B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long Multiply_Int64Int64(long A, long B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Multiply_FloatFloat(float A, float B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte Multiply_ByteByte(byte A, byte B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector MirrorVectorByNormal(FVector InVect, FVector InNormal);

	public unsafe static void MinOfIntArray(in TArray<int>? IntArray, ref int IndexOfMinValue, ref int MinValue)
	{
		fixed (int* ptr = &IndexOfMinValue)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &MinValue)
			{
				void* ptr4 = ptr3;
				__MinOfIntArray_Internal((IntArray ?? new TArray<int>()).NativePtr, ref IndexOfMinValue, ref MinValue);
			}
		}
	}

	public unsafe static void MinOfFloatArray(in TArray<float>? FloatArray, ref int IndexOfMinValue, ref float MinValue)
	{
		fixed (int* ptr = &IndexOfMinValue)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &MinValue)
			{
				void* ptr4 = ptr3;
				__MinOfFloatArray_Internal((FloatArray ?? new TArray<float>()).NativePtr, ref IndexOfMinValue, ref MinValue);
			}
		}
	}

	public unsafe static void MinOfByteArray(in TArray<byte>? ByteArray, ref int IndexOfMinValue, ref byte MinValue)
	{
		fixed (int* ptr = &IndexOfMinValue)
		{
			void* ptr2 = ptr;
			fixed (byte* ptr3 = &MinValue)
			{
				void* ptr4 = ptr3;
				__MinOfByteArray_Internal((ByteArray ?? new TArray<byte>()).NativePtr, ref IndexOfMinValue, ref MinValue);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long MinInt64(long A, long B);

	public unsafe static void MinimumAreaRectangle(UObject? WorldContextObject, in TArray<FVector>? InVerts, in FVector SampleSurfaceNormal, ref FVector OutRectCenter, ref FRotator OutRectRotation, ref float OutSideLengthX, ref float OutSideLengthY, bool bDebugDraw = false)
	{
		fixed (FVector* ptr = &OutRectCenter)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &OutRectRotation)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &OutSideLengthX)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &OutSideLengthY)
					{
						void* ptr8 = ptr7;
						__MinimumAreaRectangle_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (InVerts ?? new TArray<FVector>()).NativePtr, in SampleSurfaceNormal, ref OutRectCenter, ref OutRectRotation, ref OutSideLengthX, ref OutSideLengthY, bDebugDraw);
					}
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Min(int A, int B);

	public unsafe static void MaxOfIntArray(in TArray<int>? IntArray, ref int IndexOfMaxValue, ref int MaxValue)
	{
		fixed (int* ptr = &IndexOfMaxValue)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &MaxValue)
			{
				void* ptr4 = ptr3;
				__MaxOfIntArray_Internal((IntArray ?? new TArray<int>()).NativePtr, ref IndexOfMaxValue, ref MaxValue);
			}
		}
	}

	public unsafe static void MaxOfFloatArray(in TArray<float>? FloatArray, ref int IndexOfMaxValue, ref float MaxValue)
	{
		fixed (int* ptr = &IndexOfMaxValue)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &MaxValue)
			{
				void* ptr4 = ptr3;
				__MaxOfFloatArray_Internal((FloatArray ?? new TArray<float>()).NativePtr, ref IndexOfMaxValue, ref MaxValue);
			}
		}
	}

	public unsafe static void MaxOfByteArray(in TArray<byte>? ByteArray, ref int IndexOfMaxValue, ref byte MaxValue)
	{
		fixed (int* ptr = &IndexOfMaxValue)
		{
			void* ptr2 = ptr;
			fixed (byte* ptr3 = &MaxValue)
			{
				void* ptr4 = ptr3;
				__MaxOfByteArray_Internal((ByteArray ?? new TArray<byte>()).NativePtr, ref IndexOfMaxValue, ref MaxValue);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long MaxInt64(long A, long B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Max(int A, int B);

	public unsafe static FVector4 Matrix_TransformVector4(in FMatrix M, FVector4 V)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = M;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = V;
		return __Matrix_TransformVector4_Internal(in reference, in reference2);
	}

	public unsafe static FVector4 Matrix_TransformVector(in FMatrix M, FVector V)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_TransformVector_Internal(in *(FMatrix*)num, V);
	}

	public unsafe static FVector4 Matrix_TransformPosition(in FMatrix M, FVector V)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_TransformPosition_Internal(in *(FMatrix*)num, V);
	}

	public unsafe static FQuat Matrix_ToQuat(in FMatrix M)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_ToQuat_Internal(in *(FMatrix*)num);
	}

	public unsafe static void Matrix_SetOrigin(ref FMatrix M, FVector NewOrigin)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = M;
		__Matrix_SetOrigin_Internal(ref reference, NewOrigin);
		M = reference;
	}

	public unsafe static void Matrix_SetAxis(ref FMatrix M, EAxis Axis, FVector AxisVector)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = M;
		__Matrix_SetAxis_Internal(ref reference, Axis, AxisVector);
		M = reference;
	}

	public unsafe static FMatrix Matrix_ScaleTranslation(in FMatrix M, FVector Scale3D)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_ScaleTranslation_Internal(in *(FMatrix*)num, Scale3D);
	}

	public unsafe static FMatrix Matrix_RemoveTranslation(in FMatrix M)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_RemoveTranslation_Internal(in *(FMatrix*)num);
	}

	public unsafe static void Matrix_RemoveScaling(ref FMatrix M, float Tolerance = 0f)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = M;
		__Matrix_RemoveScaling_Internal(ref reference, Tolerance);
		M = reference;
	}

	public unsafe static FMatrix Matrix_Mirror(in FMatrix M, EAxis MirrorAxis, EAxis FlipAxis)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_Mirror_Internal(in *(FMatrix*)num, MirrorAxis, FlipAxis);
	}

	public unsafe static FVector Matrix_InverseTransformVector(in FMatrix M, FVector V)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_InverseTransformVector_Internal(in *(FMatrix*)num, V);
	}

	public unsafe static FVector Matrix_InverseTransformPosition(in FMatrix M, FVector V)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_InverseTransformPosition_Internal(in *(FMatrix*)num, V);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FMatrix Matrix_Identity();

	public unsafe static FVector Matrix_GetUnitAxis(in FMatrix M, EAxis Axis)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_GetUnitAxis_Internal(in *(FMatrix*)num, Axis);
	}

	public unsafe static void Matrix_GetUnitAxes(in FMatrix M, ref FVector X, ref FVector Y, ref FVector Z)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		fixed (FVector* ptr = &X)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &Y)
			{
				void* ptr4 = ptr3;
				fixed (FVector* ptr5 = &Z)
				{
					void* ptr6 = ptr5;
					__Matrix_GetUnitAxes_Internal(in *(FMatrix*)num, ref X, ref Y, ref Z);
				}
			}
		}
	}

	public unsafe static FMatrix Matrix_GetTransposed(in FMatrix M)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_GetTransposed_Internal(in *(FMatrix*)num);
	}

	public unsafe static FMatrix Matrix_GetTransposeAdjoint(in FMatrix M)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_GetTransposeAdjoint_Internal(in *(FMatrix*)num);
	}

	public unsafe static FVector Matrix_GetScaleVector(in FMatrix M, float Tolerance = 0f)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_GetScaleVector_Internal(in *(FMatrix*)num, Tolerance);
	}

	public unsafe static FVector Matrix_GetScaledAxis(in FMatrix M, EAxis Axis)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_GetScaledAxis_Internal(in *(FMatrix*)num, Axis);
	}

	public unsafe static void Matrix_GetScaledAxes(in FMatrix M, ref FVector X, ref FVector Y, ref FVector Z)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		fixed (FVector* ptr = &X)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &Y)
			{
				void* ptr4 = ptr3;
				fixed (FVector* ptr5 = &Z)
				{
					void* ptr6 = ptr5;
					__Matrix_GetScaledAxes_Internal(in *(FMatrix*)num, ref X, ref Y, ref Z);
				}
			}
		}
	}

	public unsafe static float Matrix_GetRotDeterminant(in FMatrix M)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_GetRotDeterminant_Internal(in *(FMatrix*)num);
	}

	public unsafe static FRotator Matrix_GetRotator(in FMatrix M)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_GetRotator_Internal(in *(FMatrix*)num);
	}

	public unsafe static FVector Matrix_GetOrigin(in FMatrix InMatrix)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = InMatrix;
		return __Matrix_GetOrigin_Internal(in *(FMatrix*)num);
	}

	public unsafe static float Matrix_GetMaximumAxisScale(in FMatrix M)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_GetMaximumAxisScale_Internal(in *(FMatrix*)num);
	}

	public unsafe static FMatrix Matrix_GetMatrixWithoutScale(in FMatrix M, float Tolerance = 0f)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_GetMatrixWithoutScale_Internal(in *(FMatrix*)num, Tolerance);
	}

	public unsafe static FMatrix Matrix_GetInverse(in FMatrix M)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_GetInverse_Internal(in *(FMatrix*)num);
	}

	public unsafe static bool Matrix_GetFrustumTopPlane(in FMatrix M, ref FPlane OutPlane)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = M;
		ref FPlane reference2 = ref *(FPlane*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = OutPlane;
		bool result = __Matrix_GetFrustumTopPlane_Internal(in reference, ref reference2);
		OutPlane = reference2;
		return result;
	}

	public unsafe static bool Matrix_GetFrustumRightPlane(in FMatrix M, ref FPlane OutPlane)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = M;
		ref FPlane reference2 = ref *(FPlane*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = OutPlane;
		bool result = __Matrix_GetFrustumRightPlane_Internal(in reference, ref reference2);
		OutPlane = reference2;
		return result;
	}

	public unsafe static bool Matrix_GetFrustumNearPlane(in FMatrix M, ref FPlane OutPlane)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = M;
		ref FPlane reference2 = ref *(FPlane*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = OutPlane;
		bool result = __Matrix_GetFrustumNearPlane_Internal(in reference, ref reference2);
		OutPlane = reference2;
		return result;
	}

	public unsafe static bool Matrix_GetFrustumLeftPlane(in FMatrix M, ref FPlane OutPlane)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = M;
		ref FPlane reference2 = ref *(FPlane*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = OutPlane;
		bool result = __Matrix_GetFrustumLeftPlane_Internal(in reference, ref reference2);
		OutPlane = reference2;
		return result;
	}

	public unsafe static bool Matrix_GetFrustumFarPlane(in FMatrix M, ref FPlane OutPlane)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = M;
		ref FPlane reference2 = ref *(FPlane*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = OutPlane;
		bool result = __Matrix_GetFrustumFarPlane_Internal(in reference, ref reference2);
		OutPlane = reference2;
		return result;
	}

	public unsafe static bool Matrix_GetFrustumBottomPlane(in FMatrix M, ref FPlane OutPlane)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = M;
		ref FPlane reference2 = ref *(FPlane*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = OutPlane;
		bool result = __Matrix_GetFrustumBottomPlane_Internal(in reference, ref reference2);
		OutPlane = reference2;
		return result;
	}

	public unsafe static float Matrix_GetDeterminant(in FMatrix M)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_GetDeterminant_Internal(in *(FMatrix*)num);
	}

	public unsafe static bool Matrix_ContainsNaN(in FMatrix M)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_ContainsNaN_Internal(in *(FMatrix*)num);
	}

	public unsafe static FMatrix Matrix_ConcatenateTranslation(in FMatrix M, FVector Translation)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_ConcatenateTranslation_Internal(in *(FMatrix*)num, Translation);
	}

	public unsafe static FMatrix Matrix_ApplyScale(in FMatrix M, float Scale)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = M;
		return __Matrix_ApplyScale_Internal(in *(FMatrix*)num, Scale);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float MapRangeUnclamped(float Value, float InRangeA, float InRangeB, float OutRangeA, float OutRangeB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float MapRangeClamped(float Value, float InRangeA, float InRangeB, float OutRangeA, float OutRangeB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble MakeVectorDouble(double X, double Y, double Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector4 MakeVector4(float X, float Y, float Z, float W);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble MakeVector2DDouble(double X, double Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D MakeVector2D(float X, float Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector MakeVector(float X, float Y, float Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FTransformDouble MakeTransformDouble(FVectorDouble Location, FRotator Rotation, FVector Scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FTransform MakeTransform(FVector Location, FRotator Rotation, FVector Scale);

	public static FTimespan MakeTimespan2(int Days, int Hours, int Minutes, int Seconds, int FractionNano)
	{
		return new FTimespan(__MakeTimespan2_Internal(Days, Hours, Minutes, Seconds, FractionNano), null);
	}

	public static FTimespan MakeTimespan(int Days, int Hours, int Minutes, int Seconds, int Milliseconds)
	{
		return new FTimespan(__MakeTimespan_Internal(Days, Hours, Minutes, Seconds, Milliseconds), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator MakeRotFromZY(in FVector Z, in FVector Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator MakeRotFromZX(in FVector Z, in FVector X);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator MakeRotFromZ(in FVector Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator MakeRotFromYZ(in FVector Y, in FVector Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator MakeRotFromYX(in FVector Y, in FVector X);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator MakeRotFromY(in FVector Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator MakeRotFromXZ(in FVector X, in FVector Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator MakeRotFromXY(in FVector X, in FVector Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator MakeRotFromX(in FVector X);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator MakeRotator(float Roll, float Pitch, float Yaw);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator MakeRotationFromAxes(FVector Forward, FVector Right, FVector Up);

	public unsafe static FTransform MakeRelativeTransform(in FTransform A, in FTransform RelativeTo)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = A;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = RelativeTo;
		return __MakeRelativeTransform_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRandomStream MakeRandomStream(int InitialSeed);

	public static FQualifiedFrameTime MakeQualifiedFrameTime(FFrameNumber? Frame, FFrameRate FrameRate, float SubFrame = 0f)
	{
		return new FQualifiedFrameTime(__MakeQualifiedFrameTime_Internal((Frame ?? new FFrameNumber()).NativePtr, FrameRate, SubFrame), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float MakePulsatingValue(float InCurrentTime, float InPulsesPerSecond = 1f, float InPhase = 0f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FPlane MakePlaneFromPointAndNormal(FVector Point, FVector Normal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FFrameRate MakeFrameRate(int Numerator, int Denominator = 1);

	public static FDateTime MakeDateTime(int Year, int Month, int Day, int Hour = 0, int Minute = 0, int Second = 0, int Millisecond = 0)
	{
		return new FDateTime(__MakeDateTime_Internal(Year, Month, Day, Hour, Minute, Second, Millisecond), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor MakeColor(float R, float G, float B, float A = 1f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FBox2D MakeBox2D(FVector2D Min, FVector2D Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FBox MakeBox(FVector Min, FVector Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Loge(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Log(float A, float Base = 1f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool LinePlaneIntersection_OriginNormal(in FVector LineStart, in FVector LineEnd, FVector PlaneOrigin, FVector PlaneNormal, ref float T, ref FVector Intersection);

	public unsafe static bool LinePlaneIntersection(in FVector LineStart, in FVector LineEnd, in FPlane APlane, ref float T, ref FVector Intersection)
	{
		ref FPlane reference = ref *(FPlane*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = APlane;
		fixed (float* ptr = &T)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &Intersection)
			{
				void* ptr4 = ptr3;
				return __LinePlaneIntersection_Internal(in LineStart, in LineEnd, in reference, ref T, ref Intersection);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColorLerpUsingHSV(FLinearColor A, FLinearColor B, float Alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColorLerp(FLinearColor A, FLinearColor B, float Alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColor_Yellow();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColor_White();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColor_Transparent();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FColor LinearColor_ToRGBE(FLinearColor InLinearColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColor_ToNewOpacity(FLinearColor InColor, float InOpacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LinearColor_SetTemperature(ref FLinearColor InOutColor, float InTemperature);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LinearColor_SetRGBA(ref FLinearColor InOutColor, float R, float G, float B, float A = 1f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LinearColor_SetRandomHue(ref FLinearColor InOutColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LinearColor_SetFromSRGB(ref FLinearColor InOutColor, in FColor InSRGB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LinearColor_SetFromPow22(ref FLinearColor InOutColor, in FColor InColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LinearColor_SetFromHSV(ref FLinearColor InOutColor, float H, float S, float V, float A = 1f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void LinearColor_Set(ref FLinearColor InOutColor, FLinearColor InColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColor_Red();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FColor LinearColor_QuantizeRound(FLinearColor InColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FColor LinearColor_Quantize(FLinearColor InColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool LinearColor_IsNearEqual(FLinearColor A, FLinearColor B, float Tolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColor_Green();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColor_Gray();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float LinearColor_GetMin(FLinearColor InColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float LinearColor_GetMax(FLinearColor InColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float LinearColor_GetLuminance(FLinearColor InColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float LinearColor_Distance(FLinearColor C1, FLinearColor C2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColor_Desaturated(FLinearColor InColor, float InDesaturation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColor_Blue();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor LinearColor_Black();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector LessLess_VectorRotator(FVector A, FRotator B);

	public static bool LessEqual_TimespanTimespan(FTimespan? A, FTimespan? B)
	{
		return __LessEqual_TimespanTimespan_Internal((A ?? new FTimespan()).NativePtr, (B ?? new FTimespan()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool LessEqual_IntInt(int A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool LessEqual_Int64Int64(long A, long B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool LessEqual_FloatFloat(float A, float B);

	public static bool LessEqual_DateTimeDateTime(FDateTime? A, FDateTime? B)
	{
		return __LessEqual_DateTimeDateTime_Internal((A ?? new FDateTime()).NativePtr, (B ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool LessEqual_ByteByte(byte A, byte B);

	public static bool Less_TimespanTimespan(FTimespan? A, FTimespan? B)
	{
		return __Less_TimespanTimespan_Internal((A ?? new FTimespan()).NativePtr, (B ?? new FTimespan()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Less_IntInt(int A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Less_Int64Int64(long A, long B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Less_FloatFloat(float A, float B);

	public static bool Less_DateTimeDateTime(FDateTime? A, FDateTime? B)
	{
		return __Less_DateTimeDateTime_Internal((A ?? new FDateTime()).NativePtr, (B ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Less_ByteByte(byte A, byte B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Lerp(float A, float B, float Alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsZero2D(in FVector2D A);

	public unsafe static bool IsPointInBoxWithTransform(FVector Point, in FTransform BoxWorldTransform, FVector BoxExtent)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = BoxWorldTransform;
		return __IsPointInBoxWithTransform_Internal(Point, in reference, BoxExtent);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsPointInBox(FVector Point, FVector BoxOrigin, FVector BoxExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsNearlyZero2D(in FVector2D A, float Tolerance = 0.0001f);

	public static bool IsMorning(FDateTime? A)
	{
		return __IsMorning_Internal((A ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsLeapYear(int Year);

	public static bool IsAfternoon(FDateTime? A)
	{
		return __IsAfternoon_Internal((A ?? new FDateTime()).NativePtr);
	}

	public unsafe static FTransform InvertTransform(in FTransform T)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = T;
		return __InvertTransform_Internal(in *(FTransform*)num);
	}

	public unsafe static FRotator InverseTransformRotation(in FTransform T, FRotator Rotation)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = T;
		return __InverseTransformRotation_Internal(in *(FTransform*)num, Rotation);
	}

	public unsafe static FVector InverseTransformLocation(in FTransform T, FVector Location)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = T;
		return __InverseTransformLocation_Internal(in *(FTransform*)num, Location);
	}

	public unsafe static FVector InverseTransformDirection(in FTransform T, FVector Direction)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = T;
		return __InverseTransformDirection_Internal(in *(FTransform*)num, Direction);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint IntPoint_Zero();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint IntPoint_Up();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint IntPoint_Right();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint IntPoint_One();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint IntPoint_Left();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint IntPoint_Down();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool InRange_IntInt(int Value, int Min, int Max, bool InclusiveMin = true, bool InclusiveMax = true);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool InRange_Int64Int64(long Value, long Min, long Max, bool InclusiveMin = true, bool InclusiveMax = true);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool InRange_FloatFloat(float Value, float Min, float Max, bool InclusiveMin = true, bool InclusiveMax = true);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Hypotenuse(float Width, float Height);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor HSVToRGBLinear(FLinearColor HSV);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void HSVToRGB_Vector(FLinearColor HSV, ref FLinearColor RGB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor HSVToRGB(float H, float S, float V, float A = 1f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GridSnap_Float(float Location, float GridSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector GreaterGreater_VectorRotator(FVector A, FRotator B);

	public static bool GreaterEqual_TimespanTimespan(FTimespan? A, FTimespan? B)
	{
		return __GreaterEqual_TimespanTimespan_Internal((A ?? new FTimespan()).NativePtr, (B ?? new FTimespan()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GreaterEqual_IntInt(int A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GreaterEqual_Int64Int64(long A, long B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GreaterEqual_FloatFloat(float A, float B);

	public static bool GreaterEqual_DateTimeDateTime(FDateTime? A, FDateTime? B)
	{
		return __GreaterEqual_DateTimeDateTime_Internal((A ?? new FDateTime()).NativePtr, (B ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GreaterEqual_ByteByte(byte A, byte B);

	public static bool Greater_TimespanTimespan(FTimespan? A, FTimespan? B)
	{
		return __Greater_TimespanTimespan_Internal((A ?? new FTimespan()).NativePtr, (B ?? new FTimespan()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Greater_IntInt(int A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Greater_Int64Int64(long A, long B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Greater_FloatFloat(float A, float B);

	public static bool Greater_DateTimeDateTime(FDateTime? A, FDateTime? B)
	{
		return __Greater_DateTimeDateTime_Internal((A ?? new FDateTime()).NativePtr, (B ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Greater_ByteByte(byte A, byte B);

	public static int GetYear(FDateTime? A)
	{
		return __GetYear_Internal((A ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetYawPitchFromVector(FVector InVec, ref float Yaw, ref float Pitch);

	public static FVector GetVectorArrayAverage(in TArray<FVector>? Vectors)
	{
		return __GetVectorArrayAverage_Internal((Vectors ?? new TArray<FVector>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector GetUpVector(FRotator InRot);

	public static float GetTotalSeconds(FTimespan? A)
	{
		return __GetTotalSeconds_Internal((A ?? new FTimespan()).NativePtr);
	}

	public static float GetTotalMinutes(FTimespan? A)
	{
		return __GetTotalMinutes_Internal((A ?? new FTimespan()).NativePtr);
	}

	public static float GetTotalMilliseconds(FTimespan? A)
	{
		return __GetTotalMilliseconds_Internal((A ?? new FTimespan()).NativePtr);
	}

	public static float GetTotalHours(FTimespan? A)
	{
		return __GetTotalHours_Internal((A ?? new FTimespan()).NativePtr);
	}

	public static float GetTotalDays(FTimespan? A)
	{
		return __GetTotalDays_Internal((A ?? new FTimespan()).NativePtr);
	}

	public static FTimespan GetTimeOfDay(FDateTime? A)
	{
		return new FTimespan(__GetTimeOfDay_Internal((A ?? new FDateTime()).NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetTAU();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetSlopeDegreeAngles(in FVector MyRightYAxis, in FVector FloorNormal, in FVector UpVector, ref float OutSlopePitchDegreeAngle, ref float OutSlopeRollDegreeAngle);

	public static int GetSeconds(FTimespan? A)
	{
		return __GetSeconds_Internal((A ?? new FTimespan()).NativePtr);
	}

	public static int GetSecond(FDateTime? A)
	{
		return __GetSecond_Internal((A ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetRotated2D(FVector2D A, float AngleDeg);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector GetRightVector(FRotator InRot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector GetReflectionVector(FVector Direction, FVector SurfaceNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetPointDistanceToSegment(FVector Point, FVector SegmentStart, FVector SegmentEnd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetPointDistanceToLine(FVector Point, FVector LineOrigin, FVector LineDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetPI();

	public static int GetMonth(FDateTime? A)
	{
		return __GetMonth_Internal((A ?? new FDateTime()).NativePtr);
	}

	public static int GetMinutes(FTimespan? A)
	{
		return __GetMinutes_Internal((A ?? new FTimespan()).NativePtr);
	}

	public static int GetMinute(FDateTime? A)
	{
		return __GetMinute_Internal((A ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetMinElement(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetMin2D(FVector2D A);

	public static int GetMilliseconds(FTimespan? A)
	{
		return __GetMilliseconds_Internal((A ?? new FTimespan()).NativePtr);
	}

	public static int GetMillisecond(FDateTime? A)
	{
		return __GetMillisecond_Internal((A ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetMaxElement(FVector A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetMax2D(FVector2D A);

	public static int GetHours(FTimespan? A)
	{
		return __GetHours_Internal((A ?? new FTimespan()).NativePtr);
	}

	public static int GetHour12(FDateTime? A)
	{
		return __GetHour12_Internal((A ?? new FDateTime()).NativePtr);
	}

	public static int GetHour(FDateTime? A)
	{
		return __GetHour_Internal((A ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector GetForwardVector(FRotator InRot);

	public static FTimespan GetDuration(FTimespan? A)
	{
		return new FTimespan(__GetDuration_Internal((A ?? new FTimespan()).NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector GetDirectionUnitVector(FVector From, FVector To);

	public static int GetDays(FTimespan? A)
	{
		return __GetDays_Internal((A ?? new FTimespan()).NativePtr);
	}

	public static int GetDayOfYear(FDateTime? A)
	{
		return __GetDayOfYear_Internal((A ?? new FDateTime()).NativePtr);
	}

	public static int GetDay(FDateTime? A)
	{
		return __GetDay_Internal((A ?? new FDateTime()).NativePtr);
	}

	public static FDateTime GetDate(FDateTime? A)
	{
		return new FDateTime(__GetDate_Internal((A ?? new FDateTime()).NativePtr), null);
	}

	public unsafe static void GetAzimuthAndElevation(FVector InDirection, in FTransform ReferenceFrame, ref float Azimuth, ref float Elevation)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = ReferenceFrame;
		fixed (float* ptr = &Azimuth)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &Elevation)
			{
				void* ptr4 = ptr3;
				__GetAzimuthAndElevation_Internal(InDirection, in reference, ref Azimuth, ref Elevation);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void GetAxes(FRotator A, ref FVector X, ref FVector Y, ref FVector Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetAbsMax2D(FVector2D A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D GetAbs2D(FVector2D A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float FWrap(float Value, float Min, float Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntVector FTruncVector(in FVector InVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long FTrunc64(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int FTrunc(float A);

	public static FTimespan FromSeconds(float Seconds)
	{
		return new FTimespan(__FromSeconds_Internal(Seconds), null);
	}

	public static FTimespan FromMinutes(float Minutes)
	{
		return new FTimespan(__FromMinutes_Internal(Minutes), null);
	}

	public static FTimespan FromMilliseconds(float Milliseconds)
	{
		return new FTimespan(__FromMilliseconds_Internal(Milliseconds), null);
	}

	public static FTimespan FromHours(float Hours)
	{
		return new FTimespan(__FromHours_Internal(Hours), null);
	}

	public static FTimespan FromDays(float Days)
	{
		return new FTimespan(__FromDays_Internal(Days), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Fraction(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int FMod(float Dividend, float Divisor, ref float Remainder);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float FMin(float A, float B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float FMax(float A, float B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float FixedTurn(float InCurrent, float InDesired, float InDeltaRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float FInterpTo_Constant(float Current, float Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float FInterpTo(float Current, float Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float FInterpEaseInOut(float A, float B, float Alpha, float Exponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void FindNearestPointsOnLineSegments(FVector Segment1Start, FVector Segment1End, FVector Segment2Start, FVector Segment2End, ref FVector Segment1Point, ref FVector Segment2Point);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator FindLookAtRotation(in FVector Start, in FVector Target);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector FindClosestPointOnSegment(FVector Point, FVector SegmentStart, FVector SegmentEnd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector FindClosestPointOnLine(FVector Point, FVector LineOrigin, FVector LineDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long FFloor64(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int FFloor(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float FClamp(float Value, float Min, float Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long FCeil64(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int FCeil(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Exp(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualExactly_VectorVector(FVector A, FVector B);

	public unsafe static bool EqualExactly_Vector4Vector4(in FVector4 A, in FVector4 B)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __EqualExactly_Vector4Vector4_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualExactly_Vector2DVector2D(FVector2D A, FVector2D B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_VectorVector(FVector A, FVector B, float ErrorTolerance = 0.0001f);

	public unsafe static bool EqualEqual_Vector4Vector4(in FVector4 A, in FVector4 B, float ErrorTolerance = 0.0001f)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __EqualEqual_Vector4Vector4_Internal(in reference, in reference2, ErrorTolerance);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_Vector2DVector2D(FVector2D A, FVector2D B, float ErrorTolerance = 0.0001f);

	public unsafe static bool EqualEqual_TransformTransform(in FTransform A, in FTransform B)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = A;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = B;
		return __EqualEqual_TransformTransform_Internal(in reference, in reference2);
	}

	public static bool EqualEqual_TimespanTimespan(FTimespan? A, FTimespan? B)
	{
		return __EqualEqual_TimespanTimespan_Internal((A ?? new FTimespan()).NativePtr, (B ?? new FTimespan()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_RotatorRotator(FRotator A, FRotator B, float ErrorTolerance = 0.0001f);

	public unsafe static bool EqualEqual_QuatQuat(in FQuat A, in FQuat B, float Tolerance = 0.0001f)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FQuat reference2 = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __EqualEqual_QuatQuat_Internal(in reference, in reference2, Tolerance);
	}

	public static bool EqualEqual_ObjectObject(UObject? A, UObject? B)
	{
		return __EqualEqual_ObjectObject_Internal(A?.NativePtr ?? IntPtr.Zero, B?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_NameName(FName A, FName B);

	public unsafe static bool EqualEqual_MatrixMatrix(in FMatrix A, in FMatrix B, float Tolerance = 0.0001f)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = A;
		ref FMatrix reference2 = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference2 = B;
		return __EqualEqual_MatrixMatrix_Internal(in reference, in reference2, Tolerance);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_LinearColorLinearColor(FLinearColor A, FLinearColor B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_IntInt(int A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_Int64Int64(long A, long B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_FloatFloat(float A, float B);

	public static bool EqualEqual_DateTimeDateTime(FDateTime? A, FDateTime? B)
	{
		return __EqualEqual_DateTimeDateTime_Internal((A ?? new FDateTime()).NativePtr, (B ?? new FDateTime()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_ClassClass(UClassStackOnlyPtr A, UClassStackOnlyPtr B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_ByteByte(byte A, byte B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool EqualEqual_BoolBool(bool A, bool B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Equal_IntPointIntPoint(FIntPoint A, FIntPoint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Ease(float A, float B, float Alpha, EEasingFunc EasingFunc, float BlendExp = 2f, int Steps = 2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector DynamicWeightedMovingAverage_FVector(FVector CurrentSample, FVector PreviousSample, float MaxDistance, float MinWeight, float MaxWeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator DynamicWeightedMovingAverage_FRotator(FRotator CurrentSample, FRotator PreviousSample, float MaxDistance, float MinWeight, float MaxWeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float DynamicWeightedMovingAverage_Float(float CurrentSample, float PreviousSample, float MaxDistance, float MinWeight, float MaxWeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float DotProduct2D(FVector2D A, FVector2D B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Dot_VectorVector(FVector A, FVector B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Divide_VectorVector(FVector A, FVector? B = null);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Divide_VectorInt(FVector A, int B = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Divide_VectorFloat(FVector A, float B = 1f);

	public unsafe static FVector4 Divide_Vector4Vector4(in FVector4 A, in FVector4 B)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __Divide_Vector4Vector4_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Divide_Vector2DVector2D(FVector2D A, FVector2D B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Divide_Vector2DFloat(FVector2D A, float B = 1f);

	public static FTimespan Divide_TimespanFloat(FTimespan? A, float Scalar)
	{
		return new FTimespan(__Divide_TimespanFloat_Internal((A ?? new FTimespan()).NativePtr, Scalar), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor Divide_LinearColorLinearColor(FLinearColor A, FLinearColor B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint Divide_IntPointIntPoint(FIntPoint A, FIntPoint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint Divide_IntPointInt(FIntPoint A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Divide_IntInt(int A, int B = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long Divide_Int64Int64(long A, long B = 1L);

	[SkipLocalsInit]
	public unsafe static float Divide_FloatFloat(float A, float B = 1f)
	{
		__Divide_FloatFloat_FunctionParams* ptr = (__Divide_FloatFloat_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Divide_FloatFloat_NativeFunctionPtr, ptr);
		ptr->A = A;
		ptr->B = B;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Divide_FloatFloat_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte Divide_ByteByte(byte A, byte B = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float DistanceSquared2D(FVector2D V1, FVector2D V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Distance2D(FVector2D V1, FVector2D V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float DegTan(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float DegSin(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float DegreesToRadians(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float DegCos(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float DegAtan2(float Y, float X);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float DegAtan(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float DegAsin(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float DegAcos(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int DaysInYear(int Year);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int DaysInMonth(int Year, int Month);

	public static FDateTime DateTimeMinValue()
	{
		return new FDateTime(__DateTimeMinValue_Internal(), null);
	}

	public static FDateTime DateTimeMaxValue()
	{
		return new FDateTime(__DateTimeMaxValue_Internal(), null);
	}

	public unsafe static bool DateTimeFromString(string DateTimeString, ref FDateTime? Result)
	{
		FString DateTimeString2 = FString.AllocTemp(DateTimeString);
		bool result = __DateTimeFromString_Internal(in DateTimeString2, (Result ?? new FDateTime()).NativePtr);
		FString.NativeDestruct(&DateTimeString2);
		return result;
	}

	public unsafe static bool DateTimeFromIsoString(string IsoString, ref FDateTime? Result)
	{
		FString IsoString2 = FString.AllocTemp(IsoString);
		bool result = __DateTimeFromIsoString_Internal(in IsoString2, (Result ?? new FDateTime()).NativePtr);
		FString.NativeDestruct(&IsoString2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_VSizeXYSquared(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_VSizeXY(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_VSizeSquared(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_VSize2DSquared(FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_VSize2D(FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_VSize(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_VLerp(FVectorDouble A, FVectorDouble B, double Alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_VInterpTo_Constant(FVectorDouble Current, FVectorDouble Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_VInterpTo(FVectorDouble Current, FVectorDouble Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_Zero();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_Up();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_Right();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_One();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_Normal2D(FVectorDouble A, double Tolerance = 0.0001);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_Left();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_Vector_IsZero(in FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Vector_HeadingAngle(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_GetSignVector(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Vector_GetAbsMin(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Vector_GetAbsMax(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_GetAbs(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_Forward();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_Down();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Vector_DistanceSquared(FVectorDouble V1, FVectorDouble V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Vector_Distance2D(FVectorDouble V1, FVectorDouble V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Vector_Distance(FVectorDouble V1, FVectorDouble V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Vector_CosineAngle2D(FVectorDouble A, FVectorDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_ClampSizeMax(FVectorDouble A, double Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Vector_Backward();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Vector2DInterpTo_Constant(FVector2DDouble Current, FVector2DDouble Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Vector2DInterpTo(FVector2DDouble Current, FVector2DDouble Target, float DeltaTime, float InterpSpeed);

	public unsafe static FRotator D_TransformRotation(in FTransformDouble T, FRotator Rotation)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FTransformDouble*)num = T;
		return __D_TransformRotation_Internal(in *(FTransformDouble*)num, Rotation);
	}

	public unsafe static FVectorDouble D_TransformLocation(in FTransformDouble T, FVectorDouble Location)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FTransformDouble*)num = T;
		return __D_TransformLocation_Internal(in *(FTransformDouble*)num, Location);
	}

	public unsafe static FVectorDouble D_TransformDirection(in FTransformDouble T, FVectorDouble Direction)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FTransformDouble*)num = T;
		return __D_TransformDirection_Internal(in *(FTransformDouble*)num, Direction);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_ToSign2D(FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_ToRounded2D(FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void D_ToDirectionAndLength2D(FVector2DDouble A, ref FVector2DDouble OutDir, ref double OutLength);

	public unsafe static FTransformDouble D_TLerp(in FTransformDouble A, in FTransformDouble B, float Alpha, ELerpInterpolationMode InterpMode = ELerpInterpolationMode.QuatInterp)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = A;
		ref FTransformDouble reference2 = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference2 = B;
		return __D_TLerp_Internal(in reference, in reference2, Alpha, InterpMode);
	}

	public unsafe static FTransformDouble D_TInterpTo(in FTransformDouble Current, in FTransformDouble Target, float DeltaTime, float InterpSpeed)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Current;
		ref FTransformDouble reference2 = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference2 = Target;
		return __D_TInterpTo_Internal(in reference, in reference2, DeltaTime, InterpSpeed);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Tan(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Subtract_VectorVector(FVectorDouble A, FVectorDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Subtract_VectorFloat(FVectorDouble A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Subtract_Vector2DVector2D(FVector2DDouble A, FVector2DDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Subtract_Vector2DFloat(FVector2DDouble A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Subtract_FloatFloat(double A, double B = 1.0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Square(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Sqrt(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Spherical2DToUnitCartesian(FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Sin(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_SignOfFloat(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void D_Set2D(ref FVector2DDouble A, double X, double Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_SelectVector(FVectorDouble A, FVectorDouble B, bool bPickA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_SafeDivide(double A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long D_Round64(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int D_Round(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_RotatorFromAxisAndAngle(FVectorDouble Axis, float Angle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_RotateAngleAxis(FVectorDouble InVect, float AngleDeg, FVectorDouble Axis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_RandomPointInBoundingBox(FVectorDouble Origin, FVectorDouble BoxExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_RandomFloatInRange(double Min, double Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_RandomFloat();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_RandomBoolWithWeight(double Weight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_RadiansToDegrees(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_ProjectVectorOnToVector(FVectorDouble V, FVectorDouble Target);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_ProjectVectorOnToPlane(FVectorDouble V, FVectorDouble PlaneNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_ProjectPointOnToPlane(FVectorDouble Point, FVectorDouble PlaneBase, FVectorDouble PlaneNormal);

	[SkipLocalsInit]
	public unsafe static double D_Percent_FloatFloat(double A, double B = 1.0)
	{
		__D_Percent_FloatFloat_FunctionParams* ptr = (__D_Percent_FloatFloat_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__D_Percent_FloatFloat_NativeFunctionPtr, ptr);
		ptr->A = A;
		ptr->B = B;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __D_Percent_FloatFloat_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_NotEqualExactly_VectorVector(FVectorDouble A, FVectorDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_NotEqualExactly_Vector2DVector2D(FVector2DDouble A, FVector2DDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_NotEqual_VectorVector(FVectorDouble A, FVectorDouble B, float ErrorTolerance = 0.0001f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_NotEqual_Vector2DVector2D(FVector2DDouble A, FVector2DDouble B, double ErrorTolerance = 0.0001);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_NotEqual_FloatFloat(double A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_NormalSafe2D(FVector2DDouble A, double Tolerance = 0.0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_NormalizeToRange(double Value, double RangeMin, double RangeMax);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void D_Normalize2D(ref FVector2DDouble A, double Tolerance = 0.0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Normal2D(FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Normal(FVectorDouble A, double Tolerance = 0.0001);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_NegateVector(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Negated2D(in FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_NearlyEqual_FloatFloat(double A, double B, double ErrorTolerance = 1E-06);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_MultiplyMultiply_FloatFloat(double Base, double Exp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_MultiplyByPi(double Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Multiply_VectorVector(FVectorDouble A, FVectorDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Multiply_VectorInt(FVectorDouble A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Multiply_VectorFloat(FVectorDouble A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Multiply_Vector2DVector2D(FVector2DDouble A, FVector2DDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Multiply_Vector2DFloat(FVector2DDouble A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Multiply_IntFloat(int A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Multiply_FloatFloat(double A, double B);

	public unsafe static void D_MinOfFloatArray(in TArray<double>? FloatArray, ref int IndexOfMinValue, ref double MinValue)
	{
		fixed (int* ptr = &IndexOfMinValue)
		{
			void* ptr2 = ptr;
			fixed (double* ptr3 = &MinValue)
			{
				void* ptr4 = ptr3;
				__D_MinOfFloatArray_Internal((FloatArray ?? new TArray<double>()).NativePtr, ref IndexOfMinValue, ref MinValue);
			}
		}
	}

	public unsafe static void D_MaxOfFloatArray(in TArray<double>? FloatArray, ref int IndexOfMaxValue, ref double MaxValue)
	{
		fixed (int* ptr = &IndexOfMaxValue)
		{
			void* ptr2 = ptr;
			fixed (double* ptr3 = &MaxValue)
			{
				void* ptr4 = ptr3;
				__D_MaxOfFloatArray_Internal((FloatArray ?? new TArray<double>()).NativePtr, ref IndexOfMaxValue, ref MaxValue);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_MapRangeUnclamped(double Value, double InRangeA, double InRangeB, double OutRangeA, double OutRangeB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_MapRangeClamped(double Value, double InRangeA, double InRangeB, double OutRangeA, double OutRangeB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_MakeRotFromZY(in FVectorDouble Z, in FVectorDouble Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_MakeRotFromZX(in FVectorDouble Z, in FVectorDouble X);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_MakeRotFromZ(in FVectorDouble Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_MakeRotFromYZ(in FVectorDouble Y, in FVectorDouble Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_MakeRotFromYX(in FVectorDouble Y, in FVectorDouble X);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_MakeRotFromY(in FVectorDouble Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_MakeRotFromXZ(in FVectorDouble X, in FVectorDouble Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_MakeRotFromXY(in FVectorDouble X, in FVectorDouble Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_MakeRotFromX(in FVectorDouble X);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_MakeRotationFromAxes(FVectorDouble Forward, FVectorDouble Right, FVectorDouble Up);

	public unsafe static FTransformDouble D_MakeRelativeTransform(in FTransformDouble A, in FTransformDouble RelativeTo)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = A;
		ref FTransformDouble reference2 = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference2 = RelativeTo;
		return __D_MakeRelativeTransform_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_MakePulsatingValue(double InCurrentTime, double InPulsesPerSecond = 1.0, double InPhase = 0.0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Loge(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Log(double A, double Base = 1.0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_LessEqual_FloatFloat(double A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_Less_FloatFloat(double A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Lerp(double A, double B, double Alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_IsZero2D(in FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_IsNearlyZero2D(in FVector2DDouble A, double Tolerance = 0.0001);

	public unsafe static FTransformDouble D_InvertTransform(in FTransformDouble T)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FTransformDouble*)num = T;
		return __D_InvertTransform_Internal(in *(FTransformDouble*)num);
	}

	public unsafe static FRotator D_InverseTransformRotation(in FTransformDouble T, FRotator Rotation)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FTransformDouble*)num = T;
		return __D_InverseTransformRotation_Internal(in *(FTransformDouble*)num, Rotation);
	}

	public unsafe static FVectorDouble D_InverseTransformLocation(in FTransformDouble T, FVectorDouble Location)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FTransformDouble*)num = T;
		return __D_InverseTransformLocation_Internal(in *(FTransformDouble*)num, Location);
	}

	public unsafe static FVectorDouble D_InverseTransformDirection(in FTransformDouble T, FVectorDouble Direction)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FTransformDouble*)num = T;
		return __D_InverseTransformDirection_Internal(in *(FTransformDouble*)num, Direction);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_InRange_FloatFloat(double Value, double Min, double Max, bool InclusiveMin = true, bool InclusiveMax = true);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Hypotenuse(double Width, double Height);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_GridSnap_Float(double Location, double GridSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_GreaterGreater_VectorRotator(FVectorDouble A, FRotator B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_GreaterEqual_FloatFloat(double A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_Greater_FloatFloat(double A, double B);

	public static FVectorDouble D_GetVectorArrayAverage(in TArray<FVectorDouble>? Vectors)
	{
		return __D_GetVectorArrayAverage_Internal((Vectors ?? new TArray<FVectorDouble>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_GetUpVector(FRotator InRot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_GetTAU();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_GetRotated2D(FVector2DDouble A, double AngleDeg);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_GetRightVector(FRotator InRot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_GetPI();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_GetMinElement(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_GetMin2D(FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_GetMaxElement(FVectorDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_GetMax2D(FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_GetForwardVector(FRotator InRot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_GetDirectionUnitVector(FVectorDouble From, FVectorDouble To);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_GetAbsMax2D(FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_GetAbs2D(FVector2DDouble A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_FWrap(double Value, double Min, double Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntVector D_FTruncVector(in FVectorDouble InVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long D_FTrunc64(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int D_FTrunc(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Fraction(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int D_FMod(double Dividend, double Divisor, ref double Remainder);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_FMin(double A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_FMax(double A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_FixedTurn(double InCurrent, double InDesired, double InDeltaRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_FInterpTo_Constant(double Current, double Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_FInterpTo(double Current, double Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_FInterpEaseInOut(double A, double B, double Alpha, double Exponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator D_FindLookAtRotation(in FVectorDouble Start, in FVectorDouble Target);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_FindClosestPointOnSegment(FVectorDouble Point, FVectorDouble SegmentStart, FVectorDouble SegmentEnd);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_FindClosestPointOnLine(FVectorDouble Point, FVectorDouble LineOrigin, FVectorDouble LineDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long D_FFloor64(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int D_FFloor(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_FClamp(double Value, double Min, double Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long D_FCeil64(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int D_FCeil(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Exp(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_EqualExactly_VectorVector(FVectorDouble A, FVectorDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_EqualExactly_Vector2DVector2D(FVector2DDouble A, FVector2DDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_EqualEqual_VectorVector(FVectorDouble A, FVectorDouble B, double ErrorTolerance = 0.0001);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_EqualEqual_Vector2DVector2D(FVector2DDouble A, FVector2DDouble B, double ErrorTolerance = 0.0001);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool D_EqualEqual_FloatFloat(double A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Ease(double A, double B, double Alpha, EEasingFunc EasingFunc, double BlendExp = 2.0, int Steps = 2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_DotProduct2D(FVector2DDouble A, FVector2DDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Dot_VectorVector(FVectorDouble A, FVectorDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Divide_VectorVector(FVectorDouble A, FVectorDouble? B = null);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Divide_VectorFloat(FVectorDouble A, double B = 1.0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Divide_Vector2DVector2D(FVector2DDouble A, FVector2DDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Divide_Vector2DFloat(FVector2DDouble A, double B = 1.0);

	[SkipLocalsInit]
	public unsafe static double D_Divide_FloatFloat(double A, double B = 1.0)
	{
		__D_Divide_FloatFloat_FunctionParams* ptr = (__D_Divide_FloatFloat_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__D_Divide_FloatFloat_NativeFunctionPtr, ptr);
		ptr->A = A;
		ptr->B = B;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __D_Divide_FloatFloat_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_DistanceSquared2D(FVector2DDouble V1, FVector2DDouble V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Distance2D(FVector2DDouble V1, FVector2DDouble V2);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_DegTan(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_DegSin(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_DegreesToRadians(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_DegCos(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_DegAtan2(double Y, double X);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_DegAtan(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_DegAsin(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_DegAcos(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_CrossProduct2D(FVector2DDouble A, FVector2DDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Cross_VectorVector(FVectorDouble A, FVectorDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Cos(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Conv_VectorToVector2D(FVectorDouble InVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FTransformDouble D_Conv_VectorToTransform(FVectorDouble InLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Conv_Vector2DToVector(FVector2DDouble InVector2D, double Z = 0.0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint D_Conv_Vector2DToIntPoint(FVector2DDouble InVector2D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Conv_IntToFloat(int InInt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Conv_FloatToVector(double InFloat);

	public unsafe static FTransformDouble D_ComposeTransforms(in FTransformDouble A, in FTransformDouble B)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = A;
		ref FTransformDouble reference2 = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference2 = B;
		return __D_ComposeTransforms_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_ClampVectorSize(FVectorDouble A, double Min, double Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_ClampAxes2D(FVector2DDouble A, double MinAxisVal, double MaxAxisVal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_ClampAngle(double AngleDegrees, double MinAngleDegrees, double MaxAngleDegrees);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Atan2(double Y, double X);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Atan(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Asin(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Add_VectorVector(FVectorDouble A, FVectorDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble D_Add_VectorFloat(FVectorDouble A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Add_Vector2DVector2D(FVector2DDouble A, FVector2DDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2DDouble D_Add_Vector2DFloat(FVector2DDouble A, double B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Add_FloatFloat(double A, double B = 1.0);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Acos(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double D_Abs(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float CrossProduct2D(FVector2D A, FVector2D B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Cross_VectorVector(FVector A, FVector B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector CreateVectorFromYawPitch(float Yaw, float Pitch, float Length = 1f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Cos(float A);

	public unsafe static FTransform ConvertTransformToRelative(in FTransform Transform, in FTransform ParentTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = Transform;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = ParentTransform;
		return __ConvertTransformToRelative_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVectorDouble Conv_VectorToVectorDouble(FVector InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Conv_VectorToVector2D(FVector InVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FTransform Conv_VectorToTransform(FVector InLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator Conv_VectorToRotator(FVector InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FQuat Conv_VectorToQuaternion(FVector InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor Conv_VectorToLinearColor(FVector InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Conv_VectorDoubleToVector(FVectorDouble InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator Conv_VectorDoubleToRotator(FVectorDouble InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor Conv_VectorDoubleToLinearColor(FVectorDouble InVec);

	public unsafe static FVector Conv_Vector4ToVector(in FVector4 InVector4)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = InVector4;
		return __Conv_Vector4ToVector_Internal(in *(FVector4*)num);
	}

	public unsafe static FRotator Conv_Vector4ToRotator(in FVector4 InVec)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = InVec;
		return __Conv_Vector4ToRotator_Internal(in *(FVector4*)num);
	}

	public unsafe static FQuat Conv_Vector4ToQuaternion(in FVector4 InVec)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = InVec;
		return __Conv_Vector4ToQuaternion_Internal(in *(FVector4*)num);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Conv_Vector2DToVector(FVector2D InVector2D, float Z = 0f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint Conv_Vector2DToIntPoint(FVector2D InVector2D);

	public unsafe static FTransformDouble Conv_TransformToTransformDouble(FTransform InT)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = InT;
		return __Conv_TransformToTransformDouble_Internal(in *(FTransform*)num);
	}

	public unsafe static FMatrix Conv_TransformToMatrix(in FTransform Transform)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = Transform;
		return __Conv_TransformToMatrix_Internal(in *(FTransform*)num);
	}

	public unsafe static FTransform Conv_TransformDoubleToTransform(FTransformDouble InT)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FTransformDouble*)num = InT;
		return __Conv_TransformDoubleToTransform_Internal(in *(FTransformDouble*)num);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Conv_RotatorToVector(FRotator InRot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FTransform Conv_RotatorToTransform(in FRotator InRotator);

	public unsafe static FTransform Conv_MatrixToTransform(in FMatrix InMatrix)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = InMatrix;
		return __Conv_MatrixToTransform_Internal(in *(FMatrix*)num);
	}

	public unsafe static FRotator Conv_MatrixToRotator(in FMatrix InMatrix)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FMatrix*)num = InMatrix;
		return __Conv_MatrixToRotator_Internal(in *(FMatrix*)num);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Conv_LinearColorToVector(FLinearColor InLinearColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FColor Conv_LinearColorToColor(FLinearColor InLinearColor, bool InUseSRGB = true);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Conv_IntVectorToVector(in FIntVector InIntVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntVector Conv_IntToIntVector(int InInt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long Conv_IntToInt64(int InInt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Conv_IntToFloat(int InInt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte Conv_IntToByte(int InInt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool Conv_IntToBool(int InInt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Conv_IntPointToVector2D(FIntPoint InIntPoint);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Conv_Int64ToInt(long InInt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte Conv_Int64ToByte(long InInt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Conv_FloatToVector(float InFloat);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor Conv_FloatToLinearColor(float InFloat);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double Conv_FloatToDouble(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Conv_DoubleToFloat(double A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor Conv_ColorToLinearColor(FColor InColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Conv_ByteToInt(byte InByte);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Conv_ByteToFloat(byte InByte);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Conv_BoolToInt(bool InBool);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Conv_BoolToFloat(bool InBool);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte Conv_BoolToByte(bool InBool);

	public unsafe static FTransform ComposeTransforms(in FTransform A, in FTransform B)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = A;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = B;
		return __ComposeTransforms_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FRotator ComposeRotators(FRotator A, FRotator B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool ClassIsChildOf(UClassStackOnlyPtr TestClass, UClassStackOnlyPtr ParentClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector ClampVectorSize(FVector A, float Min, float Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long ClampInt64(long Value, long Min, long Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float ClampAxis(float Angle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D ClampAxes2D(FVector2D A, float MinAxisVal, float MaxAxisVal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float ClampAngle(float AngleDegrees, float MinAngleDegrees, float MaxAngleDegrees);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Clamp(int Value, int Min, int Max);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor CInterpTo(FLinearColor Current, FLinearColor Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BreakVectorDouble(FVectorDouble InVec, ref double X, ref double Y, ref double Z);

	public unsafe static void BreakVector4(in FVector4 InVec, ref float X, ref float Y, ref float Z, ref float W)
	{
		nuint num = (nuint)(((long)stackalloc byte[31] + 15L) & -16);
		*(FVector4*)num = InVec;
		fixed (float* ptr = &X)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &Y)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &Z)
				{
					void* ptr6 = ptr5;
					fixed (float* ptr7 = &W)
					{
						void* ptr8 = ptr7;
						__BreakVector4_Internal(in *(FVector4*)num, ref X, ref Y, ref Z, ref W);
					}
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BreakVector2DDouble(FVector2DDouble InVec, ref double X, ref double Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BreakVector2D(FVector2D InVec, ref float X, ref float Y);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BreakVector(FVector InVec, ref float X, ref float Y, ref float Z);

	public unsafe static void BreakTransformDouble(in FTransformDouble InTransform, ref FVectorDouble Location, ref FRotator Rotation, ref FVector Scale)
	{
		nuint num = (nuint)(((long)stackalloc byte[79] + 15L) & -16);
		*(FTransformDouble*)num = InTransform;
		fixed (FVectorDouble* ptr = &Location)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &Rotation)
			{
				void* ptr4 = ptr3;
				fixed (FVector* ptr5 = &Scale)
				{
					void* ptr6 = ptr5;
					__BreakTransformDouble_Internal(in *(FTransformDouble*)num, ref Location, ref Rotation, ref Scale);
				}
			}
		}
	}

	public unsafe static void BreakTransform(in FTransform InTransform, ref FVector Location, ref FRotator Rotation, ref FVector Scale)
	{
		nuint num = (nuint)(((long)stackalloc byte[63] + 15L) & -16);
		*(FTransform*)num = InTransform;
		fixed (FVector* ptr = &Location)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &Rotation)
			{
				void* ptr4 = ptr3;
				fixed (FVector* ptr5 = &Scale)
				{
					void* ptr6 = ptr5;
					__BreakTransform_Internal(in *(FTransform*)num, ref Location, ref Rotation, ref Scale);
				}
			}
		}
	}

	public unsafe static void BreakTimespan2(FTimespan? InTimespan, ref int Days, ref int Hours, ref int Minutes, ref int Seconds, ref int FractionNano)
	{
		fixed (int* ptr = &Days)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &Hours)
			{
				void* ptr4 = ptr3;
				fixed (int* ptr5 = &Minutes)
				{
					void* ptr6 = ptr5;
					fixed (int* ptr7 = &Seconds)
					{
						void* ptr8 = ptr7;
						fixed (int* ptr9 = &FractionNano)
						{
							void* ptr10 = ptr9;
							__BreakTimespan2_Internal((InTimespan ?? new FTimespan()).NativePtr, ref Days, ref Hours, ref Minutes, ref Seconds, ref FractionNano);
						}
					}
				}
			}
		}
	}

	public unsafe static void BreakTimespan(FTimespan? InTimespan, ref int Days, ref int Hours, ref int Minutes, ref int Seconds, ref int Milliseconds)
	{
		fixed (int* ptr = &Days)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &Hours)
			{
				void* ptr4 = ptr3;
				fixed (int* ptr5 = &Minutes)
				{
					void* ptr6 = ptr5;
					fixed (int* ptr7 = &Seconds)
					{
						void* ptr8 = ptr7;
						fixed (int* ptr9 = &Milliseconds)
						{
							void* ptr10 = ptr9;
							__BreakTimespan_Internal((InTimespan ?? new FTimespan()).NativePtr, ref Days, ref Hours, ref Minutes, ref Seconds, ref Milliseconds);
						}
					}
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BreakRotIntoAxes(in FRotator InRot, ref FVector X, ref FVector Y, ref FVector Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BreakRotator(FRotator InRot, ref float Roll, ref float Pitch, ref float Yaw);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BreakRandomStream(in FRandomStream InRandomStream, ref int InitialSeed);

	public unsafe static void BreakQualifiedFrameTime(in FQualifiedFrameTime? InFrameTime, ref FFrameNumber? Frame, ref FFrameRate FrameRate, ref float SubFrame)
	{
		fixed (FFrameRate* ptr = &FrameRate)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &SubFrame)
			{
				void* ptr4 = ptr3;
				__BreakQualifiedFrameTime_Internal((InFrameTime ?? new FQualifiedFrameTime()).NativePtr, (Frame ?? new FFrameNumber()).NativePtr, ref FrameRate, ref SubFrame);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BreakFrameRate(in FFrameRate InFrameRate, ref int Numerator, ref int Denominator);

	public unsafe static void BreakDateTime(FDateTime? InDateTime, ref int Year, ref int Month, ref int Day, ref int Hour, ref int Minute, ref int Second, ref int Millisecond)
	{
		fixed (int* ptr = &Year)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &Month)
			{
				void* ptr4 = ptr3;
				fixed (int* ptr5 = &Day)
				{
					void* ptr6 = ptr5;
					fixed (int* ptr7 = &Hour)
					{
						void* ptr8 = ptr7;
						fixed (int* ptr9 = &Minute)
						{
							void* ptr10 = ptr9;
							fixed (int* ptr11 = &Second)
							{
								void* ptr12 = ptr11;
								fixed (int* ptr13 = &Millisecond)
								{
									void* ptr14 = ptr13;
									__BreakDateTime_Internal((InDateTime ?? new FDateTime()).NativePtr, ref Year, ref Month, ref Day, ref Hour, ref Minute, ref Second, ref Millisecond);
								}
							}
						}
					}
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void BreakColor(FLinearColor InColor, ref float R, ref float G, ref float B, ref float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool BooleanXOR(bool A, bool B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool BooleanOR(bool A, bool B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool BooleanNOR(bool A, bool B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool BooleanNAND(bool A, bool B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool BooleanAND(bool A, bool B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte BMin(byte A, byte B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte BMax(byte A, byte B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Atan2(float Y, float X);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Atan(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Asin(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int And_IntInt(int A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long And_Int64Int64(long A, long B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Add_VectorVector(FVector A, FVector B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Add_VectorInt(FVector A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector Add_VectorFloat(FVector A, float B);

	public unsafe static FVector4 Add_Vector4Vector4(in FVector4 A, in FVector4 B)
	{
		ref FVector4 reference = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FVector4 reference2 = ref *(FVector4*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __Add_Vector4Vector4_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Add_Vector2DVector2D(FVector2D A, FVector2D B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FVector2D Add_Vector2DFloat(FVector2D A, float B);

	public static FTimespan Add_TimespanTimespan(FTimespan? A, FTimespan? B)
	{
		return new FTimespan(__Add_TimespanTimespan_Internal((A ?? new FTimespan()).NativePtr, (B ?? new FTimespan()).NativePtr), null);
	}

	public unsafe static FQuat Add_QuatQuat(in FQuat A, in FQuat B)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = A;
		ref FQuat reference2 = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference2 = B;
		return __Add_QuatQuat_Internal(in reference, in reference2);
	}

	public unsafe static FMatrix Add_MatrixMatrix(in FMatrix A, in FMatrix B)
	{
		ref FMatrix reference = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = A;
		ref FMatrix reference2 = ref *(FMatrix*)(((long)stackalloc byte[79] + 15L) & -16);
		reference2 = B;
		return __Add_MatrixMatrix_Internal(in reference, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FLinearColor Add_LinearColorLinearColor(FLinearColor A, FLinearColor B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint Add_IntPointIntPoint(FIntPoint A, FIntPoint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern FIntPoint Add_IntPointInt(FIntPoint A, int B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Add_IntInt(int A, int B = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long Add_Int64Int64(long A, long B = 1L);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Add_FloatFloat(float A, float B = 1f);

	public static FDateTime Add_DateTimeTimespan(FDateTime? A, FTimespan? B)
	{
		return new FDateTime(__Add_DateTimeTimespan_Internal((A ?? new FDateTime()).NativePtr, (B ?? new FTimespan()).NativePtr), null);
	}

	public static FDateTime Add_DateTimeDateTime(FDateTime? A, FDateTime? B)
	{
		return new FDateTime(__Add_DateTimeDateTime_Internal((A ?? new FDateTime()).NativePtr, (B ?? new FDateTime()).NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern byte Add_ByteByte(byte A, byte B = 1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Acos(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern long Abs_Int64(long A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern int Abs_Int(int A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float Abs(float A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __WD_WorldToLocal_Internal(nint WorldContextObject, FVectorDouble InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __WD_TransformToTransformDouble_Internal(nint WorldContextObject, in FTransform InT);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __WD_TransformDoubleToTransform_Internal(nint WorldContextObject, in FTransformDouble InT);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __WD_LocalToWorld_Internal(nint WorldContextObject, FVector InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Vector_MirrorByPlane_Internal(FVector A, in FPlane InPlane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Vector4_SizeSquared3_Internal(in FVector4 A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Vector4_SizeSquared_Internal(in FVector4 A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Vector4_Size3_Internal(in FVector4 A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Vector4_Size_Internal(in FVector4 A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Vector4_Set_Internal(ref FVector4 A, float X, float Y, float Z, float W);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Vector4_NormalUnsafe3_Internal(in FVector4 A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Vector4_Normalize3_Internal(ref FVector4 A, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Vector4_Normal3_Internal(in FVector4 A, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Vector4_Negated_Internal(in FVector4 A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Vector4_MirrorByVector3_Internal(in FVector4 Direction, in FVector4 SurfaceNormal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Vector4_IsZero_Internal(in FVector4 A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Vector4_IsUnit3_Internal(in FVector4 A, float SquaredLenthTolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Vector4_IsNormal3_Internal(in FVector4 A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Vector4_IsNearlyZero3_Internal(in FVector4 A, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Vector4_IsNAN_Internal(in FVector4 A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Vector4_DotProduct3_Internal(in FVector4 A, in FVector4 B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Vector4_DotProduct_Internal(in FVector4 A, in FVector4 B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Vector4_CrossProduct3_Internal(in FVector4 A, in FVector4 B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Vector4_Assign_Internal(ref FVector4 A, in FVector4 InVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __UtcNow_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __TransformVector4_Internal(in FMatrix Matrix, in FVector4 Vec4);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __TransformRotation_Internal(in FTransform T, FRotator Rotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __TransformLocation_Internal(in FTransform T, FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __TransformDirection_Internal(in FTransform T, FVector Direction);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Transform_Determinant_Internal(in FTransform Transform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Today_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __TLerp_Internal(in FTransform A, in FTransform B, float Alpha, TEnumAsByte<ELerpInterpolationMode> InterpMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __TInterpTo_Internal(in FTransform Current, in FTransform Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __TimespanZeroValue_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __TimespanRatio_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __TimespanMinValue_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __TimespanMaxValue_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TimespanFromString_Internal(in FString TimespanString, nint Result);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __TEase_Internal(in FTransform A, in FTransform B, float Alpha, TEnumAsByte<EEasingFunc> EasingFunc, float BlendExp, int Steps);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Subtract_Vector4Vector4_Internal(in FVector4 A, in FVector4 B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Subtract_TimespanTimespan_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __Subtract_QuatQuat_Internal(in FQuat A, in FQuat B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Subtract_DateTimeTimespan_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Subtract_DateTimeDateTime_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __SelectTransform_Internal(in FTransform A, in FTransform B, bool bPickA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __SelectString_Internal(in FString A, in FString B, bool bPickA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SelectObject_Internal(nint A, nint B, bool bSelectA);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Quat_VectorUp_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Quat_VectorRight_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Quat_VectorForward_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Quat_UnrotateVector_Internal(in FQuat Q, in FVector V);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Quat_SizeSquared_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Quat_Size_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Quat_SetFromEuler_Internal(ref FQuat Q, in FVector Euler);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Quat_SetComponents_Internal(ref FQuat Q, float X, float Y, float Z, float W);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __Quat_Rotator_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Quat_RotateVector_Internal(in FQuat Q, in FVector V);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __Quat_Normalized_Internal(in FQuat Q, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Quat_Normalize_Internal(ref FQuat Q, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __Quat_Log_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Quat_IsNormalized_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Quat_IsNonFinite_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Quat_IsIdentity_Internal(in FQuat Q, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Quat_IsFinite_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __Quat_Inversed_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Quat_GetRotationAxis_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Quat_GetAxisZ_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Quat_GetAxisY_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Quat_GetAxisX_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Quat_GetAngle_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __Quat_Exp_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Quat_Euler_Internal(in FQuat Q);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Quat_EnforceShortestArcWith_Internal(ref FQuat A, in FQuat B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Quat_AngularDistance_Internal(in FQuat A, in FQuat B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PointsAreCoplanar_Internal(nint Points, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Now_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqualExactly_Vector4Vector4_Internal(in FVector4 A, in FVector4 B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_Vector4Vector4_Internal(in FVector4 A, in FVector4 B, float ErrorTolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_TimespanTimespan_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_QuatQuat_Internal(in FQuat A, in FQuat B, float ErrorTolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_ObjectObject_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_MatrixMatrix_Internal(in FMatrix A, in FMatrix B, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NotEqual_DateTimeDateTime_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NearlyEqual_TransformTransform_Internal(in FTransform A, in FTransform B, float LocationTolerance, float RotationTolerance, float Scale3DTolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Multiply_Vector4Vector4_Internal(in FVector4 A, in FVector4 B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Multiply_TimespanFloat_Internal(nint A, float Scalar);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __Multiply_QuatQuat_Internal(in FQuat A, in FQuat B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Multiply_MatrixMatrix_Internal(in FMatrix A, in FMatrix B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Multiply_MatrixFloat_Internal(in FMatrix A, float B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MinOfIntArray_Internal(nint IntArray, ref int IndexOfMinValue, ref int MinValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MinOfFloatArray_Internal(nint FloatArray, ref int IndexOfMinValue, ref float MinValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MinOfByteArray_Internal(nint ByteArray, ref int IndexOfMinValue, ref byte MinValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MinimumAreaRectangle_Internal(nint WorldContextObject, nint InVerts, in FVector SampleSurfaceNormal, ref FVector OutRectCenter, ref FRotator OutRectRotation, ref float OutSideLengthX, ref float OutSideLengthY, bool bDebugDraw);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MaxOfIntArray_Internal(nint IntArray, ref int IndexOfMaxValue, ref int MaxValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MaxOfFloatArray_Internal(nint FloatArray, ref int IndexOfMaxValue, ref float MaxValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MaxOfByteArray_Internal(nint ByteArray, ref int IndexOfMaxValue, ref byte MaxValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Matrix_TransformVector4_Internal(in FMatrix M, in FVector4 V);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Matrix_TransformVector_Internal(in FMatrix M, FVector V);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Matrix_TransformPosition_Internal(in FMatrix M, FVector V);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __Matrix_ToQuat_Internal(in FMatrix M);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Matrix_SetOrigin_Internal(ref FMatrix M, FVector NewOrigin);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Matrix_SetAxis_Internal(ref FMatrix M, TEnumAsByte<EAxis> Axis, FVector AxisVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Matrix_ScaleTranslation_Internal(in FMatrix M, FVector Scale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Matrix_RemoveTranslation_Internal(in FMatrix M);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Matrix_RemoveScaling_Internal(ref FMatrix M, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Matrix_Mirror_Internal(in FMatrix M, TEnumAsByte<EAxis> MirrorAxis, TEnumAsByte<EAxis> FlipAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Matrix_InverseTransformVector_Internal(in FMatrix M, FVector V);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Matrix_InverseTransformPosition_Internal(in FMatrix M, FVector V);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Matrix_GetUnitAxis_Internal(in FMatrix M, TEnumAsByte<EAxis> Axis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Matrix_GetUnitAxes_Internal(in FMatrix M, ref FVector X, ref FVector Y, ref FVector Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Matrix_GetTransposed_Internal(in FMatrix M);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Matrix_GetTransposeAdjoint_Internal(in FMatrix M);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Matrix_GetScaleVector_Internal(in FMatrix M, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Matrix_GetScaledAxis_Internal(in FMatrix M, TEnumAsByte<EAxis> Axis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Matrix_GetScaledAxes_Internal(in FMatrix M, ref FVector X, ref FVector Y, ref FVector Z);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Matrix_GetRotDeterminant_Internal(in FMatrix M);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __Matrix_GetRotator_Internal(in FMatrix M);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Matrix_GetOrigin_Internal(in FMatrix InMatrix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Matrix_GetMaximumAxisScale_Internal(in FMatrix M);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Matrix_GetMatrixWithoutScale_Internal(in FMatrix M, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Matrix_GetInverse_Internal(in FMatrix M);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Matrix_GetFrustumTopPlane_Internal(in FMatrix M, ref FPlane OutPlane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Matrix_GetFrustumRightPlane_Internal(in FMatrix M, ref FPlane OutPlane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Matrix_GetFrustumNearPlane_Internal(in FMatrix M, ref FPlane OutPlane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Matrix_GetFrustumLeftPlane_Internal(in FMatrix M, ref FPlane OutPlane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Matrix_GetFrustumFarPlane_Internal(in FMatrix M, ref FPlane OutPlane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Matrix_GetFrustumBottomPlane_Internal(in FMatrix M, ref FPlane OutPlane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __Matrix_GetDeterminant_Internal(in FMatrix M);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Matrix_ContainsNaN_Internal(in FMatrix M);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Matrix_ConcatenateTranslation_Internal(in FMatrix M, FVector Translation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Matrix_ApplyScale_Internal(in FMatrix M, float Scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeTimespan2_Internal(int Days, int Hours, int Minutes, int Seconds, int FractionNano);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeTimespan_Internal(int Days, int Hours, int Minutes, int Seconds, int Milliseconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __MakeRelativeTransform_Internal(in FTransform A, in FTransform RelativeTo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeQualifiedFrameTime_Internal(nint Frame, FFrameRate FrameRate, float SubFrame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __MakeDateTime_Internal(int Year, int Month, int Day, int Hour, int Minute, int Second, int Millisecond);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LinePlaneIntersection_Internal(in FVector LineStart, in FVector LineEnd, in FPlane APlane, ref float T, ref FVector Intersection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LessEqual_TimespanTimespan_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LessEqual_DateTimeDateTime_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Less_TimespanTimespan_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Less_DateTimeDateTime_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPointInBoxWithTransform_Internal(FVector Point, in FTransform BoxWorldTransform, FVector BoxExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMorning_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAfternoon_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __InvertTransform_Internal(in FTransform T);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __InverseTransformRotation_Internal(in FTransform T, FRotator Rotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __InverseTransformLocation_Internal(in FTransform T, FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __InverseTransformDirection_Internal(in FTransform T, FVector Direction);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GreaterEqual_TimespanTimespan_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GreaterEqual_DateTimeDateTime_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Greater_TimespanTimespan_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Greater_DateTimeDateTime_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetYear_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetVectorArrayAverage_Internal(nint Vectors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTotalSeconds_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTotalMinutes_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTotalMilliseconds_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTotalHours_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTotalDays_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTimeOfDay_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetSeconds_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetSecond_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMonth_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMinutes_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMinute_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMilliseconds_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMillisecond_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetHours_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetHour12_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetHour_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDuration_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetDays_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetDayOfYear_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetDay_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDate_Internal(nint A);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAzimuthAndElevation_Internal(FVector InDirection, in FTransform ReferenceFrame, ref float Azimuth, ref float Elevation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FromSeconds_Internal(float Seconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FromMinutes_Internal(float Minutes);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FromMilliseconds_Internal(float Milliseconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FromHours_Internal(float Hours);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FromDays_Internal(float Days);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualExactly_Vector4Vector4_Internal(in FVector4 A, in FVector4 B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_Vector4Vector4_Internal(in FVector4 A, in FVector4 B, float ErrorTolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_TransformTransform_Internal(in FTransform A, in FTransform B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_TimespanTimespan_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_QuatQuat_Internal(in FQuat A, in FQuat B, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_ObjectObject_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_MatrixMatrix_Internal(in FMatrix A, in FMatrix B, float Tolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EqualEqual_DateTimeDateTime_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Divide_Vector4Vector4_Internal(in FVector4 A, in FVector4 B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Divide_TimespanFloat_Internal(nint A, float Scalar);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __DateTimeMinValue_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __DateTimeMaxValue_Internal();

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DateTimeFromString_Internal(in FString DateTimeString, nint Result);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DateTimeFromIsoString_Internal(in FString IsoString, nint Result);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __D_TransformRotation_Internal(in FTransformDouble T, FRotator Rotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_TransformLocation_Internal(in FTransformDouble T, FVectorDouble Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_TransformDirection_Internal(in FTransformDouble T, FVectorDouble Direction);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_TLerp_Internal(in FTransformDouble A, in FTransformDouble B, float Alpha, TEnumAsByte<ELerpInterpolationMode> InterpMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_TInterpTo_Internal(in FTransformDouble Current, in FTransformDouble Target, float DeltaTime, float InterpSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_MinOfFloatArray_Internal(nint FloatArray, ref int IndexOfMinValue, ref double MinValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_MaxOfFloatArray_Internal(nint FloatArray, ref int IndexOfMaxValue, ref double MaxValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_MakeRelativeTransform_Internal(in FTransformDouble A, in FTransformDouble RelativeTo);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_InvertTransform_Internal(in FTransformDouble T);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __D_InverseTransformRotation_Internal(in FTransformDouble T, FRotator Rotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_InverseTransformLocation_Internal(in FTransformDouble T, FVectorDouble Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_InverseTransformDirection_Internal(in FTransformDouble T, FVectorDouble Direction);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetVectorArrayAverage_Internal(nint Vectors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_ComposeTransforms_Internal(in FTransformDouble A, in FTransformDouble B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __ConvertTransformToRelative_Internal(in FTransform Transform, in FTransform ParentTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __Conv_Vector4ToVector_Internal(in FVector4 InVector4);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __Conv_Vector4ToRotator_Internal(in FVector4 InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __Conv_Vector4ToQuaternion_Internal(in FVector4 InVec);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __Conv_TransformToTransformDouble_Internal(in FTransform InT);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Conv_TransformToMatrix_Internal(in FTransform Transform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __Conv_TransformDoubleToTransform_Internal(in FTransformDouble InT);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __Conv_MatrixToTransform_Internal(in FMatrix InMatrix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __Conv_MatrixToRotator_Internal(in FMatrix InMatrix);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __ComposeTransforms_Internal(in FTransform A, in FTransform B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakVector4_Internal(in FVector4 InVec, ref float X, ref float Y, ref float Z, ref float W);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakTransformDouble_Internal(in FTransformDouble InTransform, ref FVectorDouble Location, ref FRotator Rotation, ref FVector Scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakTransform_Internal(in FTransform InTransform, ref FVector Location, ref FRotator Rotation, ref FVector Scale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakTimespan2_Internal(nint InTimespan, ref int Days, ref int Hours, ref int Minutes, ref int Seconds, ref int FractionNano);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakTimespan_Internal(nint InTimespan, ref int Days, ref int Hours, ref int Minutes, ref int Seconds, ref int Milliseconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakQualifiedFrameTime_Internal(nint InFrameTime, nint Frame, ref FFrameRate FrameRate, ref float SubFrame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BreakDateTime_Internal(nint InDateTime, ref int Year, ref int Month, ref int Day, ref int Hour, ref int Minute, ref int Second, ref int Millisecond);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector4 __Add_Vector4Vector4_Internal(in FVector4 A, in FVector4 B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Add_TimespanTimespan_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FQuat __Add_QuatQuat_Internal(in FQuat A, in FQuat B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix __Add_MatrixMatrix_Internal(in FMatrix A, in FMatrix B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Add_DateTimeTimespan_Internal(nint A, nint B);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Add_DateTimeDateTime_Internal(nint A, nint B);

	static UKismetMathLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.KismetMathLibrary");
	}

	protected UKismetMathLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
