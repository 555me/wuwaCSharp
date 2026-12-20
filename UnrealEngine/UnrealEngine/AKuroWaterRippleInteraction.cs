#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroWaterRippleInteraction")]
[UnrealStructLayout(2304, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2304)]
public class AKuroWaterRippleInteraction : AKuroBPActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroWaterRippleInteraction";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AddNewMaterial;

	internal static int __PropertyOffset_tempToPrevMaterial;

	internal static int __PropertyOffset_DrawMaterial;

	internal static int __PropertyOffset_bSim;

	internal static int __PropertyOffset_PrevState;

	internal static int __PropertyOffset_State;

	internal static int __PropertyOffset_Step;

	internal static int __PropertyOffset_captureSize;

	internal static int __PropertyOffset_rippleMaterial;

	internal static int __PropertyOffset_prevRT;

	internal static int __PropertyOffset_currentRT;

	internal static int __PropertyOffset_PlayerLocation;

	internal static int __PropertyOffset_Offset;

	internal static int __PropertyOffset_PlayerSize;

	internal static int __PropertyOffset_Global_MPC;

	internal static int __PropertyOffset_bPlayerInWaterLast;

	internal static int __PropertyOffset_RippleDistanceNormal;

	internal static int __PropertyOffset_RippleDistanceFluo;

	internal static int __PropertyOffset_LastRippleLocationNormal;

	internal static int __PropertyOffset_RippleOffset;

	internal static int __PropertyOffset_LastRippleLocationFluo;

	internal static int __PropertyOffset_SwimRippleOffset;

	internal static int __PropertyOffset_PlayerPosNormal;

	internal static int __PropertyOffset_PlayerPosFluo;

	internal static int __PropertyOffset_LastRipplePastTime;

	internal static int __PropertyOffset_InFixedRippleArea;

	internal static int __PropertyOffset_PersistRT;

	internal static int __PropertyOffset_bSetUV;

	internal static int __PropertyOffset_FlightRayLength;

	internal static int __PropertyOffset_CurrRippleOffset;

	internal static int __PropertyOffset_CurrRippleIntensity;

	internal static int __PropertyOffset_RippleIntensity;

	internal static int __PropertyOffset_FlyMaxDistance;

	internal static int __PropertyOffset_FlyMinDistance;

	internal static int __PropertyOffset_RippleAttenuation;

	internal static int __PropertyOffset_BulletMinConnectDistance;

	internal static int __PropertyOffset_BulletMaxConnectDistance;

	internal static int __PropertyOffset_Distance;

	internal static int __PropertyOffset_BulletLastHitTime0;

	internal static int __PropertyOffset_BulletPointList0;

	private TArray<FVectorDouble>? _BulletPointList0;

	internal static int __PropertyOffset_BulletLastHitTime1;

	internal static int __PropertyOffset_BulletPointList1;

	private TArray<FVectorDouble>? _BulletPointList1;

	internal static int __PropertyOffset_BulletLastHitTime2;

	internal static int __PropertyOffset_BulletPointList2;

	private TArray<FVectorDouble>? _BulletPointList2;

	internal static int __PropertyOffset_CatMullStep;

	internal static int __PropertyOffset_Alpha;

	internal static int __PropertyOffset_Tension;

	internal static int __PropertyOffset_PointRT;

	internal static int __PropertyOffset_AddPointsMaterial;

	internal static int __PropertyOffset_AddCapsuleMaterial;

	internal static int __PropertyOffset_CurrentRippleCenter;

	internal static int __PropertyOffset_RippleCenterOffset;

	internal static int __PropertyOffset_bEnableSwimRipple;

	internal static int __PropertyOffset_WaterDepth;

	internal static int __PropertyOffset_FallJumpDepthThreshold;

	internal static int __PropertyOffset_bForceSwimRipple;

	internal static int __PropertyOffset_bRippleSimulationActive;

	internal static int __PropertyOffset_bRippleNeedsTrackingRebase;

	internal static int __PropertyOffset_CompactAlphaRenderTarget;

	internal static int __PropertyOffset_NativeCurrentRT;

	internal static int __PropertyOffset_NativePrevRT;

	internal static int __PropertyOffset_NativePersistRT;

	internal static int __PropertyOffset_NativeFinalRT;

	internal static int __PropertyOffset_NativeCompactAlphaRT;

	internal static int __PropertyOffset_NativePointRT;

	internal static int __PropertyOffset_NativeGlobalMPC;

	internal static int __PropertyOffset_NativeDrawMID;

	internal static int __PropertyOffset_NativeAddMID;

	internal static int __PropertyOffset_NativeRippleMID;

	internal static int __PropertyOffset_NativeCopyMID;

	internal static int __PropertyOffset_NativePointsMID;

	internal static int __PropertyOffset_NativeCapsuleMID;

	internal static int __PropertyOffset_ConfiguredFinalRT;

	internal static int __PropertyOffset_ConfiguredMaterials;

	private TArray<UMaterialInterface>? _ConfiguredMaterials;

	internal static int __PropertyOffset_ConfiguredGlobalMPC;

	public unsafe UMaterialInstanceDynamic? AddNewMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_AddNewMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AddNewMaterial), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? tempToPrevMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_tempToPrevMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_tempToPrevMaterial), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DrawMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_DrawMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DrawMaterial), value);
		}
	}

	public unsafe bool bSim
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSim);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSim) = value;
		}
	}

	public unsafe int PrevState
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PrevState);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PrevState) = value;
		}
	}

	public unsafe int State
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_State);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_State) = value;
		}
	}

	public unsafe float Step
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Step);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Step) = value;
		}
	}

	public unsafe float captureSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_captureSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_captureSize) = value;
		}
	}

	public unsafe UMaterialInstanceDynamic? rippleMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_rippleMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_rippleMaterial), value);
		}
	}

	public unsafe UTextureRenderTarget2D? prevRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_prevRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_prevRT), value);
		}
	}

	public unsafe UTextureRenderTarget2D? currentRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_currentRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_currentRT), value);
		}
	}

	public unsafe FVector PlayerLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_PlayerLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_PlayerLocation) = value;
		}
	}

	public unsafe FVector2D Offset
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Offset);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Offset) = value;
		}
	}

	public unsafe float PlayerSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PlayerSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PlayerSize) = value;
		}
	}

	public unsafe UMaterialParameterCollection? Global_MPC
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(NativePtr + __PropertyOffset_Global_MPC));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Global_MPC), value);
		}
	}

	public unsafe bool bPlayerInWaterLast
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPlayerInWaterLast);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPlayerInWaterLast) = value;
		}
	}

	public unsafe float RippleDistanceNormal
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RippleDistanceNormal);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RippleDistanceNormal) = value;
		}
	}

	public unsafe float RippleDistanceFluo
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RippleDistanceFluo);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RippleDistanceFluo) = value;
		}
	}

	public unsafe FVector LastRippleLocationNormal
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LastRippleLocationNormal);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LastRippleLocationNormal) = value;
		}
	}

	public unsafe float RippleOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RippleOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RippleOffset) = value;
		}
	}

	public unsafe FVector LastRippleLocationFluo
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LastRippleLocationFluo);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LastRippleLocationFluo) = value;
		}
	}

	public unsafe float SwimRippleOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SwimRippleOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SwimRippleOffset) = value;
		}
	}

	public unsafe FVector2D PlayerPosNormal
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_PlayerPosNormal);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_PlayerPosNormal) = value;
		}
	}

	public unsafe FVector2D PlayerPosFluo
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_PlayerPosFluo);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_PlayerPosFluo) = value;
		}
	}

	public unsafe float LastRipplePastTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LastRipplePastTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LastRipplePastTime) = value;
		}
	}

	public unsafe bool InFixedRippleArea
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_InFixedRippleArea);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_InFixedRippleArea) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? PersistRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_PersistRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PersistRT), value);
		}
	}

	public unsafe bool bSetUV
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSetUV);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSetUV) = value;
		}
	}

	public unsafe double FlightRayLength
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_FlightRayLength);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_FlightRayLength) = value;
		}
	}

	public unsafe float CurrRippleOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrRippleOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrRippleOffset) = value;
		}
	}

	public unsafe float CurrRippleIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrRippleIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrRippleIntensity) = value;
		}
	}

	public unsafe float RippleIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RippleIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RippleIntensity) = value;
		}
	}

	public unsafe float FlyMaxDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FlyMaxDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FlyMaxDistance) = value;
		}
	}

	public unsafe float FlyMinDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FlyMinDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FlyMinDistance) = value;
		}
	}

	public unsafe float RippleAttenuation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RippleAttenuation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RippleAttenuation) = value;
		}
	}

	public unsafe float BulletMinConnectDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BulletMinConnectDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BulletMinConnectDistance) = value;
		}
	}

	public unsafe float BulletMaxConnectDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BulletMaxConnectDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BulletMaxConnectDistance) = value;
		}
	}

	public unsafe double Distance
	{
		get
		{
			return *(double*)(NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(double*)(NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	public unsafe float BulletLastHitTime0
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BulletLastHitTime0);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BulletLastHitTime0) = value;
		}
	}

	public TArray<FVectorDouble> BulletPointList0
	{
		get
		{
			FastCheckIsValid();
			return _BulletPointList0 ?? (_BulletPointList0 = new TArray<FVectorDouble>(NativePtr + __PropertyOffset_BulletPointList0, this));
		}
		set
		{
			BulletPointList0.CopyAssign(value);
		}
	}

	public unsafe float BulletLastHitTime1
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BulletLastHitTime1);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BulletLastHitTime1) = value;
		}
	}

	public TArray<FVectorDouble> BulletPointList1
	{
		get
		{
			FastCheckIsValid();
			return _BulletPointList1 ?? (_BulletPointList1 = new TArray<FVectorDouble>(NativePtr + __PropertyOffset_BulletPointList1, this));
		}
		set
		{
			BulletPointList1.CopyAssign(value);
		}
	}

	public unsafe float BulletLastHitTime2
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BulletLastHitTime2);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BulletLastHitTime2) = value;
		}
	}

	public TArray<FVectorDouble> BulletPointList2
	{
		get
		{
			FastCheckIsValid();
			return _BulletPointList2 ?? (_BulletPointList2 = new TArray<FVectorDouble>(NativePtr + __PropertyOffset_BulletPointList2, this));
		}
		set
		{
			BulletPointList2.CopyAssign(value);
		}
	}

	public unsafe int CatMullStep
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CatMullStep);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CatMullStep) = value;
		}
	}

	public unsafe float Alpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Alpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Alpha) = value;
		}
	}

	public unsafe float Tension
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Tension);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Tension) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? PointRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_PointRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PointRT), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? AddPointsMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_AddPointsMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AddPointsMaterial), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? AddCapsuleMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_AddCapsuleMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AddCapsuleMaterial), value);
		}
	}

	public unsafe FVector2D CurrentRippleCenter
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_CurrentRippleCenter);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_CurrentRippleCenter) = value;
		}
	}

	public unsafe FVector2D RippleCenterOffset
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_RippleCenterOffset);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_RippleCenterOffset) = value;
		}
	}

	public unsafe bool bEnableSwimRipple
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableSwimRipple);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableSwimRipple) = value;
		}
	}

	public unsafe float WaterDepth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WaterDepth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WaterDepth) = value;
		}
	}

	public unsafe float FallJumpDepthThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FallJumpDepthThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FallJumpDepthThreshold) = value;
		}
	}

	public unsafe bool bForceSwimRipple
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceSwimRipple);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceSwimRipple) = value;
		}
	}

	public unsafe bool bRippleSimulationActive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRippleSimulationActive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRippleSimulationActive) = value;
		}
	}

	public unsafe bool bRippleNeedsTrackingRebase
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRippleNeedsTrackingRebase);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRippleNeedsTrackingRebase) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? CompactAlphaRenderTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_CompactAlphaRenderTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CompactAlphaRenderTarget), value);
		}
	}

	public unsafe UTextureRenderTarget2D? NativeCurrentRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_NativeCurrentRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativeCurrentRT), value);
		}
	}

	public unsafe UTextureRenderTarget2D? NativePrevRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_NativePrevRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativePrevRT), value);
		}
	}

	public unsafe UTextureRenderTarget2D? NativePersistRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_NativePersistRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativePersistRT), value);
		}
	}

	public unsafe UTextureRenderTarget2D? NativeFinalRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_NativeFinalRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativeFinalRT), value);
		}
	}

	public unsafe UTextureRenderTarget2D? NativeCompactAlphaRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_NativeCompactAlphaRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativeCompactAlphaRT), value);
		}
	}

	public unsafe UTextureRenderTarget2D? NativePointRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_NativePointRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativePointRT), value);
		}
	}

	public unsafe UMaterialParameterCollection? NativeGlobalMPC
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(NativePtr + __PropertyOffset_NativeGlobalMPC));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativeGlobalMPC), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? NativeDrawMID
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_NativeDrawMID));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativeDrawMID), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? NativeAddMID
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_NativeAddMID));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativeAddMID), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? NativeRippleMID
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_NativeRippleMID));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativeRippleMID), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? NativeCopyMID
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_NativeCopyMID));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativeCopyMID), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? NativePointsMID
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_NativePointsMID));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativePointsMID), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? NativeCapsuleMID
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_NativeCapsuleMID));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NativeCapsuleMID), value);
		}
	}

	public unsafe UTextureRenderTarget2D? ConfiguredFinalRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_ConfiguredFinalRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ConfiguredFinalRT), value);
		}
	}

	public TArray<UMaterialInterface> ConfiguredMaterials
	{
		get
		{
			FastCheckIsValid();
			return _ConfiguredMaterials ?? (_ConfiguredMaterials = new TArray<UMaterialInterface>(NativePtr + __PropertyOffset_ConfiguredMaterials, this));
		}
		set
		{
			ConfiguredMaterials.CopyAssign(value);
		}
	}

	public unsafe UMaterialParameterCollection? ConfiguredGlobalMPC
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(NativePtr + __PropertyOffset_ConfiguredGlobalMPC));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ConfiguredGlobalMPC), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroWaterRippleInteraction()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroWaterRippleInteraction(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool UsesCompactRippleHistory()
	{
		return __UsesCompactRippleHistory_Internal(NativePtr);
	}

	public bool UpdateRippleTrackingOnly()
	{
		return __UpdateRippleTrackingOnly_Internal(NativePtr);
	}

	public bool UpdateRippleFromSnapshot(bool bIsTsCharacter, bool bInWater, FVectorDouble GravityDirection)
	{
		return __UpdateRippleFromSnapshot_Internal(NativePtr, bIsTsCharacter, bInWater, GravityDirection);
	}

	public void SetRippleSimulationActive(bool bActive)
	{
		__SetRippleSimulationActive_Internal(NativePtr, bActive);
	}

	public bool RequestRippleActivation(bool bEnabled)
	{
		return __RequestRippleActivation_Internal(NativePtr, bEnabled);
	}

	public void ReleaseRipple()
	{
		__ReleaseRipple_Internal(NativePtr);
	}

	public bool IsRippleActive()
	{
		return __IsRippleActive_Internal(NativePtr);
	}

	public long GetPrivateGPUBytes()
	{
		return __GetPrivateGPUBytes_Internal(NativePtr);
	}

	public virtual void EvaluateRippleResumeState()
	{
		__EvaluateRippleResumeState_Internal(NativePtr);
	}

	public bool CopyCompactRippleOutput(UTextureRenderTarget2D? OutputTarget)
	{
		return __CopyCompactRippleOutput_Internal(NativePtr, OutputTarget?.NativePtr ?? IntPtr.Zero);
	}

	public bool ConsumeExternalPointDraw(UMaterialInstanceDynamic? SourceMID, UTextureRenderTarget2D? SourceTarget, float ProjectionCaptureSize)
	{
		return __ConsumeExternalPointDraw_Internal(NativePtr, SourceMID?.NativePtr ?? IntPtr.Zero, SourceTarget?.NativePtr ?? IntPtr.Zero, ProjectionCaptureSize);
	}

	public ACharacter? CollectRippleFrameInput(float DeltaSeconds)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ACharacter>(__CollectRippleFrameInput_Internal(NativePtr, DeltaSeconds));
	}

	public void ClearRipple()
	{
		__ClearRipple_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UsesCompactRippleHistory_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UpdateRippleTrackingOnly_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UpdateRippleFromSnapshot_Internal(nint @this, bool bIsTsCharacter, bool bInWater, FVectorDouble GravityDirection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRippleSimulationActive_Internal(nint @this, bool bActive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RequestRippleActivation_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReleaseRipple_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRippleActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __GetPrivateGPUBytes_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EvaluateRippleResumeState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CopyCompactRippleOutput_Internal(nint @this, nint OutputTarget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ConsumeExternalPointDraw_Internal(nint @this, nint SourceMID, nint SourceTarget, float ProjectionCaptureSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CollectRippleFrameInput_Internal(nint @this, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearRipple_Internal(nint @this);

	static AKuroWaterRippleInteraction()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroWaterRippleInteraction");
	}

	protected AKuroWaterRippleInteraction(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
