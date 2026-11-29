using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/DualSenseInput.DualSenseInputBPLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UDualSenseInputBPLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __StartHapticStream_FunctionParams
	{
		[FieldOffset(0)]
		public int RingMs;

		[FieldOffset(4)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetTriggerWeapon_FunctionParams
	{
		[FieldOffset(0)]
		public int Side;

		[FieldOffset(4)]
		public int Start;

		[FieldOffset(8)]
		public int End;

		[FieldOffset(12)]
		public int Force;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetTriggerVibration_FunctionParams
	{
		[FieldOffset(0)]
		public int Side;

		[FieldOffset(4)]
		public int Position;

		[FieldOffset(8)]
		public int Amplitude;

		[FieldOffset(12)]
		public int FreqHz;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __SetTriggerSlopeFeedback_FunctionParams
	{
		[FieldOffset(0)]
		public int Side;

		[FieldOffset(4)]
		public int Start;

		[FieldOffset(8)]
		public int End;

		[FieldOffset(12)]
		public int StartStrength;

		[FieldOffset(16)]
		public int EndStrength;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetTriggerOff_FunctionParams
	{
		[FieldOffset(0)]
		public int Side;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetTriggerMultiPosVibration_FunctionParams
	{
		[FieldOffset(0)]
		public int Side;

		[FieldOffset(4)]
		public int FreqHz;

		[FieldOffset(8)]
		public byte Amplitudes;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetTriggerMultiPosFeedback_FunctionParams
	{
		[FieldOffset(0)]
		public int Side;

		[FieldOffset(8)]
		public byte Strengths;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __SetTriggerFeedback_FunctionParams
	{
		[FieldOffset(0)]
		public int Side;

		[FieldOffset(4)]
		public int Position;

		[FieldOffset(8)]
		public int Strength;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetSpeakerVolume_FunctionParams
	{
		[FieldOffset(0)]
		public float Volume01;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetSpeakerMuted_FunctionParams
	{
		[FieldOffset(0)]
		public bool bMuted;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetRumble_FunctionParams
	{
		[FieldOffset(0)]
		public int Left;

		[FieldOffset(4)]
		public int Right;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetPlayerLeds_FunctionParams
	{
		[FieldOffset(0)]
		public int Mask;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetPlayerLedBrightness_FunctionParams
	{
		[FieldOffset(0)]
		public int Brightness;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetMuteLed_FunctionParams
	{
		[FieldOffset(0)]
		public int Mode;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __SetLightbar_FunctionParams
	{
		[FieldOffset(0)]
		public int R;

		[FieldOffset(4)]
		public int G;

		[FieldOffset(8)]
		public int B;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __PushHapticsFrames_FunctionParams
	{
		[FieldOffset(0)]
		public byte InterleavedPcm2ch;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __PushAudioFrames_FunctionParams
	{
		[FieldOffset(0)]
		public byte InterleavedPcm2ch;

		[FieldOffset(16)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __PlayAudioTone_FunctionParams
	{
		[FieldOffset(0)]
		public bool bSpeaker;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsSpeakerMuted_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsPS5HeadphoneConnected_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsPS5Connected_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsPS5Bluetooth_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsHapticStreamRunning_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetSpeakerVolume_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	public new const string __ObjectPath = "/Script/DualSenseInput.DualSenseInputBPLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __StopRumble_NativeFunctionPtr;

	private static nint __StopHapticStream_NativeFunctionPtr;

	private static nint __StartHapticStream_NativeFunctionPtr;

	private static nint __SetTriggerWeapon_NativeFunctionPtr;

	private static nint __SetTriggerVibration_NativeFunctionPtr;

	private static nint __SetTriggerSlopeFeedback_NativeFunctionPtr;

	private static nint __SetTriggerOff_NativeFunctionPtr;

	private static nint __SetTriggerMultiPosVibration_NativeFunctionPtr;

	private static nint __SetTriggerMultiPosFeedback_NativeFunctionPtr;

	private static nint __SetTriggerFeedback_NativeFunctionPtr;

	private static nint __SetSpeakerVolume_NativeFunctionPtr;

	private static nint __SetSpeakerMuted_NativeFunctionPtr;

	private static nint __SetRumble_NativeFunctionPtr;

	private static nint __SetPlayerLeds_NativeFunctionPtr;

	private static nint __SetPlayerLedBrightness_NativeFunctionPtr;

	private static nint __SetMuteLed_NativeFunctionPtr;

	private static nint __SetLightbar_NativeFunctionPtr;

	private static nint __PushHapticsFrames_NativeFunctionPtr;

	private static nint __PushAudioFrames_NativeFunctionPtr;

	private static nint __PlayAudioTone_NativeFunctionPtr;

	private static nint __IsSpeakerMuted_NativeFunctionPtr;

	private static nint __IsPS5HeadphoneConnected_NativeFunctionPtr;

	private static nint __IsPS5Connected_NativeFunctionPtr;

	private static nint __IsPS5Bluetooth_NativeFunctionPtr;

	private static nint __IsHapticStreamRunning_NativeFunctionPtr;

	private static nint __GetSpeakerVolume_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDualSenseInputBPLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDualSenseInputBPLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe static void StopRumble()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StopRumble_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static void StopHapticStream()
	{
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StopHapticStream_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe static bool StartHapticStream(int RingMs = 100)
	{
		__StartHapticStream_FunctionParams* ptr = (__StartHapticStream_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__StartHapticStream_NativeFunctionPtr, ptr);
		ptr->RingMs = RingMs;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __StartHapticStream_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static void SetTriggerWeapon(int Side, int Start, int End, int Force)
	{
		__SetTriggerWeapon_FunctionParams* ptr = (__SetTriggerWeapon_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTriggerWeapon_NativeFunctionPtr, ptr);
		ptr->Side = Side;
		ptr->Start = Start;
		ptr->End = End;
		ptr->Force = Force;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetTriggerWeapon_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetTriggerVibration(int Side, int Position, int Amplitude, int FreqHz)
	{
		__SetTriggerVibration_FunctionParams* ptr = (__SetTriggerVibration_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTriggerVibration_NativeFunctionPtr, ptr);
		ptr->Side = Side;
		ptr->Position = Position;
		ptr->Amplitude = Amplitude;
		ptr->FreqHz = FreqHz;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetTriggerVibration_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetTriggerSlopeFeedback(int Side, int Start, int End, int StartStrength, int EndStrength)
	{
		__SetTriggerSlopeFeedback_FunctionParams* ptr = (__SetTriggerSlopeFeedback_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTriggerSlopeFeedback_NativeFunctionPtr, ptr);
		ptr->Side = Side;
		ptr->Start = Start;
		ptr->End = End;
		ptr->StartStrength = StartStrength;
		ptr->EndStrength = EndStrength;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetTriggerSlopeFeedback_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetTriggerOff(int Side)
	{
		__SetTriggerOff_FunctionParams* ptr = (__SetTriggerOff_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTriggerOff_NativeFunctionPtr, ptr);
		ptr->Side = Side;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetTriggerOff_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetTriggerMultiPosVibration(int Side, int FreqHz, in TArray<int>? Amplitudes)
	{
		__SetTriggerMultiPosVibration_FunctionParams* ptr = (__SetTriggerMultiPosVibration_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTriggerMultiPosVibration_NativeFunctionPtr, ptr);
		ptr->Side = Side;
		ptr->FreqHz = FreqHz;
		TArray<int>? obj = Amplitudes;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Amplitudes));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetTriggerMultiPosVibration_NativeFunctionPtr, ptr);
		Amplitudes?.MoveAssign((nint)(&ptr->Amplitudes));
		UnrealReflectionUtils.DestroyStruct(__SetTriggerMultiPosVibration_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetTriggerMultiPosFeedback(int Side, in TArray<int>? Strengths)
	{
		__SetTriggerMultiPosFeedback_FunctionParams* ptr = (__SetTriggerMultiPosFeedback_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTriggerMultiPosFeedback_NativeFunctionPtr, ptr);
		ptr->Side = Side;
		TArray<int>? obj = Strengths;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Strengths));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetTriggerMultiPosFeedback_NativeFunctionPtr, ptr);
		Strengths?.MoveAssign((nint)(&ptr->Strengths));
		UnrealReflectionUtils.DestroyStruct(__SetTriggerMultiPosFeedback_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetTriggerFeedback(int Side, int Position, int Strength)
	{
		__SetTriggerFeedback_FunctionParams* ptr = (__SetTriggerFeedback_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetTriggerFeedback_NativeFunctionPtr, ptr);
		ptr->Side = Side;
		ptr->Position = Position;
		ptr->Strength = Strength;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetTriggerFeedback_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetSpeakerVolume(float Volume01)
	{
		__SetSpeakerVolume_FunctionParams* ptr = (__SetSpeakerVolume_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSpeakerVolume_NativeFunctionPtr, ptr);
		ptr->Volume01 = Volume01;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetSpeakerVolume_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetSpeakerMuted(bool bMuted)
	{
		__SetSpeakerMuted_FunctionParams* ptr = (__SetSpeakerMuted_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetSpeakerMuted_NativeFunctionPtr, ptr);
		ptr->bMuted = bMuted;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetSpeakerMuted_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetRumble(int Left, int Right)
	{
		__SetRumble_FunctionParams* ptr = (__SetRumble_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetRumble_NativeFunctionPtr, ptr);
		ptr->Left = Left;
		ptr->Right = Right;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetRumble_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetPlayerLeds(int Mask)
	{
		__SetPlayerLeds_FunctionParams* ptr = (__SetPlayerLeds_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetPlayerLeds_NativeFunctionPtr, ptr);
		ptr->Mask = Mask;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetPlayerLeds_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetPlayerLedBrightness(int Brightness)
	{
		__SetPlayerLedBrightness_FunctionParams* ptr = (__SetPlayerLedBrightness_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetPlayerLedBrightness_NativeFunctionPtr, ptr);
		ptr->Brightness = Brightness;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetPlayerLedBrightness_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetMuteLed(int Mode)
	{
		__SetMuteLed_FunctionParams* ptr = (__SetMuteLed_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetMuteLed_NativeFunctionPtr, ptr);
		ptr->Mode = Mode;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetMuteLed_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void SetLightbar(int R, int G, int B)
	{
		__SetLightbar_FunctionParams* ptr = (__SetLightbar_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetLightbar_NativeFunctionPtr, ptr);
		ptr->R = R;
		ptr->G = G;
		ptr->B = B;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __SetLightbar_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static int PushHapticsFrames(in TArray<float>? InterleavedPcm2ch)
	{
		__PushHapticsFrames_FunctionParams* ptr = (__PushHapticsFrames_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PushHapticsFrames_NativeFunctionPtr, ptr);
		TArray<float>? obj = InterleavedPcm2ch;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InterleavedPcm2ch));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PushHapticsFrames_NativeFunctionPtr, ptr);
		InterleavedPcm2ch?.MoveAssign((nint)(&ptr->InterleavedPcm2ch));
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__PushHapticsFrames_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static int PushAudioFrames(in TArray<float>? InterleavedPcm2ch)
	{
		__PushAudioFrames_FunctionParams* ptr = (__PushAudioFrames_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PushAudioFrames_NativeFunctionPtr, ptr);
		TArray<float>? obj = InterleavedPcm2ch;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->InterleavedPcm2ch));
		}
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PushAudioFrames_NativeFunctionPtr, ptr);
		InterleavedPcm2ch?.MoveAssign((nint)(&ptr->InterleavedPcm2ch));
		int _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__PushAudioFrames_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static void PlayAudioTone(bool bSpeaker = false)
	{
		__PlayAudioTone_FunctionParams* ptr = (__PlayAudioTone_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__PlayAudioTone_NativeFunctionPtr, ptr);
		ptr->bSpeaker = bSpeaker;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __PlayAudioTone_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static bool IsSpeakerMuted()
	{
		__IsSpeakerMuted_FunctionParams* ptr = (__IsSpeakerMuted_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsSpeakerMuted_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsSpeakerMuted_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsPS5HeadphoneConnected()
	{
		__IsPS5HeadphoneConnected_FunctionParams* ptr = (__IsPS5HeadphoneConnected_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsPS5HeadphoneConnected_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsPS5HeadphoneConnected_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsPS5Connected()
	{
		__IsPS5Connected_FunctionParams* ptr = (__IsPS5Connected_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsPS5Connected_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsPS5Connected_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsPS5Bluetooth()
	{
		__IsPS5Bluetooth_FunctionParams* ptr = (__IsPS5Bluetooth_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsPS5Bluetooth_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsPS5Bluetooth_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool IsHapticStreamRunning()
	{
		__IsHapticStreamRunning_FunctionParams* ptr = (__IsHapticStreamRunning_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsHapticStreamRunning_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __IsHapticStreamRunning_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static float GetSpeakerVolume()
	{
		__GetSpeakerVolume_FunctionParams* ptr = (__GetSpeakerVolume_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetSpeakerVolume_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __GetSpeakerVolume_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UDualSenseInputBPLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/DualSenseInput.DualSenseInputBPLibrary");
	}

	protected UDualSenseInputBPLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
