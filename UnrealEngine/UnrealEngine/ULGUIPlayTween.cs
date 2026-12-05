using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIPlayTween")]
[UnrealStructLayout(192, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 192)]
public abstract class ULGUIPlayTween : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIPlayTween";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_loopCount;

	internal static int __PropertyOffset_easeType;

	internal static int __PropertyOffset_easeCurve;

	internal static int __PropertyOffset_duration;

	internal static int __PropertyOffset_startDelay;

	internal static int __PropertyOffset_speed;

	internal static int __PropertyOffset_tweener;

	public unsafe int loopCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_loopCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_loopCount) = value;
		}
	}

	public unsafe LTweenEase easeType
	{
		get
		{
			return *(LTweenEase*)(NativePtr + __PropertyOffset_easeType);
		}
		set
		{
			*(LTweenEase*)(NativePtr + __PropertyOffset_easeType) = value;
		}
	}

	public unsafe UCurveFloat? easeCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_easeCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_easeCurve), value);
		}
	}

	public unsafe float duration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_duration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_duration) = value;
		}
	}

	public unsafe float startDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_startDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_startDelay) = value;
		}
	}

	public unsafe float speed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_speed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_speed) = value;
		}
	}

	public unsafe ULTweener? tweener
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULTweener>((void**)(NativePtr + __PropertyOffset_tweener));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_tweener), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void UnregisterOnComplete(in FLGUIDelegateHandleWrapper? InDelegateHandle)
	{
		__UnregisterOnComplete_Internal(NativePtr, (InDelegateHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public void Stop()
	{
		__Stop_Internal(NativePtr);
	}

	public void Start()
	{
		__Start_Internal(NativePtr);
	}

	public void Resume()
	{
		__Resume_Internal(NativePtr);
	}

	public FLGUIDelegateHandleWrapper RegisterOnComplete(in FLGUIPlayTweenCompleteDynamicDelegate? InDelegate)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterOnComplete_Internal(NativePtr, InDelegate?.NativePtr ?? 0), null);
	}

	public void Pause()
	{
		__Pause_Internal(NativePtr);
	}

	public ULTweener? GetTweener()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULTweener>(__GetTweener_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterOnComplete_Internal(nint @this, nint InDelegateHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Stop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Start_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Resume_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterOnComplete_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Pause_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTweener_Internal(nint @this);

	static ULGUIPlayTween()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIPlayTween");
	}

	protected ULGUIPlayTween()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULGUIPlayTween(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
