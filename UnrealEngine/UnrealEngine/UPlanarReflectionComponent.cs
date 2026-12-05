using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PlanarReflectionComponent")]
[UnrealStructLayout(1168, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1168)]
public class UPlanarReflectionComponent : USceneCaptureComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetMaxViewDistanceOverride_FunctionParams
	{
		[FieldOffset(0)]
		public float InMaxViewDistanceOverride;
	}

	public new const string __ObjectPath = "/Script/Engine.PlanarReflectionComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PreviewBox;

	internal static int __PropertyOffset_NormalDistortionStrength;

	internal static int __PropertyOffset_PrefilterRoughness;

	internal static int __PropertyOffset_PrefilterRoughnessDistance;

	internal static int __PropertyOffset_ScreenPercentage;

	internal static int __PropertyOffset_MirrorHalfWidth;

	internal static int __PropertyOffset_MirrorHalfHeight;

	internal static int __PropertyOffset_MirrorBoundsPadding;

	internal static int __PropertyOffset_ExtraFOV;

	internal static int __PropertyOffset_DistanceFromPlaneFadeStart_DEPRECATED;

	internal static int __PropertyOffset_DistanceFromPlaneFadeEnd_DEPRECATED;

	internal static int __PropertyOffset_DistanceFromPlaneFadeoutStart;

	internal static int __PropertyOffset_DistanceFromPlaneFadeoutEnd;

	internal static int __PropertyOffset_AngleFromPlaneFadeStart;

	internal static int __PropertyOffset_AngleFromPlaneFadeEnd;

	internal static int __PropertyOffset_bShowPreviewPlane;

	internal static int __PropertyOffset_bCustomComposite;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_bEnableCapture;

	internal static int __PropertyOffset_CaptureInterval;

	internal static int __PropertyOffset_bRenderDynamicShadows;

	internal static int __PropertyOffset_bRenderDecals;

	internal static int __PropertyOffset_bRenderAmbientOcclusion;

	internal static int __PropertyOffset_bRenderTranslucency;

	internal static int __PropertyOffset_bRenderFog;

	internal static int __PropertyOffset_bRenderAtmosphere;

	internal static int __PropertyOffset_bRenderGodRay;

	internal static int __PropertyOffset_bRenderVolumetricLight;

	internal static int __PropertyOffset_bRenderDataDistortion;

	internal static int __PropertyOffset_bRenderKuroCloud;

	internal static int __PropertyOffset_bEnableGaussianPrefilter;

	internal static int __PropertyOffset_bRenderSceneTwoSided;

	internal static int __PropertyOffset_bApplyPrimitivePlanarReflectionRenderOffset;

	internal static int __PropertyOffset_bRenderParticlesInPlanarReflection;

	private static nint __SetMaxViewDistanceOverride_NativeFunctionPtr;

	public unsafe UBoxComponent? PreviewBox
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(NativePtr + __PropertyOffset_PreviewBox));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PreviewBox), value);
		}
	}

	public unsafe float NormalDistortionStrength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NormalDistortionStrength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NormalDistortionStrength) = value;
		}
	}

	public unsafe float PrefilterRoughness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PrefilterRoughness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PrefilterRoughness) = value;
		}
	}

	public unsafe float PrefilterRoughnessDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PrefilterRoughnessDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PrefilterRoughnessDistance) = value;
		}
	}

	public unsafe int ScreenPercentage
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ScreenPercentage);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ScreenPercentage) = value;
		}
	}

	public unsafe float MirrorHalfWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MirrorHalfWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MirrorHalfWidth) = value;
		}
	}

	public unsafe float MirrorHalfHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MirrorHalfHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MirrorHalfHeight) = value;
		}
	}

	public unsafe float MirrorBoundsPadding
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MirrorBoundsPadding);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MirrorBoundsPadding) = value;
		}
	}

	public unsafe float ExtraFOV
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ExtraFOV);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ExtraFOV) = value;
		}
	}

	public unsafe float DistanceFromPlaneFadeStart_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DistanceFromPlaneFadeStart_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DistanceFromPlaneFadeStart_DEPRECATED) = value;
		}
	}

	public unsafe float DistanceFromPlaneFadeEnd_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DistanceFromPlaneFadeEnd_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DistanceFromPlaneFadeEnd_DEPRECATED) = value;
		}
	}

	public unsafe float DistanceFromPlaneFadeoutStart
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DistanceFromPlaneFadeoutStart);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DistanceFromPlaneFadeoutStart) = value;
		}
	}

	public unsafe float DistanceFromPlaneFadeoutEnd
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DistanceFromPlaneFadeoutEnd);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DistanceFromPlaneFadeoutEnd) = value;
		}
	}

	public unsafe float AngleFromPlaneFadeStart
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AngleFromPlaneFadeStart);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AngleFromPlaneFadeStart) = value;
		}
	}

	public unsafe float AngleFromPlaneFadeEnd
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AngleFromPlaneFadeEnd);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AngleFromPlaneFadeEnd) = value;
		}
	}

	public unsafe bool bShowPreviewPlane
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bShowPreviewPlane);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bShowPreviewPlane) = value;
		}
	}

	public unsafe bool bCustomComposite
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCustomComposite);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCustomComposite) = value;
		}
	}

	public unsafe int Priority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public unsafe bool bEnableCapture
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableCapture);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableCapture) = value;
		}
	}

	public unsafe float CaptureInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CaptureInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CaptureInterval) = value;
		}
	}

	public unsafe bool bRenderDynamicShadows
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderDynamicShadows);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderDynamicShadows) = value;
		}
	}

	public unsafe bool bRenderDecals
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderDecals);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderDecals) = value;
		}
	}

	public unsafe bool bRenderAmbientOcclusion
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderAmbientOcclusion);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderAmbientOcclusion) = value;
		}
	}

	public unsafe bool bRenderTranslucency
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderTranslucency);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderTranslucency) = value;
		}
	}

	public unsafe bool bRenderFog
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderFog);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderFog) = value;
		}
	}

	public unsafe bool bRenderAtmosphere
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderAtmosphere);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderAtmosphere) = value;
		}
	}

	public unsafe bool bRenderGodRay
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderGodRay);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderGodRay) = value;
		}
	}

	public unsafe bool bRenderVolumetricLight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderVolumetricLight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderVolumetricLight) = value;
		}
	}

	public unsafe bool bRenderDataDistortion
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderDataDistortion);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderDataDistortion) = value;
		}
	}

	public unsafe bool bRenderKuroCloud
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderKuroCloud);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderKuroCloud) = value;
		}
	}

	public unsafe bool bEnableGaussianPrefilter
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableGaussianPrefilter);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableGaussianPrefilter) = value;
		}
	}

	public unsafe bool bRenderSceneTwoSided
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderSceneTwoSided);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderSceneTwoSided) = value;
		}
	}

	public unsafe bool bApplyPrimitivePlanarReflectionRenderOffset
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bApplyPrimitivePlanarReflectionRenderOffset);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bApplyPrimitivePlanarReflectionRenderOffset) = value;
		}
	}

	public unsafe bool bRenderParticlesInPlanarReflection
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderParticlesInPlanarReflection);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderParticlesInPlanarReflection) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPlanarReflectionComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPlanarReflectionComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetMaxViewDistanceOverride(float InMaxViewDistanceOverride)
	{
		__SetMaxViewDistanceOverride_FunctionParams* ptr = (__SetMaxViewDistanceOverride_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetMaxViewDistanceOverride_NativeFunctionPtr, ptr);
		ptr->InMaxViewDistanceOverride = InMaxViewDistanceOverride;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetMaxViewDistanceOverride_NativeFunctionPtr, ptr);
	}

	public void RequestCapture()
	{
		__RequestCapture_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RequestCapture_Internal(nint @this);

	static UPlanarReflectionComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PlanarReflectionComponent");
	}

	protected UPlanarReflectionComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
