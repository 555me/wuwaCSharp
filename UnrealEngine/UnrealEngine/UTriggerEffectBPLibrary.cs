using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/TriggerEffect.TriggerEffectBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UTriggerEffectBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TriggerEffectSetWeaponMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public byte StartPosition;

		[FieldOffset(9)]
		public byte EndPosition;

		[FieldOffset(10)]
		public byte Strength;

		[FieldOffset(11)]
		public ETriggerEffectSide TriggerSide;

		[FieldOffset(12)]
		public ETriggerEffectControllerType ControllerType;

		[FieldOffset(13)]
		public bool bUseEffectForThreshold;

		[FieldOffset(14)]
		public byte AnalogThreshold;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TriggerEffectSetVibrationMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public byte Position;

		[FieldOffset(9)]
		public byte Frequency;

		[FieldOffset(10)]
		public byte Amplitude;

		[FieldOffset(11)]
		public ETriggerEffectSide TriggerSide;

		[FieldOffset(12)]
		public ETriggerEffectControllerType ControllerType;

		[FieldOffset(13)]
		public bool bUseEffectForThreshold;

		[FieldOffset(14)]
		public byte AnalogThreshold;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TriggerEffectSetSlopeFeedbackMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public byte StartPosition;

		[FieldOffset(9)]
		public byte EndPosition;

		[FieldOffset(10)]
		public byte StartStrength;

		[FieldOffset(11)]
		public byte EndStrength;

		[FieldOffset(12)]
		public ETriggerEffectSide TriggerSide;

		[FieldOffset(13)]
		public ETriggerEffectControllerType ControllerType;

		[FieldOffset(14)]
		public bool bUseEffectForThreshold;

		[FieldOffset(15)]
		public byte AnalogThreshold;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __TriggerEffectSetOffModeBothControllers_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TriggerEffectSetOffMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public ETriggerEffectSide TriggerSide;

		[FieldOffset(9)]
		public ETriggerEffectControllerType ControllerType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __TriggerEffectSetMultipositionVibrationMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public byte Frequency;

		[FieldOffset(16)]
		public byte Amplitudes;

		[FieldOffset(32)]
		public ETriggerEffectSide TriggerSide;

		[FieldOffset(33)]
		public ETriggerEffectControllerType ControllerType;

		[FieldOffset(34)]
		public bool bUseEffectForThreshold;

		[FieldOffset(35)]
		public byte AnalogThreshold;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __TriggerEffectSetMultipositionFeedbackMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public byte Strengths;

		[FieldOffset(24)]
		public ETriggerEffectSide TriggerSide;

		[FieldOffset(25)]
		public ETriggerEffectControllerType ControllerType;

		[FieldOffset(26)]
		public bool bUseEffectForThreshold;

		[FieldOffset(27)]
		public byte AnalogThreshold;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TriggerEffectSetFeedbackMode_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public byte Position;

		[FieldOffset(9)]
		public byte Strength;

		[FieldOffset(10)]
		public ETriggerEffectSide TriggerSide;

		[FieldOffset(11)]
		public ETriggerEffectControllerType ControllerType;

		[FieldOffset(12)]
		public bool bUseEffectForThreshold;

		[FieldOffset(13)]
		public byte AnalogThreshold;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetTriggerEffectState_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public bool bNewState;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetPadColor_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public FColor Color;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetLightEffectColorCycleDefaultController_FunctionParams
	{
		[FieldOffset(0)]
		public byte CycleColors;

		[FieldOffset(16)]
		public bool bSine;

		[FieldOffset(20)]
		public float OnTimeSec;

		[FieldOffset(24)]
		public float OffTimeSec;

		[FieldOffset(28)]
		public float BrightnessScale;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __SetLightEffectColorCycle_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public byte CycleColors;

		[FieldOffset(24)]
		public bool bSine;

		[FieldOffset(28)]
		public float OnTimeSec;

		[FieldOffset(32)]
		public float OffTimeSec;

		[FieldOffset(36)]
		public float BrightnessScale;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetLightEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public byte R;

		[FieldOffset(9)]
		public byte G;

		[FieldOffset(10)]
		public byte B;

		[FieldOffset(11)]
		public bool bSine;

		[FieldOffset(12)]
		public float OnTimeSec;

		[FieldOffset(16)]
		public float OffTimeSec;

		[FieldOffset(20)]
		public float BrightnessScale;

		[FieldOffset(24)]
		public byte R2;

		[FieldOffset(25)]
		public byte G2;

		[FieldOffset(26)]
		public byte B2;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ResetPadColor_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __Play_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;

		[FieldOffset(8)]
		public ETriggerEffectSide TriggerSide;

		[FieldOffset(16)]
		public nint TriggerEffect;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ClearLightEffectColorCycle_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ClearLightEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlayerController;
	}

	public new const string __ObjectPath = "/Script/TriggerEffect.TriggerEffectBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __TriggerEffectSetWeaponMode_NativeFunctionPtr;

	private static nint __TriggerEffectSetVibrationMode_NativeFunctionPtr;

	private static nint __TriggerEffectSetSlopeFeedbackMode_NativeFunctionPtr;

	private static nint __TriggerEffectSetOffModeBothControllers_NativeFunctionPtr;

	private static nint __TriggerEffectSetOffMode_NativeFunctionPtr;

	private static nint __TriggerEffectSetMultipositionVibrationMode_NativeFunctionPtr;

	private static nint __TriggerEffectSetMultipositionFeedbackMode_NativeFunctionPtr;

	private static nint __TriggerEffectSetFeedbackMode_NativeFunctionPtr;

	private static nint __SetTriggerEffectState_NativeFunctionPtr;

	private static nint __SetPadColor_NativeFunctionPtr;

	private static nint __SetLightEffectColorCycleDefaultController_NativeFunctionPtr;

	private static nint __SetLightEffectColorCycle_NativeFunctionPtr;

	private static nint __SetLightEffect_NativeFunctionPtr;

	private static nint __ResetPadColor_NativeFunctionPtr;

	private static nint __Play_NativeFunctionPtr;

	private static nint __ClearLightEffectColorCycleDefaultController_NativeFunctionPtr;

	private static nint __ClearLightEffectColorCycle_NativeFunctionPtr;

	private static nint __ClearLightEffect_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTriggerEffectBPLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTriggerEffectBPLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void TriggerEffectSetWeaponMode(APlayerController? PlayerController, byte StartPosition, byte EndPosition, byte Strength, ETriggerEffectSide TriggerSide, ETriggerEffectControllerType ControllerType, bool bUseEffectForThreshold = true, byte AnalogThreshold = 0)
	{
		__TriggerEffectSetWeaponMode_FunctionParams* ptr = (__TriggerEffectSetWeaponMode_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TriggerEffectSetWeaponMode_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		ptr->StartPosition = StartPosition;
		ptr->EndPosition = EndPosition;
		ptr->Strength = Strength;
		ptr->TriggerSide = TriggerSide;
		ptr->ControllerType = ControllerType;
		ptr->bUseEffectForThreshold = bUseEffectForThreshold;
		ptr->AnalogThreshold = AnalogThreshold;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TriggerEffectSetWeaponMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void TriggerEffectSetVibrationMode(APlayerController? PlayerController, byte Position, byte Frequency, byte Amplitude, ETriggerEffectSide TriggerSide, ETriggerEffectControllerType ControllerType, bool bUseEffectForThreshold = true, byte AnalogThreshold = 0)
	{
		__TriggerEffectSetVibrationMode_FunctionParams* ptr = (__TriggerEffectSetVibrationMode_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TriggerEffectSetVibrationMode_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		ptr->Position = Position;
		ptr->Frequency = Frequency;
		ptr->Amplitude = Amplitude;
		ptr->TriggerSide = TriggerSide;
		ptr->ControllerType = ControllerType;
		ptr->bUseEffectForThreshold = bUseEffectForThreshold;
		ptr->AnalogThreshold = AnalogThreshold;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TriggerEffectSetVibrationMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void TriggerEffectSetSlopeFeedbackMode(APlayerController? PlayerController, byte StartPosition, byte EndPosition, byte StartStrength, byte EndStrength, ETriggerEffectSide TriggerSide, ETriggerEffectControllerType ControllerType, bool bUseEffectForThreshold = true, byte AnalogThreshold = 0)
	{
		__TriggerEffectSetSlopeFeedbackMode_FunctionParams* ptr = (__TriggerEffectSetSlopeFeedbackMode_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TriggerEffectSetSlopeFeedbackMode_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		ptr->StartPosition = StartPosition;
		ptr->EndPosition = EndPosition;
		ptr->StartStrength = StartStrength;
		ptr->EndStrength = EndStrength;
		ptr->TriggerSide = TriggerSide;
		ptr->ControllerType = ControllerType;
		ptr->bUseEffectForThreshold = bUseEffectForThreshold;
		ptr->AnalogThreshold = AnalogThreshold;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TriggerEffectSetSlopeFeedbackMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void TriggerEffectSetOffModeBothControllers(APlayerController? PlayerController)
	{
		__TriggerEffectSetOffModeBothControllers_FunctionParams* ptr = (__TriggerEffectSetOffModeBothControllers_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TriggerEffectSetOffModeBothControllers_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TriggerEffectSetOffModeBothControllers_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void TriggerEffectSetOffMode(APlayerController? PlayerController, ETriggerEffectSide TriggerSide, ETriggerEffectControllerType ControllerType)
	{
		__TriggerEffectSetOffMode_FunctionParams* ptr = (__TriggerEffectSetOffMode_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TriggerEffectSetOffMode_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		ptr->TriggerSide = TriggerSide;
		ptr->ControllerType = ControllerType;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TriggerEffectSetOffMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void TriggerEffectSetMultipositionVibrationMode(APlayerController? PlayerController, byte Frequency, TArray<byte>? Amplitudes, ETriggerEffectSide TriggerSide, ETriggerEffectControllerType ControllerType, bool bUseEffectForThreshold = true, byte AnalogThreshold = 0)
	{
		__TriggerEffectSetMultipositionVibrationMode_FunctionParams* ptr = (__TriggerEffectSetMultipositionVibrationMode_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TriggerEffectSetMultipositionVibrationMode_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		ptr->Frequency = Frequency;
		Amplitudes?.CopyTo((nint)(&ptr->Amplitudes));
		ptr->TriggerSide = TriggerSide;
		ptr->ControllerType = ControllerType;
		ptr->bUseEffectForThreshold = bUseEffectForThreshold;
		ptr->AnalogThreshold = AnalogThreshold;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TriggerEffectSetMultipositionVibrationMode_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__TriggerEffectSetMultipositionVibrationMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void TriggerEffectSetMultipositionFeedbackMode(APlayerController? PlayerController, TArray<byte>? Strengths, ETriggerEffectSide TriggerSide, ETriggerEffectControllerType ControllerType, bool bUseEffectForThreshold = true, byte AnalogThreshold = 0)
	{
		__TriggerEffectSetMultipositionFeedbackMode_FunctionParams* ptr = (__TriggerEffectSetMultipositionFeedbackMode_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TriggerEffectSetMultipositionFeedbackMode_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		Strengths?.CopyTo((nint)(&ptr->Strengths));
		ptr->TriggerSide = TriggerSide;
		ptr->ControllerType = ControllerType;
		ptr->bUseEffectForThreshold = bUseEffectForThreshold;
		ptr->AnalogThreshold = AnalogThreshold;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TriggerEffectSetMultipositionFeedbackMode_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.DestroyStruct(__TriggerEffectSetMultipositionFeedbackMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void TriggerEffectSetFeedbackMode(APlayerController? PlayerController, byte Position, byte Strength, ETriggerEffectSide TriggerSide, ETriggerEffectControllerType ControllerType, bool bUseEffectForThreshold = true, byte AnalogThreshold = 0)
	{
		__TriggerEffectSetFeedbackMode_FunctionParams* ptr = (__TriggerEffectSetFeedbackMode_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__TriggerEffectSetFeedbackMode_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		ptr->Position = Position;
		ptr->Strength = Strength;
		ptr->TriggerSide = TriggerSide;
		ptr->ControllerType = ControllerType;
		ptr->bUseEffectForThreshold = bUseEffectForThreshold;
		ptr->AnalogThreshold = AnalogThreshold;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __TriggerEffectSetFeedbackMode_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetTriggerEffectState(APlayerController? PlayerController, bool bNewState)
	{
		__SetTriggerEffectState_FunctionParams* ptr = (__SetTriggerEffectState_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTriggerEffectState_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		ptr->bNewState = bNewState;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetTriggerEffectState_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetPadColor(APlayerController? PlayerController, FColor Color)
	{
		__SetPadColor_FunctionParams* ptr = (__SetPadColor_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetPadColor_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		ptr->Color = Color;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetPadColor_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetLightEffectColorCycleDefaultController(in TArray<FColor>? CycleColors, bool bSine = false, float OnTimeSec = 0f, float OffTimeSec = 0f, float BrightnessScale = 1f)
	{
		__SetLightEffectColorCycleDefaultController_FunctionParams* ptr = (__SetLightEffectColorCycleDefaultController_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetLightEffectColorCycleDefaultController_NativeFunctionPtr, ptr);
		TArray<FColor>? obj = CycleColors;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->CycleColors));
		}
		ptr->bSine = bSine;
		ptr->OnTimeSec = OnTimeSec;
		ptr->OffTimeSec = OffTimeSec;
		ptr->BrightnessScale = BrightnessScale;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetLightEffectColorCycleDefaultController_NativeFunctionPtr, ptr);
		CycleColors?.MoveAssign((nint)(&ptr->CycleColors));
		UnrealReflectionUtils.DestroyStruct(__SetLightEffectColorCycleDefaultController_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetLightEffectColorCycle(APlayerController? PlayerController, in TArray<FColor>? CycleColors, bool bSine = false, float OnTimeSec = 0f, float OffTimeSec = 0f, float BrightnessScale = 1f)
	{
		__SetLightEffectColorCycle_FunctionParams* ptr = (__SetLightEffectColorCycle_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetLightEffectColorCycle_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		TArray<FColor>? obj = CycleColors;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->CycleColors));
		}
		ptr->bSine = bSine;
		ptr->OnTimeSec = OnTimeSec;
		ptr->OffTimeSec = OffTimeSec;
		ptr->BrightnessScale = BrightnessScale;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetLightEffectColorCycle_NativeFunctionPtr, ptr);
		CycleColors?.MoveAssign((nint)(&ptr->CycleColors));
		UnrealReflectionUtils.DestroyStruct(__SetLightEffectColorCycle_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetLightEffect(APlayerController? PlayerController, byte R, byte G, byte B, bool bSine = false, float OnTimeSec = 0f, float OffTimeSec = 0f, float BrightnessScale = 1f, byte R2 = 0, byte G2 = 0, byte B2 = 0)
	{
		__SetLightEffect_FunctionParams* ptr = (__SetLightEffect_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetLightEffect_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		ptr->R = R;
		ptr->G = G;
		ptr->B = B;
		ptr->bSine = bSine;
		ptr->OnTimeSec = OnTimeSec;
		ptr->OffTimeSec = OffTimeSec;
		ptr->BrightnessScale = BrightnessScale;
		ptr->R2 = R2;
		ptr->G2 = G2;
		ptr->B2 = B2;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetLightEffect_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ResetPadColor(APlayerController? PlayerController)
	{
		__ResetPadColor_FunctionParams* ptr = (__ResetPadColor_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ResetPadColor_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ResetPadColor_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void Play(APlayerController? PlayerController, ETriggerEffectSide TriggerSide, UKuroTriggerEffect? TriggerEffect)
	{
		__Play_FunctionParams* ptr = (__Play_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Play_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		ptr->TriggerSide = TriggerSide;
		ptr->TriggerEffect = TriggerEffect?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __Play_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ClearLightEffectColorCycleDefaultController()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearLightEffectColorCycleDefaultController_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void ClearLightEffectColorCycle(APlayerController? PlayerController)
	{
		__ClearLightEffectColorCycle_FunctionParams* ptr = (__ClearLightEffectColorCycle_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ClearLightEffectColorCycle_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearLightEffectColorCycle_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void ClearLightEffect(APlayerController? PlayerController)
	{
		__ClearLightEffect_FunctionParams* ptr = (__ClearLightEffect_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__ClearLightEffect_NativeFunctionPtr, ptr);
		ptr->PlayerController = PlayerController?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __ClearLightEffect_NativeFunctionPtr, ptr);
	}

	static UTriggerEffectBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/TriggerEffect.TriggerEffectBPLibrary");
	}

	protected UTriggerEffectBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
