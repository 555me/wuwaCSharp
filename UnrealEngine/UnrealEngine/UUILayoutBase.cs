#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UILayoutBase")]
[UnrealStructLayout(384, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 384)]
public abstract class UUILayoutBase : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UILayoutBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GridAnimationStartTime;

	internal static int __PropertyOffset_GridAnimationInterval;

	internal static int __PropertyOffset_IsInAnimation;

	internal static int __PropertyOffset_bIsScaleCalculated;

	internal static int __PropertyOffset_bUseOriginalChildrenOrder;

	internal static int __PropertyOffset_OnRebuildLayoutDelegate;

	private FOnRebuildLayoutDelegate? _OnRebuildLayoutDelegate;

	public unsafe float GridAnimationStartTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GridAnimationStartTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GridAnimationStartTime) = value;
		}
	}

	public unsafe float GridAnimationInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GridAnimationInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GridAnimationInterval) = value;
		}
	}

	public unsafe bool IsInAnimation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsInAnimation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsInAnimation) = value;
		}
	}

	public unsafe bool bIsScaleCalculated
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsScaleCalculated);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsScaleCalculated) = value;
		}
	}

	public unsafe bool bUseOriginalChildrenOrder
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseOriginalChildrenOrder);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseOriginalChildrenOrder) = value;
		}
	}

	public FOnRebuildLayoutDelegate OnRebuildLayoutDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnRebuildLayoutDelegate ?? (_OnRebuildLayoutDelegate = new FOnRebuildLayoutDelegate(NativePtr + __PropertyOffset_OnRebuildLayoutDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnRebuildLayoutDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetInAnimation(bool state)
	{
		__SetInAnimation_Internal(NativePtr, state);
	}

	public void SetGridAnimationStartTime(float value)
	{
		__SetGridAnimationStartTime_Internal(NativePtr, value);
	}

	public void SetGridAnimationInterval(float value)
	{
		__SetGridAnimationInterval_Internal(NativePtr, value);
	}

	public bool GetInAnimation()
	{
		return __GetInAnimation_Internal(NativePtr);
	}

	public float GetGridAnimationStartTime()
	{
		return __GetGridAnimationStartTime_Internal(NativePtr);
	}

	public float GetGridAnimationInterval()
	{
		return __GetGridAnimationInterval_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInAnimation_Internal(nint @this, bool state);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGridAnimationStartTime_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGridAnimationInterval_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetInAnimation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGridAnimationStartTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGridAnimationInterval_Internal(nint @this);

	static UUILayoutBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UILayoutBase");
	}

	protected UUILayoutBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUILayoutBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
