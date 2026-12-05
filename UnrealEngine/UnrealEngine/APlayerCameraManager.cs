#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PlayerCameraManager")]
[UnrealStructLayout(18432, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 18432)]
public class APlayerCameraManager : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __PhotographyCameraModify_FunctionParams
	{
		[FieldOffset(0)]
		public FVector NewCameraLocation;

		[FieldOffset(12)]
		public FVector PreviousCameraLocation;

		[FieldOffset(24)]
		public FVector OriginalCameraLocation;

		[FieldOffset(36)]
		public FVector ResultCameraLocation;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __BlueprintUpdateCamera_FunctionParams
	{
		[FieldOffset(0)]
		public nint CameraTarget;

		[FieldOffset(8)]
		public FVector NewCameraLocation;

		[FieldOffset(20)]
		public FRotator NewCameraRotation;

		[FieldOffset(32)]
		public float NewCameraFOV;

		[FieldOffset(36)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.PlayerCameraManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PCOwner;

	internal static int __PropertyOffset_TransformComponent;

	internal static int __PropertyOffset_DefaultFOV;

	internal static int __PropertyOffset_DefaultOrthoWidth;

	internal static int __PropertyOffset_DefaultAspectRatio;

	internal static int __PropertyOffset_ViewPointOverride;

	internal static int __PropertyOffset_ViewSizeOverride;

	internal static int __PropertyOffset_FadeColor;

	internal static int __PropertyOffset_FadeAmount;

	internal static int __PropertyOffset_ViewTarget;

	private FTViewTarget? _ViewTarget;

	internal static int __PropertyOffset_PendingViewTarget;

	private FTViewTarget? _PendingViewTarget;

	internal static int __PropertyOffset_ModifierList;

	private TArray<UCameraModifier>? _ModifierList;

	internal static int __PropertyOffset_DefaultModifiers;

	private TArray<TSubclassOf<UCameraModifier>>? _DefaultModifiers;

	internal static int __PropertyOffset_FreeCamDistance;

	internal static int __PropertyOffset_FreeCamOffset;

	internal static int __PropertyOffset_ViewTargetOffset;

	internal static int __PropertyOffset_OnAudioFadeChangeEvent;

	private FOnAudioFadeChangeSignature? _OnAudioFadeChangeEvent;

	internal static int __PropertyOffset_CachedCameraShakeMod;

	internal static int __PropertyOffset_bOpenCameraShake;

	internal static int __PropertyOffset_PostProcessBlendCache;

	private TArray<FPostProcessSettings>? _PostProcessBlendCache;

	internal static int __PropertyOffset_AnimCameraActor;

	internal static int __PropertyOffset_bIsOrthographic;

	internal static byte __PropertyMask_bIsOrthographic;

	internal static int __PropertyOffset_bDefaultConstrainAspectRatio;

	internal static byte __PropertyMask_bDefaultConstrainAspectRatio;

	internal static int __PropertyOffset_bEnableFading;

	internal static byte __PropertyMask_bEnableFading;

	internal static int __PropertyOffset_bClientSimulatingViewTarget;

	internal static byte __PropertyMask_bClientSimulatingViewTarget;

	internal static int __PropertyOffset_bUseClientSideCameraUpdates;

	internal static byte __PropertyMask_bUseClientSideCameraUpdates;

	internal static int __PropertyOffset_bGameCameraCutThisFrame;

	internal static byte __PropertyMask_bGameCameraCutThisFrame;

	internal static int __PropertyOffset_ViewPitchMin;

	internal static int __PropertyOffset_ViewPitchMax;

	internal static int __PropertyOffset_ViewYawMin;

	internal static int __PropertyOffset_ViewYawMax;

	internal static int __PropertyOffset_ViewRollMin;

	internal static int __PropertyOffset_ViewRollMax;

	internal static int __PropertyOffset_ServerUpdateCameraTimeout;

	internal static int __PropertyOffset_CameraModifyCustomTimeDilation;

	public unsafe APlayerController? PCOwner
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<APlayerController>((void**)(NativePtr + __PropertyOffset_PCOwner));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PCOwner), value);
		}
	}

	public unsafe USceneComponent? TransformComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_TransformComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TransformComponent), value);
		}
	}

	public unsafe float DefaultFOV
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultFOV);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultFOV) = value;
		}
	}

	public unsafe float DefaultOrthoWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultOrthoWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultOrthoWidth) = value;
		}
	}

	public unsafe float DefaultAspectRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultAspectRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultAspectRatio) = value;
		}
	}

	public unsafe FVector2D ViewPointOverride
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_ViewPointOverride);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_ViewPointOverride) = value;
		}
	}

	public unsafe FVector2D ViewSizeOverride
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_ViewSizeOverride);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_ViewSizeOverride) = value;
		}
	}

	public unsafe FLinearColor FadeColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_FadeColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_FadeColor) = value;
		}
	}

	public unsafe float FadeAmount
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FadeAmount);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FadeAmount) = value;
		}
	}

	public FTViewTarget ViewTarget
	{
		get
		{
			FastCheckIsValid();
			return _ViewTarget ?? (_ViewTarget = new FTViewTarget(NativePtr + __PropertyOffset_ViewTarget, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTViewTarget.StaticStruct(), NativePtr + __PropertyOffset_ViewTarget, value.NativePtr);
		}
	}

	public FTViewTarget PendingViewTarget
	{
		get
		{
			FastCheckIsValid();
			return _PendingViewTarget ?? (_PendingViewTarget = new FTViewTarget(NativePtr + __PropertyOffset_PendingViewTarget, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FTViewTarget.StaticStruct(), NativePtr + __PropertyOffset_PendingViewTarget, value.NativePtr);
		}
	}

	public TArray<UCameraModifier> ModifierList
	{
		get
		{
			FastCheckIsValid();
			return _ModifierList ?? (_ModifierList = new TArray<UCameraModifier>(NativePtr + __PropertyOffset_ModifierList, this));
		}
		set
		{
			ModifierList.CopyAssign(value);
		}
	}

	public TArray<TSubclassOf<UCameraModifier>> DefaultModifiers
	{
		get
		{
			FastCheckIsValid();
			return _DefaultModifiers ?? (_DefaultModifiers = new TArray<TSubclassOf<UCameraModifier>>(NativePtr + __PropertyOffset_DefaultModifiers, this));
		}
		set
		{
			DefaultModifiers.CopyAssign(value);
		}
	}

	public unsafe float FreeCamDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FreeCamDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FreeCamDistance) = value;
		}
	}

	public unsafe FVector FreeCamOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_FreeCamOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_FreeCamOffset) = value;
		}
	}

	public unsafe FVector ViewTargetOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_ViewTargetOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_ViewTargetOffset) = value;
		}
	}

	public FOnAudioFadeChangeSignature OnAudioFadeChangeEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnAudioFadeChangeEvent ?? (_OnAudioFadeChangeEvent = new FOnAudioFadeChangeSignature(NativePtr + __PropertyOffset_OnAudioFadeChangeEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnAudioFadeChangeEvent, value?.NativePtr ?? 0);
		}
	}

	public unsafe UCameraModifier_CameraShake? CachedCameraShakeMod
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCameraModifier_CameraShake>((void**)(NativePtr + __PropertyOffset_CachedCameraShakeMod));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CachedCameraShakeMod), value);
		}
	}

	public unsafe bool bOpenCameraShake
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOpenCameraShake);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOpenCameraShake) = value;
		}
	}

	public TArray<FPostProcessSettings> PostProcessBlendCache
	{
		get
		{
			FastCheckIsValid();
			return _PostProcessBlendCache ?? (_PostProcessBlendCache = new TArray<FPostProcessSettings>(NativePtr + __PropertyOffset_PostProcessBlendCache, this));
		}
		set
		{
			PostProcessBlendCache.CopyAssign(value);
		}
	}

	public unsafe ACameraActor? AnimCameraActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ACameraActor>((void**)(NativePtr + __PropertyOffset_AnimCameraActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AnimCameraActor), value);
		}
	}

	public unsafe bool bIsOrthographic
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsOrthographic) & __PropertyMask_bIsOrthographic) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsOrthographic) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsOrthographic) & ~__PropertyMask_bIsOrthographic) | (value ? __PropertyMask_bIsOrthographic : 0));
		}
	}

	public unsafe bool bDefaultConstrainAspectRatio
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDefaultConstrainAspectRatio) & __PropertyMask_bDefaultConstrainAspectRatio) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDefaultConstrainAspectRatio) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDefaultConstrainAspectRatio) & ~__PropertyMask_bDefaultConstrainAspectRatio) | (value ? __PropertyMask_bDefaultConstrainAspectRatio : 0));
		}
	}

	public unsafe bool bEnableFading
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableFading) & __PropertyMask_bEnableFading) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableFading) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableFading) & ~__PropertyMask_bEnableFading) | (value ? __PropertyMask_bEnableFading : 0));
		}
	}

	public unsafe bool bClientSimulatingViewTarget
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bClientSimulatingViewTarget) & __PropertyMask_bClientSimulatingViewTarget) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bClientSimulatingViewTarget) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bClientSimulatingViewTarget) & ~__PropertyMask_bClientSimulatingViewTarget) | (value ? __PropertyMask_bClientSimulatingViewTarget : 0));
		}
	}

	public unsafe bool bUseClientSideCameraUpdates
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseClientSideCameraUpdates) & __PropertyMask_bUseClientSideCameraUpdates) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseClientSideCameraUpdates) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseClientSideCameraUpdates) & ~__PropertyMask_bUseClientSideCameraUpdates) | (value ? __PropertyMask_bUseClientSideCameraUpdates : 0));
		}
	}

	public unsafe bool bGameCameraCutThisFrame
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGameCameraCutThisFrame) & __PropertyMask_bGameCameraCutThisFrame) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGameCameraCutThisFrame) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGameCameraCutThisFrame) & ~__PropertyMask_bGameCameraCutThisFrame) | (value ? __PropertyMask_bGameCameraCutThisFrame : 0));
		}
	}

	public unsafe float ViewPitchMin
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ViewPitchMin);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ViewPitchMin) = value;
		}
	}

	public unsafe float ViewPitchMax
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ViewPitchMax);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ViewPitchMax) = value;
		}
	}

	public unsafe float ViewYawMin
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ViewYawMin);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ViewYawMin) = value;
		}
	}

	public unsafe float ViewYawMax
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ViewYawMax);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ViewYawMax) = value;
		}
	}

	public unsafe float ViewRollMin
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ViewRollMin);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ViewRollMin) = value;
		}
	}

	public unsafe float ViewRollMax
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ViewRollMax);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ViewRollMax) = value;
		}
	}

	public unsafe float ServerUpdateCameraTimeout
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ServerUpdateCameraTimeout);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ServerUpdateCameraTimeout) = value;
		}
	}

	public unsafe float CameraModifyCustomTimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CameraModifyCustomTimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CameraModifyCustomTimeDilation) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public APlayerCameraManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public APlayerCameraManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SwapPendingViewTargetWhenUsingClientSideCameraUpdates()
	{
		__SwapPendingViewTargetWhenUsingClientSideCameraUpdates_Internal(NativePtr);
	}

	public void StopCameraShake(UCameraShakeBase? ShakeInstance, bool bImmediately = true)
	{
		__StopCameraShake_Internal(NativePtr, ShakeInstance?.NativePtr ?? IntPtr.Zero, bImmediately);
	}

	public void StopCameraFade()
	{
		__StopCameraFade_Internal(NativePtr);
	}

	public void StopAllInstancesOfCameraShake(TSubclassOf<UCameraShakeBase> Shake, bool bImmediately = true)
	{
		__StopAllInstancesOfCameraShake_Internal(NativePtr, Shake._NativePtr, bImmediately);
	}

	public void StopAllCameraShakes(bool bImmediately = true)
	{
		__StopAllCameraShakes_Internal(NativePtr, bImmediately);
	}

	public void StopAllCameraAnims(bool bImmediate = false)
	{
		__StopAllCameraAnims_Internal(NativePtr, bImmediate);
	}

	public UMatineeCameraShake? StartMatineeCameraShake(TSubclassOf<UMatineeCameraShake> ShakeClass, float Scale = 1f, ECameraShakePlaySpace PlaySpace = ECameraShakePlaySpace.CameraLocal, FRotator UserPlaySpaceRot = default(FRotator), float TimeDilation = 1f)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMatineeCameraShake>(__StartMatineeCameraShake_Internal(NativePtr, ShakeClass._NativePtr, Scale, PlaySpace, UserPlaySpaceRot, TimeDilation));
	}

	public UCameraShakeBase? StartCameraShake(TSubclassOf<UCameraShakeBase> ShakeClass, float Scale = 1f, ECameraShakePlaySpace PlaySpace = ECameraShakePlaySpace.CameraLocal, FRotator UserPlaySpaceRot = default(FRotator), float TimeDilation = 1f)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UCameraShakeBase>(__StartCameraShake_Internal(NativePtr, ShakeClass._NativePtr, Scale, PlaySpace, UserPlaySpaceRot, TimeDilation));
	}

	public void StartCameraFade(float FromAlpha, float ToAlpha, float Duration, FLinearColor Color, bool bShouldFadeAudio = false, bool bHoldWhenFinished = false, ECameraFadeMode FadeMode = ECameraFadeMode.CFM_Linear)
	{
		__StartCameraFade_Internal(NativePtr, FromAlpha, ToAlpha, Duration, Color, bShouldFadeAudio, bHoldWhenFinished, FadeMode);
	}

	public void SetManualCameraFade(float InFadeAmount, FLinearColor Color, bool bInFadeAudio)
	{
		__SetManualCameraFade_Internal(NativePtr, InFadeAmount, Color, bInFadeAudio);
	}

	public void SetGameCameraCutThisFrame()
	{
		__SetGameCameraCutThisFrame_Internal(NativePtr);
	}

	public void ResetViewTarget(AActor? NewViewTarget, in FViewTargetTransitionParams? TransitionParams)
	{
		__ResetViewTarget_Internal(NativePtr, NewViewTarget?.NativePtr ?? IntPtr.Zero, (TransitionParams ?? new FViewTargetTransitionParams()).NativePtr);
	}

	public bool RemoveCameraModifier(UCameraModifier? ModifierToRemove)
	{
		return __RemoveCameraModifier_Internal(NativePtr, ModifierToRemove?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe virtual void PhotographyCameraModify(FVector NewCameraLocation, FVector PreviousCameraLocation, FVector OriginalCameraLocation, ref FVector ResultCameraLocation)
	{
		fixed (FVector* ptr = &ResultCameraLocation)
		{
			void* ptr2 = ptr;
			__PhotographyCameraModify_Internal(NativePtr, NewCameraLocation, PreviousCameraLocation, OriginalCameraLocation, ref ResultCameraLocation);
		}
	}

	protected unsafe virtual void PhotographyCameraModify_Implementation(FVector NewCameraLocation, FVector PreviousCameraLocation, FVector OriginalCameraLocation, ref FVector ResultCameraLocation)
	{
		fixed (FVector* ptr = &ResultCameraLocation)
		{
			void* ptr2 = ptr;
			__PhotographyCameraModify_Implementation_Internal(NativePtr, NewCameraLocation, PreviousCameraLocation, OriginalCameraLocation, ref ResultCameraLocation);
		}
	}

	public virtual void OnPhotographySessionStart()
	{
		__OnPhotographySessionStart_Internal(NativePtr);
	}

	protected virtual void OnPhotographySessionStart_Implementation()
	{
		__OnPhotographySessionStart_Implementation_Internal(NativePtr);
	}

	public virtual void OnPhotographySessionEnd()
	{
		__OnPhotographySessionEnd_Internal(NativePtr);
	}

	protected virtual void OnPhotographySessionEnd_Implementation()
	{
		__OnPhotographySessionEnd_Implementation_Internal(NativePtr);
	}

	public virtual void OnPhotographyMultiPartCaptureStart()
	{
		__OnPhotographyMultiPartCaptureStart_Internal(NativePtr);
	}

	protected virtual void OnPhotographyMultiPartCaptureStart_Implementation()
	{
		__OnPhotographyMultiPartCaptureStart_Implementation_Internal(NativePtr);
	}

	public virtual void OnPhotographyMultiPartCaptureEnd()
	{
		__OnPhotographyMultiPartCaptureEnd_Internal(NativePtr);
	}

	protected virtual void OnPhotographyMultiPartCaptureEnd_Implementation()
	{
		__OnPhotographyMultiPartCaptureEnd_Implementation_Internal(NativePtr);
	}

	public APlayerController? GetOwningPlayerController()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APlayerController>(__GetOwningPlayerController_Internal(NativePtr));
	}

	public float GetFOVAngle()
	{
		return __GetFOVAngle_Internal(NativePtr);
	}

	public FRotator GetCameraRotation()
	{
		return __GetCameraRotation_Internal(NativePtr);
	}

	public FVector GetCameraLocation()
	{
		return __GetCameraLocation_Internal(NativePtr);
	}

	public UCameraModifier? FindCameraModifierByClass(TSubclassOf<UCameraModifier> ModifierClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UCameraModifier>(__FindCameraModifierByClass_Internal(NativePtr, ModifierClass._NativePtr));
	}

	public FVectorDouble D_GetCameraLocation()
	{
		return __D_GetCameraLocation_Internal(NativePtr);
	}

	public void ClearCameraLensEffects()
	{
		__ClearCameraLensEffects_Internal(NativePtr);
	}

	public unsafe virtual bool BlueprintUpdateCamera(AActor? CameraTarget, ref FVector NewCameraLocation, ref FRotator NewCameraRotation, ref float NewCameraFOV)
	{
		fixed (FVector* ptr = &NewCameraLocation)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &NewCameraRotation)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &NewCameraFOV)
				{
					void* ptr6 = ptr5;
					return __BlueprintUpdateCamera_Internal(NativePtr, CameraTarget?.NativePtr ?? IntPtr.Zero, ref NewCameraLocation, ref NewCameraRotation, ref NewCameraFOV);
				}
			}
		}
	}

	public UCameraModifier? AddNewCameraModifier(TSubclassOf<UCameraModifier> ModifierClass)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UCameraModifier>(__AddNewCameraModifier_Internal(NativePtr, ModifierClass._NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SwapPendingViewTargetWhenUsingClientSideCameraUpdates_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopCameraShake_Internal(nint @this, nint ShakeInstance, bool bImmediately);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopCameraFade_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAllInstancesOfCameraShake_Internal(nint @this, nint Shake, bool bImmediately);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAllCameraShakes_Internal(nint @this, bool bImmediately);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopAllCameraAnims_Internal(nint @this, bool bImmediate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __StartMatineeCameraShake_Internal(nint @this, nint ShakeClass, float Scale, ECameraShakePlaySpace PlaySpace, FRotator UserPlaySpaceRot, float TimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __StartCameraShake_Internal(nint @this, nint ShakeClass, float Scale, ECameraShakePlaySpace PlaySpace, FRotator UserPlaySpaceRot, float TimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartCameraFade_Internal(nint @this, float FromAlpha, float ToAlpha, float Duration, FLinearColor Color, bool bShouldFadeAudio, bool bHoldWhenFinished, TEnumAsByte<ECameraFadeMode> FadeMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetManualCameraFade_Internal(nint @this, float InFadeAmount, FLinearColor Color, bool bInFadeAudio);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGameCameraCutThisFrame_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetViewTarget_Internal(nint @this, nint NewViewTarget, nint TransitionParams);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveCameraModifier_Internal(nint @this, nint ModifierToRemove);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PhotographyCameraModify_Internal(nint @this, FVector NewCameraLocation, FVector PreviousCameraLocation, FVector OriginalCameraLocation, ref FVector ResultCameraLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PhotographyCameraModify_Implementation_Internal(nint @this, FVector NewCameraLocation, FVector PreviousCameraLocation, FVector OriginalCameraLocation, ref FVector ResultCameraLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPhotographySessionStart_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPhotographySessionStart_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPhotographySessionEnd_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPhotographySessionEnd_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPhotographyMultiPartCaptureStart_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPhotographyMultiPartCaptureStart_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPhotographyMultiPartCaptureEnd_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPhotographyMultiPartCaptureEnd_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOwningPlayerController_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFOVAngle_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetCameraRotation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetCameraLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindCameraModifierByClass_Internal(nint @this, nint ModifierClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetCameraLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearCameraLensEffects_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BlueprintUpdateCamera_Internal(nint @this, nint CameraTarget, ref FVector NewCameraLocation, ref FRotator NewCameraRotation, ref float NewCameraFOV);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddNewCameraModifier_Internal(nint @this, nint ModifierClass);

	static APlayerCameraManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PlayerCameraManager");
	}

	protected APlayerCameraManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
