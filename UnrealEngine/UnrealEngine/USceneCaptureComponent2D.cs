#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SceneCaptureComponent2D")]
[UnrealStructLayout(3744, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3744)]
public class USceneCaptureComponent2D : USceneCaptureComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SceneCaptureComponent2D";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bForceCaptureOnce;

	internal static byte __PropertyMask_bForceCaptureOnce;

	internal static int __PropertyOffset_bEnableCapture;

	internal static int __PropertyOffset_CaptureInterval;

	internal static int __PropertyOffset_CaptureMaxRTSize;

	internal static int __PropertyOffset_CaptureMaxRTSizeXScale;

	internal static int __PropertyOffset_CaptureMaxRTSizeYScale;

	internal static int __PropertyOffset_bIgnoreCaptureMaxRTSize;

	internal static int __PropertyOffset_ProjectionType;

	internal static int __PropertyOffset_FOVAngle;

	internal static int __PropertyOffset_OrthoWidth;

	internal static int __PropertyOffset_TextureTarget;

	internal static int __PropertyOffset_PostProcessSettings;

	private FPostProcessSettings? _PostProcessSettings;

	internal static int __PropertyOffset_PostProcessBlendWeight;

	internal static int __PropertyOffset_bOverride_CustomNearClippingPlane;

	internal static byte __PropertyMask_bOverride_CustomNearClippingPlane;

	internal static int __PropertyOffset_CustomNearClippingPlane;

	internal static int __PropertyOffset_bUseCustomAspectRatio;

	internal static byte __PropertyMask_bUseCustomAspectRatio;

	internal static int __PropertyOffset_CustomAspectRatio;

	internal static int __PropertyOffset_bUseCustomProjectionMatrix;

	internal static int __PropertyOffset_CustomProjectionMatrix;

	internal static int __PropertyOffset_bEnableClipPlane;

	internal static int __PropertyOffset_ClipPlaneBase;

	internal static int __PropertyOffset_ClipPlaneNormal;

	internal static int __PropertyOffset_bCameraCutThisFrame;

	internal static byte __PropertyMask_bCameraCutThisFrame;

	internal static int __PropertyOffset_bConsiderUnrenderedOpaquePixelAsFullyTranslucent;

	internal static byte __PropertyMask_bConsiderUnrenderedOpaquePixelAsFullyTranslucent;

	internal static int __PropertyOffset_bDisableFlipCopyGLES;

	public unsafe bool bForceCaptureOnce
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceCaptureOnce) & __PropertyMask_bForceCaptureOnce) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceCaptureOnce) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceCaptureOnce) & ~__PropertyMask_bForceCaptureOnce) | (value ? __PropertyMask_bForceCaptureOnce : 0));
		}
	}

	public unsafe byte bEnableCapture
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_bEnableCapture);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_bEnableCapture) = value;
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

	public unsafe int CaptureMaxRTSize
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSize);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSize) = value;
		}
	}

	public unsafe int CaptureMaxRTSizeXScale
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSizeXScale);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSizeXScale) = value;
		}
	}

	public unsafe int CaptureMaxRTSizeYScale
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSizeYScale);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CaptureMaxRTSizeYScale) = value;
		}
	}

	public unsafe bool bIgnoreCaptureMaxRTSize
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreCaptureMaxRTSize);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreCaptureMaxRTSize) = value;
		}
	}

	public unsafe TEnumAsByte<ECameraProjectionMode> ProjectionType
	{
		get
		{
			return *(TEnumAsByte<ECameraProjectionMode>*)(NativePtr + __PropertyOffset_ProjectionType);
		}
		set
		{
			*(TEnumAsByte<ECameraProjectionMode>*)(NativePtr + __PropertyOffset_ProjectionType) = value;
		}
	}

	public unsafe float FOVAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FOVAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FOVAngle) = value;
		}
	}

	public unsafe float OrthoWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrthoWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrthoWidth) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? TextureTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_TextureTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TextureTarget), value);
		}
	}

	public FPostProcessSettings PostProcessSettings
	{
		get
		{
			FastCheckIsValid();
			return _PostProcessSettings ?? (_PostProcessSettings = new FPostProcessSettings(NativePtr + __PropertyOffset_PostProcessSettings, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FPostProcessSettings.StaticStruct(), NativePtr + __PropertyOffset_PostProcessSettings, value.NativePtr);
		}
	}

	public unsafe float PostProcessBlendWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PostProcessBlendWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PostProcessBlendWeight) = value;
		}
	}

	public unsafe bool bOverride_CustomNearClippingPlane
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverride_CustomNearClippingPlane) & __PropertyMask_bOverride_CustomNearClippingPlane) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverride_CustomNearClippingPlane) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverride_CustomNearClippingPlane) & ~__PropertyMask_bOverride_CustomNearClippingPlane) | (value ? __PropertyMask_bOverride_CustomNearClippingPlane : 0));
		}
	}

	public unsafe float CustomNearClippingPlane
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CustomNearClippingPlane);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CustomNearClippingPlane) = value;
		}
	}

	public unsafe bool bUseCustomAspectRatio
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseCustomAspectRatio) & __PropertyMask_bUseCustomAspectRatio) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseCustomAspectRatio) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseCustomAspectRatio) & ~__PropertyMask_bUseCustomAspectRatio) | (value ? __PropertyMask_bUseCustomAspectRatio : 0));
		}
	}

	public unsafe float CustomAspectRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CustomAspectRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CustomAspectRatio) = value;
		}
	}

	public unsafe bool bUseCustomProjectionMatrix
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseCustomProjectionMatrix);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseCustomProjectionMatrix) = value;
		}
	}

	public unsafe FMatrix CustomProjectionMatrix
	{
		get
		{
			return *(FMatrix*)(NativePtr + __PropertyOffset_CustomProjectionMatrix);
		}
		set
		{
			*(FMatrix*)(NativePtr + __PropertyOffset_CustomProjectionMatrix) = value;
		}
	}

	public unsafe bool bEnableClipPlane
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableClipPlane);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableClipPlane) = value;
		}
	}

	public unsafe FVector ClipPlaneBase
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ClipPlaneBase);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ClipPlaneBase) = value;
		}
	}

	public unsafe FVector ClipPlaneNormal
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ClipPlaneNormal);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ClipPlaneNormal) = value;
		}
	}

	public unsafe bool bCameraCutThisFrame
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCameraCutThisFrame) & __PropertyMask_bCameraCutThisFrame) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCameraCutThisFrame) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCameraCutThisFrame) & ~__PropertyMask_bCameraCutThisFrame) | (value ? __PropertyMask_bCameraCutThisFrame : 0));
		}
	}

	public unsafe bool bConsiderUnrenderedOpaquePixelAsFullyTranslucent
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bConsiderUnrenderedOpaquePixelAsFullyTranslucent) & __PropertyMask_bConsiderUnrenderedOpaquePixelAsFullyTranslucent) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bConsiderUnrenderedOpaquePixelAsFullyTranslucent) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bConsiderUnrenderedOpaquePixelAsFullyTranslucent) & ~__PropertyMask_bConsiderUnrenderedOpaquePixelAsFullyTranslucent) | (value ? __PropertyMask_bConsiderUnrenderedOpaquePixelAsFullyTranslucent : 0));
		}
	}

	public unsafe bool bDisableFlipCopyGLES
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDisableFlipCopyGLES);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDisableFlipCopyGLES) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USceneCaptureComponent2D()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USceneCaptureComponent2D(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateCaptureParams(in FSceneCaptureComponent2DParams? Params, bool ForceCaptureOnce)
	{
		__UpdateCaptureParams_Internal(NativePtr, (Params ?? new FSceneCaptureComponent2DParams()).NativePtr, ForceCaptureOnce);
	}

	public void CaptureScene()
	{
		__CaptureScene_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateCaptureParams_Internal(nint @this, nint Params, bool ForceCaptureOnce);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CaptureScene_Internal(nint @this);

	static USceneCaptureComponent2D()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SceneCaptureComponent2D");
	}

	protected USceneCaptureComponent2D(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
