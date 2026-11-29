#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CameraComponent")]
[UnrealStructLayout(3376, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3376)]
public class UCameraComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CameraComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FieldOfView;

	internal static int __PropertyOffset_OrthoWidth;

	internal static int __PropertyOffset_OrthoNearClipPlane;

	internal static int __PropertyOffset_OrthoFarClipPlane;

	internal static int __PropertyOffset_AspectRatio;

	internal static int __PropertyOffset_bConstrainAspectRatio;

	internal static byte __PropertyMask_bConstrainAspectRatio;

	internal static int __PropertyOffset_bUseFieldOfViewForLOD;

	internal static byte __PropertyMask_bUseFieldOfViewForLOD;

	internal static int __PropertyOffset_bEnableScissorOffCenter;

	internal static byte __PropertyMask_bEnableScissorOffCenter;

	internal static int __PropertyOffset_bLockToHmd;

	internal static byte __PropertyMask_bLockToHmd;

	internal static int __PropertyOffset_bUsePawnControlRotation;

	internal static byte __PropertyMask_bUsePawnControlRotation;

	internal static int __PropertyOffset_ProjectionMode;

	internal static int __PropertyOffset_PostProcessBlendWeight;

	internal static int __PropertyOffset_PostProcessSettings;

	private FPostProcessSettings? _PostProcessSettings;

	public unsafe float FieldOfView
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FieldOfView);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FieldOfView) = value;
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

	public unsafe float OrthoNearClipPlane
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrthoNearClipPlane);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrthoNearClipPlane) = value;
		}
	}

	public unsafe float OrthoFarClipPlane
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OrthoFarClipPlane);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OrthoFarClipPlane) = value;
		}
	}

	public unsafe float AspectRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AspectRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AspectRatio) = value;
		}
	}

	public unsafe bool bConstrainAspectRatio
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bConstrainAspectRatio) & __PropertyMask_bConstrainAspectRatio) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bConstrainAspectRatio) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bConstrainAspectRatio) & ~__PropertyMask_bConstrainAspectRatio) | (value ? __PropertyMask_bConstrainAspectRatio : 0));
		}
	}

	public unsafe bool bUseFieldOfViewForLOD
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseFieldOfViewForLOD) & __PropertyMask_bUseFieldOfViewForLOD) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseFieldOfViewForLOD) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseFieldOfViewForLOD) & ~__PropertyMask_bUseFieldOfViewForLOD) | (value ? __PropertyMask_bUseFieldOfViewForLOD : 0));
		}
	}

	public unsafe bool bEnableScissorOffCenter
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableScissorOffCenter) & __PropertyMask_bEnableScissorOffCenter) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableScissorOffCenter) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableScissorOffCenter) & ~__PropertyMask_bEnableScissorOffCenter) | (value ? __PropertyMask_bEnableScissorOffCenter : 0));
		}
	}

	public unsafe bool bLockToHmd
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLockToHmd) & __PropertyMask_bLockToHmd) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLockToHmd) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLockToHmd) & ~__PropertyMask_bLockToHmd) | (value ? __PropertyMask_bLockToHmd : 0));
		}
	}

	public unsafe bool bUsePawnControlRotation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsePawnControlRotation) & __PropertyMask_bUsePawnControlRotation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsePawnControlRotation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsePawnControlRotation) & ~__PropertyMask_bUsePawnControlRotation) | (value ? __PropertyMask_bUsePawnControlRotation : 0));
		}
	}

	public unsafe TEnumAsByte<ECameraProjectionMode> ProjectionMode
	{
		get
		{
			return *(TEnumAsByte<ECameraProjectionMode>*)(NativePtr + __PropertyOffset_ProjectionMode);
		}
		set
		{
			*(TEnumAsByte<ECameraProjectionMode>*)(NativePtr + __PropertyOffset_ProjectionMode) = value;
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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCameraComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCameraComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetUseFieldOfViewForLOD(bool bInUseFieldOfViewForLOD)
	{
		__SetUseFieldOfViewForLOD_Internal(NativePtr, bInUseFieldOfViewForLOD);
	}

	public void SetProjectionMode(ECameraProjectionMode InProjectionMode)
	{
		__SetProjectionMode_Internal(NativePtr, InProjectionMode);
	}

	public void SetPostProcessBlendWeight(float InPostProcessBlendWeight)
	{
		__SetPostProcessBlendWeight_Internal(NativePtr, InPostProcessBlendWeight);
	}

	public void SetOrthoWidth(float InOrthoWidth)
	{
		__SetOrthoWidth_Internal(NativePtr, InOrthoWidth);
	}

	public void SetOrthoNearClipPlane(float InOrthoNearClipPlane)
	{
		__SetOrthoNearClipPlane_Internal(NativePtr, InOrthoNearClipPlane);
	}

	public void SetOrthoFarClipPlane(float InOrthoFarClipPlane)
	{
		__SetOrthoFarClipPlane_Internal(NativePtr, InOrthoFarClipPlane);
	}

	public void SetFieldOfView(float InFieldOfView)
	{
		__SetFieldOfView_Internal(NativePtr, InFieldOfView);
	}

	public void SetEnableScissorOffCenter(bool bInEnableScissorOffCenter)
	{
		__SetEnableScissorOffCenter_Internal(NativePtr, bInEnableScissorOffCenter);
	}

	public void SetConstraintAspectRatio(bool bInConstrainAspectRatio)
	{
		__SetConstraintAspectRatio_Internal(NativePtr, bInConstrainAspectRatio);
	}

	public void SetAspectRatio(float InAspectRatio)
	{
		__SetAspectRatio_Internal(NativePtr, InAspectRatio);
	}

	public void OnCameraMeshHiddenChanged()
	{
		__OnCameraMeshHiddenChanged_Internal(NativePtr);
	}

	public unsafe void KuroGetAdditiveOffset(ref FTransform OutAdditiveOffset, ref float OutAdditiveFOVOffset)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = OutAdditiveOffset;
		fixed (float* ptr = &OutAdditiveFOVOffset)
		{
			void* ptr2 = ptr;
			__KuroGetAdditiveOffset_Internal(NativePtr, ref reference, ref OutAdditiveFOVOffset);
			OutAdditiveOffset = reference;
		}
	}

	public void KuroClearExtraPostProcessBlends()
	{
		__KuroClearExtraPostProcessBlends_Internal(NativePtr);
	}

	public void KuroClearAdditiveOffset()
	{
		__KuroClearAdditiveOffset_Internal(NativePtr);
	}

	public void CameraFrustumHiddenSetter(bool bHidden)
	{
		__CameraFrustumHiddenSetter_Internal(NativePtr, bHidden);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseFieldOfViewForLOD_Internal(nint @this, bool bInUseFieldOfViewForLOD);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetProjectionMode_Internal(nint @this, TEnumAsByte<ECameraProjectionMode> InProjectionMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPostProcessBlendWeight_Internal(nint @this, float InPostProcessBlendWeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOrthoWidth_Internal(nint @this, float InOrthoWidth);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOrthoNearClipPlane_Internal(nint @this, float InOrthoNearClipPlane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOrthoFarClipPlane_Internal(nint @this, float InOrthoFarClipPlane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFieldOfView_Internal(nint @this, float InFieldOfView);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableScissorOffCenter_Internal(nint @this, bool bInEnableScissorOffCenter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetConstraintAspectRatio_Internal(nint @this, bool bInConstrainAspectRatio);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAspectRatio_Internal(nint @this, float InAspectRatio);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnCameraMeshHiddenChanged_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroGetAdditiveOffset_Internal(nint @this, ref FTransform OutAdditiveOffset, ref float OutAdditiveFOVOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroClearExtraPostProcessBlends_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroClearAdditiveOffset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CameraFrustumHiddenSetter_Internal(nint @this, bool bHidden);

	static UCameraComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CameraComponent");
	}

	protected UCameraComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
