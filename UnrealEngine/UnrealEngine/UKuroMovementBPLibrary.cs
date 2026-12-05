using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroMovementBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroMovementBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __KuroSoar_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;

		[FieldOffset(8)]
		public nint CharMoveComp;

		[FieldOffset(16)]
		public float AirFriction;

		[FieldOffset(20)]
		public float Aerodynamics;

		[FieldOffset(24)]
		public FVector Gravity;

		[FieldOffset(36)]
		public FVector SoarPlaneNormal;

		[FieldOffset(48)]
		public float MaxSpeed;

		[FieldOffset(52)]
		public EMoveHitType __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __KuroSki_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;

		[FieldOffset(8)]
		public nint CharMoveComp;

		[FieldOffset(16)]
		public FVector PrevBlockNormal;

		[FieldOffset(28)]
		public FVector Direction;

		[FieldOffset(40)]
		public FVector SpeedParams;

		[FieldOffset(52)]
		public float IgnoreStepHeight;

		[FieldOffset(56)]
		public nint SpeedReduceCurve;

		[FieldOffset(64)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __KuroRoll_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;

		[FieldOffset(8)]
		public nint CharMoveComp;

		[FieldOffset(16)]
		public float TargetSpeed;

		[FieldOffset(20)]
		public float Friction;

		[FieldOffset(24)]
		public float AccelOnGround;

		[FieldOffset(28)]
		public FVector FloorNormal;

		[FieldOffset(40)]
		public float Gravity;

		[FieldOffset(44)]
		public float StepUpHeight;

		[FieldOffset(48)]
		public float MaxSpeed;

		[FieldOffset(52)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __KuroMoveByOffset_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;

		[FieldOffset(8)]
		public nint CharMoveComp;

		[FieldOffset(16)]
		public FVector MoveDelta;

		[FieldOffset(28)]
		public EMoveSlideType SlideType;

		[FieldOffset(32)]
		public FVector SlideDirection;

		[FieldOffset(44)]
		public EMoveHitType __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __KuroKite_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;

		[FieldOffset(8)]
		public nint CharMoveComp;

		[FieldOffset(16)]
		public FVector TargetPrevPos;

		[FieldOffset(28)]
		public FVector TargetNextPos;

		[FieldOffset(40)]
		public float MinDist;

		[FieldOffset(44)]
		public float MaxDist;

		[FieldOffset(48)]
		public float MinAccel;

		[FieldOffset(52)]
		public float MaxAccel;

		[FieldOffset(56)]
		public float Friction;

		[FieldOffset(60)]
		public FVector InOutTargetForward;

		[FieldOffset(72)]
		public float FacingLerpSpeed;

		[FieldOffset(76)]
		public float FacingLerpRate;

		[FieldOffset(80)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __KuroEaseSpeedTo_FunctionParams
	{
		[FieldOffset(0)]
		public nint PawnMoveComp;

		[FieldOffset(8)]
		public float TargetSpeed;

		[FieldOffset(12)]
		public EKuroEasingFuncType EaseType;

		[FieldOffset(16)]
		public float TransitionTime;

		[FieldOffset(20)]
		public float Exponent;

		[FieldOffset(24)]
		public FString CurvePath;

		[FieldOffset(40)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __KuroBinarySearchCurve_FunctionParams
	{
		[FieldOffset(0)]
		public nint Curve;

		[FieldOffset(8)]
		public float Y;

		[FieldOffset(12)]
		public float From;

		[FieldOffset(16)]
		public float To;

		[FieldOffset(20)]
		public float tolerance;

		[FieldOffset(24)]
		public float __Result;
	}

	public new const string __ObjectPath = "/Script/KuroMovement.KuroMovementBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __KuroSoar_NativeFunctionPtr;

	private static nint __KuroSki_NativeFunctionPtr;

	private static nint __KuroRoll_NativeFunctionPtr;

	private static nint __KuroMoveByOffset_NativeFunctionPtr;

	private static nint __KuroKite_NativeFunctionPtr;

	private static nint __KuroEaseSpeedTo_NativeFunctionPtr;

	private static nint __KuroBinarySearchCurve_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static EMoveHitType KuroSoar(float DeltaSeconds, UCharacterMovementComponent? CharMoveComp, float AirFriction, float Aerodynamics, FVector Gravity, FVector SoarPlaneNormal, float MaxSpeed = 3000f)
	{
		__KuroSoar_FunctionParams* ptr = (__KuroSoar_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__KuroSoar_NativeFunctionPtr, ptr);
		ptr->DeltaSeconds = DeltaSeconds;
		ptr->CharMoveComp = CharMoveComp?.NativePtr ?? IntPtr.Zero;
		ptr->AirFriction = AirFriction;
		ptr->Aerodynamics = Aerodynamics;
		ptr->Gravity = Gravity;
		ptr->SoarPlaneNormal = SoarPlaneNormal;
		ptr->MaxSpeed = MaxSpeed;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __KuroSoar_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int KuroSki(float DeltaTime, UCharacterMovementComponent? CharMoveComp, FVector PrevBlockNormal, FVector Direction, FVector SpeedParams, float IgnoreStepHeight, UCurveFloat? SpeedReduceCurve = null)
	{
		__KuroSki_FunctionParams* ptr = (__KuroSki_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__KuroSki_NativeFunctionPtr, ptr);
		ptr->DeltaTime = DeltaTime;
		ptr->CharMoveComp = CharMoveComp?.NativePtr ?? IntPtr.Zero;
		ptr->PrevBlockNormal = PrevBlockNormal;
		ptr->Direction = Direction;
		ptr->SpeedParams = SpeedParams;
		ptr->IgnoreStepHeight = IgnoreStepHeight;
		ptr->SpeedReduceCurve = SpeedReduceCurve?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __KuroSki_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool KuroRoll(float DeltaSeconds, UCharacterMovementComponent? CharMoveComp, float TargetSpeed, float Friction, float AccelOnGround, ref FVector FloorNormal, float Gravity, float StepUpHeight, float MaxSpeed)
	{
		__KuroRoll_FunctionParams* ptr = (__KuroRoll_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__KuroRoll_NativeFunctionPtr, ptr);
		ptr->DeltaSeconds = DeltaSeconds;
		ptr->CharMoveComp = CharMoveComp?.NativePtr ?? IntPtr.Zero;
		ptr->TargetSpeed = TargetSpeed;
		ptr->Friction = Friction;
		ptr->AccelOnGround = AccelOnGround;
		ptr->FloorNormal = FloorNormal;
		ptr->Gravity = Gravity;
		ptr->StepUpHeight = StepUpHeight;
		ptr->MaxSpeed = MaxSpeed;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __KuroRoll_NativeFunctionPtr, ptr);
		FloorNormal = ptr->FloorNormal;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static EMoveHitType KuroMoveByOffset(float DeltaSeconds, UCharacterMovementComponent? CharMoveComp, FVector MoveDelta, EMoveSlideType SlideType = EMoveSlideType.Free, FVector SlideDirection = default(FVector))
	{
		__KuroMoveByOffset_FunctionParams* ptr = (__KuroMoveByOffset_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__KuroMoveByOffset_NativeFunctionPtr, ptr);
		ptr->DeltaSeconds = DeltaSeconds;
		ptr->CharMoveComp = CharMoveComp?.NativePtr ?? IntPtr.Zero;
		ptr->MoveDelta = MoveDelta;
		ptr->SlideType = SlideType;
		ptr->SlideDirection = SlideDirection;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __KuroMoveByOffset_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool KuroKite(float DeltaSeconds, UCharacterMovementComponent? CharMoveComp, FVector TargetPrevPos, FVector TargetNextPos, float MinDist, float MaxDist, float MinAccel, float MaxAccel, float Friction, ref FVector InOutTargetForward, float FacingLerpSpeed, float FacingLerpRate)
	{
		__KuroKite_FunctionParams* ptr = (__KuroKite_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__KuroKite_NativeFunctionPtr, ptr);
		ptr->DeltaSeconds = DeltaSeconds;
		ptr->CharMoveComp = CharMoveComp?.NativePtr ?? IntPtr.Zero;
		ptr->TargetPrevPos = TargetPrevPos;
		ptr->TargetNextPos = TargetNextPos;
		ptr->MinDist = MinDist;
		ptr->MaxDist = MaxDist;
		ptr->MinAccel = MinAccel;
		ptr->MaxAccel = MaxAccel;
		ptr->Friction = Friction;
		ptr->InOutTargetForward = InOutTargetForward;
		ptr->FacingLerpSpeed = FacingLerpSpeed;
		ptr->FacingLerpRate = FacingLerpRate;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __KuroKite_NativeFunctionPtr, ptr);
		InOutTargetForward = ptr->InOutTargetForward;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static int KuroEaseSpeedTo(UPawnMovementComponent? PawnMoveComp, float TargetSpeed, EKuroEasingFuncType EaseType, float TransitionTime, float Exponent = 1f, string CurvePath = "")
	{
		__KuroEaseSpeedTo_FunctionParams* ptr = (__KuroEaseSpeedTo_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__KuroEaseSpeedTo_NativeFunctionPtr, ptr);
		ptr->PawnMoveComp = PawnMoveComp?.NativePtr ?? IntPtr.Zero;
		ptr->TargetSpeed = TargetSpeed;
		ptr->EaseType = EaseType;
		ptr->TransitionTime = TransitionTime;
		ptr->Exponent = Exponent;
		FString.CopyFrom(&ptr->CurvePath, CurvePath);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __KuroEaseSpeedTo_NativeFunctionPtr, ptr);
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__KuroEaseSpeedTo_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static float KuroBinarySearchCurve(UCurveFloat? Curve, float Y, float From, float To, float tolerance = 0.01f)
	{
		__KuroBinarySearchCurve_FunctionParams* ptr = (__KuroBinarySearchCurve_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__KuroBinarySearchCurve_NativeFunctionPtr, ptr);
		ptr->Curve = Curve?.NativePtr ?? IntPtr.Zero;
		ptr->Y = Y;
		ptr->From = From;
		ptr->To = To;
		ptr->tolerance = tolerance;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __KuroBinarySearchCurve_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UKuroMovementBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroMovementBPLibrary");
	}

	protected UKuroMovementBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
