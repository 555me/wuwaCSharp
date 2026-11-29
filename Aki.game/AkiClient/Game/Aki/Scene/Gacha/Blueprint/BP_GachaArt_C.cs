using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Scene.Gacha.Blueprint;

[UnrealObjectPath("/Game/Aki/Scene/Gacha/Blueprint/BP_GachaArt.BP_GachaArt_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_GachaArt_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __TSInitParameters_FunctionParams
	{
		[FieldOffset(0)]
		public FVector2D ScreenResolution;

		[FieldOffset(8)]
		public float BleedingDistance;

		[FieldOffset(12)]
		public FLinearColor AwardColor;

		[FieldOffset(28)]
		public TEnumAsByte<E_GachaResult> GachaResult;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __TSUpdateParameters_FunctionParams
	{
		[FieldOffset(0)]
		public float DefaultProcess;

		[FieldOffset(4)]
		public float ColorChangeProcess;

		[FieldOffset(8)]
		public FVector2D MousePosition;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Scene/Gacha/Blueprint/BP_GachaArt.BP_GachaArt_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NS_Fx_UI_Chouka_04;

	internal static int __PropertyOffset_NS_Fx_UI_Chouka_03;

	internal static int __PropertyOffset_NS_Fx_UI_Chouka_01;

	internal static int __PropertyOffset_NS_Fx_UI_Chouka_02;

	internal static int __PropertyOffset_BGPlane;

	internal static int __PropertyOffset_CenterDisk;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_CenterMaterialDynamic;

	internal static int __PropertyOffset_DefaultProcessInput;

	internal static int __PropertyOffset_Mouse_Position;

	internal static int __PropertyOffset_DefaultProcessFinal;

	internal static int __PropertyOffset_Screen_Resolution;

	internal static int __PropertyOffset_Camera_FOV;

	internal static int __PropertyOffset_ColorChangeProcessInput;

	internal static int __PropertyOffset_Camera_Length;

	internal static int __PropertyOffset_SceneCameraActor;

	internal static int __PropertyOffset_CameraRotation;

	internal static int __PropertyOffset_SidesAngle;

	internal static int __PropertyOffset_BleedingDist_PixelNum_;

	internal static int __PropertyOffset_Debug;

	internal static int __PropertyOffset_MousePositionX;

	internal static int __PropertyOffset_MousePositionXFinal;

	internal static int __PropertyOffset_Process;

	internal static int __PropertyOffset_CCProcess;

	internal static int __PropertyOffset_Hidden;

	internal static int __PropertyOffset_Award_Color;

	internal static int __PropertyOffset_Gacha_Result;

	internal static int __PropertyOffset_ProcessTemp;

	private static nint __UpdateAudio_NativeFunctionPtr;

	private static nint __TSInitParameters_NativeFunctionPtr;

	private static nint __PreUpdate_NativeFunctionPtr;

	private static nint __UpdateDebugParameters_NativeFunctionPtr;

	private static nint __TSUpdateParameters_NativeFunctionPtr;

	private static nint __UpdateCamera_NativeFunctionPtr;

	private static nint __Init_NativeFunctionPtr;

	private static nint __UpdateParticlePosition_NativeFunctionPtr;

	private static nint __UpdateParticleParameters_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe UNiagaraComponent? NS_Fx_UI_Chouka_04
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_UI_Chouka_04));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_UI_Chouka_04), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? NS_Fx_UI_Chouka_03
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_UI_Chouka_03));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_UI_Chouka_03), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? NS_Fx_UI_Chouka_01
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_UI_Chouka_01));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_UI_Chouka_01), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? NS_Fx_UI_Chouka_02
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_UI_Chouka_02));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NS_Fx_UI_Chouka_02), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? BGPlane
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BGPlane));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BGPlane), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? CenterDisk
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterDisk));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterDisk), (IUnrealUObject)(object)value);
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

	public unsafe UMaterialInstanceDynamic? CenterMaterialDynamic
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterMaterialDynamic));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterMaterialDynamic), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float DefaultProcessInput
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultProcessInput);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultProcessInput) = value;
		}
	}

	public unsafe FVector2D Mouse_Position
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mouse_Position));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Mouse_Position), value);
		}
	}

	public unsafe float DefaultProcessFinal
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultProcessFinal);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultProcessFinal) = value;
		}
	}

	public unsafe FVector2D Screen_Resolution
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Screen_Resolution));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Screen_Resolution), value);
		}
	}

	public unsafe float Camera_FOV
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Camera_FOV);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Camera_FOV) = value;
		}
	}

	public unsafe float ColorChangeProcessInput
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorChangeProcessInput);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorChangeProcessInput) = value;
		}
	}

	public unsafe float Camera_Length
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Camera_Length);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Camera_Length) = value;
		}
	}

	public unsafe ACameraActor? SceneCameraActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ACameraActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneCameraActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SceneCameraActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FRotator CameraRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraRotation), value);
		}
	}

	public unsafe float SidesAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SidesAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SidesAngle) = value;
		}
	}

	public unsafe float BleedingDist_PixelNum_
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BleedingDist_PixelNum_);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BleedingDist_PixelNum_) = value;
		}
	}

	public unsafe bool Debug
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Debug);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Debug) = value;
		}
	}

	public unsafe float MousePositionX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MousePositionX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MousePositionX) = value;
		}
	}

	public unsafe float MousePositionXFinal
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MousePositionXFinal);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MousePositionXFinal) = value;
		}
	}

	public unsafe float Process
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Process);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Process) = value;
		}
	}

	public unsafe float CCProcess
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CCProcess);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CCProcess) = value;
		}
	}

	public unsafe bool Hidden
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hidden);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Hidden) = value;
		}
	}

	public unsafe FLinearColor Award_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Award_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Award_Color), value);
		}
	}

	public unsafe TEnumAsByte<E_GachaResult> Gacha_Result
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<E_GachaResult>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Gacha_Result));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Gacha_Result), value);
		}
	}

	public unsafe float ProcessTemp
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProcessTemp);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProcessTemp) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Scene/Gacha/Blueprint/BP_GachaArt.BP_GachaArt_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_GachaArt_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_GachaArt_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateAudio()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateAudio_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TSInitParameters(FVector2D ScreenResolution, float BleedingDistance, FLinearColor AwardColor, E_GachaResult GachaResult)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		__TSInitParameters_FunctionParams* ptr = (__TSInitParameters_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TSInitParameters_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->ScreenResolution, ScreenResolution);
		ptr->BleedingDistance = BleedingDistance;
		Unsafe.Write(&ptr->AwardColor, AwardColor);
		Unsafe.Write(&ptr->GachaResult, TEnumAsByte<E_GachaResult>.op_Implicit(GachaResult));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TSInitParameters_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void PreUpdate()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PreUpdate_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateDebugParameters()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateDebugParameters_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TSUpdateParameters(float DefaultProcess, float ColorChangeProcess, FVector2D MousePosition)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		__TSUpdateParameters_FunctionParams* ptr = (__TSUpdateParameters_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TSUpdateParameters_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DefaultProcess = DefaultProcess;
		ptr->ColorChangeProcess = ColorChangeProcess;
		Unsafe.Write(&ptr->MousePosition, MousePosition);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TSUpdateParameters_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateCamera()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateCamera_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Init()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Init_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateParticlePosition()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateParticlePosition_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateParticleParameters()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateParticleParameters_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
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

	protected BP_GachaArt_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
