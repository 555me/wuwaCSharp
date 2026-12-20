using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.GamePlay.Bubble.Enum;
using AkiClient.Game.Aki.GamePlay.Bubble.Structure;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.GamePlay.Bubble;

[UnrealObjectPath("/Game/Aki/GamePlay/Bubble/PDA_BubbleBarrierConfig.PDA_BubbleBarrierConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class PDA_BubbleBarrierConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/Bubble/PDA_BubbleBarrierConfig.PDA_BubbleBarrierConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BubbleRadius;

	internal static int __PropertyOffset_RotateAngle;

	internal static int __PropertyOffset_RotateDuration;

	internal static int __PropertyOffset_CoreChargeMax;

	internal static int __PropertyOffset_RotateCurve;

	internal static int __PropertyOffset_PointModeThreshold;

	internal static int __PropertyOffset_MinSegments;

	internal static int __PropertyOffset_HighlightPointSize;

	internal static int __PropertyOffset_HudZOffset;

	internal static int __PropertyOffset_EliminateMarkDuration;

	internal static int __PropertyOffset_MatchEliminateDebugColor;

	internal static int __PropertyOffset_DisconnectEliminateDebugColor;

	internal static int __PropertyOffset_ProceduralShellHops;

	internal static int __PropertyOffset_ProceduralBlackRatio;

	internal static int __PropertyOffset_CenterDistance;

	internal static int __PropertyOffset_AimRayLength;

	internal static int __PropertyOffset_AimRayStartOffset;

	internal static int __PropertyOffset_BubbleInfo;

	private TMap<TEnumAsByte<BPE_BubbleColor>, SBubbleInfo>? _BubbleInfo;

	internal static int __PropertyOffset_BubbleDebugColor;

	private TMap<TEnumAsByte<BPE_BubbleColor>, FLinearColor>? _BubbleDebugColor;

	internal static int __PropertyOffset_BlockBubbleColor;

	internal static int __PropertyOffset_CoreMesh;

	internal static int __PropertyOffset_MaxBubbleCoordinate;

	internal static int __PropertyOffset_UniversalBubbleColor;

	internal static int __PropertyOffset_CoreMeshTransform;

	internal static int __PropertyOffset_BlinkSpeed;

	internal static int __PropertyOffset_BlinkMaxIntensity;

	internal static int __PropertyOffset_GhostTransparency;

	internal static int __PropertyOffset_ExplosionEffect;

	internal static int __PropertyOffset_ParticlesPerBubble;

	internal static int __PropertyOffset_PositionsName;

	internal static int __PropertyOffset_ColorsName;

	internal static int __PropertyOffset_SpawnCountName;

	internal static int __PropertyOffset_ParticlesPerBubbleName;

	internal static int __PropertyOffset_Collision;

	private FCollisionResponseContainer? _Collision;

	internal static int __PropertyOffset_CollisionEnabled;

	internal static int __PropertyOffset_CollisionObjectType;

	internal static int __PropertyOffset_CoreExposedEffect;

	internal static int __PropertyOffset_CoreHitEffect;

	internal static int __PropertyOffset_CoreBurstEffect;

	internal static int __PropertyOffset_CoreExposedMaterial;

	internal static int __PropertyOffset_CoreHitMaterial;

	internal static int __PropertyOffset_EliminateMeshHideDelay;

	internal static int __PropertyOffset_EliminateRotationDelay;

	internal static int __PropertyOffset_ManifestRevealDuration;

	internal static int __PropertyOffset_ManifestRevealCurve;

	internal static int __PropertyOffset_CenterMaskRadiusName;

	internal static int __PropertyOffset_EliminateAudioDelay;

	internal static int __PropertyOffset_CoreHitScaleCurve;

	internal static int __PropertyOffset_CoreHitScaleDelay;

	internal static int __PropertyOffset_CoreBurstCameraShake;

	internal static int __PropertyOffset_CoreBurstShakeInnerRadius;

	internal static int __PropertyOffset_CoreBurstShakeOuterRadius;

	internal static int __PropertyOffset_CoreBurstShakeFalloff;

	internal static int __PropertyOffset_CoreCollision;

	private FCollisionResponseContainer? _CoreCollision;

	internal static int __PropertyOffset_CoreCollisionEnabled;

	internal static int __PropertyOffset_CoreCollisionObjectType;

	public unsafe float BubbleRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleRadius) = value;
		}
	}

	public unsafe float RotateAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateAngle) = value;
		}
	}

	public unsafe float RotateDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateDuration) = value;
		}
	}

	public unsafe int CoreChargeMax
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreChargeMax);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreChargeMax) = value;
		}
	}

	public unsafe UCurveFloat? RotateCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RotateCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int PointModeThreshold
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointModeThreshold);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PointModeThreshold) = value;
		}
	}

	public unsafe int MinSegments
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinSegments);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinSegments) = value;
		}
	}

	public unsafe int HighlightPointSize
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HighlightPointSize);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_HighlightPointSize) = value;
		}
	}

	public unsafe float HudZOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HudZOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HudZOffset) = value;
		}
	}

	public unsafe float EliminateMarkDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EliminateMarkDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EliminateMarkDuration) = value;
		}
	}

	public unsafe FLinearColor MatchEliminateDebugColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MatchEliminateDebugColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MatchEliminateDebugColor), value);
		}
	}

	public unsafe FLinearColor DisconnectEliminateDebugColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisconnectEliminateDebugColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DisconnectEliminateDebugColor), value);
		}
	}

	public unsafe int ProceduralShellHops
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProceduralShellHops);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProceduralShellHops) = value;
		}
	}

	public unsafe float ProceduralBlackRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProceduralBlackRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ProceduralBlackRatio) = value;
		}
	}

	public unsafe float CenterDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterDistance) = value;
		}
	}

	public unsafe float AimRayLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimRayLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimRayLength) = value;
		}
	}

	public unsafe float AimRayStartOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimRayStartOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AimRayStartOffset) = value;
		}
	}

	public TMap<TEnumAsByte<BPE_BubbleColor>, SBubbleInfo> BubbleInfo
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BubbleInfo ?? (_BubbleInfo = new TMap<TEnumAsByte<BPE_BubbleColor>, SBubbleInfo>(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleInfo, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<BPE_BubbleColor>, SBubbleInfo>(BubbleInfo, value);
		}
	}

	public TMap<TEnumAsByte<BPE_BubbleColor>, FLinearColor> BubbleDebugColor
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BubbleDebugColor ?? (_BubbleDebugColor = new TMap<TEnumAsByte<BPE_BubbleColor>, FLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_BubbleDebugColor, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<TEnumAsByte<BPE_BubbleColor>, FLinearColor>(BubbleDebugColor, value);
		}
	}

	public unsafe TEnumAsByte<BPE_BubbleColor> BlockBubbleColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<BPE_BubbleColor>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlockBubbleColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlockBubbleColor), value);
		}
	}

	public unsafe UStaticMesh? CoreMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreMesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FIntVector MaxBubbleCoordinate
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FIntVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxBubbleCoordinate));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxBubbleCoordinate), value);
		}
	}

	public unsafe TEnumAsByte<BPE_BubbleColor> UniversalBubbleColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<BPE_BubbleColor>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UniversalBubbleColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_UniversalBubbleColor), value);
		}
	}

	public unsafe FTransform CoreMeshTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreMeshTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreMeshTransform), value);
		}
	}

	public unsafe float BlinkSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlinkSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlinkSpeed) = value;
		}
	}

	public unsafe float BlinkMaxIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlinkMaxIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlinkMaxIntensity) = value;
		}
	}

	public unsafe float GhostTransparency
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GhostTransparency);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GhostTransparency) = value;
		}
	}

	public TSoftObjectPtr<UEffectModelNiagara> ExplosionEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelNiagara>(((UnrealObject)this).NativePtr + __PropertyOffset_ExplosionEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_ExplosionEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe int ParticlesPerBubble
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParticlesPerBubble);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParticlesPerBubble) = value;
		}
	}

	public unsafe FName PositionsName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionsName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionsName), value);
		}
	}

	public unsafe FName ColorsName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorsName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorsName), value);
		}
	}

	public unsafe FName SpawnCountName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpawnCountName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SpawnCountName), value);
		}
	}

	public unsafe FName ParticlesPerBubbleName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParticlesPerBubbleName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParticlesPerBubbleName), value);
		}
	}

	public FCollisionResponseContainer Collision
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FCollisionResponseContainer obj = _Collision;
			if (obj == null)
			{
				FCollisionResponseContainer val = new FCollisionResponseContainer(((UnrealObject)this).NativePtr + __PropertyOffset_Collision, (UnrealObject)(object)this);
				FCollisionResponseContainer val2 = val;
				_Collision = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FCollisionResponseContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Collision, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe TEnumAsByte<ECollisionEnabled> CollisionEnabled
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECollisionEnabled>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionEnabled));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionEnabled), value);
		}
	}

	public unsafe TEnumAsByte<ECollisionChannel> CollisionObjectType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECollisionChannel>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionObjectType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionObjectType), value);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> CoreExposedEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_CoreExposedEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CoreExposedEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> CoreHitEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_CoreHitEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CoreHitEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UEffectModelGroup> CoreBurstEffect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelGroup>(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstEffect, (UnrealObject)(object)this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstEffect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public unsafe ItemMaterialControllerActorData? CoreExposedMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ItemMaterialControllerActorData>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreExposedMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreExposedMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe ItemMaterialControllerActorData? CoreHitMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ItemMaterialControllerActorData>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreHitMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreHitMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float EliminateMeshHideDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EliminateMeshHideDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EliminateMeshHideDelay) = value;
		}
	}

	public unsafe float EliminateRotationDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EliminateRotationDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EliminateRotationDelay) = value;
		}
	}

	public unsafe float ManifestRevealDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ManifestRevealDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ManifestRevealDuration) = value;
		}
	}

	public unsafe UCurveFloat? ManifestRevealCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ManifestRevealCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ManifestRevealCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FName CenterMaskRadiusName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterMaskRadiusName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CenterMaskRadiusName), value);
		}
	}

	public unsafe float EliminateAudioDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EliminateAudioDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EliminateAudioDelay) = value;
		}
	}

	public unsafe UCurveFloat? CoreHitScaleCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreHitScaleCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreHitScaleCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float CoreHitScaleDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreHitScaleDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreHitScaleDelay) = value;
		}
	}

	public unsafe TSubclassOf<UCameraShakeBase> CoreBurstCameraShake
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TSubclassOf<UCameraShakeBase>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstCameraShake));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstCameraShake), value);
		}
	}

	public unsafe float CoreBurstShakeInnerRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstShakeInnerRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstShakeInnerRadius) = value;
		}
	}

	public unsafe float CoreBurstShakeOuterRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstShakeOuterRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstShakeOuterRadius) = value;
		}
	}

	public unsafe float CoreBurstShakeFalloff
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstShakeFalloff);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreBurstShakeFalloff) = value;
		}
	}

	public FCollisionResponseContainer CoreCollision
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FCollisionResponseContainer obj = _CoreCollision;
			if (obj == null)
			{
				FCollisionResponseContainer val = new FCollisionResponseContainer(((UnrealObject)this).NativePtr + __PropertyOffset_CoreCollision, (UnrealObject)(object)this);
				FCollisionResponseContainer val2 = val;
				_CoreCollision = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FCollisionResponseContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_CoreCollision, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe TEnumAsByte<ECollisionEnabled> CoreCollisionEnabled
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECollisionEnabled>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreCollisionEnabled));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreCollisionEnabled), value);
		}
	}

	public unsafe TEnumAsByte<ECollisionChannel> CoreCollisionObjectType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECollisionChannel>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreCollisionObjectType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CoreCollisionObjectType), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/GamePlay/Bubble/PDA_BubbleBarrierConfig.PDA_BubbleBarrierConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public PDA_BubbleBarrierConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public PDA_BubbleBarrierConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected PDA_BubbleBarrierConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
