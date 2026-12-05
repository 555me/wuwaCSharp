using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Effect.Portal;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Effect/Portal/BP_Portal.BP_Portal_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Portal_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 336)]
	protected ref struct __DrawDebugPortalBounds_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsPortal1;
	}

	[StructLayout(LayoutKind.Explicit, Size = 800)]
	protected ref struct __PrintDebugCaptureParams_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsCapture1;

		[FieldOffset(4)]
		public byte CaptureParam;
	}

	[StructLayout(LayoutKind.Explicit, Size = 288)]
	protected ref struct __CheckCapturePerformanceLevel_FunctionParams
	{
		[FieldOffset(0)]
		public bool isPortalA;

		[FieldOffset(16)]
		public FTransformDouble targetTrans;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __ApplyCapturePerformace_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsPortalA;

		[FieldOffset(4)]
		public int ConfigLevel;

		[FieldOffset(8)]
		public float CaptureMaxViewDistance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __GetAngleBetweenVector_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Vector1;

		[FieldOffset(12)]
		public FVector Vector2;

		[FieldOffset(24)]
		public float Angle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 416)]
	protected ref struct __DrawDebugFrustum_FunctionParams
	{
		[FieldOffset(0)]
		public FTransformDouble Transform;

		[FieldOffset(64)]
		public float FovX;

		[FieldOffset(68)]
		public float NearClipPlane;

		[FieldOffset(72)]
		public float AspectRatio;
	}

	[StructLayout(LayoutKind.Explicit, Size = 592)]
	protected ref struct __GetMappingTransformToOtherPortal_FunctionParams
	{
		[FieldOffset(0)]
		public FTransformDouble SourceTransform;

		[FieldOffset(64)]
		public bool bA2B;

		[FieldOffset(80)]
		public FTransformDouble TargetTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __UpdatePortalAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float ShowLen;

		[FieldOffset(4)]
		public float FadeLen;

		[FieldOffset(8)]
		public bool IsShown;

		[FieldOffset(16)]
		public nint ShowCurve;

		[FieldOffset(24)]
		public nint FadeCurve;

		[FieldOffset(32)]
		public float Counter;

		[FieldOffset(40)]
		public nint SM;

		[FieldOffset(48)]
		public nint DMI;

		[FieldOffset(56)]
		public float OutputCounter;

		[FieldOffset(60)]
		public float Factor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 528)]
	protected ref struct __SetCaptureShowFlags_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsCapture1;

		[FieldOffset(8)]
		public byte ShowFlags;
	}

	[StructLayout(LayoutKind.Explicit, Size = 224)]
	protected ref struct __GetCaptureShowFlags_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsCapture1;

		[FieldOffset(8)]
		public byte ShowFlags;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetCaptureMaxViewDistance_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsCapture1;

		[FieldOffset(4)]
		public float MaxViewDistance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SetCaptureShowingActors_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsCapture1;

		[FieldOffset(8)]
		public byte HiddenActors;

		[FieldOffset(24)]
		public byte ForceShowActors;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __SetPortal2Transform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransformDouble Transform;

		[FieldOffset(64)]
		public FTransformDouble CaptureTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __SetPortal1Transform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransformDouble Transform;

		[FieldOffset(64)]
		public FTransformDouble CaptureTransform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 36)]
	protected ref struct __SetPortal2Bounds_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Bounds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 36)]
	protected ref struct __SetPortal1Bounds_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Bounds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Effect/Portal/BP_Portal.BP_Portal_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CapturePosition1;

	internal static int __PropertyOffset_CapturePosition2;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_PortalWorldTransform1;

	internal static int __PropertyOffset_PortalWorldTransform2;

	internal static int __PropertyOffset_DMI_Portal1;

	internal static int __PropertyOffset_DMI_Portal2;

	internal static int __PropertyOffset_PortalColor1;

	internal static int __PropertyOffset_PortalColor2;

	internal static int __PropertyOffset_DebugActor1;

	internal static int __PropertyOffset_DebugActor2;

	internal static int __PropertyOffset_Portal1Enable;

	internal static int __PropertyOffset_Portal2Enable;

	internal static int __PropertyOffset_RT2;

	internal static int __PropertyOffset_AnimShowLen_Portal1;

	internal static int __PropertyOffset_AnimFadeLen_Portal1;

	internal static int __PropertyOffset_AnimIsShowing_Portal1;

	internal static int __PropertyOffset_AnimShowCurve_Portal1;

	internal static int __PropertyOffset_AnimFadeCurve_Portal1;

	internal static int __PropertyOffset_AnimCounter_Portal1;

	internal static int __PropertyOffset_AnimShowLen_Portal2;

	internal static int __PropertyOffset_AnimFadeLen_Portal2;

	internal static int __PropertyOffset_AnimIsShowing_Portal2;

	internal static int __PropertyOffset_AnimShowCurve_Portal2;

	internal static int __PropertyOffset_AnimFadeCurve_Portal2;

	internal static int __PropertyOffset_AnimCounter_Portal2;

	internal static int __PropertyOffset_RT1;

	internal static int __PropertyOffset_EffectData_1;

	private FSoftObjectPath? _EffectData_1;

	internal static int __PropertyOffset_EffectData_2;

	private FSoftObjectPath? _EffectData_2;

	internal static int __PropertyOffset_PortalBounds1;

	internal static int __PropertyOffset_EnableDebugCamera1;

	internal static int __PropertyOffset_EnableDebugCamera2;

	internal static int __PropertyOffset_PortalBounds2;

	internal static int __PropertyOffset_CaptureConfig_Mobile_VeryLow;

	private FSceneCaptureComponent2DParams? _CaptureConfig_Mobile_VeryLow;

	internal static int __PropertyOffset_CaptureConfig_Mobile_Low;

	private FSceneCaptureComponent2DParams? _CaptureConfig_Mobile_Low;

	internal static int __PropertyOffset_CaptureConfig_Mobile_Mid;

	private FSceneCaptureComponent2DParams? _CaptureConfig_Mobile_Mid;

	internal static int __PropertyOffset_CaptureConfig_Mobile_High;

	private FSceneCaptureComponent2DParams? _CaptureConfig_Mobile_High;

	internal static int __PropertyOffset_CaptureConfig_Pc_VeryLow;

	private FSceneCaptureComponent2DParams? _CaptureConfig_Pc_VeryLow;

	internal static int __PropertyOffset_CaptureConfig_Pc_Low;

	private FSceneCaptureComponent2DParams? _CaptureConfig_Pc_Low;

	internal static int __PropertyOffset_CaptureConfig_Pc_Mid;

	private FSceneCaptureComponent2DParams? _CaptureConfig_Pc_Mid;

	internal static int __PropertyOffset_CaptureConfig_Pc_High;

	private FSceneCaptureComponent2DParams? _CaptureConfig_Pc_High;

	internal static int __PropertyOffset_IsMobile;

	internal static int __PropertyOffset_PerformanceLevel_A;

	internal static int __PropertyOffset_PerformanceLevel_B;

	internal static int __PropertyOffset_CaptureMaxViewDistance_A;

	internal static int __PropertyOffset_CaptureMaxViewDistance_B;

	internal static int __PropertyOffset_EnableDebugCapture1Params;

	internal static int __PropertyOffset_EnableDebugCapture2Params;

	internal static int __PropertyOffset_CapturePerf_Lv0_MaxDist;

	internal static int __PropertyOffset_CapturePerf_Lv1_MaxDist;

	internal static int __PropertyOffset_CapturePerf_Lv2_MaxDist;

	internal static int __PropertyOffset_Capture1InitShowFlags;

	private TMap<string, bool>? _Capture1InitShowFlags;

	internal static int __PropertyOffset_Capture2InitShowFlags;

	private TMap<string, bool>? _Capture2InitShowFlags;

	internal static int __PropertyOffset_IsMac;

	private static nint __DrawDebugPortalBounds_NativeFunctionPtr;

	private static nint __PrintDebugCaptureParams_NativeFunctionPtr;

	private static nint __CheckCapturePerformanceLevel_NativeFunctionPtr;

	private static nint __ApplyCapturePerformace_NativeFunctionPtr;

	private static nint __GetAngleBetweenVector_NativeFunctionPtr;

	private static nint __DrawDebugFrustum_NativeFunctionPtr;

	private static nint __GetMappingTransformToOtherPortal_NativeFunctionPtr;

	private static nint __UpdatePortalsCameraPosition_NativeFunctionPtr;

	private static nint __UpdatePortalAnimation_NativeFunctionPtr;

	private static nint __SetCaptureShowFlags_NativeFunctionPtr;

	private static nint __GetCaptureShowFlags_NativeFunctionPtr;

	private static nint __SetCaptureMaxViewDistance_NativeFunctionPtr;

	private static nint __SetCaptureShowingActors_NativeFunctionPtr;

	private static nint __DEBUG_关闭2_NativeFunctionPtr;

	private static nint __DEBUG_关闭1_NativeFunctionPtr;

	private static nint __DEBUG_开启2_NativeFunctionPtr;

	private static nint __DisablePortal2Rendering_NativeFunctionPtr;

	private static nint __EnablePortal2Rendering_NativeFunctionPtr;

	private static nint __DisablePortal1Rendering_NativeFunctionPtr;

	private static nint __EnablePortal1Rendering_NativeFunctionPtr;

	private static nint __SetPortal2Transform_NativeFunctionPtr;

	private static nint __SetPortal1Transform_NativeFunctionPtr;

	private static nint __SetPortal2Bounds_NativeFunctionPtr;

	private static nint __SetPortal1Bounds_NativeFunctionPtr;

	private static nint __DEBUG_开启1_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	public unsafe USceneCaptureComponent2D? CapturePosition1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneCaptureComponent2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapturePosition1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapturePosition1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneCaptureComponent2D? CapturePosition2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneCaptureComponent2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapturePosition2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapturePosition2), (IUnrealUObject)(object)value);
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

	public unsafe FTransformDouble PortalWorldTransform1
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransformDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalWorldTransform1));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalWorldTransform1), value);
		}
	}

	public unsafe FTransformDouble PortalWorldTransform2
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransformDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalWorldTransform2));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalWorldTransform2), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DMI_Portal1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_Portal1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_Portal1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DMI_Portal2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_Portal2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_Portal2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FLinearColor PortalColor1
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalColor1));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalColor1), value);
		}
	}

	public unsafe FLinearColor PortalColor2
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalColor2));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalColor2), value);
		}
	}

	public unsafe AActor? DebugActor1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugActor1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugActor1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe AActor? DebugActor2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugActor2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugActor2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool Portal1Enable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Portal1Enable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Portal1Enable) = value;
		}
	}

	public unsafe bool Portal2Enable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Portal2Enable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Portal2Enable) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? RT2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float AnimShowLen_Portal1
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimShowLen_Portal1);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimShowLen_Portal1) = value;
		}
	}

	public unsafe float AnimFadeLen_Portal1
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimFadeLen_Portal1);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimFadeLen_Portal1) = value;
		}
	}

	public unsafe bool AnimIsShowing_Portal1
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimIsShowing_Portal1);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimIsShowing_Portal1) = value;
		}
	}

	public unsafe UCurveFloat? AnimShowCurve_Portal1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimShowCurve_Portal1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimShowCurve_Portal1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? AnimFadeCurve_Portal1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimFadeCurve_Portal1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimFadeCurve_Portal1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float AnimCounter_Portal1
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimCounter_Portal1);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimCounter_Portal1) = value;
		}
	}

	public unsafe float AnimShowLen_Portal2
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimShowLen_Portal2);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimShowLen_Portal2) = value;
		}
	}

	public unsafe float AnimFadeLen_Portal2
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimFadeLen_Portal2);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimFadeLen_Portal2) = value;
		}
	}

	public unsafe bool AnimIsShowing_Portal2
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimIsShowing_Portal2);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimIsShowing_Portal2) = value;
		}
	}

	public unsafe UCurveFloat? AnimShowCurve_Portal2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimShowCurve_Portal2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimShowCurve_Portal2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? AnimFadeCurve_Portal2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimFadeCurve_Portal2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimFadeCurve_Portal2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float AnimCounter_Portal2
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimCounter_Portal2);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnimCounter_Portal2) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? RT1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RT1), (IUnrealUObject)(object)value);
		}
	}

	public FSoftObjectPath EffectData_1
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _EffectData_1;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_EffectData_1, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_EffectData_1 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_EffectData_1, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FSoftObjectPath EffectData_2
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _EffectData_2;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_EffectData_2, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_EffectData_2 = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_EffectData_2, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe FVector PortalBounds1
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalBounds1));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalBounds1), value);
		}
	}

	public unsafe bool EnableDebugCamera1
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugCamera1);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugCamera1) = value;
		}
	}

	public unsafe bool EnableDebugCamera2
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugCamera2);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugCamera2) = value;
		}
	}

	public unsafe FVector PortalBounds2
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalBounds2));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PortalBounds2), value);
		}
	}

	public FSceneCaptureComponent2DParams CaptureConfig_Mobile_VeryLow
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSceneCaptureComponent2DParams obj = _CaptureConfig_Mobile_VeryLow;
			if (obj == null)
			{
				FSceneCaptureComponent2DParams val = new FSceneCaptureComponent2DParams(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Mobile_VeryLow, (UnrealObject)(object)this);
				FSceneCaptureComponent2DParams val2 = val;
				_CaptureConfig_Mobile_VeryLow = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSceneCaptureComponent2DParams.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Mobile_VeryLow, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FSceneCaptureComponent2DParams CaptureConfig_Mobile_Low
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSceneCaptureComponent2DParams obj = _CaptureConfig_Mobile_Low;
			if (obj == null)
			{
				FSceneCaptureComponent2DParams val = new FSceneCaptureComponent2DParams(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Mobile_Low, (UnrealObject)(object)this);
				FSceneCaptureComponent2DParams val2 = val;
				_CaptureConfig_Mobile_Low = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSceneCaptureComponent2DParams.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Mobile_Low, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FSceneCaptureComponent2DParams CaptureConfig_Mobile_Mid
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSceneCaptureComponent2DParams obj = _CaptureConfig_Mobile_Mid;
			if (obj == null)
			{
				FSceneCaptureComponent2DParams val = new FSceneCaptureComponent2DParams(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Mobile_Mid, (UnrealObject)(object)this);
				FSceneCaptureComponent2DParams val2 = val;
				_CaptureConfig_Mobile_Mid = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSceneCaptureComponent2DParams.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Mobile_Mid, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FSceneCaptureComponent2DParams CaptureConfig_Mobile_High
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSceneCaptureComponent2DParams obj = _CaptureConfig_Mobile_High;
			if (obj == null)
			{
				FSceneCaptureComponent2DParams val = new FSceneCaptureComponent2DParams(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Mobile_High, (UnrealObject)(object)this);
				FSceneCaptureComponent2DParams val2 = val;
				_CaptureConfig_Mobile_High = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSceneCaptureComponent2DParams.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Mobile_High, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FSceneCaptureComponent2DParams CaptureConfig_Pc_VeryLow
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSceneCaptureComponent2DParams obj = _CaptureConfig_Pc_VeryLow;
			if (obj == null)
			{
				FSceneCaptureComponent2DParams val = new FSceneCaptureComponent2DParams(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Pc_VeryLow, (UnrealObject)(object)this);
				FSceneCaptureComponent2DParams val2 = val;
				_CaptureConfig_Pc_VeryLow = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSceneCaptureComponent2DParams.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Pc_VeryLow, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FSceneCaptureComponent2DParams CaptureConfig_Pc_Low
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSceneCaptureComponent2DParams obj = _CaptureConfig_Pc_Low;
			if (obj == null)
			{
				FSceneCaptureComponent2DParams val = new FSceneCaptureComponent2DParams(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Pc_Low, (UnrealObject)(object)this);
				FSceneCaptureComponent2DParams val2 = val;
				_CaptureConfig_Pc_Low = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSceneCaptureComponent2DParams.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Pc_Low, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FSceneCaptureComponent2DParams CaptureConfig_Pc_Mid
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSceneCaptureComponent2DParams obj = _CaptureConfig_Pc_Mid;
			if (obj == null)
			{
				FSceneCaptureComponent2DParams val = new FSceneCaptureComponent2DParams(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Pc_Mid, (UnrealObject)(object)this);
				FSceneCaptureComponent2DParams val2 = val;
				_CaptureConfig_Pc_Mid = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSceneCaptureComponent2DParams.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Pc_Mid, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public FSceneCaptureComponent2DParams CaptureConfig_Pc_High
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSceneCaptureComponent2DParams obj = _CaptureConfig_Pc_High;
			if (obj == null)
			{
				FSceneCaptureComponent2DParams val = new FSceneCaptureComponent2DParams(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Pc_High, (UnrealObject)(object)this);
				FSceneCaptureComponent2DParams val2 = val;
				_CaptureConfig_Pc_High = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSceneCaptureComponent2DParams.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CaptureConfig_Pc_High, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool IsMobile
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsMobile);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsMobile) = value;
		}
	}

	public unsafe int PerformanceLevel_A
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformanceLevel_A);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformanceLevel_A) = value;
		}
	}

	public unsafe int PerformanceLevel_B
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformanceLevel_B);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformanceLevel_B) = value;
		}
	}

	public unsafe float CaptureMaxViewDistance_A
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureMaxViewDistance_A);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureMaxViewDistance_A) = value;
		}
	}

	public unsafe float CaptureMaxViewDistance_B
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureMaxViewDistance_B);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaptureMaxViewDistance_B) = value;
		}
	}

	public unsafe bool EnableDebugCapture1Params
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugCapture1Params);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugCapture1Params) = value;
		}
	}

	public unsafe bool EnableDebugCapture2Params
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugCapture2Params);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugCapture2Params) = value;
		}
	}

	public unsafe float CapturePerf_Lv0_MaxDist
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CapturePerf_Lv0_MaxDist);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CapturePerf_Lv0_MaxDist) = value;
		}
	}

	public unsafe float CapturePerf_Lv1_MaxDist
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CapturePerf_Lv1_MaxDist);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CapturePerf_Lv1_MaxDist) = value;
		}
	}

	public unsafe float CapturePerf_Lv2_MaxDist
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CapturePerf_Lv2_MaxDist);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CapturePerf_Lv2_MaxDist) = value;
		}
	}

	public TMap<string, bool> Capture1InitShowFlags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Capture1InitShowFlags ?? (_Capture1InitShowFlags = new TMap<string, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_Capture1InitShowFlags, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, bool>(Capture1InitShowFlags, value);
		}
	}

	public TMap<string, bool> Capture2InitShowFlags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Capture2InitShowFlags ?? (_Capture2InitShowFlags = new TMap<string, bool>(((UnrealObject)this).NativePtr + __PropertyOffset_Capture2InitShowFlags, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, bool>(Capture2InitShowFlags, value);
		}
	}

	public unsafe bool IsMac
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsMac);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsMac) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Effect/Portal/BP_Portal.BP_Portal_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_Portal_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_Portal_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void DrawDebugPortalBounds(bool IsPortal1)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__DrawDebugPortalBounds_FunctionParams* ptr = (__DrawDebugPortalBounds_FunctionParams*)(((long)stackalloc byte[351] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DrawDebugPortalBounds_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsPortal1 = IsPortal1;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DrawDebugPortalBounds_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void PrintDebugCaptureParams(bool IsCapture1, FSceneCaptureComponent2DParams? CaptureParam)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		__PrintDebugCaptureParams_FunctionParams* ptr = (__PrintDebugCaptureParams_FunctionParams*)(((long)stackalloc byte[815] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PrintDebugCaptureParams_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsCapture1 = IsCapture1;
		if ((UnrealScriptStructProxy)(object)CaptureParam != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FSceneCaptureComponent2DParams.StaticStruct(), (nint)(&ptr->CaptureParam), ((UnrealObject)CaptureParam).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PrintDebugCaptureParams_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void CheckCapturePerformanceLevel(bool isPortalA, FTransformDouble targetTrans)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		__CheckCapturePerformanceLevel_FunctionParams* ptr = (__CheckCapturePerformanceLevel_FunctionParams*)(((long)stackalloc byte[303] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CheckCapturePerformanceLevel_NativeFunctionPtr), (void*)ptr, 1);
		ptr->isPortalA = isPortalA;
		Unsafe.Write(&ptr->targetTrans, targetTrans);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CheckCapturePerformanceLevel_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplyCapturePerformace(bool IsPortalA, int ConfigLevel, float CaptureMaxViewDistance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ApplyCapturePerformace_FunctionParams* ptr = (__ApplyCapturePerformace_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ApplyCapturePerformace_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsPortalA = IsPortalA;
		ptr->ConfigLevel = ConfigLevel;
		ptr->CaptureMaxViewDistance = CaptureMaxViewDistance;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplyCapturePerformace_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetAngleBetweenVector(FVector Vector1, FVector Vector2, ref float Angle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__GetAngleBetweenVector_FunctionParams* ptr = (__GetAngleBetweenVector_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetAngleBetweenVector_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Vector1, Vector1);
		Unsafe.Write(&ptr->Vector2, Vector2);
		ptr->Angle = Angle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetAngleBetweenVector_NativeFunctionPtr, (void*)ptr);
		Angle = ptr->Angle;
	}

	[SkipLocalsInit]
	public unsafe virtual void DrawDebugFrustum(FTransformDouble Transform, float FovX, float NearClipPlane, float AspectRatio)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		__DrawDebugFrustum_FunctionParams* ptr = (__DrawDebugFrustum_FunctionParams*)(((long)stackalloc byte[431] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DrawDebugFrustum_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Transform, Transform);
		ptr->FovX = FovX;
		ptr->NearClipPlane = NearClipPlane;
		ptr->AspectRatio = AspectRatio;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DrawDebugFrustum_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetMappingTransformToOtherPortal(FTransformDouble SourceTransform, bool bA2B, ref FTransformDouble TargetTransform)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		__GetMappingTransformToOtherPortal_FunctionParams* ptr = (__GetMappingTransformToOtherPortal_FunctionParams*)(((long)stackalloc byte[607] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetMappingTransformToOtherPortal_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->SourceTransform, SourceTransform);
		ptr->bA2B = bA2B;
		Unsafe.Write(&ptr->TargetTransform, TargetTransform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetMappingTransformToOtherPortal_NativeFunctionPtr, (void*)ptr);
		TargetTransform = ptr->TargetTransform;
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdatePortalsCameraPosition()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdatePortalsCameraPosition_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdatePortalAnimation(float ShowLen, float FadeLen, bool IsShown, UCurveFloat? ShowCurve, UCurveFloat? FadeCurve, float Counter, UStaticMeshComponent? SM, UStaticMeshComponent? DMI, ref float OutputCounter, ref float Factor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdatePortalAnimation_FunctionParams* ptr = (__UpdatePortalAnimation_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdatePortalAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ShowLen = ShowLen;
		ptr->FadeLen = FadeLen;
		ptr->IsShown = IsShown;
		ptr->ShowCurve = ((ShowCurve != null) ? ((UnrealObject)ShowCurve).NativePtr : IntPtr.Zero);
		ptr->FadeCurve = ((FadeCurve != null) ? ((UnrealObject)FadeCurve).NativePtr : IntPtr.Zero);
		ptr->Counter = Counter;
		ptr->SM = ((SM != null) ? ((UnrealObject)SM).NativePtr : IntPtr.Zero);
		ptr->DMI = ((DMI != null) ? ((UnrealObject)DMI).NativePtr : IntPtr.Zero);
		ptr->OutputCounter = OutputCounter;
		ptr->Factor = Factor;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdatePortalAnimation_NativeFunctionPtr, (void*)ptr);
		OutputCounter = ptr->OutputCounter;
		Factor = ptr->Factor;
	}

	[SkipLocalsInit]
	public unsafe virtual void SetCaptureShowFlags(bool IsCapture1, TMap<string, bool>? ShowFlags)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		__SetCaptureShowFlags_FunctionParams* ptr = (__SetCaptureShowFlags_FunctionParams*)(((long)stackalloc byte[543] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetCaptureShowFlags_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsCapture1 = IsCapture1;
		if (ShowFlags != null)
		{
			((UnrealProxyObject)ShowFlags).CopyTo((nint)(&ptr->ShowFlags), default(UScriptStructStackOnlyPtr));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetCaptureShowFlags_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetCaptureShowFlags_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetCaptureShowFlags(bool IsCapture1, ref TMap<string, bool>? ShowFlags)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		__GetCaptureShowFlags_FunctionParams* ptr = (__GetCaptureShowFlags_FunctionParams*)(((long)stackalloc byte[239] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetCaptureShowFlags_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsCapture1 = IsCapture1;
		TMap<string, bool>? obj = ShowFlags;
		if (obj != null)
		{
			TMapExtensions.MoveTo<string, bool>(obj, (nint)(&ptr->ShowFlags));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetCaptureShowFlags_NativeFunctionPtr, (void*)ptr);
		TMap<string, bool>? obj2 = ShowFlags;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->ShowFlags));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetCaptureShowFlags_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetCaptureMaxViewDistance(bool IsCapture1, float MaxViewDistance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetCaptureMaxViewDistance_FunctionParams* ptr = (__SetCaptureMaxViewDistance_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetCaptureMaxViewDistance_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsCapture1 = IsCapture1;
		ptr->MaxViewDistance = MaxViewDistance;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetCaptureMaxViewDistance_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetCaptureShowingActors(bool IsCapture1, ref TArray<AActor>? HiddenActors, ref TArray<AActor>? ForceShowActors)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		__SetCaptureShowingActors_FunctionParams* ptr = (__SetCaptureShowingActors_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetCaptureShowingActors_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsCapture1 = IsCapture1;
		TArray<AActor>? obj = HiddenActors;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<AActor>(obj, (nint)(&ptr->HiddenActors));
		}
		TArray<AActor>? obj2 = ForceShowActors;
		if (obj2 != null)
		{
			TArrayExtensions.MoveTo<AActor>(obj2, (nint)(&ptr->ForceShowActors));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetCaptureShowingActors_NativeFunctionPtr, (void*)ptr);
		TArray<AActor>? obj3 = HiddenActors;
		if (obj3 != null)
		{
			((UnrealProxyObject)obj3).MoveAssign((nint)(&ptr->HiddenActors));
		}
		TArray<AActor>? obj4 = ForceShowActors;
		if (obj4 != null)
		{
			((UnrealProxyObject)obj4).MoveAssign((nint)(&ptr->ForceShowActors));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetCaptureShowingActors_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void DEBUG_关闭2()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DEBUG_关闭2_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DEBUG_关闭1()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DEBUG_关闭1_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DEBUG_开启2()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DEBUG_开启2_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DisablePortal2Rendering()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DisablePortal2Rendering_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void EnablePortal2Rendering()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EnablePortal2Rendering_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DisablePortal1Rendering()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DisablePortal1Rendering_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void EnablePortal1Rendering()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EnablePortal1Rendering_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPortal2Transform(FTransformDouble Transform, FTransformDouble CaptureTransform)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		__SetPortal2Transform_FunctionParams* ptr = (__SetPortal2Transform_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPortal2Transform_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Transform, Transform);
		Unsafe.Write(&ptr->CaptureTransform, CaptureTransform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPortal2Transform_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPortal1Transform(FTransformDouble Transform, FTransformDouble CaptureTransform)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		__SetPortal1Transform_FunctionParams* ptr = (__SetPortal1Transform_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPortal1Transform_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Transform, Transform);
		Unsafe.Write(&ptr->CaptureTransform, CaptureTransform);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPortal1Transform_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPortal2Bounds(FVector Bounds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__SetPortal2Bounds_FunctionParams* ptr = (__SetPortal2Bounds_FunctionParams*)(((long)stackalloc byte[51] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPortal2Bounds_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Bounds, Bounds);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPortal2Bounds_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPortal1Bounds(FVector Bounds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__SetPortal1Bounds_FunctionParams* ptr = (__SetPortal1Bounds_FunctionParams*)(((long)stackalloc byte[51] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPortal1Bounds_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Bounds, Bounds);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPortal1Bounds_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void DEBUG_开启1()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DEBUG_开启1_NativeFunctionPtr, (void*)null);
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
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	protected BP_Portal_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
