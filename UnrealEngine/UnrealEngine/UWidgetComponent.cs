using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/UMG.WidgetComponent")]
[UnrealStructLayout(2000, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2000)]
public class UWidgetComponent : UMeshComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/UMG.WidgetComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_WidgetClass;

	internal static int __PropertyOffset_DrawSize;

	internal static int __PropertyOffset_bManuallyRedraw;

	internal static int __PropertyOffset_bRedrawRequested;

	internal static int __PropertyOffset_RedrawTime;

	internal static int __PropertyOffset_CurrentDrawSize;

	internal static int __PropertyOffset_bDrawAtDesiredSize;

	internal static int __PropertyOffset_Pivot;

	internal static int __PropertyOffset_bReceiveHardwareInput;

	internal static int __PropertyOffset_bWindowFocusable;

	internal static int __PropertyOffset_bApplyGammaCorrection;

	internal static int __PropertyOffset_BackgroundColor;

	internal static int __PropertyOffset_TintColorAndOpacity;

	internal static int __PropertyOffset_OpacityFromTexture;

	internal static int __PropertyOffset_bIsTwoSided;

	internal static int __PropertyOffset_TickWhenOffscreen;

	internal static int __PropertyOffset_BodySetup;

	internal static int __PropertyOffset_TranslucentMaterial;

	internal static int __PropertyOffset_TranslucentMaterial_OneSided;

	internal static int __PropertyOffset_OpaqueMaterial;

	internal static int __PropertyOffset_OpaqueMaterial_OneSided;

	internal static int __PropertyOffset_MaskedMaterial;

	internal static int __PropertyOffset_MaskedMaterial_OneSided;

	internal static int __PropertyOffset_RenderTarget;

	internal static int __PropertyOffset_MaterialInstance;

	internal static int __PropertyOffset_bAddedToScreen;

	internal static int __PropertyOffset_bEditTimeUsable;

	internal static int __PropertyOffset_SharedLayerName;

	internal static int __PropertyOffset_LayerZOrder;

	internal static int __PropertyOffset_CylinderArcAngle;

	internal static int __PropertyOffset_Widget;

	public unsafe TSubclassOf<UUserWidget> WidgetClass
	{
		get
		{
			return *(TSubclassOf<UUserWidget>*)(NativePtr + __PropertyOffset_WidgetClass);
		}
		set
		{
			*(TSubclassOf<UUserWidget>*)(NativePtr + __PropertyOffset_WidgetClass) = value;
		}
	}

	public unsafe FIntPoint DrawSize
	{
		get
		{
			return *(FIntPoint*)(NativePtr + __PropertyOffset_DrawSize);
		}
		set
		{
			*(FIntPoint*)(NativePtr + __PropertyOffset_DrawSize) = value;
		}
	}

	public unsafe bool bManuallyRedraw
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bManuallyRedraw);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bManuallyRedraw) = value;
		}
	}

	public unsafe bool bRedrawRequested
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRedrawRequested);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRedrawRequested) = value;
		}
	}

	public unsafe float RedrawTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RedrawTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RedrawTime) = value;
		}
	}

	public unsafe FIntPoint CurrentDrawSize
	{
		get
		{
			return *(FIntPoint*)(NativePtr + __PropertyOffset_CurrentDrawSize);
		}
		set
		{
			*(FIntPoint*)(NativePtr + __PropertyOffset_CurrentDrawSize) = value;
		}
	}

	public unsafe bool bDrawAtDesiredSize
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDrawAtDesiredSize);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDrawAtDesiredSize) = value;
		}
	}

	public unsafe FVector2D Pivot
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_Pivot);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_Pivot) = value;
		}
	}

	public unsafe bool bReceiveHardwareInput
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bReceiveHardwareInput);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bReceiveHardwareInput) = value;
		}
	}

	public unsafe bool bWindowFocusable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bWindowFocusable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bWindowFocusable) = value;
		}
	}

	public unsafe bool bApplyGammaCorrection
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bApplyGammaCorrection);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bApplyGammaCorrection) = value;
		}
	}

	public unsafe FLinearColor BackgroundColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_BackgroundColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_BackgroundColor) = value;
		}
	}

	public unsafe FLinearColor TintColorAndOpacity
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_TintColorAndOpacity);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_TintColorAndOpacity) = value;
		}
	}

	public unsafe float OpacityFromTexture
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OpacityFromTexture);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OpacityFromTexture) = value;
		}
	}

	public unsafe bool bIsTwoSided
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsTwoSided);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsTwoSided) = value;
		}
	}

	public unsafe bool TickWhenOffscreen
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_TickWhenOffscreen);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_TickWhenOffscreen) = value;
		}
	}

	public unsafe UBodySetup? BodySetup
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBodySetup>((void**)(NativePtr + __PropertyOffset_BodySetup));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BodySetup), value);
		}
	}

	public unsafe UMaterialInterface? TranslucentMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_TranslucentMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TranslucentMaterial), value);
		}
	}

	public unsafe UMaterialInterface? TranslucentMaterial_OneSided
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_TranslucentMaterial_OneSided));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TranslucentMaterial_OneSided), value);
		}
	}

	public unsafe UMaterialInterface? OpaqueMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_OpaqueMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OpaqueMaterial), value);
		}
	}

	public unsafe UMaterialInterface? OpaqueMaterial_OneSided
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_OpaqueMaterial_OneSided));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OpaqueMaterial_OneSided), value);
		}
	}

	public unsafe UMaterialInterface? MaskedMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_MaskedMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaskedMaterial), value);
		}
	}

	public unsafe UMaterialInterface? MaskedMaterial_OneSided
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_MaskedMaterial_OneSided));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaskedMaterial_OneSided), value);
		}
	}

	public unsafe UTextureRenderTarget2D? RenderTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(NativePtr + __PropertyOffset_RenderTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RenderTarget), value);
		}
	}

	public unsafe UMaterialInstanceDynamic? MaterialInstance
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(NativePtr + __PropertyOffset_MaterialInstance));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialInstance), value);
		}
	}

	public unsafe bool bAddedToScreen
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAddedToScreen);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAddedToScreen) = value;
		}
	}

	public unsafe bool bEditTimeUsable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEditTimeUsable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEditTimeUsable) = value;
		}
	}

	public unsafe FName SharedLayerName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_SharedLayerName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_SharedLayerName) = value;
		}
	}

	public unsafe int LayerZOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LayerZOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LayerZOrder) = value;
		}
	}

	public unsafe float CylinderArcAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CylinderArcAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CylinderArcAngle) = value;
		}
	}

	public unsafe UUserWidget? Widget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUserWidget>((void**)(NativePtr + __PropertyOffset_Widget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Widget), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWidgetComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWidgetComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetWindowFocusable(bool bInWindowFocusable)
	{
		__SetWindowFocusable_Internal(NativePtr, bInWindowFocusable);
	}

	public void SetWidget(UUserWidget? Widget)
	{
		__SetWidget_Internal(NativePtr, Widget?.NativePtr ?? IntPtr.Zero);
	}

	public void SetTwoSided(bool bWantTwoSided)
	{
		__SetTwoSided_Internal(NativePtr, bWantTwoSided);
	}

	public void SetTintColorAndOpacity(FLinearColor NewTintColorAndOpacity)
	{
		__SetTintColorAndOpacity_Internal(NativePtr, NewTintColorAndOpacity);
	}

	public void SetTickWhenOffscreen(bool bWantTickWhenOffscreen)
	{
		__SetTickWhenOffscreen_Internal(NativePtr, bWantTickWhenOffscreen);
	}

	public void SetRedrawTime(float InRedrawTime)
	{
		__SetRedrawTime_Internal(NativePtr, InRedrawTime);
	}

	public void SetPivot(in FVector2D InPivot)
	{
		__SetPivot_Internal(NativePtr, in InPivot);
	}

	public void SetManuallyRedraw(bool bUseManualRedraw)
	{
		__SetManuallyRedraw_Internal(NativePtr, bUseManualRedraw);
	}

	public void SetDrawSize(FVector2D Size)
	{
		__SetDrawSize_Internal(NativePtr, Size);
	}

	public void SetDrawAtDesiredSize(bool bInDrawAtDesiredSize)
	{
		__SetDrawAtDesiredSize_Internal(NativePtr, bInDrawAtDesiredSize);
	}

	public void SetCylinderArcAngle(float InCylinderArcAngle)
	{
		__SetCylinderArcAngle_Internal(NativePtr, InCylinderArcAngle);
	}

	public void SetBackgroundColor(FLinearColor NewBackgroundColor)
	{
		__SetBackgroundColor_Internal(NativePtr, NewBackgroundColor);
	}

	public void RequestRedraw()
	{
		__RequestRedraw_Internal(NativePtr);
	}

	public bool IsWidgetVisible()
	{
		return __IsWidgetVisible_Internal(NativePtr);
	}

	public bool GetWindowFocusable()
	{
		return __GetWindowFocusable_Internal(NativePtr);
	}

	public UUserWidget? GetWidget()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUserWidget>(__GetWidget_Internal(NativePtr));
	}

	public UUserWidget? GetUserWidgetObject()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUserWidget>(__GetUserWidgetObject_Internal(NativePtr));
	}

	public bool GetTwoSided()
	{
		return __GetTwoSided_Internal(NativePtr);
	}

	public bool GetTickWhenOffscreen()
	{
		return __GetTickWhenOffscreen_Internal(NativePtr);
	}

	public UTextureRenderTarget2D? GetRenderTarget()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTextureRenderTarget2D>(__GetRenderTarget_Internal(NativePtr));
	}

	public float GetRedrawTime()
	{
		return __GetRedrawTime_Internal(NativePtr);
	}

	public FVector2D GetPivot()
	{
		return __GetPivot_Internal(NativePtr);
	}

	public UMaterialInstanceDynamic? GetMaterialInstance()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(__GetMaterialInstance_Internal(NativePtr));
	}

	public bool GetManuallyRedraw()
	{
		return __GetManuallyRedraw_Internal(NativePtr);
	}

	public FVector2D GetDrawSize()
	{
		return __GetDrawSize_Internal(NativePtr);
	}

	public bool GetDrawAtDesiredSize()
	{
		return __GetDrawAtDesiredSize_Internal(NativePtr);
	}

	public float GetCylinderArcAngle()
	{
		return __GetCylinderArcAngle_Internal(NativePtr);
	}

	public FVector2D GetCurrentDrawSize()
	{
		return __GetCurrentDrawSize_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWindowFocusable_Internal(nint @this, bool bInWindowFocusable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWidget_Internal(nint @this, nint Widget);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTwoSided_Internal(nint @this, bool bWantTwoSided);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTintColorAndOpacity_Internal(nint @this, FLinearColor NewTintColorAndOpacity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickWhenOffscreen_Internal(nint @this, bool bWantTickWhenOffscreen);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRedrawTime_Internal(nint @this, float InRedrawTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPivot_Internal(nint @this, in FVector2D InPivot);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetManuallyRedraw_Internal(nint @this, bool bUseManualRedraw);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDrawSize_Internal(nint @this, FVector2D Size);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDrawAtDesiredSize_Internal(nint @this, bool bInDrawAtDesiredSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCylinderArcAngle_Internal(nint @this, float InCylinderArcAngle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBackgroundColor_Internal(nint @this, FLinearColor NewBackgroundColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RequestRedraw_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsWidgetVisible_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetWindowFocusable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetWidget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetUserWidgetObject_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetTwoSided_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetTickWhenOffscreen_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRenderTarget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRedrawTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetPivot_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMaterialInstance_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetManuallyRedraw_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetDrawSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetDrawAtDesiredSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetCylinderArcAngle_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetCurrentDrawSize_Internal(nint @this);

	static UWidgetComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/UMG.WidgetComponent");
	}

	protected UWidgetComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
