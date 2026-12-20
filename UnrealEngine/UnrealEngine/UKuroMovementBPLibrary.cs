using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroMovementBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroMovementBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMovement.KuroMovementBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMovementBPLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMovementBPLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static EMoveHitType KuroSoar(float DeltaSeconds, UCharacterMovementComponent? CharMoveComp, float AirFriction, float Aerodynamics, FVector Gravity, FVector SoarPlaneNormal, float MaxSpeed = 3000f)
	{
		return __KuroSoar_Internal(DeltaSeconds, CharMoveComp?.NativePtr ?? IntPtr.Zero, AirFriction, Aerodynamics, Gravity, SoarPlaneNormal, MaxSpeed);
	}

	public static int KuroSki(float DeltaTime, UCharacterMovementComponent? CharMoveComp, FVector PrevBlockNormal, FVector Direction, FVector SpeedParams, float IgnoreStepHeight, UCurveFloat? SpeedReduceCurve = null)
	{
		return __KuroSki_Internal(DeltaTime, CharMoveComp?.NativePtr ?? IntPtr.Zero, PrevBlockNormal, Direction, SpeedParams, IgnoreStepHeight, SpeedReduceCurve?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool KuroRoll(float DeltaSeconds, UCharacterMovementComponent? CharMoveComp, float TargetSpeed, float Friction, float AccelOnGround, ref FVector FloorNormal, float Gravity, float StepUpHeight, float MaxSpeed)
	{
		fixed (FVector* ptr = &FloorNormal)
		{
			void* ptr2 = ptr;
			return __KuroRoll_Internal(DeltaSeconds, CharMoveComp?.NativePtr ?? IntPtr.Zero, TargetSpeed, Friction, AccelOnGround, ref FloorNormal, Gravity, StepUpHeight, MaxSpeed);
		}
	}

	public static EMoveHitType KuroMoveByOffset(float DeltaSeconds, UCharacterMovementComponent? CharMoveComp, FVector MoveDelta, EMoveSlideType SlideType = EMoveSlideType.Free, FVector SlideDirection = default(FVector))
	{
		return __KuroMoveByOffset_Internal(DeltaSeconds, CharMoveComp?.NativePtr ?? IntPtr.Zero, MoveDelta, SlideType, SlideDirection);
	}

	public unsafe static bool KuroKite(float DeltaSeconds, UCharacterMovementComponent? CharMoveComp, FVector TargetPrevPos, FVector TargetNextPos, float MinDist, float MaxDist, float MinAccel, float MaxAccel, float Friction, ref FVector InOutTargetForward, float FacingLerpSpeed, float FacingLerpRate)
	{
		fixed (FVector* ptr = &InOutTargetForward)
		{
			void* ptr2 = ptr;
			return __KuroKite_Internal(DeltaSeconds, CharMoveComp?.NativePtr ?? IntPtr.Zero, TargetPrevPos, TargetNextPos, MinDist, MaxDist, MinAccel, MaxAccel, Friction, ref InOutTargetForward, FacingLerpSpeed, FacingLerpRate);
		}
	}

	public unsafe static int KuroEaseSpeedTo(UPawnMovementComponent? PawnMoveComp, float TargetSpeed, EKuroEasingFuncType EaseType, float TransitionTime, float Exponent = 1f, string CurvePath = "")
	{
		FString CurvePath2 = FString.AllocTemp(CurvePath);
		int result = __KuroEaseSpeedTo_Internal(PawnMoveComp?.NativePtr ?? IntPtr.Zero, TargetSpeed, EaseType, TransitionTime, Exponent, in CurvePath2);
		FString.NativeDestruct(&CurvePath2);
		return result;
	}

	public static float KuroBinarySearchCurve(UCurveFloat? Curve, float Y, float From, float To, float tolerance = 0.01f)
	{
		return __KuroBinarySearchCurve_Internal(Curve?.NativePtr ?? IntPtr.Zero, Y, From, To, tolerance);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EMoveHitType __KuroSoar_Internal(float DeltaSeconds, nint CharMoveComp, float AirFriction, float Aerodynamics, FVector Gravity, FVector SoarPlaneNormal, float MaxSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __KuroSki_Internal(float DeltaTime, nint CharMoveComp, FVector PrevBlockNormal, FVector Direction, FVector SpeedParams, float IgnoreStepHeight, nint SpeedReduceCurve);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __KuroRoll_Internal(float DeltaSeconds, nint CharMoveComp, float TargetSpeed, float Friction, float AccelOnGround, ref FVector FloorNormal, float Gravity, float StepUpHeight, float MaxSpeed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EMoveHitType __KuroMoveByOffset_Internal(float DeltaSeconds, nint CharMoveComp, FVector MoveDelta, EMoveSlideType SlideType, FVector SlideDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __KuroKite_Internal(float DeltaSeconds, nint CharMoveComp, FVector TargetPrevPos, FVector TargetNextPos, float MinDist, float MaxDist, float MinAccel, float MaxAccel, float Friction, ref FVector InOutTargetForward, float FacingLerpSpeed, float FacingLerpRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __KuroEaseSpeedTo_Internal(nint PawnMoveComp, float TargetSpeed, EKuroEasingFuncType EaseType, float TransitionTime, float Exponent, in FString CurvePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __KuroBinarySearchCurve_Internal(nint Curve, float Y, float From, float To, float tolerance);

	static UKuroMovementBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroMovementBPLibrary");
	}

	protected UKuroMovementBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
