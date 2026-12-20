#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UILayoutWithAnimation")]
[UnrealStructLayout(416, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 416)]
public abstract class UUILayoutWithAnimation : UUILayoutBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UILayoutWithAnimation";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AnimationType;

	internal static int __PropertyOffset_AnimationDuration;

	internal static int __PropertyOffset_TweenerArray;

	private TArray<ULTweener>? _TweenerArray;

	public unsafe EUILayoutChangePositionAnimationType AnimationType
	{
		get
		{
			return *(EUILayoutChangePositionAnimationType*)(NativePtr + __PropertyOffset_AnimationType);
		}
		set
		{
			*(EUILayoutChangePositionAnimationType*)(NativePtr + __PropertyOffset_AnimationType) = value;
		}
	}

	public unsafe float AnimationDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AnimationDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AnimationDuration) = value;
		}
	}

	public TArray<ULTweener> TweenerArray
	{
		get
		{
			FastCheckIsValid();
			return _TweenerArray ?? (_TweenerArray = new TArray<ULTweener>(NativePtr + __PropertyOffset_TweenerArray, this));
		}
		set
		{
			TweenerArray.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetAnimationType(EUILayoutChangePositionAnimationType value)
	{
		__SetAnimationType_Internal(NativePtr, value);
	}

	public void SetAnimationDuration(float value)
	{
		__SetAnimationDuration_Internal(NativePtr, value);
	}

	public EUILayoutChangePositionAnimationType GetAnimationType()
	{
		return __GetAnimationType_Internal(NativePtr);
	}

	public float GetAnimationDuration()
	{
		return __GetAnimationDuration_Internal(NativePtr);
	}

	public void CancelAnimation(bool callComplete = false)
	{
		__CancelAnimation_Internal(NativePtr, callComplete);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimationType_Internal(nint @this, EUILayoutChangePositionAnimationType value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAnimationDuration_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EUILayoutChangePositionAnimationType __GetAnimationType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAnimationDuration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CancelAnimation_Internal(nint @this, bool callComplete);

	static UUILayoutWithAnimation()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UILayoutWithAnimation");
	}

	protected UUILayoutWithAnimation()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUILayoutWithAnimation(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
