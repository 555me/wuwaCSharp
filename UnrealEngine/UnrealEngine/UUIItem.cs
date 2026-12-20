#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIItem")]
[UnrealStructLayout(1616, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1616)]
public class UUIItem : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIItem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bAllowInactiveParentTransformDeferral;

	internal static int __PropertyOffset_widget;

	private FUIWidget? _widget;

	internal static int __PropertyOffset_UIChildren;

	private TArray<UUIItem>? _UIChildren;

	internal static int __PropertyOffset_inheritAlpha;

	internal static int __PropertyOffset_bInheritColor;

	internal static int __PropertyOffset_Color;

	internal static int __PropertyOffset_Alpha;

	internal static int __PropertyOffset_Width;

	internal static int __PropertyOffset_Height;

	internal static int __PropertyOffset_useChangeColor;

	internal static int __PropertyOffset_changeColor;

	internal static int __PropertyOffset_LevelSequences;

	private TMap<string, FSequenceInfo>? _LevelSequences;

	internal static int __PropertyOffset_HardRefAssets;

	private TArray<UObject>? _HardRefAssets;

	internal static int __PropertyOffset_RenderCanvasActor;

	internal static int __PropertyOffset_bIsRenderAfterBlur;

	internal static int __PropertyOffset_bIsRenderBeforeBloom;

	internal static int __PropertyOffset_bIsRenderBeforeUpScale;

	internal static int __PropertyOffset_bIsRenderAsMask;

	internal static int __PropertyOffset_bIsReadMask;

	internal static int __PropertyOffset_bIsUIActive;

	internal static int __PropertyOffset_bClipOutOfViewport;

	internal static int __PropertyOffset_hierarchyIndex;

	internal static int __PropertyOffset_flattenHierarchyIndex;

	internal static int __PropertyOffset_inCanvasFlattenHierarchyIndex;

	internal static int __PropertyOffset_AdditionalIndexDelta;

	internal static int __PropertyOffset_displayName;

	internal static int __PropertyOffset_bRaycastTarget;

	internal static int __PropertyOffset_bBubbleUpToParent;

	internal static int __PropertyOffset_traceChannel;

	internal static int __PropertyOffset_DebugCollisionLine;

	internal static int __PropertyOffset_AdditionalRenderOrder;

	public unsafe bool bAllowInactiveParentTransformDeferral
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowInactiveParentTransformDeferral);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowInactiveParentTransformDeferral) = value;
		}
	}

	public FUIWidget widget
	{
		get
		{
			FastCheckIsValid();
			return _widget ?? (_widget = new FUIWidget(NativePtr + __PropertyOffset_widget, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FUIWidget.StaticStruct(), NativePtr + __PropertyOffset_widget, value.NativePtr);
		}
	}

	public TArray<UUIItem> UIChildren
	{
		get
		{
			FastCheckIsValid();
			return _UIChildren ?? (_UIChildren = new TArray<UUIItem>(NativePtr + __PropertyOffset_UIChildren, this));
		}
		set
		{
			UIChildren.CopyAssign(value);
		}
	}

	public unsafe bool inheritAlpha
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_inheritAlpha);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_inheritAlpha) = value;
		}
	}

	public unsafe bool bInheritColor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInheritColor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInheritColor) = value;
		}
	}

	public unsafe FColor Color
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_Color);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_Color) = value;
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

	public unsafe float Width
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Width);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Width) = value;
		}
	}

	public unsafe float Height
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Height);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Height) = value;
		}
	}

	public unsafe bool useChangeColor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_useChangeColor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_useChangeColor) = value;
		}
	}

	public unsafe FColor changeColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_changeColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_changeColor) = value;
		}
	}

	public TMap<string, FSequenceInfo> LevelSequences
	{
		get
		{
			FastCheckIsValid();
			return _LevelSequences ?? (_LevelSequences = new TMap<string, FSequenceInfo>(NativePtr + __PropertyOffset_LevelSequences, this));
		}
		set
		{
			LevelSequences.CopyAssign(value);
		}
	}

	public TArray<UObject> HardRefAssets
	{
		get
		{
			FastCheckIsValid();
			return _HardRefAssets ?? (_HardRefAssets = new TArray<UObject>(NativePtr + __PropertyOffset_HardRefAssets, this));
		}
		set
		{
			HardRefAssets.CopyAssign(value);
		}
	}

	public unsafe TWeakObjectPtr<AActor> RenderCanvasActor
	{
		get
		{
			return *(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_RenderCanvasActor);
		}
		set
		{
			*(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_RenderCanvasActor) = value;
		}
	}

	public unsafe bool bIsRenderAfterBlur
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsRenderAfterBlur);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsRenderAfterBlur) = value;
		}
	}

	public unsafe bool bIsRenderBeforeBloom
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsRenderBeforeBloom);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsRenderBeforeBloom) = value;
		}
	}

	public unsafe bool bIsRenderBeforeUpScale
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsRenderBeforeUpScale);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsRenderBeforeUpScale) = value;
		}
	}

	public unsafe bool bIsRenderAsMask
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsRenderAsMask);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsRenderAsMask) = value;
		}
	}

	public unsafe bool bIsReadMask
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsReadMask);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsReadMask) = value;
		}
	}

	public unsafe bool bIsUIActive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsUIActive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsUIActive) = value;
		}
	}

	public unsafe bool bClipOutOfViewport
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bClipOutOfViewport);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bClipOutOfViewport) = value;
		}
	}

	public unsafe int hierarchyIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_hierarchyIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_hierarchyIndex) = value;
		}
	}

	public unsafe int flattenHierarchyIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_flattenHierarchyIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_flattenHierarchyIndex) = value;
		}
	}

	public unsafe int inCanvasFlattenHierarchyIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_inCanvasFlattenHierarchyIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_inCanvasFlattenHierarchyIndex) = value;
		}
	}

	public unsafe int AdditionalIndexDelta
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AdditionalIndexDelta);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AdditionalIndexDelta) = value;
		}
	}

	public unsafe string displayName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_displayName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_displayName), value);
		}
	}

	public unsafe bool bRaycastTarget
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRaycastTarget);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRaycastTarget) = value;
		}
	}

	public unsafe bool bBubbleUpToParent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bBubbleUpToParent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bBubbleUpToParent) = value;
		}
	}

	public unsafe TEnumAsByte<ETraceTypeQuery> traceChannel
	{
		get
		{
			return *(TEnumAsByte<ETraceTypeQuery>*)(NativePtr + __PropertyOffset_traceChannel);
		}
		set
		{
			*(TEnumAsByte<ETraceTypeQuery>*)(NativePtr + __PropertyOffset_traceChannel) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> DebugCollisionLine
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_DebugCollisionLine);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_DebugCollisionLine) = value;
		}
	}

	public unsafe int AdditionalRenderOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AdditionalRenderOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AdditionalRenderOrder) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIItem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIItem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetWidth(float NewWidth)
	{
		__SetWidth_Internal(NativePtr, NewWidth);
	}

	public void SetWidget(in FUIWidget? inWidget)
	{
		__SetWidget_Internal(NativePtr, (inWidget ?? new FUIWidget()).NativePtr);
	}

	public void SetVerticalStretch(FVector2D newStretch)
	{
		__SetVerticalStretch_Internal(NativePtr, newStretch);
	}

	public void SetUIWorldScale(in FVector NewScale)
	{
		__SetUIWorldScale_Internal(NativePtr, in NewScale);
	}

	public void SetUIWorldRotation(in FRotator NewRotation)
	{
		__SetUIWorldRotation_Internal(NativePtr, in NewRotation);
	}

	public void SetUIWorldLocation(in FVector NewLocation)
	{
		__SetUIWorldLocation_Internal(NativePtr, in NewLocation);
	}

	public void SetUIRenderBeforeUpScale(bool bBeforeUpScale)
	{
		__SetUIRenderBeforeUpScale_Internal(NativePtr, bBeforeUpScale);
	}

	public void SetUIRenderBeforeBloom(bool bBeforeBloom)
	{
		__SetUIRenderBeforeBloom_Internal(NativePtr, bBeforeBloom);
	}

	public void SetUIRenderAfterBlur(bool bAfterBlur)
	{
		__SetUIRenderAfterBlur_Internal(NativePtr, bAfterBlur);
	}

	public void SetUIRelativeScale3D(in FVector NewScale3D)
	{
		__SetUIRelativeScale3D_Internal(NativePtr, in NewScale3D);
	}

	public void SetUIRelativeRotation(in FRotator NewRotation)
	{
		__SetUIRelativeRotation_Internal(NativePtr, in NewRotation);
	}

	public void SetUIRelativeLocation(FVector NewLocation)
	{
		__SetUIRelativeLocation_Internal(NativePtr, NewLocation);
	}

	public void SetUIParent(UUIItem? InParent, bool KeepWorldTransform = false)
	{
		__SetUIParent_Internal(NativePtr, InParent?.NativePtr ?? IntPtr.Zero, KeepWorldTransform);
	}

	public void SetUIItemScale(FVector Value)
	{
		__SetUIItemScale_Internal(NativePtr, Value);
	}

	public void SetUIItemAlpha(float Value)
	{
		__SetUIItemAlpha_Internal(NativePtr, Value);
	}

	public void SetUIActive(bool bActive)
	{
		__SetUIActive_Internal(NativePtr, bActive);
	}

	public void SetTraceChannel(ETraceTypeQuery InTraceChannel)
	{
		__SetTraceChannel_Internal(NativePtr, InTraceChannel);
	}

	public void SetStretchTop(float newTop)
	{
		__SetStretchTop_Internal(NativePtr, newTop);
	}

	public void SetStretchRight(float newRight)
	{
		__SetStretchRight_Internal(NativePtr, newRight);
	}

	public void SetStretchLeft(float newLeft)
	{
		__SetStretchLeft_Internal(NativePtr, newLeft);
	}

	public void SetStretchBottom(float newBottom)
	{
		__SetStretchBottom_Internal(NativePtr, newBottom);
	}

	public void SetRaycastTarget(bool NewBool)
	{
		__SetRaycastTarget_Internal(NativePtr, NewBool);
	}

	public void SetPivot_Raw(FVector2D NewPivot, bool bAdjustLocation = true)
	{
		__SetPivot_Raw_Internal(NativePtr, NewPivot, bAdjustLocation);
	}

	public void SetPivot(FVector2D NewPivot)
	{
		__SetPivot_Internal(NativePtr, NewPivot);
	}

	public void SetLGUISpaceAbsolutePosition(in FVector Pos)
	{
		__SetLGUISpaceAbsolutePosition_Internal(NativePtr, in Pos);
	}

	public void SetIsUIActive(bool active)
	{
		__SetIsUIActive_Internal(NativePtr, active);
	}

	public void SetHorizontalStretch(FVector2D newStretch)
	{
		__SetHorizontalStretch_Internal(NativePtr, newStretch);
	}

	public void SetHierarchyIndex(int InInt)
	{
		__SetHierarchyIndex_Internal(NativePtr, InInt);
	}

	public void SetHeight(float NewHeight)
	{
		__SetHeight_Internal(NativePtr, NewHeight);
	}

	public unsafe void SetDisplayName(string InName)
	{
		FString InName2 = FString.AllocTemp(InName);
		__SetDisplayName_Internal(NativePtr, in InName2);
		FString.NativeDestruct(&InName2);
	}

	public void SetDepth(int depth, bool propagateToChildren = false)
	{
		__SetDepth_Internal(NativePtr, depth, propagateToChildren);
	}

	public void SetColor(FColor NewColor)
	{
		__SetColor_Internal(NativePtr, NewColor);
	}

	public void SetChildrenAdditionalRenderOrder(int InAdditionalRenderOrder, bool bIncludeSelf = true)
	{
		__SetChildrenAdditionalRenderOrder_Internal(NativePtr, InAdditionalRenderOrder, bIncludeSelf);
	}

	public void SetChangeColor(bool bUseChangeColor, in FColor? NewColor = null)
	{
		__SetChangeColor_Internal(NativePtr, bUseChangeColor, NewColor ?? new FColor
		{
			R = byte.MaxValue,
			G = byte.MaxValue,
			B = byte.MaxValue,
			A = byte.MaxValue
		});
	}

	public void SetBubbleUpToParent(bool NewBool)
	{
		__SetBubbleUpToParent_Internal(NativePtr, NewBool);
	}

	public void SetAsLastHierarchy()
	{
		__SetAsLastHierarchy_Internal(NativePtr);
	}

	public void SetAsFirstHierarchy()
	{
		__SetAsFirstHierarchy_Internal(NativePtr);
	}

	public void SetAnchorVAlign(UIAnchorVerticalAlign align)
	{
		__SetAnchorVAlign_Internal(NativePtr, align);
	}

	public void SetAnchorOffsetY(float NewOffset)
	{
		__SetAnchorOffsetY_Internal(NativePtr, NewOffset);
	}

	public void SetAnchorOffsetX(float NewOffset)
	{
		__SetAnchorOffsetX_Internal(NativePtr, NewOffset);
	}

	public void SetAnchorOffset(FVector2D NewOffset)
	{
		__SetAnchorOffset_Internal(NativePtr, NewOffset);
	}

	public void SetAnchorHAlign(UIAnchorHorizontalAlign align)
	{
		__SetAnchorHAlign_Internal(NativePtr, align);
	}

	public void SetAnchorAlign(UIAnchorHorizontalAlign HAlign, UIAnchorVerticalAlign VAlign)
	{
		__SetAnchorAlign_Internal(NativePtr, HAlign, VAlign);
	}

	public void SetAlpha(float newAlpha)
	{
		__SetAlpha_Internal(NativePtr, newAlpha);
	}

	public void SetAdditionalRenderOrder(int InAdditionalRenderOrder)
	{
		__SetAdditionalRenderOrder_Internal(NativePtr, InAdditionalRenderOrder);
	}

	public void ReverseChildrenIndex()
	{
		__ReverseChildrenIndex_Internal(NativePtr);
	}

	public void PlayUIItemScaleTween(float StartValue, float EndValue, float Duration)
	{
		__PlayUIItemScaleTween_Internal(NativePtr, StartValue, EndValue, Duration);
	}

	public void PlayUIItemAlphaTween(float StartValue, float EndValue, float Duration)
	{
		__PlayUIItemAlphaTween_Internal(NativePtr, StartValue, EndValue, Duration);
	}

	public bool IsWorldSpaceUI()
	{
		return __IsWorldSpaceUI_Internal(NativePtr);
	}

	public bool IsUsedCustomMinMaxAnchor()
	{
		return __IsUsedCustomMinMaxAnchor_Internal(NativePtr);
	}

	public bool IsUIActiveSelf()
	{
		return __IsUIActiveSelf_Internal(NativePtr);
	}

	public bool IsUIActiveInHierarchy()
	{
		return __IsUIActiveInHierarchy_Internal(NativePtr);
	}

	public bool IsScreenSpaceOverlayUI()
	{
		return __IsScreenSpaceOverlayUI_Internal(NativePtr);
	}

	public bool IsRenderTargetUI()
	{
		return __IsRenderTargetUI_Internal(NativePtr);
	}

	public bool IsRaycastTarget()
	{
		return __IsRaycastTarget_Internal(NativePtr);
	}

	public bool IsBubbleUpToParent()
	{
		return __IsBubbleUpToParent_Internal(NativePtr);
	}

	public bool IsBoundOutOfScreen()
	{
		return __IsBoundOutOfScreen_Internal(NativePtr);
	}

	public float GetWidth()
	{
		return __GetWidth_Internal(NativePtr);
	}

	public FUIWidget GetWidget()
	{
		return new FUIWidget(__GetWidget_Internal(NativePtr), null);
	}

	public FVector GetUIWorldPosition()
	{
		return __GetUIWorldPosition_Internal(NativePtr);
	}

	public TEnumAsByte<ETraceTypeQuery> GetTraceChannel()
	{
		return __GetTraceChannel_Internal(NativePtr);
	}

	public float GetStretchTop()
	{
		return __GetStretchTop_Internal(NativePtr);
	}

	public float GetStretchRight()
	{
		return __GetStretchRight_Internal(NativePtr);
	}

	public float GetStretchLeft()
	{
		return __GetStretchLeft_Internal(NativePtr);
	}

	public float GetStretchBottom()
	{
		return __GetStretchBottom_Internal(NativePtr);
	}

	public ULGUICanvas? GetRootCanvas()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUICanvas>(__GetRootCanvas_Internal(NativePtr));
	}

	public ULGUICanvas? GetRenderCanvas()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUICanvas>(__GetRenderCanvas_Internal(NativePtr));
	}

	public FVector2D GetPositionInViewportWithPivotNormalized(bool bIsScaledByDPI, in FVector2D SpecifiedPivot)
	{
		return __GetPositionInViewportWithPivotNormalized_Internal(NativePtr, bIsScaledByDPI, in SpecifiedPivot);
	}

	public FVector2D GetPositionInViewportWithPivot(bool bIsScaledByDPI, in FVector2D SpecifiedPivot)
	{
		return __GetPositionInViewportWithPivot_Internal(NativePtr, bIsScaledByDPI, in SpecifiedPivot);
	}

	public FVector2D GetPositionInViewPortOld(bool bIsScaledByDPI)
	{
		return __GetPositionInViewPortOld_Internal(NativePtr, bIsScaledByDPI);
	}

	public FVector2D GetPositionInViewPort(bool bIsScaledByDPI)
	{
		return __GetPositionInViewPort_Internal(NativePtr, bIsScaledByDPI);
	}

	public FVector2D GetPositionInScreenWithPivot(bool bIsScaledByDPI, in FVector2D SpecifiedPivot)
	{
		return __GetPositionInScreenWithPivot_Internal(NativePtr, bIsScaledByDPI, in SpecifiedPivot);
	}

	public FVector2D GetPositionInScreen(bool bIsScaledByDPI)
	{
		return __GetPositionInScreen_Internal(NativePtr, bIsScaledByDPI);
	}

	public FVector2D GetPivot()
	{
		return __GetPivot_Internal(NativePtr);
	}

	public UUIItem? GetParentAsUIItem()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(__GetParentAsUIItem_Internal(NativePtr));
	}

	public bool GetOverlapWith(UUIItem? UIItem)
	{
		return __GetOverlapWith_Internal(NativePtr, UIItem?.NativePtr ?? IntPtr.Zero);
	}

	public float GetLocalSpaceTop()
	{
		return __GetLocalSpaceTop_Internal(NativePtr);
	}

	public FVector2D GetLocalSpaceRightTopPoint()
	{
		return __GetLocalSpaceRightTopPoint_Internal(NativePtr);
	}

	public float GetLocalSpaceRight()
	{
		return __GetLocalSpaceRight_Internal(NativePtr);
	}

	public FVector2D GetLocalSpaceLeftBottomPoint()
	{
		return __GetLocalSpaceLeftBottomPoint_Internal(NativePtr);
	}

	public float GetLocalSpaceLeft()
	{
		return __GetLocalSpaceLeft_Internal(NativePtr);
	}

	public FVector2D GetLocalSpaceCenter()
	{
		return __GetLocalSpaceCenter_Internal(NativePtr);
	}

	public float GetLocalSpaceBottom()
	{
		return __GetLocalSpaceBottom_Internal(NativePtr);
	}

	public FVector GetLGUISpaceCenterAbsolutePosition()
	{
		return __GetLGUISpaceCenterAbsolutePosition_Internal(NativePtr);
	}

	public FVector GetLGUISpaceAbsolutePositionByPivot(in FVector2D Pivot)
	{
		return __GetLGUISpaceAbsolutePositionByPivot_Internal(NativePtr, in Pivot);
	}

	public FVector GetLGUISpaceAbsolutePosition()
	{
		return __GetLGUISpaceAbsolutePosition_Internal(NativePtr);
	}

	public bool GetInheritAlpha()
	{
		return __GetInheritAlpha_Internal(NativePtr);
	}

	public int GetInCanvasFlattenHierarchyIndex()
	{
		return __GetInCanvasFlattenHierarchyIndex_Internal(NativePtr);
	}

	public int GetHierarchyIndex()
	{
		return __GetHierarchyIndex_Internal(NativePtr);
	}

	public float GetHeight()
	{
		return __GetHeight_Internal(NativePtr);
	}

	public int GetFlattenHierarchyIndexV2()
	{
		return __GetFlattenHierarchyIndexV2_Internal(NativePtr);
	}

	public int GetFlattenHierarchyIndexClassic()
	{
		return __GetFlattenHierarchyIndexClassic_Internal(NativePtr);
	}

	public int GetFlattenHierarchyIndex()
	{
		return __GetFlattenHierarchyIndex_Internal(NativePtr);
	}

	public unsafe string GetDisplayName()
	{
		return FString.ToStringAndDeleteNativePtr(__GetDisplayName_Internal(NativePtr));
	}

	public int GetDepth()
	{
		return __GetDepth_Internal(NativePtr);
	}

	public FColor GetColor()
	{
		return __GetColor_Internal(NativePtr);
	}

	public ULGUICanvasScaler? GetCanvasScaler()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUICanvasScaler>(__GetCanvasScaler_Internal(NativePtr));
	}

	public FVector GetCalculatedParentColor()
	{
		return __GetCalculatedParentColor_Internal(NativePtr);
	}

	public float GetCalculatedParentAlpha()
	{
		return __GetCalculatedParentAlpha_Internal(NativePtr);
	}

	public TArray<UUIItem> GetAttachUIChildren()
	{
		return new TArray<UUIItem>(__GetAttachUIChildren_Internal(NativePtr), null);
	}

	public UUIItem? GetAttachUIChild(int index)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(__GetAttachUIChild_Internal(NativePtr, index));
	}

	public UIAnchorVerticalAlign GetAnchorVAlign()
	{
		return __GetAnchorVAlign_Internal(NativePtr);
	}

	public float GetAnchorOffsetY()
	{
		return __GetAnchorOffsetY_Internal(NativePtr);
	}

	public float GetAnchorOffsetX()
	{
		return __GetAnchorOffsetX_Internal(NativePtr);
	}

	public FVector2D GetAnchorOffset()
	{
		return __GetAnchorOffset_Internal(NativePtr);
	}

	public UIAnchorHorizontalAlign GetAnchorHAlign()
	{
		return __GetAnchorHAlign_Internal(NativePtr);
	}

	public float GetAlpha()
	{
		return __GetAlpha_Internal(NativePtr);
	}

	public void GetAllAttachUIChildren(ref TArray<UUIItem>? OutArray)
	{
		__GetAllAttachUIChildren_Internal(NativePtr, (OutArray ?? new TArray<UUIItem>()).NativePtr);
	}

	public int GetAdditionalRenderOrder()
	{
		return __GetAdditionalRenderOrder_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWidth_Internal(nint @this, float NewWidth);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWidget_Internal(nint @this, nint inWidget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVerticalStretch_Internal(nint @this, FVector2D newStretch);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIWorldScale_Internal(nint @this, in FVector NewScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIWorldRotation_Internal(nint @this, in FRotator NewRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIWorldLocation_Internal(nint @this, in FVector NewLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIRenderBeforeUpScale_Internal(nint @this, bool bBeforeUpScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIRenderBeforeBloom_Internal(nint @this, bool bBeforeBloom);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIRenderAfterBlur_Internal(nint @this, bool bAfterBlur);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIRelativeScale3D_Internal(nint @this, in FVector NewScale3D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIRelativeRotation_Internal(nint @this, in FRotator NewRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIRelativeLocation_Internal(nint @this, FVector NewLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIParent_Internal(nint @this, nint InParent, bool KeepWorldTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIItemScale_Internal(nint @this, FVector Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIItemAlpha_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUIActive_Internal(nint @this, bool bActive);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTraceChannel_Internal(nint @this, TEnumAsByte<ETraceTypeQuery> InTraceChannel);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStretchTop_Internal(nint @this, float newTop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStretchRight_Internal(nint @this, float newRight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStretchLeft_Internal(nint @this, float newLeft);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStretchBottom_Internal(nint @this, float newBottom);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRaycastTarget_Internal(nint @this, bool NewBool);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPivot_Raw_Internal(nint @this, FVector2D NewPivot, bool bAdjustLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPivot_Internal(nint @this, FVector2D NewPivot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLGUISpaceAbsolutePosition_Internal(nint @this, in FVector Pos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsUIActive_Internal(nint @this, bool active);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHorizontalStretch_Internal(nint @this, FVector2D newStretch);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHierarchyIndex_Internal(nint @this, int InInt);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetHeight_Internal(nint @this, float NewHeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDisplayName_Internal(nint @this, in FString InName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDepth_Internal(nint @this, int depth, bool propagateToChildren);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetColor_Internal(nint @this, FColor NewColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetChildrenAdditionalRenderOrder_Internal(nint @this, int InAdditionalRenderOrder, bool bIncludeSelf);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetChangeColor_Internal(nint @this, bool bUseChangeColor, in FColor NewColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBubbleUpToParent_Internal(nint @this, bool NewBool);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAsLastHierarchy_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAsFirstHierarchy_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnchorVAlign_Internal(nint @this, UIAnchorVerticalAlign align);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnchorOffsetY_Internal(nint @this, float NewOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnchorOffsetX_Internal(nint @this, float NewOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnchorOffset_Internal(nint @this, FVector2D NewOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnchorHAlign_Internal(nint @this, UIAnchorHorizontalAlign align);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnchorAlign_Internal(nint @this, UIAnchorHorizontalAlign HAlign, UIAnchorVerticalAlign VAlign);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAlpha_Internal(nint @this, float newAlpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAdditionalRenderOrder_Internal(nint @this, int InAdditionalRenderOrder);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReverseChildrenIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayUIItemScaleTween_Internal(nint @this, float StartValue, float EndValue, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayUIItemAlphaTween_Internal(nint @this, float StartValue, float EndValue, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsWorldSpaceUI_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsUsedCustomMinMaxAnchor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsUIActiveSelf_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsUIActiveInHierarchy_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsScreenSpaceOverlayUI_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRenderTargetUI_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRaycastTarget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsBubbleUpToParent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsBoundOutOfScreen_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetWidth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetWidget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetUIWorldPosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ETraceTypeQuery> __GetTraceChannel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetStretchTop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetStretchRight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetStretchLeft_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetStretchBottom_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRootCanvas_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRenderCanvas_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetPositionInViewportWithPivotNormalized_Internal(nint @this, bool bIsScaledByDPI, in FVector2D SpecifiedPivot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetPositionInViewportWithPivot_Internal(nint @this, bool bIsScaledByDPI, in FVector2D SpecifiedPivot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetPositionInViewPortOld_Internal(nint @this, bool bIsScaledByDPI);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetPositionInViewPort_Internal(nint @this, bool bIsScaledByDPI);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetPositionInScreenWithPivot_Internal(nint @this, bool bIsScaledByDPI, in FVector2D SpecifiedPivot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetPositionInScreen_Internal(nint @this, bool bIsScaledByDPI);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetPivot_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetParentAsUIItem_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetOverlapWith_Internal(nint @this, nint UIItem);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetLocalSpaceTop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetLocalSpaceRightTopPoint_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetLocalSpaceRight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetLocalSpaceLeftBottomPoint_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetLocalSpaceLeft_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetLocalSpaceCenter_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetLocalSpaceBottom_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLGUISpaceCenterAbsolutePosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLGUISpaceAbsolutePositionByPivot_Internal(nint @this, in FVector2D Pivot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLGUISpaceAbsolutePosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetInheritAlpha_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetInCanvasFlattenHierarchyIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetHierarchyIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetFlattenHierarchyIndexV2_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetFlattenHierarchyIndexClassic_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetFlattenHierarchyIndex_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetDisplayName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetDepth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FColor __GetColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCanvasScaler_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetCalculatedParentColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCalculatedParentAlpha_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAttachUIChildren_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAttachUIChild_Internal(nint @this, int index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern UIAnchorVerticalAlign __GetAnchorVAlign_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAnchorOffsetY_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAnchorOffsetX_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetAnchorOffset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern UIAnchorHorizontalAlign __GetAnchorHAlign_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAlpha_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllAttachUIChildren_Internal(nint @this, nint OutArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetAdditionalRenderOrder_Internal(nint @this);

	static UUIItem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIItem");
	}

	protected UUIItem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
