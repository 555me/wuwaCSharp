using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIPlayTweenComponent")]
[UnrealStructLayout(232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 232)]
public class ULGUIPlayTweenComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIPlayTweenComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_playOnStart;

	internal static int __PropertyOffset_playTween;

	internal static int __PropertyOffset_activeOptimized;

	public unsafe bool playOnStart
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_playOnStart);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_playOnStart) = value;
		}
	}

	public unsafe ULGUIPlayTween? playTween
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUIPlayTween>((void**)(NativePtr + __PropertyOffset_playTween));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_playTween), value);
		}
	}

	public unsafe bool activeOptimized
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_activeOptimized);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_activeOptimized) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIPlayTweenComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIPlayTweenComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Stop()
	{
		__Stop_Internal(NativePtr);
	}

	public void Resume()
	{
		__Resume_Internal(NativePtr);
	}

	public void Play()
	{
		__Play_Internal(NativePtr);
	}

	public void Pause()
	{
		__Pause_Internal(NativePtr);
	}

	public ULGUIPlayTween? GetPlayTween()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPlayTween>(__GetPlayTween_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Stop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Resume_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Play_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Pause_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPlayTween_Internal(nint @this);

	static ULGUIPlayTweenComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIPlayTweenComponent");
	}

	protected ULGUIPlayTweenComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
