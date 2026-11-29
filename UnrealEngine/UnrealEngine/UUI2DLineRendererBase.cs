using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UI2DLineRendererBase")]
[UnrealStructLayout(2256, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2256)]
public abstract class UUI2DLineRendererBase : UUISpriteBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UI2DLineRendererBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LineWidth;

	internal static int __PropertyOffset_EndType;

	internal static int __PropertyOffset_LineWidthOffset;

	internal static int __PropertyOffset_bFixedThickness;

	internal static int __PropertyOffset_bEnableDash;

	internal static int __PropertyOffset_DashLength;

	internal static int __PropertyOffset_DashGapRatio;

	public unsafe float LineWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LineWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LineWidth) = value;
		}
	}

	public unsafe EUI2DLineRenderer_EndType EndType
	{
		get
		{
			return *(EUI2DLineRenderer_EndType*)(NativePtr + __PropertyOffset_EndType);
		}
		set
		{
			*(EUI2DLineRenderer_EndType*)(NativePtr + __PropertyOffset_EndType) = value;
		}
	}

	public unsafe float LineWidthOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LineWidthOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LineWidthOffset) = value;
		}
	}

	public unsafe bool bFixedThickness
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFixedThickness);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFixedThickness) = value;
		}
	}

	public unsafe bool bEnableDash
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableDash);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableDash) = value;
		}
	}

	public unsafe float DashLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DashLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DashLength) = value;
		}
	}

	public unsafe float DashGapRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DashGapRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DashGapRatio) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetLineWidthOffset(float newValue)
	{
		__SetLineWidthOffset_Internal(NativePtr, newValue);
	}

	public void SetLineWidth(float newValue)
	{
		__SetLineWidth_Internal(NativePtr, newValue);
	}

	public void SetEndType(EUI2DLineRenderer_EndType newValue)
	{
		__SetEndType_Internal(NativePtr, newValue);
	}

	public void SetDashLength(float newValue)
	{
		__SetDashLength_Internal(NativePtr, newValue);
	}

	public void SetDashGapRatio(float newValue)
	{
		__SetDashGapRatio_Internal(NativePtr, newValue);
	}

	public void SetDashEnabled(bool bNewValue)
	{
		__SetDashEnabled_Internal(NativePtr, bNewValue);
	}

	public ULTweener? LineWidthTo(float endValue, float duration, float delay = 0f, LTweenEase easeType = LTweenEase.OutCubic)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__LineWidthTo_Internal(NativePtr, endValue, duration, delay, easeType));
	}

	public float GetLineWidthOffset()
	{
		return __GetLineWidthOffset_Internal(NativePtr);
	}

	public float GetLineWidth()
	{
		return __GetLineWidth_Internal(NativePtr);
	}

	public EUI2DLineRenderer_EndType GetEndType()
	{
		return __GetEndType_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLineWidthOffset_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLineWidth_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEndType_Internal(nint @this, EUI2DLineRenderer_EndType newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDashLength_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDashGapRatio_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDashEnabled_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LineWidthTo_Internal(nint @this, float endValue, float duration, float delay, LTweenEase easeType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetLineWidthOffset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetLineWidth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EUI2DLineRenderer_EndType __GetEndType_Internal(nint @this);

	static UUI2DLineRendererBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UI2DLineRendererBase");
	}

	protected UUI2DLineRendererBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUI2DLineRendererBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
