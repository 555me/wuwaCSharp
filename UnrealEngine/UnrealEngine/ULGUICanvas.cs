#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUICanvas")]
[UnrealStructLayout(1984, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1984)]
public class ULGUICanvas : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUICanvas";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RootCanvasActor;

	internal static int __PropertyOffset_bUseSharedGeometryBuffers;

	internal static int __PropertyOffset_renderTarget;

	internal static int __PropertyOffset_pixelPerfect;

	internal static int __PropertyOffset_CanvasDepth;

	internal static int __PropertyOffset_sortOrder;

	internal static int __PropertyOffset_AdditionalSortOrder;

	internal static int __PropertyOffset_bOverrideSortOrder;

	internal static int __PropertyOffset_bIsMainLayer;

	internal static int __PropertyOffset_SubLayerOrder;

	internal static int __PropertyOffset_clipFeather;

	internal static int __PropertyOffset_clipFeatherNew;

	internal static int __PropertyOffset_clipRectOffset;

	internal static int __PropertyOffset_clipTexture;

	internal static int __PropertyOffset_bEnableSliceBorder;

	internal static int __PropertyOffset_SliceBorder;

	internal static int __PropertyOffset_clipTextureAlpha;

	internal static int __PropertyOffset_inheritRectClip;

	internal static int __PropertyOffset_inheritRectClipFull;

	internal static int __PropertyOffset_bScreenSpaceRectClip;

	internal static int __PropertyOffset_bFlipClipArea;

	internal static int __PropertyOffset_bClipWithRectOp;

	internal static int __PropertyOffset_bPointVisibleWithFeather;

	internal static int __PropertyOffset_bForceTopmostText;

	internal static int __PropertyOffset_dynamicPixelsPerUnit;

	internal static int __PropertyOffset_additionalShaderChannels;

	internal static int __PropertyOffset_DefaultMaterials;

	private TFixedArray<UMaterialInterface>? _DefaultMaterials;

	internal static int __PropertyOffset_ownerNoSee;

	internal static int __PropertyOffset_onlyOwnerSee;

	internal static int __PropertyOffset_overrideParameters;

	internal static int __PropertyOffset_bClipOutOfScreenRenderables;

	internal static int __PropertyOffset_ProjectCenterOffset;

	internal static int __PropertyOffset_bEnableOnlyCanvasMovedOpt;

	internal static int __PropertyOffset_bCheckSameMaterialAndSkipBatchCal;

	internal static int __PropertyOffset_bEnableCalBatchDepth;

	internal static int __PropertyOffset_RenderableSet;

	private TSet<UUIBaseRenderable>? _RenderableSet;

	internal static int __PropertyOffset_ToRenderList;

	private TArray<UUIBaseRenderable>? _ToRenderList;

	internal static int __PropertyOffset_RenderableMasks;

	private TArray<UUIRenderableMask>? _RenderableMasks;

	internal static int __PropertyOffset_IsUiScenePrimitive;

	internal static byte __PropertyMask_IsUiScenePrimitive;

	internal static int __PropertyOffset_bPostTickUpdate;

	internal static int __PropertyOffset_bUseNewBatchDepthCalculator;

	internal static int __PropertyOffset_bPrintBatchDepthCost;

	public unsafe TWeakObjectPtr<AActor> RootCanvasActor
	{
		get
		{
			return *(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_RootCanvasActor);
		}
		set
		{
			*(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_RootCanvasActor) = value;
		}
	}

	public unsafe bool bUseSharedGeometryBuffers
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseSharedGeometryBuffers);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseSharedGeometryBuffers) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? renderTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_renderTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_renderTarget), value);
		}
	}

	public unsafe bool pixelPerfect
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_pixelPerfect);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_pixelPerfect) = value;
		}
	}

	public unsafe int CanvasDepth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CanvasDepth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CanvasDepth) = value;
		}
	}

	public unsafe int sortOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_sortOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_sortOrder) = value;
		}
	}

	public unsafe int AdditionalSortOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AdditionalSortOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AdditionalSortOrder) = value;
		}
	}

	public unsafe bool bOverrideSortOrder
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverrideSortOrder);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverrideSortOrder) = value;
		}
	}

	public unsafe bool bIsMainLayer
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsMainLayer);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsMainLayer) = value;
		}
	}

	public unsafe int SubLayerOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SubLayerOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SubLayerOrder) = value;
		}
	}

	public unsafe FVector2D clipFeather
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_clipFeather);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_clipFeather) = value;
		}
	}

	public unsafe FMargin clipFeatherNew
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_clipFeatherNew);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_clipFeatherNew) = value;
		}
	}

	public unsafe FMargin clipRectOffset
	{
		get
		{
			return *(FMargin*)(NativePtr + __PropertyOffset_clipRectOffset);
		}
		set
		{
			*(FMargin*)(NativePtr + __PropertyOffset_clipRectOffset) = value;
		}
	}

	public unsafe UTexture? clipTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture>((void**)(NativePtr + __PropertyOffset_clipTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_clipTexture), value);
		}
	}

	public unsafe bool bEnableSliceBorder
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableSliceBorder);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableSliceBorder) = value;
		}
	}

	public unsafe FVector4 SliceBorder
	{
		get
		{
			return *(FVector4*)(NativePtr + __PropertyOffset_SliceBorder);
		}
		set
		{
			*(FVector4*)(NativePtr + __PropertyOffset_SliceBorder) = value;
		}
	}

	public unsafe float clipTextureAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_clipTextureAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_clipTextureAlpha) = value;
		}
	}

	public unsafe bool inheritRectClip
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_inheritRectClip);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_inheritRectClip) = value;
		}
	}

	public unsafe bool inheritRectClipFull
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_inheritRectClipFull);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_inheritRectClipFull) = value;
		}
	}

	public unsafe bool bScreenSpaceRectClip
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bScreenSpaceRectClip);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bScreenSpaceRectClip) = value;
		}
	}

	public unsafe bool bFlipClipArea
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFlipClipArea);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFlipClipArea) = value;
		}
	}

	public unsafe bool bClipWithRectOp
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bClipWithRectOp);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bClipWithRectOp) = value;
		}
	}

	public unsafe bool bPointVisibleWithFeather
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPointVisibleWithFeather);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPointVisibleWithFeather) = value;
		}
	}

	public unsafe bool bForceTopmostText
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bForceTopmostText);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bForceTopmostText) = value;
		}
	}

	public unsafe float dynamicPixelsPerUnit
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_dynamicPixelsPerUnit);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_dynamicPixelsPerUnit) = value;
		}
	}

	public unsafe sbyte additionalShaderChannels
	{
		get
		{
			return *(sbyte*)(NativePtr + __PropertyOffset_additionalShaderChannels);
		}
		set
		{
			*(sbyte*)(NativePtr + __PropertyOffset_additionalShaderChannels) = value;
		}
	}

	public TFixedArray<UMaterialInterface> DefaultMaterials
	{
		get
		{
			FastCheckIsValid();
			return _DefaultMaterials ?? (_DefaultMaterials = new TFixedArray<UMaterialInterface>(NativePtr + __PropertyOffset_DefaultMaterials, 3, this));
		}
		set
		{
			DefaultMaterials.CopyAssign(value);
		}
	}

	public unsafe bool ownerNoSee
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ownerNoSee);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ownerNoSee) = value;
		}
	}

	public unsafe bool onlyOwnerSee
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_onlyOwnerSee);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_onlyOwnerSee) = value;
		}
	}

	public unsafe sbyte overrideParameters
	{
		get
		{
			return *(sbyte*)(NativePtr + __PropertyOffset_overrideParameters);
		}
		set
		{
			*(sbyte*)(NativePtr + __PropertyOffset_overrideParameters) = value;
		}
	}

	public unsafe bool bClipOutOfScreenRenderables
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bClipOutOfScreenRenderables);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bClipOutOfScreenRenderables) = value;
		}
	}

	public unsafe FVector2D ProjectCenterOffset
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_ProjectCenterOffset);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_ProjectCenterOffset) = value;
		}
	}

	public unsafe bool bEnableOnlyCanvasMovedOpt
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableOnlyCanvasMovedOpt);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableOnlyCanvasMovedOpt) = value;
		}
	}

	public unsafe bool bCheckSameMaterialAndSkipBatchCal
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCheckSameMaterialAndSkipBatchCal);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCheckSameMaterialAndSkipBatchCal) = value;
		}
	}

	public unsafe bool bEnableCalBatchDepth
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableCalBatchDepth);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableCalBatchDepth) = value;
		}
	}

	public TSet<UUIBaseRenderable> RenderableSet
	{
		get
		{
			FastCheckIsValid();
			return _RenderableSet ?? (_RenderableSet = new TSet<UUIBaseRenderable>(NativePtr + __PropertyOffset_RenderableSet, this));
		}
		set
		{
			RenderableSet.CopyAssign(value);
		}
	}

	public TArray<UUIBaseRenderable> ToRenderList
	{
		get
		{
			FastCheckIsValid();
			return _ToRenderList ?? (_ToRenderList = new TArray<UUIBaseRenderable>(NativePtr + __PropertyOffset_ToRenderList, this));
		}
		set
		{
			ToRenderList.CopyAssign(value);
		}
	}

	public TArray<UUIRenderableMask> RenderableMasks
	{
		get
		{
			FastCheckIsValid();
			return _RenderableMasks ?? (_RenderableMasks = new TArray<UUIRenderableMask>(NativePtr + __PropertyOffset_RenderableMasks, this));
		}
		set
		{
			RenderableMasks.CopyAssign(value);
		}
	}

	public unsafe bool IsUiScenePrimitive
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_IsUiScenePrimitive) & __PropertyMask_IsUiScenePrimitive) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_IsUiScenePrimitive) = (byte)((*(byte*)(NativePtr + __PropertyOffset_IsUiScenePrimitive) & ~__PropertyMask_IsUiScenePrimitive) | (value ? __PropertyMask_IsUiScenePrimitive : 0));
		}
	}

	public unsafe bool bPostTickUpdate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPostTickUpdate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPostTickUpdate) = value;
		}
	}

	public unsafe bool bUseNewBatchDepthCalculator
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseNewBatchDepthCalculator);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseNewBatchDepthCalculator) = value;
		}
	}

	public unsafe bool bPrintBatchDepthCost
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPrintBatchDepthCost);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPrintBatchDepthCost) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUICanvas()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUICanvas(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetUseSharedGeometryBuffers(bool Value)
	{
		__SetUseSharedGeometryBuffers_Internal(NativePtr, Value);
	}

	public void SetUIRenderable(bool bNewRenderable)
	{
		__SetUIRenderable_Internal(NativePtr, bNewRenderable);
	}

	public void SetSubLayerOrder(int NewSubLayerOrder)
	{
		__SetSubLayerOrder_Internal(NativePtr, NewSubLayerOrder);
	}

	public void SetSortOrderToHighestOfHierarchy(bool propagateToChildrenCanvas = true)
	{
		__SetSortOrderToHighestOfHierarchy_Internal(NativePtr, propagateToChildrenCanvas);
	}

	public void SetSortOrderNew(int newValue, bool propagateToChildrenCanvas = true)
	{
		__SetSortOrderNew_Internal(NativePtr, newValue, propagateToChildrenCanvas);
	}

	public void SetSortOrder(int newValue, bool propagateToChildrenCanvas = true)
	{
		__SetSortOrder_Internal(NativePtr, newValue, propagateToChildrenCanvas);
	}

	public void SetRenderTarget(UTextureRenderTarget2D? value)
	{
		__SetRenderTarget_Internal(NativePtr, value?.NativePtr ?? IntPtr.Zero);
	}

	public void SetRectClipOffset(FMargin newOffset)
	{
		__SetRectClipOffset_Internal(NativePtr, newOffset);
	}

	public void SetRectClipFeather(FMargin newFeather)
	{
		__SetRectClipFeather_Internal(NativePtr, newFeather);
	}

	public void SetProjectionParameters(ECameraProjectionMode InProjectionType, float InFovAngle, float InNearClipPlane, float InFarClipPlane)
	{
		__SetProjectionParameters_Internal(NativePtr, InProjectionType, InFovAngle, InNearClipPlane, InFarClipPlane);
	}

	public void SetPixelPerfect(bool value)
	{
		__SetPixelPerfect_Internal(NativePtr, value);
	}

	public void SetOwnerNoSee(bool value)
	{
		__SetOwnerNoSee_Internal(NativePtr, value);
	}

	public void SetOnlyOwnerSee(bool value)
	{
		__SetOnlyOwnerSee_Internal(NativePtr, value);
	}

	public void SetInheriRectClip(bool newBool)
	{
		__SetInheriRectClip_Internal(NativePtr, newBool);
	}

	public void SetDynamicPixelsPerUnit(float newValue)
	{
		__SetDynamicPixelsPerUnit_Internal(NativePtr, newValue);
	}

	public void SetClipTextureAlpha(float newAlpha)
	{
		__SetClipTextureAlpha_Internal(NativePtr, newAlpha);
	}

	public void SetClipTexture(UTexture? newTexture)
	{
		__SetClipTexture_Internal(NativePtr, newTexture?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsUIVisible(UUIItem? HitUI)
	{
		return __IsUIVisible_Internal(NativePtr, HitUI?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsUIRenderable()
	{
		return __IsUIRenderable_Internal(NativePtr);
	}

	public bool IsPostTickUpdate()
	{
		return __IsPostTickUpdate_Internal(NativePtr);
	}

	public FIntPoint GetViewportSize()
	{
		return __GetViewportSize_Internal(NativePtr);
	}

	public bool GetUseSharedGeometryBuffers()
	{
		return __GetUseSharedGeometryBuffers_Internal(NativePtr);
	}

	public int GetSubLayerOrder()
	{
		return __GetSubLayerOrder_Internal(NativePtr);
	}

	public ULGUICanvas? GetRootCanvas()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUICanvas>(__GetRootCanvas_Internal(NativePtr));
	}

	public bool GetRequireUV6()
	{
		return __GetRequireUV6_Internal(NativePtr);
	}

	public bool GetRequireUV5()
	{
		return __GetRequireUV5_Internal(NativePtr);
	}

	public bool GetRequireUV4()
	{
		return __GetRequireUV4_Internal(NativePtr);
	}

	public bool GetRequireUV3()
	{
		return __GetRequireUV3_Internal(NativePtr);
	}

	public bool GetRequireUV2()
	{
		return __GetRequireUV2_Internal(NativePtr);
	}

	public bool GetRequireUV1()
	{
		return __GetRequireUV1_Internal(NativePtr);
	}

	public bool GetRequireTangent()
	{
		return __GetRequireTangent_Internal(NativePtr);
	}

	public bool GetRequireNormal()
	{
		return __GetRequireNormal_Internal(NativePtr);
	}

	public UTextureRenderTarget2D? GetRenderTarget()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTextureRenderTarget2D>(__GetRenderTarget_Internal(NativePtr));
	}

	public bool GetPixelPerfect()
	{
		return __GetPixelPerfect_Internal(NativePtr);
	}

	public bool GetOwnerNoSee()
	{
		return __GetOwnerNoSee_Internal(NativePtr);
	}

	public bool GetOnlyOwnerSee()
	{
		return __GetOnlyOwnerSee_Internal(NativePtr);
	}

	public bool GetInheritRectClip()
	{
		return __GetInheritRectClip_Internal(NativePtr);
	}

	public bool GetEnableSliceBorder()
	{
		return __GetEnableSliceBorder_Internal(NativePtr);
	}

	public float GetDynamicPixelsPerUnit()
	{
		return __GetDynamicPixelsPerUnit_Internal(NativePtr);
	}

	public float GetClipTextureAlpha()
	{
		return __GetClipTextureAlpha_Internal(NativePtr);
	}

	public UTexture? GetClipTexture()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture>(__GetClipTexture_Internal(NativePtr));
	}

	public FVector2D GetClipRectMin()
	{
		return __GetClipRectMin_Internal(NativePtr);
	}

	public FVector2D GetClipRectMax()
	{
		return __GetClipRectMax_Internal(NativePtr);
	}

	public FVector2D GetClipFeatherRectMin()
	{
		return __GetClipFeatherRectMin_Internal(NativePtr);
	}

	public FVector2D GetClipFeatherRectMax()
	{
		return __GetClipFeatherRectMax_Internal(NativePtr);
	}

	public FMargin GetClipFeather()
	{
		return __GetClipFeather_Internal(NativePtr);
	}

	public float GetCanvasScale()
	{
		return __GetCanvasScale_Internal(NativePtr);
	}

	public UTextureRenderTarget2D? GetActualRenderTarget()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTextureRenderTarget2D>(__GetActualRenderTarget_Internal(NativePtr));
	}

	public bool GetActualPixelPerfect()
	{
		return __GetActualPixelPerfect_Internal(NativePtr);
	}

	public bool GetActualOwnerNoSee()
	{
		return __GetActualOwnerNoSee_Internal(NativePtr);
	}

	public bool GetActualOnlyOwnerSee()
	{
		return __GetActualOnlyOwnerSee_Internal(NativePtr);
	}

	public float GetActualDynamicPixelsPerUnit()
	{
		return __GetActualDynamicPixelsPerUnit_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseSharedGeometryBuffers_Internal(nint @this, bool Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIRenderable_Internal(nint @this, bool bNewRenderable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSubLayerOrder_Internal(nint @this, int NewSubLayerOrder);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSortOrderToHighestOfHierarchy_Internal(nint @this, bool propagateToChildrenCanvas);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSortOrderNew_Internal(nint @this, int newValue, bool propagateToChildrenCanvas);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSortOrder_Internal(nint @this, int newValue, bool propagateToChildrenCanvas);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderTarget_Internal(nint @this, nint value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRectClipOffset_Internal(nint @this, FMargin newOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRectClipFeather_Internal(nint @this, FMargin newFeather);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetProjectionParameters_Internal(nint @this, TEnumAsByte<ECameraProjectionMode> InProjectionType, float InFovAngle, float InNearClipPlane, float InFarClipPlane);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPixelPerfect_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOwnerNoSee_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOnlyOwnerSee_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInheriRectClip_Internal(nint @this, bool newBool);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDynamicPixelsPerUnit_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetClipTextureAlpha_Internal(nint @this, float newAlpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetClipTexture_Internal(nint @this, nint newTexture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsUIVisible_Internal(nint @this, nint HitUI);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsUIRenderable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPostTickUpdate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FIntPoint __GetViewportSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetUseSharedGeometryBuffers_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetSubLayerOrder_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRootCanvas_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRequireUV6_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRequireUV5_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRequireUV4_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRequireUV3_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRequireUV2_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRequireUV1_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRequireTangent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRequireNormal_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRenderTarget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetPixelPerfect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetOwnerNoSee_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetOnlyOwnerSee_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetInheritRectClip_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetEnableSliceBorder_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDynamicPixelsPerUnit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetClipTextureAlpha_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetClipTexture_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetClipRectMin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetClipRectMax_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetClipFeatherRectMin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetClipFeatherRectMax_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMargin __GetClipFeather_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCanvasScale_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActualRenderTarget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetActualPixelPerfect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetActualOwnerNoSee_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetActualOnlyOwnerSee_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetActualDynamicPixelsPerUnit_Internal(nint @this);

	static ULGUICanvas()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUICanvas");
	}

	protected ULGUICanvas(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
