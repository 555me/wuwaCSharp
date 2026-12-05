#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SceneCaptureComponent")]
[UnrealStructLayout(864, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 864)]
public abstract class USceneCaptureComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SceneCaptureComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PrimitiveRenderMode;

	internal static int __PropertyOffset_CaptureSource;

	internal static int __PropertyOffset_CaptureDepthScale;

	internal static int __PropertyOffset_bCaptureShadowDepths;

	internal static int __PropertyOffset_bCaptureEveryFrame;

	internal static byte __PropertyMask_bCaptureEveryFrame;

	internal static int __PropertyOffset_bCaptureOnMovement;

	internal static byte __PropertyMask_bCaptureOnMovement;

	internal static int __PropertyOffset_bCaptureUI;

	internal static byte __PropertyMask_bCaptureUI;

	internal static int __PropertyOffset_bCaptureWithTemporalUpscaler;

	internal static byte __PropertyMask_bCaptureWithTemporalUpscaler;

	internal static int __PropertyOffset_bAlwaysPersistRenderingState;

	internal static int __PropertyOffset_HiddenComponents;

	private TArray<TWeakObjectPtr<UPrimitiveComponent>>? _HiddenComponents;

	internal static int __PropertyOffset_bUseSoftHiddenActors;

	internal static byte __PropertyMask_bUseSoftHiddenActors;

	internal static int __PropertyOffset_HiddenActors;

	private TArray<AActor>? _HiddenActors;

	internal static int __PropertyOffset_SoftHiddenActors;

	private TArray<TSoftObjectPtr<AActor>>? _SoftHiddenActors;

	internal static int __PropertyOffset_ShowOnlyComponents;

	private TArray<TWeakObjectPtr<UPrimitiveComponent>>? _ShowOnlyComponents;

	internal static int __PropertyOffset_ShowOnlyActors;

	private TArray<AActor>? _ShowOnlyActors;

	internal static int __PropertyOffset_ForceShowComponents;

	private TArray<TWeakObjectPtr<UPrimitiveComponent>>? _ForceShowComponents;

	internal static int __PropertyOffset_ForceShowActors;

	private TArray<AActor>? _ForceShowActors;

	internal static int __PropertyOffset_LODDistanceFactor;

	internal static int __PropertyOffset_MaxViewDistanceOverride;

	internal static int __PropertyOffset_CaptureSortPriority;

	internal static int __PropertyOffset_bUseRayTracingIfEnabled;

	internal static int __PropertyOffset_bIgnoreWorldPostProcessBlendables;

	internal static int __PropertyOffset_ShowFlagSettings;

	private TArray<FEngineShowFlagsSetting>? _ShowFlagSettings;

	internal static int __PropertyOffset_ProfilingEventName;

	public unsafe ESceneCapturePrimitiveRenderMode PrimitiveRenderMode
	{
		get
		{
			return *(ESceneCapturePrimitiveRenderMode*)(NativePtr + __PropertyOffset_PrimitiveRenderMode);
		}
		set
		{
			*(ESceneCapturePrimitiveRenderMode*)(NativePtr + __PropertyOffset_PrimitiveRenderMode) = value;
		}
	}

	public unsafe TEnumAsByte<ESceneCaptureSource> CaptureSource
	{
		get
		{
			return *(TEnumAsByte<ESceneCaptureSource>*)(NativePtr + __PropertyOffset_CaptureSource);
		}
		set
		{
			*(TEnumAsByte<ESceneCaptureSource>*)(NativePtr + __PropertyOffset_CaptureSource) = value;
		}
	}

	public unsafe float CaptureDepthScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CaptureDepthScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CaptureDepthScale) = value;
		}
	}

	public unsafe bool bCaptureShadowDepths
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCaptureShadowDepths);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCaptureShadowDepths) = value;
		}
	}

	public unsafe bool bCaptureEveryFrame
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCaptureEveryFrame) & __PropertyMask_bCaptureEveryFrame) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCaptureEveryFrame) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCaptureEveryFrame) & ~__PropertyMask_bCaptureEveryFrame) | (value ? __PropertyMask_bCaptureEveryFrame : 0));
		}
	}

	public unsafe bool bCaptureOnMovement
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCaptureOnMovement) & __PropertyMask_bCaptureOnMovement) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCaptureOnMovement) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCaptureOnMovement) & ~__PropertyMask_bCaptureOnMovement) | (value ? __PropertyMask_bCaptureOnMovement : 0));
		}
	}

	public unsafe bool bCaptureUI
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCaptureUI) & __PropertyMask_bCaptureUI) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCaptureUI) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCaptureUI) & ~__PropertyMask_bCaptureUI) | (value ? __PropertyMask_bCaptureUI : 0));
		}
	}

	public unsafe bool bCaptureWithTemporalUpscaler
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCaptureWithTemporalUpscaler) & __PropertyMask_bCaptureWithTemporalUpscaler) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCaptureWithTemporalUpscaler) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCaptureWithTemporalUpscaler) & ~__PropertyMask_bCaptureWithTemporalUpscaler) | (value ? __PropertyMask_bCaptureWithTemporalUpscaler : 0));
		}
	}

	public unsafe bool bAlwaysPersistRenderingState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAlwaysPersistRenderingState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAlwaysPersistRenderingState) = value;
		}
	}

	public TArray<TWeakObjectPtr<UPrimitiveComponent>> HiddenComponents
	{
		get
		{
			FastCheckIsValid();
			return _HiddenComponents ?? (_HiddenComponents = new TArray<TWeakObjectPtr<UPrimitiveComponent>>(NativePtr + __PropertyOffset_HiddenComponents, this));
		}
		set
		{
			HiddenComponents.CopyAssign(value);
		}
	}

	public unsafe bool bUseSoftHiddenActors
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseSoftHiddenActors) & __PropertyMask_bUseSoftHiddenActors) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseSoftHiddenActors) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseSoftHiddenActors) & ~__PropertyMask_bUseSoftHiddenActors) | (value ? __PropertyMask_bUseSoftHiddenActors : 0));
		}
	}

	public TArray<AActor> HiddenActors
	{
		get
		{
			FastCheckIsValid();
			return _HiddenActors ?? (_HiddenActors = new TArray<AActor>(NativePtr + __PropertyOffset_HiddenActors, this));
		}
		set
		{
			HiddenActors.CopyAssign(value);
		}
	}

	public TArray<TSoftObjectPtr<AActor>> SoftHiddenActors
	{
		get
		{
			FastCheckIsValid();
			return _SoftHiddenActors ?? (_SoftHiddenActors = new TArray<TSoftObjectPtr<AActor>>(NativePtr + __PropertyOffset_SoftHiddenActors, this));
		}
		set
		{
			SoftHiddenActors.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<UPrimitiveComponent>> ShowOnlyComponents
	{
		get
		{
			FastCheckIsValid();
			return _ShowOnlyComponents ?? (_ShowOnlyComponents = new TArray<TWeakObjectPtr<UPrimitiveComponent>>(NativePtr + __PropertyOffset_ShowOnlyComponents, this));
		}
		set
		{
			ShowOnlyComponents.CopyAssign(value);
		}
	}

	public TArray<AActor> ShowOnlyActors
	{
		get
		{
			FastCheckIsValid();
			return _ShowOnlyActors ?? (_ShowOnlyActors = new TArray<AActor>(NativePtr + __PropertyOffset_ShowOnlyActors, this));
		}
		set
		{
			ShowOnlyActors.CopyAssign(value);
		}
	}

	public TArray<TWeakObjectPtr<UPrimitiveComponent>> ForceShowComponents
	{
		get
		{
			FastCheckIsValid();
			return _ForceShowComponents ?? (_ForceShowComponents = new TArray<TWeakObjectPtr<UPrimitiveComponent>>(NativePtr + __PropertyOffset_ForceShowComponents, this));
		}
		set
		{
			ForceShowComponents.CopyAssign(value);
		}
	}

	public TArray<AActor> ForceShowActors
	{
		get
		{
			FastCheckIsValid();
			return _ForceShowActors ?? (_ForceShowActors = new TArray<AActor>(NativePtr + __PropertyOffset_ForceShowActors, this));
		}
		set
		{
			ForceShowActors.CopyAssign(value);
		}
	}

	public unsafe float LODDistanceFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LODDistanceFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LODDistanceFactor) = value;
		}
	}

	public unsafe float MaxViewDistanceOverride
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxViewDistanceOverride);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxViewDistanceOverride) = value;
		}
	}

	public unsafe int CaptureSortPriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CaptureSortPriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CaptureSortPriority) = value;
		}
	}

	public unsafe bool bUseRayTracingIfEnabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseRayTracingIfEnabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseRayTracingIfEnabled) = value;
		}
	}

	public unsafe bool bIgnoreWorldPostProcessBlendables
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreWorldPostProcessBlendables);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreWorldPostProcessBlendables) = value;
		}
	}

	public TArray<FEngineShowFlagsSetting> ShowFlagSettings
	{
		get
		{
			FastCheckIsValid();
			return _ShowFlagSettings ?? (_ShowFlagSettings = new TArray<FEngineShowFlagsSetting>(NativePtr + __PropertyOffset_ShowFlagSettings, this));
		}
		set
		{
			ShowFlagSettings.CopyAssign(value);
		}
	}

	public unsafe string ProfilingEventName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ProfilingEventName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ProfilingEventName), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void ShowOnlyComponent(UPrimitiveComponent? InComponent)
	{
		__ShowOnlyComponent_Internal(NativePtr, InComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void ShowOnlyActorComponents(AActor? InActor, bool bIncludeFromChildActors = false)
	{
		__ShowOnlyActorComponents_Internal(NativePtr, InActor?.NativePtr ?? IntPtr.Zero, bIncludeFromChildActors);
	}

	public void SetCaptureSortPriority(int NewCaptureSortPriority)
	{
		__SetCaptureSortPriority_Internal(NativePtr, NewCaptureSortPriority);
	}

	public void RemoveShowOnlyComponent(UPrimitiveComponent? InComponent)
	{
		__RemoveShowOnlyComponent_Internal(NativePtr, InComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void RemoveShowOnlyActorComponents(AActor? InActor, bool bIncludeFromChildActors = false)
	{
		__RemoveShowOnlyActorComponents_Internal(NativePtr, InActor?.NativePtr ?? IntPtr.Zero, bIncludeFromChildActors);
	}

	public void RemoveForceShowComponent(UPrimitiveComponent? InComponent)
	{
		__RemoveForceShowComponent_Internal(NativePtr, InComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void RemoveForceShowActorComponents(AActor? InActor, bool bIncludeFromChildActors = false)
	{
		__RemoveForceShowActorComponents_Internal(NativePtr, InActor?.NativePtr ?? IntPtr.Zero, bIncludeFromChildActors);
	}

	public void HideComponent(UPrimitiveComponent? InComponent)
	{
		__HideComponent_Internal(NativePtr, InComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void HideActorComponents(AActor? InActor, bool bIncludeFromChildActors = false)
	{
		__HideActorComponents_Internal(NativePtr, InActor?.NativePtr ?? IntPtr.Zero, bIncludeFromChildActors);
	}

	public void ForceShowComponent(UPrimitiveComponent? InComponent)
	{
		__ForceShowComponent_Internal(NativePtr, InComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void ForceShowActorComponents(AActor? InActor, bool bIncludeFromChildActors = false)
	{
		__ForceShowActorComponents_Internal(NativePtr, InActor?.NativePtr ?? IntPtr.Zero, bIncludeFromChildActors);
	}

	public void ClearShowOnlyComponents()
	{
		__ClearShowOnlyComponents_Internal(NativePtr);
	}

	public void ClearHiddenComponents()
	{
		__ClearHiddenComponents_Internal(NativePtr);
	}

	public void ClearForceShowComponents()
	{
		__ClearForceShowComponents_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowOnlyComponent_Internal(nint @this, nint InComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowOnlyActorComponents_Internal(nint @this, nint InActor, bool bIncludeFromChildActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCaptureSortPriority_Internal(nint @this, int NewCaptureSortPriority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveShowOnlyComponent_Internal(nint @this, nint InComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveShowOnlyActorComponents_Internal(nint @this, nint InActor, bool bIncludeFromChildActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveForceShowComponent_Internal(nint @this, nint InComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveForceShowActorComponents_Internal(nint @this, nint InActor, bool bIncludeFromChildActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HideComponent_Internal(nint @this, nint InComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HideActorComponents_Internal(nint @this, nint InActor, bool bIncludeFromChildActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceShowComponent_Internal(nint @this, nint InComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceShowActorComponents_Internal(nint @this, nint InActor, bool bIncludeFromChildActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearShowOnlyComponents_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearHiddenComponents_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearForceShowComponents_Internal(nint @this);

	static USceneCaptureComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SceneCaptureComponent");
	}

	protected USceneCaptureComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected USceneCaptureComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
