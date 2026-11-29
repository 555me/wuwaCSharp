using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Audio;

[UnrealObjectPath("/Game/Aki/Audio/BP_Wwise_AudioSpectrum.BP_Wwise_AudioSpectrum_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Wwise_AudioSpectrum_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __NotifyAnalyser_FunctionParams
	{
		[FieldOffset(0)]
		public nint Ak;

		[FieldOffset(8)]
		public nint akEvent;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __AkCall_FunctionParams
	{
		[FieldOffset(0)]
		public nint Ak;

		[FieldOffset(8)]
		public nint AkEvent;
	}

	public const string __ObjectPath = "/Game/Aki/Audio/BP_Wwise_AudioSpectrum.BP_Wwise_AudioSpectrum_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Ak;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Frequency_Band_Strengths;

	private TArray<float>? _Frequency_Band_Strengths;

	internal static int __PropertyOffset_OutputArray;

	private TArray<float>? _OutputArray;

	internal static int __PropertyOffset_AkResource;

	internal static int __PropertyOffset_Ak_Event;

	private static nint __NotifyAnalyser_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __AkCall_NativeFunctionPtr;

	public unsafe UAkComponent? Ak
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ak));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ak), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public TArray<float> Frequency_Band_Strengths
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Frequency_Band_Strengths ?? (_Frequency_Band_Strengths = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_Frequency_Band_Strengths, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(Frequency_Band_Strengths, value);
		}
	}

	public TArray<float> OutputArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OutputArray ?? (_OutputArray = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_OutputArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(OutputArray, value);
		}
	}

	public unsafe UAkAudioEvent? AkResource
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AkResource));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AkResource), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAkAudioEvent? Ak_Event
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ak_Event));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ak_Event), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Audio/BP_Wwise_AudioSpectrum.BP_Wwise_AudioSpectrum_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_Wwise_AudioSpectrum_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_Wwise_AudioSpectrum_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void NotifyAnalyser(UAkComponent? Ak, UAkAudioEvent? akEvent)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__NotifyAnalyser_FunctionParams* ptr = (__NotifyAnalyser_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__NotifyAnalyser_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Ak = ((Ak != null) ? ((UnrealObject)Ak).NativePtr : IntPtr.Zero);
		ptr->akEvent = ((akEvent != null) ? ((UnrealObject)akEvent).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __NotifyAnalyser_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void AkCall(UAkComponent? Ak, UAkAudioEvent? AkEvent)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__AkCall_FunctionParams* ptr = (__AkCall_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AkCall_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Ak = ((Ak != null) ? ((UnrealObject)Ak).NativePtr : IntPtr.Zero);
		ptr->AkEvent = ((AkEvent != null) ? ((UnrealObject)AkEvent).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AkCall_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_Wwise_AudioSpectrum_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
