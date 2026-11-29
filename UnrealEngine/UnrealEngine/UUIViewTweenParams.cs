#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIViewTweenParams")]
[UnrealStructLayout(232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 232)]
public class UUIViewTweenParams : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIViewTweenParams";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TweenSize;

	internal static int __PropertyOffset_TweenAlpha;

	internal static int __PropertyOffset_TweenTime;

	internal static int __PropertyOffset_ViewNameBlackList;

	private TArray<string>? _ViewNameBlackList;

	public unsafe float TweenSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TweenSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TweenSize) = value;
		}
	}

	public unsafe float TweenAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TweenAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TweenAlpha) = value;
		}
	}

	public unsafe float TweenTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TweenTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TweenTime) = value;
		}
	}

	public TArray<string> ViewNameBlackList
	{
		get
		{
			FastCheckIsValid();
			return _ViewNameBlackList ?? (_ViewNameBlackList = new TArray<string>(NativePtr + __PropertyOffset_ViewNameBlackList, this));
		}
		set
		{
			ViewNameBlackList.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIViewTweenParams()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIViewTweenParams(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public TArray<string> GetViewNameBlackList()
	{
		return new TArray<string>(__GetViewNameBlackList_Internal(NativePtr), null);
	}

	public float GetTweenTime()
	{
		return __GetTweenTime_Internal(NativePtr);
	}

	public float GetTweenSize()
	{
		return __GetTweenSize_Internal(NativePtr);
	}

	public float GetTweenAlpha()
	{
		return __GetTweenAlpha_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetViewNameBlackList_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTweenTime_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTweenSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTweenAlpha_Internal(nint @this);

	static UUIViewTweenParams()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIViewTweenParams");
	}

	protected UUIViewTweenParams(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
