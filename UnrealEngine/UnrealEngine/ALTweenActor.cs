#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LTween.LTweenActor")]
[UnrealStructLayout(1128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1128)]
public class ALTweenActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LTween.LTweenActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_tweenerList;

	private TArray<ULTweener>? _tweenerList;

	internal static int __PropertyOffset_reserveTweenerList;

	private TArray<ULTweener>? _reserveTweenerList;

	internal static int __PropertyOffset_GlobalPlayRate;

	public TArray<ULTweener> tweenerList
	{
		get
		{
			FastCheckIsValid();
			return _tweenerList ?? (_tweenerList = new TArray<ULTweener>(NativePtr + __PropertyOffset_tweenerList, this));
		}
		set
		{
			tweenerList.CopyAssign(value);
		}
	}

	public TArray<ULTweener> reserveTweenerList
	{
		get
		{
			FastCheckIsValid();
			return _reserveTweenerList ?? (_reserveTweenerList = new TArray<ULTweener>(NativePtr + __PropertyOffset_reserveTweenerList, this));
		}
		set
		{
			reserveTweenerList.CopyAssign(value);
		}
	}

	public unsafe float GlobalPlayRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GlobalPlayRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GlobalPlayRate) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ALTweenActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ALTweenActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetGlobalPlayRate(float NewPlayRate)
	{
		__SetGlobalPlayRate_Internal(NativePtr, NewPlayRate);
	}

	public void KillAllTweens(bool callComplete = false)
	{
		__KillAllTweens_Internal(NativePtr, callComplete);
	}

	public static ALTweenActor? GetLTweenInstance(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ALTweenActor>(__GetLTweenInstance_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public float GetGlobalPlayRate()
	{
		return __GetGlobalPlayRate_Internal(NativePtr);
	}

	public void EnableTick()
	{
		__EnableTick_Internal(NativePtr);
	}

	public void DisableTick()
	{
		__DisableTick_Internal(NativePtr);
	}

	public void CustomTick(float DeltaTime)
	{
		__CustomTick_Internal(NativePtr, DeltaTime);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGlobalPlayRate_Internal(nint @this, float NewPlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KillAllTweens_Internal(nint @this, bool callComplete);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLTweenInstance_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetGlobalPlayRate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnableTick_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DisableTick_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CustomTick_Internal(nint @this, float DeltaTime);

	static ALTweenActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LTween.LTweenActor");
	}

	protected ALTweenActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
