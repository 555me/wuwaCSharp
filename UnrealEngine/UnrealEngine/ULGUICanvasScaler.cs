#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUICanvasScaler")]
[UnrealStructLayout(368, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 368)]
public class ULGUICanvasScaler : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUICanvasScaler";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnViewportSizeChanged;

	private FOnViewportSizeChanged? _OnViewportSizeChanged;

	internal static int __PropertyOffset_ProjectionType;

	internal static int __PropertyOffset_FOVAngle;

	internal static int __PropertyOffset_NearClipPlane;

	internal static int __PropertyOffset_FarClipPlane;

	internal static int __PropertyOffset_ReferenceResolution;

	internal static int __PropertyOffset_MatchFromWidthToHeight;

	internal static int __PropertyOffset_Canvas;

	public FOnViewportSizeChanged OnViewportSizeChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnViewportSizeChanged ?? (_OnViewportSizeChanged = new FOnViewportSizeChanged(NativePtr + __PropertyOffset_OnViewportSizeChanged, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnViewportSizeChanged, value?.NativePtr ?? 0);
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

	public unsafe float NearClipPlane
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NearClipPlane);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NearClipPlane) = value;
		}
	}

	public unsafe float FarClipPlane
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FarClipPlane);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FarClipPlane) = value;
		}
	}

	public unsafe FVector2D ReferenceResolution
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_ReferenceResolution);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_ReferenceResolution) = value;
		}
	}

	public unsafe float MatchFromWidthToHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MatchFromWidthToHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MatchFromWidthToHeight) = value;
		}
	}

	public unsafe ULGUICanvas? Canvas
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUICanvas>((void**)(NativePtr + __PropertyOffset_Canvas));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Canvas), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUICanvasScaler()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUICanvasScaler(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetReferenceResolution(FVector2D value)
	{
		__SetReferenceResolution_Internal(NativePtr, value);
	}

	public void SetProjectionType(ECameraProjectionMode value)
	{
		__SetProjectionType_Internal(NativePtr, value);
	}

	public void SetNearClipPlane(float value)
	{
		__SetNearClipPlane_Internal(NativePtr, value);
	}

	public void SetMatchFromWidthToHeight(float value)
	{
		__SetMatchFromWidthToHeight_Internal(NativePtr, value);
	}

	public void SetFovAngle(float value)
	{
		__SetFovAngle_Internal(NativePtr, value);
	}

	public void SetFarClipPlane(float value)
	{
		__SetFarClipPlane_Internal(NativePtr, value);
	}

	public unsafe bool Project3DToScreen(in FVector Position3D, ref FVector2D OutPosition2D)
	{
		fixed (FVector2D* ptr = &OutPosition2D)
		{
			void* ptr2 = ptr;
			return __Project3DToScreen_Internal(NativePtr, in Position3D, ref OutPosition2D);
		}
	}

	public FVector2D GetReferenceResolution()
	{
		return __GetReferenceResolution_Internal(NativePtr);
	}

	public TEnumAsByte<ECameraProjectionMode> GetProjectionType()
	{
		return __GetProjectionType_Internal(NativePtr);
	}

	public float GetNearClipPlane()
	{
		return __GetNearClipPlane_Internal(NativePtr);
	}

	public float GetMatchFromWidthToHeight()
	{
		return __GetMatchFromWidthToHeight_Internal(NativePtr);
	}

	public float GetFovAngle()
	{
		return __GetFovAngle_Internal(NativePtr);
	}

	public float GetFarClipPlane()
	{
		return __GetFarClipPlane_Internal(NativePtr);
	}

	public FVector2D ConvertPositionFromViewportToLGUICanvas(in FVector2D position)
	{
		return __ConvertPositionFromViewportToLGUICanvas_Internal(NativePtr, in position);
	}

	public FVector2D ConvertPositionFromLGUICanvasToViewport(in FVector2D position)
	{
		return __ConvertPositionFromLGUICanvasToViewport_Internal(NativePtr, in position);
	}

	public unsafe void CalculateAdaptedSizeAndScale(float Width, float Height, ref float OutWidth, ref float OutHeight, ref float OutScale)
	{
		fixed (float* ptr = &OutWidth)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &OutHeight)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &OutScale)
				{
					void* ptr6 = ptr5;
					__CalculateAdaptedSizeAndScale_Internal(NativePtr, Width, Height, ref OutWidth, ref OutHeight, ref OutScale);
				}
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetReferenceResolution_Internal(nint @this, FVector2D value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetProjectionType_Internal(nint @this, TEnumAsByte<ECameraProjectionMode> value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNearClipPlane_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMatchFromWidthToHeight_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFovAngle_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFarClipPlane_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Project3DToScreen_Internal(nint @this, in FVector Position3D, ref FVector2D OutPosition2D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __GetReferenceResolution_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ECameraProjectionMode> __GetProjectionType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetNearClipPlane_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMatchFromWidthToHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFovAngle_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFarClipPlane_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __ConvertPositionFromViewportToLGUICanvas_Internal(nint @this, in FVector2D position);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D __ConvertPositionFromLGUICanvasToViewport_Internal(nint @this, in FVector2D position);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CalculateAdaptedSizeAndScale_Internal(nint @this, float Width, float Height, ref float OutWidth, ref float OutHeight, ref float OutScale);

	static ULGUICanvasScaler()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUICanvasScaler");
	}

	protected ULGUICanvasScaler(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
