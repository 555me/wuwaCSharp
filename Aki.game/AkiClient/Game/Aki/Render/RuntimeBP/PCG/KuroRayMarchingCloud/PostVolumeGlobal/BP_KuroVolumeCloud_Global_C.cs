using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.PCG.KuroRayMarchingCloud.PostVolumeGlobal;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/PCG/KuroRayMarchingCloud/PostVolumeGlobal/BP_KuroVolumeCloud_Global.BP_KuroVolumeCloud_Global_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_KuroVolumeCloud_Global_C : AKuroBPCustomCookActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/PCG/KuroRayMarchingCloud/PostVolumeGlobal/BP_KuroVolumeCloud_Global.BP_KuroVolumeCloud_Global_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Cube;

	internal static int __PropertyOffset_CloudRange;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_bEditorTick;

	internal static int __PropertyOffset_bUpdateTransformAlways;

	internal static int __PropertyOffset_bDirty;

	internal static int __PropertyOffset_BakeFlowSpeed;

	internal static int __PropertyOffset_LastMaterial;

	internal static int __PropertyOffset_LastPosition;

	internal static int __PropertyOffset_LastScale;

	internal static int __PropertyOffset_bLocal;

	internal static int __PropertyOffset_CloudSpeed;

	internal static int __PropertyOffset_LocalSpeed;

	internal static int __PropertyOffset_FadeGroup_0_2_;

	internal static int __PropertyOffset_LocalOpacity;

	internal static int __PropertyOffset_ThunderColor;

	internal static int __PropertyOffset_ThunderSpeed;

	internal static int __PropertyOffset_ThunderTimeCounter;

	internal static int __PropertyOffset_ThunderCurve;

	internal static int __PropertyOffset_ThunderCurve2;

	internal static int __PropertyOffset_ThunderCurve3;

	internal static int __PropertyOffset_Scalar_Parameters;

	private TMap<FName, float>? _Scalar_Parameters;

	internal static int __PropertyOffset_Vector_Parameters;

	private TMap<FName, FLinearColor>? _Vector_Parameters;

	internal static int __PropertyOffset_Texture_Parameters;

	private TMap<FName, UTexture>? _Texture_Parameters;

	internal static int __PropertyOffset_bUseGlobalSpeed;

	internal static int __PropertyOffset_bEnableDistanceFade;

	internal static int __PropertyOffset_DistanceFadeWidth;

	internal static int __PropertyOffset_DistanceFade;

	internal static int __PropertyOffset_NowQuality;

	internal static int __PropertyOffset_LowQualityMesh;

	internal static int __PropertyOffset_CacheLocalOpacity;

	internal static int __PropertyOffset_LastNotAffectedByVRS;

	internal static int __PropertyOffset_LastQualityLevel;

	internal static int __PropertyOffset_MPC_GlobalShader;

	internal static int __PropertyOffset_VolumeCloudSpeedMulti;

	internal static int __PropertyOffset_bShouldTick;

	internal static int __PropertyOffset_bLocalOnlyForVRS;

	internal static int __PropertyOffset_bVolumeCloudNotAffectedByVRS;

	internal static int __PropertyOffset_bMac;

	internal static int __PropertyOffset_FadeGroupName;

	internal static int __PropertyOffset_vrsNotChanged;

	internal static int __PropertyOffset_VRSQualityOffset;

	private static nint __UpdateCloudShadingRateLocal_NativeFunctionPtr;

	private static nint __UpdateCloudShadingRate_NativeFunctionPtr;

	private static nint __CleanMID_NativeFunctionPtr;

	private static nint __CheckNeed_Update_NativeFunctionPtr;

	private static nint __Update_NativeFunctionPtr;

	private static nint __UpdateCloudLighting_NativeFunctionPtr;

	private static nint __UpdateCloudTransform_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __BeforeCookForMobile_NativeFunctionPtr;

	private static nint __BeforeCookForPC_NativeFunctionPtr;

	private static nint __BeforeSave_NativeFunctionPtr;

	private static nint __UpdateQualitySwitch_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	public unsafe UStaticMeshComponent? Cube
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cube));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Cube), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? CloudRange
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudRange));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudRange), (IUnrealUObject)(object)value);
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

	public unsafe bool bEditorTick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEditorTick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEditorTick) = value;
		}
	}

	public unsafe bool bUpdateTransformAlways
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUpdateTransformAlways);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUpdateTransformAlways) = value;
		}
	}

	public unsafe bool bDirty
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bDirty);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bDirty) = value;
		}
	}

	public unsafe FLinearColor BakeFlowSpeed
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BakeFlowSpeed));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BakeFlowSpeed), value);
		}
	}

	public unsafe UMaterialInterface? LastMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LastMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LastMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVectorDouble LastPosition
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastPosition));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastPosition), value);
		}
	}

	public unsafe FVectorDouble LastScale
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastScale));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastScale), value);
		}
	}

	public unsafe bool bLocal
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bLocal);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bLocal) = value;
		}
	}

	public unsafe FLinearColor CloudSpeed
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudSpeed));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CloudSpeed), value);
		}
	}

	public unsafe FLinearColor LocalSpeed
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocalSpeed));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocalSpeed), value);
		}
	}

	public unsafe int FadeGroup_0_2_
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeGroup_0_2_);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeGroup_0_2_) = value;
		}
	}

	public unsafe float LocalOpacity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocalOpacity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocalOpacity) = value;
		}
	}

	public unsafe FLinearColor ThunderColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderColor), value);
		}
	}

	public unsafe float ThunderSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderSpeed) = value;
		}
	}

	public unsafe float ThunderTimeCounter
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderTimeCounter);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderTimeCounter) = value;
		}
	}

	public unsafe UCurveFloat? ThunderCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? ThunderCurve2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderCurve2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderCurve2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? ThunderCurve3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderCurve3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ThunderCurve3), (IUnrealUObject)(object)value);
		}
	}

	public TMap<FName, float> Scalar_Parameters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Scalar_Parameters ?? (_Scalar_Parameters = new TMap<FName, float>(((UnrealObject)this).NativePtr + __PropertyOffset_Scalar_Parameters, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, float>(Scalar_Parameters, value);
		}
	}

	public TMap<FName, FLinearColor> Vector_Parameters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Vector_Parameters ?? (_Vector_Parameters = new TMap<FName, FLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_Vector_Parameters, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, FLinearColor>(Vector_Parameters, value);
		}
	}

	public TMap<FName, UTexture> Texture_Parameters
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Texture_Parameters ?? (_Texture_Parameters = new TMap<FName, UTexture>(((UnrealObject)this).NativePtr + __PropertyOffset_Texture_Parameters, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, UTexture>(Texture_Parameters, value);
		}
	}

	public unsafe bool bUseGlobalSpeed
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUseGlobalSpeed);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUseGlobalSpeed) = value;
		}
	}

	public unsafe bool bEnableDistanceFade
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableDistanceFade);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableDistanceFade) = value;
		}
	}

	public unsafe double DistanceFadeWidth
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceFadeWidth);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceFadeWidth) = value;
		}
	}

	public unsafe double DistanceFade
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceFade);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceFade) = value;
		}
	}

	public unsafe int NowQuality
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NowQuality);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NowQuality) = value;
		}
	}

	public unsafe AStaticMeshActor? LowQualityMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AStaticMeshActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LowQualityMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LowQualityMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float CacheLocalOpacity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CacheLocalOpacity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CacheLocalOpacity) = value;
		}
	}

	public unsafe bool LastNotAffectedByVRS
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastNotAffectedByVRS);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastNotAffectedByVRS) = value;
		}
	}

	public unsafe int LastQualityLevel
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastQualityLevel);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastQualityLevel) = value;
		}
	}

	public unsafe UMaterialParameterCollection? MPC_GlobalShader
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_GlobalShader));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MPC_GlobalShader), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float VolumeCloudSpeedMulti
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumeCloudSpeedMulti);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_VolumeCloudSpeedMulti) = value;
		}
	}

	public unsafe bool bShouldTick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bShouldTick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bShouldTick) = value;
		}
	}

	public unsafe bool bLocalOnlyForVRS
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bLocalOnlyForVRS);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bLocalOnlyForVRS) = value;
		}
	}

	public unsafe bool bVolumeCloudNotAffectedByVRS
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bVolumeCloudNotAffectedByVRS);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bVolumeCloudNotAffectedByVRS) = value;
		}
	}

	public unsafe bool bMac
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bMac);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bMac) = value;
		}
	}

	public unsafe FName FadeGroupName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeGroupName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeGroupName), value);
		}
	}

	public unsafe bool vrsNotChanged
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_vrsNotChanged);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_vrsNotChanged) = value;
		}
	}

	public unsafe int VRSQualityOffset
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_VRSQualityOffset);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_VRSQualityOffset) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/PCG/KuroRayMarchingCloud/PostVolumeGlobal/BP_KuroVolumeCloud_Global.BP_KuroVolumeCloud_Global_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_KuroVolumeCloud_Global_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_KuroVolumeCloud_Global_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateCloudShadingRateLocal()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateCloudShadingRateLocal_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateCloudShadingRate()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateCloudShadingRate_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CleanMID()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CleanMID_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CheckNeed_Update()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CheckNeed_Update_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Update()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Update_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateCloudLighting()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateCloudLighting_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateCloudTransform()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateCloudTransform_NativeFunctionPtr, (void*)null);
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

	[SkipLocalsInit]
	public unsafe virtual void EditorTick()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void BeforeCookForMobile()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeforeCookForMobile_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void BeforeCookForMobile_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BeforeCookForMobile_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void BeforeCookForPC()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeforeCookForPC_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void BeforeCookForPC_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BeforeCookForPC_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void BeforeSave()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeforeSave_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BeforeSave_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BeforeSave_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateQualitySwitch()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateQualitySwitch_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_KuroVolumeCloud_Global_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
